using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz_App_Core.Models
{
    public class QuizModel
    {
        public int Id { get; set; }
        public string NameOfQuiz { get; set; } = "";
        public string Author { get; set; } = "";
        public string DescriptionOfQuiz { get; set; } = "";
        public List<QuestionModel> Questions { get; set; } = new();
        public DateOnly DateOfCreation { get; set; }
    }
}
