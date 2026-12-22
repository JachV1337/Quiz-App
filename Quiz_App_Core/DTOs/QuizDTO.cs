using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz_App_Core.DTOs
{
    public class QuizDTO
    {
        public int Id { get; set; }
        public string NameOfQuiz { get; set; } = "";
        public string Author { get; set; } = "";
        public string DescriptionOfQuiz { get; set; } = "";
    }
}
