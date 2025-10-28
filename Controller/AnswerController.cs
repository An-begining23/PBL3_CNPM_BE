using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Data;
using api.Interfaces;
using api.Repository;
using Microsoft.AspNetCore.Authorization;
using api.Dtos.Answer;
using api.Dtos.AnswerOfUser; // Ensure this namespace contains CreateAnswerRequestDto
using api.Mappers;
using api.Dtos.QAnswer;
using Microsoft.VisualBasic;


namespace api.Controller
{
    [Route("api/v1/answers")]
    public class AnswerController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public AnswerController(ApplicationDBContext context)
        {
            _context = context;
        }

        // POST: api/v1/answer

        [HttpPost]
        public async Task<IActionResult> CreateAnswer([FromBody] CreateAnswerRequestDto answerRequest)
        {
            if (answerRequest == null || answerRequest.ListAnswerOfUser == null || !answerRequest.ListAnswerOfUser.Any())
            {
                return BadRequest("Dữ liệu không hợp lệ hoặc không có câu trả lời.");
            }

            var userExists = await _context.Users.AnyAsync(u => u.UserId == answerRequest.UserId);
            if (!userExists)
            {
                return BadRequest($"UserId '{answerRequest.UserId}' không tồn tại.");
            }

            var quizExists = await _context.Quizzes.AnyAsync(q => q.QuizzId == answerRequest.QuizzId);
            if (!quizExists)
            {
                return BadRequest($"QuizzId '{answerRequest.QuizzId}' không tồn tại.");
            }

            var questionIds = await _context.Questions
                .Where(q => q.QuizzId == answerRequest.QuizzId)
                .Select(q => q.QuestionId)
                .ToListAsync();

            foreach (var userAnswer in answerRequest.ListAnswerOfUser)
            {
                if (string.IsNullOrEmpty(userAnswer.QuestionId) || !questionIds.Contains(userAnswer.QuestionId))
                {
                    return BadRequest($"QuestionId '{userAnswer.QuestionId}' không hợp lệ hoặc không thuộc quiz.");
                }

                if (string.IsNullOrEmpty(userAnswer.AnswerContent))
                {
                    return BadRequest("AnswerContent không được để trống.");
                }
            }

            var correctOptions = await _context.Options
                .Where(o => questionIds.Contains(o.QuestionId) && o.IsCorrect)
                .Select(o => new { o.OptionId, o.QuestionId })
                .ToListAsync();

            var answerId = Guid.NewGuid().ToString();
            int correctCount = 0;

            var answer = new Answer
            {
                AnswerId = answerId,
                UserId = answerRequest.UserId,
                QuizzId = answerRequest.QuizzId,
                MarkQuizz = "0"
            };
            _context.Answers.Add(answer);

            foreach (var userAnswer in answerRequest.ListAnswerOfUser)
            {
                var answerOfUser = new AnswerOfUser
                {
                    AnswerOfUserId = Guid.NewGuid().ToString(),
                    AnswerId = answerId,
                    QuestionId = userAnswer.QuestionId,
                    AnswerContent = userAnswer.AnswerContent
                };
                _context.AnswerOfUsers.Add(answerOfUser);

                var correctOption = correctOptions
                    .FirstOrDefault(o => o.QuestionId == userAnswer.QuestionId && o.OptionId == userAnswer.AnswerContent);

                if (correctOption != null)
                {
                    correctCount++;
                }}

            answer.MarkQuizz = correctCount.ToString();
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                var sqlEx = ex.GetBaseException() as Microsoft.Data.SqlClient.SqlException;
                if (sqlEx != null)
                {
                    return BadRequest($"Lỗi cơ sở dữ liệu: {sqlEx.Message}");
                }
                throw;
            }

