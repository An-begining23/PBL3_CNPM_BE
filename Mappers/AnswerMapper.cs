using api.Dtos.Option;
using api.Dtos.User;
using api.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using api.Dtos.Answer;
namespace api.Mappers
{
    public class AnswerMapper
    {
       public static AnswerDto MapToDto(Answer answer)
        {
            if (answer == null)
            {
                throw new ArgumentNullException(nameof(answer));
            }

            return new AnswerDto
            {
                AnswerId = answer.AnswerId,
                UserId = answer.UserId
            };
        }
        public static Answer MapToModel(AnswerDto answerDto)
        {
            if (answerDto == null)
            {
                throw new ArgumentNullException(nameof(answerDto));
            }

            return new Answer
            {
                AnswerId = answerDto.AnswerId,
                UserId = answerDto.UserId
               
                
            };
        }
        public static List<AnswerDto> MapToDtoList(List<Answer> answers)
        {
            if (answers == null)
            {
                throw new ArgumentNullException(nameof(answers));
            }

            return answers.Select(MapToDto).ToList();
        }
        public static List<Answer> MapToModelList(List<AnswerDto> answerDtos)
        {
            if (answerDtos == null)
            {
                throw new ArgumentNullException(nameof(answerDtos));
            }

            return answerDtos.Select(MapToModel).ToList();
        }
    }
}