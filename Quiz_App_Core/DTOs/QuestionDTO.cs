using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz_App_Core.DTOs
{
    public class QuestionDTO
    {
        public string Question { get; set; } = "";
        public string[] Answers = new string[4];
    }
}