            return Ok(new { Message = "Câu trả lời đã được lưu thành công!", MarkQuizz = correctCount, answerId = answer.AnswerId });
        }

        [HttpGet("{answerId}")]
        public async Task<IActionResult> GetAnswersByAnswerId(string answerId)
        {
            // Truy vấn câu trả lời theo AnswerId
            var answers = await _context.AnswerOfUsers
                .Where(aou => aou.AnswerId == answerId) // Lọc theo AnswerId
                .Include(aou => aou.Answer) // Bao gồm câu trả lời chính
                .Include(aou => aou.Question) // Bao gồm câu hỏi liên kết
                .ToListAsync();

            if (answers == null || answers.Count == 0)
            {
                return NotFound("Không tìm thấy câu trả lời cho AnswerId này.");
            }
            var existanswer = await _context.Answers.FirstOrDefaultAsync(ea => ea.AnswerId == answerId);
            var existquizz = await _context.Quizzes.FirstOrDefaultAsync(a => a.QuizzId == existanswer.QuizzId);
            var existcourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == existquizz.CourseId);
            var existquestion = await _context.Questions.FirstOrDefaultAsync(qu => qu.QuizzId == existquizz.QuizzId);
            // Chuyển đổi thành DTO để trả về
            string exsitCourseid = existquizz != null ? existquizz.CourseId : null;
            var results = answers.Select(aou => new AnswerOfUserResponseDto
            {
                QuestionId = aou.QuestionId,
                AnswerContent = aou.AnswerContent
            }).ToList();

            // Declare and initialize the list for correct options
            List<Options> existingTrueOption = new List<Options>();
            if (existquestion != null)
            {
                existingTrueOption = await _context.Options
                    .Where(o => o.QuestionId == existquestion.QuestionId)
                    .Where(o => o.IsCorrect == true)
                    .ToListAsync();
            }
            int count = 0;
            foreach (var trueoption in existingTrueOption)
            {
                foreach (var result in results)
                {
                    if (result.AnswerContent == trueoption.OptionText)
                    {
                        count++;
                    }
                }
            }
            existanswer.MarkQuizz = count.ToString();
            if (!string.IsNullOrEmpty(existanswer.MarkQuizz))
                existanswer.MarkQuizz = count.ToString();
            _context.Answers.Update(existanswer);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                courseid = exsitCourseid,
                coursename = existcourse.Title,
                markquizz = count,
                results
            }); // Trả về tất cả AnswerOfUser cho AnswerId
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetAnswersByUserId([FromQuery] string userId)
        {
            // Truy vấn câu trả lời của người dùng theo UserId
            var answers = await _context.Answers
                .Where(a => a.UserId == userId) // Lọc theo UserId
                .Include(a => a.ListAnswerOfUser) // Bao gồm các AnswerOfUser
                .ThenInclude(au => au.Question) // Bao gồm câu hỏi liên kết
                .ToListAsync();
            var existanswer = await _context.Answers.FirstOrDefaultAsync(a => a.UserId == userId);
            var exsitquizz = await _context.Quizzes.FirstOrDefaultAsync(q => q.QuizzId == existanswer.QuizzId);
            var existcourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == exsitquizz.CourseId);
            var listquestion = new List<Question>();
            if (exsitquizz != null)
            {
                listquestion = await _context.Questions.Where(q => q.QuizzId == exsitquizz.QuizzId).ToListAsync();
            }
            var existmarkquizz = await _context.MarkQuizzes.FirstOrDefaultAsync(m => m.QuizzId == exsitquizz.QuizzId);
            // Chuyển đổi thành DTO để trả về
            var result = answers.Select(a => new AnswerResponseDto
            {
                AnswerId = a.AnswerId,
                UserId = a.UserId,
                QuizzId = a.QuizzId,
                MarkQuizz = existmarkquizz.Score.ToString(),
                TotalMark = listquestion.Count.ToString(),
                ListAnswerOfUser = a.ListAnswerOfUser.Select(au => new AnswerOfUserResponseDto
                {
                    QuestionId = au.QuestionId,
                    AnswerContent = au.AnswerContent
                }).ToList()
            }).ToList();
            return Ok(result); // Trả về tất cả câu trả lời cho người dùng
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAnswers()
        {
            var answers = await _context.Answers
                .Include(a => a.ListAnswerOfUser)
                .ThenInclude(au => au.Question)
                .ToListAsync();
            // Lấy dữ liệu bổ sung
            var quizzData = await _context.Quizzes
                .ToDictionaryAsync(q => q.QuizzId, q => new { q.Title, q.CourseId });

            var courseData = await _context.Courses
                .ToDictionaryAsync(c => c.CourseId, c => new { c.Title, c.CourseId });
            // Đếm số lượng câu hỏi trong mỗi quiz và course
            var questionCountByQuizz = await _context.Questions
                .GroupBy(q => q.QuizzId)
                .ToDictionaryAsync(g => g.Key, g => g.Count());

            var questionCountByCourse = await _context.Questions
                .Join(_context.Quizzes, q => q.QuizzId, z => z.QuizzId, (q, z) => new { q, z.CourseId })
                .GroupBy(x => x.CourseId)
                .ToDictionaryAsync(g => g.Key, g => g.Count());

            var result = answers.Select(a => new AnswerResponseDto
            {
                AnswerId = a.AnswerId,
                UserId = a.UserId,
                QuizzId = a.QuizzId,
                MarkQuizz = a.MarkQuizz,
                TotalMark = questionCountByQuizz.ContainsKey(a.QuizzId) ? questionCountByQuizz[a.QuizzId].ToString() : "0",
                QuizzName = quizzData.ContainsKey(a.QuizzId) ? quizzData[a.QuizzId].Title : null,
                CourseName = (quizzData.ContainsKey(a.QuizzId) && courseData.ContainsKey(quizzData[a.QuizzId].CourseId))
                    ? courseData[quizzData[a.QuizzId].CourseId].Title
                    : null,
                CourseId = quizzData.ContainsKey(a.QuizzId) ? quizzData[a.QuizzId].CourseId : null,
                ListAnswerOfUser = a.ListAnswerOfUser.Select(au => new AnswerOfUserResponseDto
                {
                    QuestionId = au.QuestionId,
                    AnswerContent = au.AnswerContent
                }).ToList()
            }).ToList();

            return Ok(result);
        }
        [HttpGet("user/{userId}/quiz/{quizzId}")]
        public async Task<IActionResult> GetAnswerByUserIdAndQuizId(string userId, string quizzId)
        {
            // Truy vấn câu trả lời của người dùng cho quiz cụ thể
            var answers = await _context.Answers
                .Where(a => a.UserId == userId && a.QuizzId == quizzId) // Lọc theo UserId và QuizzId
                .Include(a => a.ListAnswerOfUser) // Bao gồm các AnswerOfUser
                .ThenInclude(au => au.Question) // Bao gồm câu hỏi liên kết
                .ToListAsync();

            if (answers == null || answers.Count == 0)
            {
                return NotFound("Không tìm thấy câu trả lời cho người dùng này trong quiz này.");
            }

            // Truy vấn thông tin về quiz và course
            var quizzData = await _context.Quizzes
                .Where(q => q.QuizzId == quizzId)
                .FirstOrDefaultAsync();

            var courseData = await _context.Courses
                .Where(c => c.CourseId == quizzData.CourseId)
                .FirstOrDefaultAsync();

            if (quizzData == null || courseData == null)
            {
                return NotFound("Không tìm thấy thông tin quiz hoặc khóa học.");
            }

            // Tính điểm quiz (MarkQuizz) dựa trên số câu trả lời đúng
            int markQuizz = 0;
            foreach (var answer in answers)
            {
                foreach (var answerOfUser in answer.ListAnswerOfUser)
                {
                    // Tìm lựa chọn đúng trong Options
                    var correctOption = await _context.Options
                        .Where(o => o.QuestionId == answerOfUser.QuestionId && o.IsCorrect)
                        .FirstOrDefaultAsync();

                    if (correctOption != null && correctOption.OptionText == answerOfUser.AnswerContent)
                    {
                        markQuizz++;
                    }
                }
            }

            // Chuyển đổi thành DTO để trả về
            var result = answers.Select(a => new AnswerResponseDto
            {
                AnswerId = a.AnswerId,
                UserId = a.UserId,
                QuizzName = quizzData.Title,
                CourseName = courseData.Title,
                CourseId = courseData.CourseId,
                MarkQuizz = markQuizz.ToString(), // Số điểm của quiz (số câu trả lời đúng)
                ListAnswerOfUser = a.ListAnswerOfUser.Select(au => new AnswerOfUserResponseDto
                {
                    QuestionId = au.QuestionId,
                    AnswerContent = au.AnswerContent
                }).ToList()
            }).ToList();
            return Ok(result);
        }
        [HttpGet("answer/{answerid}")]
        public async Task<IActionResult> GetAnswerById([FromRoute] string answerid)
        {
            var existAnswer = await _context.Answers.FirstOrDefaultAsync(a => a.AnswerId == answerid);
            if (existAnswer == null) return NotFound("Answer not found");
            var existQuizz = await _context.Quizzes.FirstOrDefaultAsync(q => q.QuizzId == existAnswer.QuizzId);
            if (existQuizz == null) return NotFound("Quiz not found");

            
            var existCourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == existQuizz.CourseId);
            if (existCourse == null) return NotFound("Course not found");

            
            var questions = await _context.Questions
                .Where(q => q.QuizzId == existQuizz.QuizzId) 
                .Include(q => q.ListOptions) 
                .ToListAsync();
            var answerOfUsers = await _context.AnswerOfUsers
                .Where(aou => aou.AnswerId == answerid)
                .ToListAsync();
            var result = new
            {
                CourseId = existCourse.CourseId,
                CourseName = existCourse.Title,
                QuizzName = existQuizz.Title,
                Questions = questions.Select(q => new
                {
                    QuestionId = q.QuestionId,
                    QuestionText = q.QuestionContent,
                    listOption = q.ListOptions.Select(o => new
                    {
                        idOption = o.OptionId,
                        textOption = o.OptionText,
                        isCorrect = o.IsCorrect, 
                        isSelect = answerOfUsers.Any(aou => aou.QuestionId == q.QuestionId && aou.AnswerContent == o.OptionId)
                    }).ToList()
                }).ToList()
            };

            return Ok(result);
        }
    }
}
