using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.MemberFeatures.Commands.UpdateMember;

public record UpdateMemberCommand(  
         int Id ,
         string Name,
         string LastName ,
         string PhoneNumber,
         string EmailAddress,
         DateOnly DateOfBirth
        )
        :IRequest
{
}
