using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz_App_Core.DTOs
{
    public class SeeAnswerQuestion
    {
        public string Question { get; set; } = "";
        public string[] Answers { get; set; } = new string[4];
        public string ChosenAnswer { get; set; } = "";
        public string CorrectAnswer { get; set; } = "";
        public bool WasCorrect { get; set; }
    }
}
