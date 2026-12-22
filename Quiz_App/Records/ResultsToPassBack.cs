using Quiz_App_Core.DTOs;

namespace Quiz_App.Records
{
    public record ResultsToPassBack(int correctAnswers,int numberOfQuestions, List<SeeAnswerQuestion> answers);
}
