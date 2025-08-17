using FluentValidation;

public class CreateCommentDtoValidator : AbstractValidator<CreateCommentDto>
{
    public CreateCommentDtoValidator()
    {
        RuleFor(x => x.Content).NotEmpty().MinimumLength(3);
        RuleFor(x => x.PostId).GreaterThan(0);
    }
}
