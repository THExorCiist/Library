namespace Application.Features.MemberFeatures.Commands.CreateMember
{
    public class CreateMemberDto
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string phoneNumber { get; set; }
        public DateOnly DateOfBirth { get; set; }

    }
}
