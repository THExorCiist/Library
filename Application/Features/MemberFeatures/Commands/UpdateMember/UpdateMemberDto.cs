namespace Application.Features.MemberFeatures.Commands.UpdateMember
{
    public class UpdateMemberDto
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public DateOnly DateOfBirth { get; set; }

    }
}
