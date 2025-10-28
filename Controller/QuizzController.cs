using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Data;
using api.Mappers;
using api.Dtos.Question;
using api.Dtos.Course;
using Microsoft.AspNetCore.Http;
using System;
using api.Dtos.Quizz;
namespace api.Controller
{
    [ApiController]
    [Route("api/v1/quizzes/")]
    public class QuizzController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        public QuizzController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetQuizzById([FromQuery]string courseId)
        {
            var quizz = await _context.Quizzes
                .Include(q => q.Course)
                .FirstOrDefaultAsync(q => q.CourseId == courseId);
            if (quizz == null)
            {
                return NotFound();
            }
            var questions = await _context.Questions
                .Include(q => q.ListOptions)
                .Where(q => q.QuizzId == quizz.QuizzId)
                .ToListAsync();
            quizz.Questions = questions;
            foreach (var question in questions)
            {
                question.ListOptions = await _context.Options
                    .Where(o => o.QuestionId == question.QuestionId)
                    .ToListAsync();
            }
            return Ok(quizz);
        }

        [HttpGet("courseid/{courseId}")]
        public async Task<IActionResult> GetQuizzByCourseId(string courseId)
        {
            var quizzes = await _context.Quizzes
                .Include(q => q.Course)
                .Where(q => q.CourseId == courseId)
                .ToListAsync();
            if (quizzes == null || quizzes.Count == 0)
            {
                return NotFound();
            }
            var questions = await _context.Questions
                .Include(q => q.ListOptions)
                .ToListAsync();
            foreach (var quiz in quizzes)
            {
                quiz.Questions = questions.Where(q => q.QuizzId == quiz.QuizzId).ToList();
                foreach (var question in quiz.Questions)
                {
                    question.ListOptions = await _context.Options.Where(o => o.QuestionId == question.QuestionId).ToListAsync();
                }
            }
            return Ok(quizzes);
        }
        [HttpGet("quizzid/{quizzid}")]
        public async Task<IActionResult> GetQuizzByQuizzId(string quizzId)
        {
            // Lấy quizz theo quizzId, bao gồm Course
            var quizz = await _context.Quizzes
                .Include(q => q.Course)
                .FirstOrDefaultAsync(q => q.QuizzId == quizzId);

            if (quizz == null)
            {
                return NotFound();
            }

            // Lấy danh sách câu hỏi thuộc quizz này
            var questions = await _context.Questions
                .Where(q => q.QuizzId == quizzId)
                .ToListAsync();

            // Lấy tất cả options cho các câu hỏi
            var questionIds = questions.Select(q => q.QuestionId).ToList();
            var allOptions = await _context.Options
                .Where(o => questionIds.Contains(o.QuestionId))
                .ToListAsync();

            // Build kết quả ngắn gọn
            var result = new
            {
                quizzId = quizz.QuizzId,
                title = quizz.Title,
                description = quizz.Description,
                courseId = quizz.CourseId,
                totalQuestion = questions.Count,
                createAt = quizz.CreateAt,
                course = new
                {
                    courseId = quizz.Course?.CourseId,
                    title = quizz.Course?.Title
                },
                questions = questions.Select(q => new
                {
                    questionId = q.QuestionId,
                    questionContent = q.QuestionContent,
                    quizzId = q.QuizzId,
                    listOptions = allOptions
                        .Where(o => o.QuestionId == q.QuestionId)
                        .Select(o => new
                        {
                            optionId = o.OptionId,
                            optionText = o.OptionText,
                            isCorrect = o.IsCorrect
                        }).ToList()
                }).ToList()
            };

            return Ok(result);
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllQuizzShort()
        {
            var quizzes = await _context.Quizzes
                .Include(q => q.Course)
                .ToListAsync();

            var allQuestions = await _context.Questions.ToListAsync();
            var allOptions = await _context.Options.ToListAsync();

            var result = quizzes.Select(quizz => new
            {
                quizzId = quizz.QuizzId,
                title = quizz.Title,
                description = quizz.Description,
                courseId = quizz.CourseId,
                totalQuestion = allQuestions.Count(q => q.QuizzId == quizz.QuizzId),
                createAt = quizz.CreateAt,
                course = new
                {
                    courseId = quizz.Course?.CourseId,
                    title = quizz.Course?.Title
                },
                questions = allQuestions
                    .Where(q => q.QuizzId == quizz.QuizzId)
                    .Select(q => new
                    {
                        questionId = q.QuestionId,
                        questionContent = q.QuestionContent,
                        quizzId = q.QuizzId,
                        listOptions = allOptions
                            .Where(o => o.QuestionId == q.QuestionId)
                            .Select(o => new
                            {
                                optionId = o.OptionId,
                                optionText = o.OptionText,
                                isCorrect = o.IsCorrect
                            }).ToList()
                    }).ToList()
            }).ToList();

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> AddQuizz([FromBody] Quizz quizz)
        {
            
            if (quizz == null || string.IsNullOrEmpty(quizz.Title) || string.IsNullOrEmpty(quizz.Description))
            {
                return BadRequest("Quiz title and description cannot be empty.");
            }
            var existquizz = await _context.Quizzes.FirstOrDefaultAsync(q => q.CourseId == quizz.CourseId);
            if (existquizz != null)
            {
                return Ok(new { status = "fail" });
            }
            // Tạo GUID cho QuizzId
                quizz.QuizzId = Guid.NewGuid().ToString(); // Tạo GUID tự động cho QuizzId
            quizz.CreateAt=DateTime.UtcNow.ToString();

            // Kiểm tra xem CourseId có tồn tại trong cơ sở dữ liệu không
            if (string.IsNullOrEmpty(quizz.CourseId))
            {
                return BadRequest("CourseId is required.");
            }

            var course = await _context.Courses.FindAsync(quizz.CourseId);
            if (course == null)
            {
                return BadRequest("Course not found.");
            }
            await _context.Quizzes.AddAsync(quizz);
            await _context.SaveChangesAsync();

            // Trả về quiz mới được tạo
            return CreatedAtAction(nameof(GetQuizzById), new { quizzId = quizz.QuizzId }, quizz);
        }


        [HttpPatch("{quizzId}")]
        public async Task<IActionResult> UpdateQuizz(string quizzId, [FromBody] Quizz quizz)
        {


            // Tìm Quizz hiện tại
            var existingQuizz = await _context.Quizzes
                .Include(q => q.Questions)
                .ThenInclude(q => q.ListOptions)
                .FirstOrDefaultAsync(q => q.QuizzId == quizzId);

            if (existingQuizz == null)
            {
                return NotFound("Quizz not found.");
            }

            // Cập nhật thông tin Quizz
            existingQuizz.Title = quizz.Title;
            existingQuizz.Description = quizz.Description;
            existingQuizz.CreateAt = quizz.CreateAt;
            existingQuizz.CourseId = quizz.CourseId;

            // Cập nhật danh sách câu hỏi (Questions)
            foreach (var question in quizz.Questions)
            {
                var existingQuestion = existingQuizz.Questions
                    .FirstOrDefault(q => q.QuestionId == question.QuestionId);

                if (existingQuestion != null)
                {
                    // Cập nhật câu hỏi hiện tại
                    existingQuestion.QuestionContent = question.QuestionContent;
                }
                else
                {
                    // Thêm câu hỏi mới
                    question.QuizzId = quizzId;
                    existingQuizz.Questions.Add(question);
                }

                // Cập nhật danh sách lựa chọn (Options) cho câu hỏi
                foreach (var option in question.ListOptions)
                {
                    var existingOption = existingQuestion?.ListOptions
                        .FirstOrDefault(o => o.OptionId == option.OptionId);

                    if (existingOption != null)
                    {
                        // Cập nhật lựa chọn hiện tại
                        existingOption.OptionText = option.OptionText;
                        existingOption.IsCorrect = option.IsCorrect;
                    }
                    else
                    {
                        // Thêm lựa chọn mới
                        if (existingQuestion != null)
                        {
                            option.QuestionId = existingQuestion.QuestionId;
                            existingQuestion.ListOptions.Add(option);
                        }
                    }
                }
            }

            // Lưu thay đổi vào cơ sở dữ liệu
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{quizzId}")]
        public async Task<IActionResult> DeleteQuizz(string quizzId)
        {
            // Tìm Quizz theo quizzId cùng với các bảng liên quan
            var quizz = await _context.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(q => q.ListOptions)
                    .ThenInclude(o => o.Answers) // Bao gồm tất cả các Answer liên quan đến Option
                .Include(q => q.Answers) // Bao gồm các Answer liên quan đến Quizz
                .Include(q => q.AnswerOfUsers) // Bao gồm các AnswerOfUser liên quan đến Quizz
                .FirstOrDefaultAsync(q => q.QuizzId == quizzId);

            if (quizz == null)
            {
                return NotFound("Quizz not found.");
            }

            // Bước 1: Xóa các bản ghi trong AnswerOfUsers liên quan đến QuizzId
            var answerOfUsers = await _context.AnswerOfUsers
                .Where(au => au.Answer.QuizzId == quizz.QuizzId)
                .ToListAsync();

            _context.AnswerOfUsers.RemoveRange(answerOfUsers); // Xóa tất cả AnswerOfUser
            await _context.SaveChangesAsync();

            // Bước 2: Xóa các Answer liên quan đến QuizzId
            var answers = await _context.Answers
                .Where(a => a.QuizzId == quizz.QuizzId)
                .ToListAsync();

            _context.Answers.RemoveRange(answers); // Xóa tất cả Answer
            await _context.SaveChangesAsync();

            // Bước 3: Xóa các Option liên quan đến QuizzId
            var options = await _context.Options
                .Where(o => o.Question.QuizzId == quizz.QuizzId)
                .ToListAsync();

            _context.Options.RemoveRange(options); // Xóa tất cả Option
            await _context.SaveChangesAsync();

            // Bước 4: Xóa các Question liên quan đến QuizzId
            var questions = await _context.Questions
                .Where(q => q.QuizzId == quizz.QuizzId)
                .ToListAsync();

            _context.Questions.RemoveRange(questions); // Xóa tất cả Question
            await _context.SaveChangesAsync();

            // Bước 5: Xóa Quizz
            _context.Quizzes.Remove(quizz); // Xóa Quizz
            await _context.SaveChangesAsync();

            return Ok(new { status = "success" }); // Trả về 204 No Content khi xóa thành công
        }


        //Hàm thêm câu hỏi (AddQuestionByQuizzId)
        [HttpPost("questions")]
        public async Task<IActionResult> AddQuestionByQuizzId([FromBody] QuestionRequestDto requestDto)
        {
            if (string.IsNullOrEmpty(requestDto.QuizzId) || requestDto.Question == null)
            {
                return BadRequest("QuizzId và thông tin câu hỏi không được để trống.");
            }

            var existingQuizz = await _context.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.QuizzId == requestDto.QuizzId);

            if (existingQuizz == null)
            {
                return NotFound("Quizz không tồn tại.");
            }

            // Tạo mới GUID cho QuestionId và OptionId
            var newQuestionId = Guid.NewGuid().ToString();
            foreach (var option in requestDto.Question.ListOptions)
            {
                option.OptionId = Guid.NewGuid().ToString();
            }

            // Gán QuestionId cho DTO để trả về client nếu cần
            requestDto.Question.QuestionId = newQuestionId;
            requestDto.Question.QuizzId = requestDto.QuizzId;

            existingQuizz.Questions.Add(new Question
            {
                QuestionId = newQuestionId,
                QuestionContent = requestDto.Question.Content,
                QuizzId = requestDto.QuizzId,
                ListOptions = requestDto.Question.ListOptions.Select(o => new Options
                {
                    OptionId = o.OptionId,
                    OptionText = o.OptionText,
                    IsCorrect = o.IsCorrect
                }).ToList()
            });

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(AddQuestionByQuizzId), new { quizzId = requestDto.QuizzId, questionId = newQuestionId }, requestDto.Question);
        }


        //Hàm thêm lựa chọn (AddOptionByQuestionId)
        [HttpPatch("questions/{questionid}")]
        public async Task<IActionResult> UpdateQuestion(string questionid, [FromBody] QuestionUpdateWrapperDto requestDto)
        {
            if (requestDto == null || requestDto.Question == null)
            {
                return BadRequest("Question data is required.");
            }

            // Tìm câu hỏi theo questionid
            var existingQuestion = await _context.Questions
                .Include(q => q.ListOptions)
                .FirstOrDefaultAsync(q => q.QuestionId == questionid);

            if (existingQuestion == null)
            {
                return NotFound("Question not found.");
            }

            // Cập nhật nội dung câu hỏi
            existingQuestion.QuestionContent = requestDto.Question.Content;

            // Xóa hết options hiện tại để dễ xử lý cập nhật (cách này đơn giản)
            _context.Options.RemoveRange(existingQuestion.ListOptions);

            // Thêm các options mới từ request
            foreach (var optionDto in requestDto.Question.ListOptions)
            {
                var option = new Options
                {
                    OptionId = Guid.NewGuid().ToString(),
                    OptionText = optionDto.OptionText,
                    IsCorrect = optionDto.IsCorrect,
                    QuestionId = existingQuestion.QuestionId
                };
                existingQuestion.ListOptions.Add(option);
            }

            await _context.SaveChangesAsync();

            return Ok(new { status = "success" });
        }

        public class QuestionUpdateWrapperDto
        {
            public QuestionUpdateDto Question { get; set; }
        }


        [HttpPatch("quizz/{id}")]
        public async Task<IActionResult> UpdateQuizz(string id, [FromBody] QuizzUpdateDto quizzdto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existquizz = await _context.Quizzes.FirstOrDefaultAsync(q => q.QuizzId == id);
            if (existquizz == null)
            {
                return NotFound("Quizz Not Found");
            }

            // Không cần gán lại existquizz.QuizzId = id vì id không thay đổi

            existquizz.Description = quizzdto.Description;

            await _context.SaveChangesAsync();

            return Ok(new { status = "success" });
        }

    }
}