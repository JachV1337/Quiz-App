using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz_App_Core.Models
{
    public class QuestionModel
    {
        public string Question { get; set; } = "";
        public string CorrectAnswer { get; set; } = "";
        public int TimeForQuestionInSeconds { get; set; }
        public List<string> Answers { get; set; } = new();
    }
}
