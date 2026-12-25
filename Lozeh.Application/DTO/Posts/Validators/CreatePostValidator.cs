using FluentValidation;
using Lozeh.Domain.Entities;

namespace Lozeh.Application.DTO.Posts.Validators
{
    public class CreatePostValidator : AbstractValidator<CreatePostDTO>
    {
        public CreatePostValidator()
        {
            RuleFor(p => p.Content).NotNull().NotEmpty().MaximumLength(PostEntity.MAX_CONTENT_LENGTH);
        }
    }
}