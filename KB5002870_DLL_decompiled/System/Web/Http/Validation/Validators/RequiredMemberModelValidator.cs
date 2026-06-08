using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation.Validators;

public class RequiredMemberModelValidator : ModelValidator
{
	public override bool IsRequired => true;

	public RequiredMemberModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders)
		: base(validatorProviders)
	{
	}

	public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
	{
		return Enumerable.Empty<ModelValidationResult>();
	}
}
