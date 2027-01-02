using System;
using FluentValidation;
using Lozeh.Domain.Entities;

namespace Lozeh.Application.DTO.Posts.Validators
{
    public class UpdatePostValidator : AbstractValidator<UpdatePostDTO>
    {

        public UpdatePostValidator()
        {
            RuleFor(p => p.newContent).NotNull().NotEmpty().MaximumLength(PostEntity.MAX_CONTENT_LENGTH);
        }

    }
}


