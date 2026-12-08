namespace ClubTask.Application.Features.Clubs.Queries.GetClubById;

public sealed class GetClubByIdValidator
{
    public Dictionary<string, string[]> Validate(GetClubByIdQuery query)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id == Guid.Empty)
        {
            errors["id"] = ["Enter a non-empty club ID."];
        }

        return errors;
    }
}