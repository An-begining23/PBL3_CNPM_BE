using System;
using System.Collections.Generic;
using api.Models;

namespace api.Dtos.Question
{
    public class QuestionDto
    {
         public string QuestionId { get; set; }=string.Empty;
         public string QuestionContent {get;set;}= string.Empty;
        public string Content { get; set; }=string.Empty;
        public string AnswerId { get; set; }=string.Empty;
        public string Answer { get; set; }=string.Empty;
        public string QuizzId { get; set; }=string.Empty;
        public string OptionId { get; set; }=string.Empty;
        
        public List<Options> ListOptions { get; set; }= new List<Options>();
      
    }
}