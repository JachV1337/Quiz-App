using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz_App_Core.DTOs
{
    public class QuestionDTO
    {
        public string Question { get; set; } = "";
        public string[] Answers { get; set; } = new string[4];
        public int TimeForQuestionInSeconds { get; set; }
        public int currentQuestion { get; set; }
    }
}
