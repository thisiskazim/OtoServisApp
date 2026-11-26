namespace OtoServis.Api.Errors;

internal static class ApiProblems
{
    internal static IResult Conflict(string field, string message)
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]> { [field] = [message] },
            statusCode: StatusCodes.Status409Conflict,
            title: message);
    }
}
