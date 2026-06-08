using System.Collections.Generic;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation.Validators;

public class ErrorModelValidator : ModelValidator
{
	private string _errorMessage;

	public ErrorModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders, string errorMessage)
		: base(validatorProviders)
	{
		if (errorMessage == null)
		{
			throw Error.ArgumentNull("errorMessage");
		}
		_errorMessage = errorMessage;
	}

	public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
	{
		throw Error.InvalidOperation(_errorMessage);
	}
}
