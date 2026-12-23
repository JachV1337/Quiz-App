
using Microsoft.AspNetCore.Components;
using Quiz_App.Components.Elements;
using Quiz_App_Core.DTOs;
using Quiz_App_Core.Models;

namespace Quiz_App.Services
{
    public class QuizService
    {
        private readonly HttpClient _httpClient;
        private readonly string? _uri;
        private QuizModel quiz = new();
        public QuizService(HttpClient httpClient,IConfiguration configuration)
        {
            _httpClient = httpClient;
            _uri = configuration["QuizzesURI"];
        }
        List<SeeAnswerQuestion> anwseredQuestions = new();
        int currentQuestion = 0;
        public async Task<bool> GetQuiz(int id)
        {
            HttpResponseMessage response = await _httpClient.GetAsync(_uri + id);
            if (response.IsSuccessStatusCode)
            {
                var quizModel = await response.Content.ReadFromJsonAsync<QuizModel>();
                if (quizModel is null)
                    return false;
                quiz = quizModel;
                anwseredQuestions.Clear();
                currentQuestion = 0;
                return true;
            }
            return false;
        }
        public async Task<List<SeeAnswerQuestion>> SendAnsweredQuestions()
        {
            return anwseredQuestions;
        }
        public async Task<int> NumberOfQuestions()
        {
            return quiz.Questions.Count;
        }

        public async Task<int> GiveInformationAboutHowManyQuestions()
        {
            return quiz.Questions.Count;
        }
        public async Task<QuestionDTO?> GenerateQuestion()
        {
            if (currentQuestion > quiz.Questions.Count - 1)
            {
                return null;
            }
            QuestionModel questionModel = quiz.Questions[currentQuestion];
            string[] answerToGive = new string[4];
            Random rnd = new();
            int positionForAnswer = rnd.Next(0, answerToGive.Length);
            answerToGive[positionForAnswer] = questionModel.CorrectAnswer;
            int[] usedQuestions = new int[3];
            int indexQuestionUsed = 0;
            for (int i = 0; i < answerToGive.Length; i++)
            {
                bool isDiffrent = false;
                if (answerToGive[i] is not null)
                {
                    continue;
                }
                do
                {
                    int indexQuestion = rnd.Next(0, questionModel.Answers.Count);
                    if (!usedQuestions.Contains(indexQuestion))
                    {
                        usedQuestions[indexQuestionUsed] = indexQuestion;
                        answerToGive[i] = questionModel.Answers[indexQuestion];
                        indexQuestionUsed++;
                        break;
                    }
                    isDiffrent = false;
                }
                while (!isDiffrent);
            }
            QuestionDTO questionDTO = new()
            {
                Question = questionModel.Question,
                TimeForQuestionInSeconds = questionModel.TimeForQuestionInSeconds,
                Answers = answerToGive
            };
            return questionDTO;
        }
        public async Task<bool> CheckIfAnswersIsCorrect(string userAnswer, string[] answersForQuestion)
        {
            string correctAnswer = quiz.Questions[currentQuestion].CorrectAnswer;
            var question = quiz.Questions[currentQuestion];
            SeeAnswerQuestion answer = new()
            {
                Question = question.Question,
                CorrectAnswer = question.CorrectAnswer,
                Answers = answersForQuestion,
                ChosenAnswer = userAnswer,
                WasCorrect = correctAnswer == userAnswer
            };
            anwseredQuestions.Add(answer);
            currentQuestion++;
            if (correctAnswer == userAnswer)
            {
                return true;
            }
            return false;
        }
    }
}
