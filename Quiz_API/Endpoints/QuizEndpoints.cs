using Quiz_App_Core.Models;

namespace Quiz_API.Endpoints
{
    public static class QuizEndpoints
    {
        public static void MapProductEndpoints(this WebApplication app,List<QuizModel> quizzesTest)
        {
            var quizzes = app.MapGroup("/quizzes");

            quizzes.MapGet("/", () => {
                var quiz = quizzesTest.GetRange(0,2);
                if (quiz is null)
                    return Results.NotFound();
                return Results.Ok(quiz);
            })
            .Produces<List<QuizModel>>()
            .Produces(StatusCodes.Status404NotFound);

            quizzes.MapGet("/{id}", (int id) => {
                var quiz = quizzesTest.FirstOrDefault(q => q.Id == id);
                if (quiz is null)
                    return Results.NotFound();
                return Results.Ok(quiz);
            })
            .Produces<QuizModel>()
            .Produces(StatusCodes.Status404NotFound);
        }
    }
}
