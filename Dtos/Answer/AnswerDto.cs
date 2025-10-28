using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using api.Dtos.Answer;
using api.Dtos.AnswerOfUser;
namespace api.Dtos.Answer
{
    public class AnswerDto
    {
    public string AnswerId { get; set; } = string.Empty;
    public string UserId { get; set; }= string.Empty;
    public List<AnswerOfUserDto> ListAnswerOfUser { get; set; } = new List<AnswerOfUserDto>();
    }
}
