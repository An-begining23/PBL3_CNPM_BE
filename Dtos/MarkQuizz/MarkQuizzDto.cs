using api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
namespace api.Dtos.MarkQuizz
{
    public class MarkQuizzDto
    {
          public string MarkQuizzId { get; set; }=string.Empty;
        public double Score { get; set; }
        public bool Status { get; set; }
        public string TotalQuizz { get; set; }=string.Empty;
        public string StudentId { get; set; }=string.Empty;
        public string QuizzId { get; set; }=string.Empty;
       
    }
}