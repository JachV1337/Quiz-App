using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz_App_Core.Models
{
    public class QuizModel
    {
        public List<QuestionModel> Questions { get; set; } = new();
    }
}
