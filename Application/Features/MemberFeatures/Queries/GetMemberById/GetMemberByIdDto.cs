namespace Application.Features.MemberFeatures.Queries.GetMemberById;

public class GetMemberByIdDto
{
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
}
