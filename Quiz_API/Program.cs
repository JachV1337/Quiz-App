using Quiz_API.Endpoints;
using Quiz_App_Core.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


List<QuizModel> quizzes = new List<QuizModel>
{
    new QuizModel()
    {
        Id = 0,
        Author = "Cosiek",
        NameOfQuiz = "Geography Quiz",
        DescriptionOfQuiz = "Quiz about capitals of countries",
        Questions = new List<QuestionModel>
            {
                new QuestionModel()
                {
                    Question = "Capital of France",
                    CorrectAnswer = "Paris",
                    TimeForQuestionInSeconds = 30,
                    Answers = {"Prague","Berlin","Warsaw","London"}
                },
                new QuestionModel()
                {
                    Question = "Capital of Poland",
                    CorrectAnswer = "Warsaw",
                    TimeForQuestionInSeconds = 30,
                    Answers = {"Prague","Berlin","Paris","London"}
                }
            }
    },
    new QuizModel()
    {
        Id = 1,
        Author = "Cosiek",
        NameOfQuiz = "Words in English",
        DescriptionOfQuiz = "Quiz to learn words in english",
        Questions = new List<QuestionModel>
            {
                new QuestionModel()
                {
                    Question = "Książka in english",
                    CorrectAnswer = "Book",
                    TimeForQuestionInSeconds = 30,
                    Answers = {"Booking","Boris","Bart","Booker"}
                },
                new QuestionModel()
                {
                    Question = "Łopata in english",
                    CorrectAnswer = "Shovel",
                    TimeForQuestionInSeconds = 30,
                    Answers = {"Wiertarka","Motyka","Siekiera","Odkurzacz"}
                }
            }
    }
};
app.MapProductEndpoints(quizzes);



app.Run();

