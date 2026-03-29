using FluentValidation;
using ProIdentity.Application.DTOs.Candidate;

namespace ProIdentity.Application.Validators
{
    public class CandidateValidator : AbstractValidator<CreateCandidateDto>
    {
        public CandidateValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Username)
                .NotEmpty()
                .MinimumLength(3);
        }
    }
}
