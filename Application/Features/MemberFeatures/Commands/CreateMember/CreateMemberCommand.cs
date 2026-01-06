using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.MemberFeatures.Commands.CreateMember;

public record class CreateMemberCommand( 
        string Name ,
        string LastName,
        string EmailAddress,
        string PhoneNumber,
        DateOnly DateOfBirth 
      ) :IRequest<int>
{
}
