using System.Collections.Generic;
using api.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using api.Dtos.Quizz;
namespace api.Mappers
{
    public static class QuizzMapper
    {
        public static QuizzDto ToQuizzDto(this Quizz quizz)
        {
            return new QuizzDto
            {
                QuizzId = quizz.QuizzId,
                Title = quizz.Title,
                CreateAt = quizz.CreateAt,
                CourseId = quizz.CourseId,
                Description = quizz.Description
            };
        }
        public static Quizz ToQuizz(this QuizzDto quizzDto)
        {
            return new Quizz
            {
                QuizzId = quizzDto.QuizzId,
                Title = quizzDto.Title,
                CreateAt = quizzDto.CreateAt,
                CourseId = quizzDto.CourseId,
                Description = quizzDto.Description
            };
        }
        public static List<QuizzDto> ToQuizzDtos(this IEnumerable<Quizz> quizzes)
        {
            var quizzDtos = new List<QuizzDto>();
            foreach (var quizz in quizzes)
            {
                quizzDtos.Add(quizz.ToQuizzDto());
            }
            return quizzDtos;

    }
    }
}