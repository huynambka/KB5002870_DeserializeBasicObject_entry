using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;

namespace System.Web.Http.Validation.Validators;

public class ValidatableObjectAdapter : ModelValidator
{
	public ValidatableObjectAdapter(IEnumerable<ModelValidatorProvider> validatorProviders)
		: base(validatorProviders)
	{
	}

	public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
	{
		object model = metadata.Model;
		if (model == null)
		{
			return Enumerable.Empty<ModelValidationResult>();
		}
		if (!(model is IValidatableObject validatableObject))
		{
			throw Error.InvalidOperation(SRResources.ValidatableObjectAdapter_IncompatibleType, model.GetType());
		}
		ValidationContext validationContext = new ValidationContext(validatableObject, null, null);
		return ConvertResults(validatableObject.Validate(validationContext));
	}

	private IEnumerable<ModelValidationResult> ConvertResults(IEnumerable<ValidationResult> results)
	{
		foreach (ValidationResult result in results)
		{
			if (result == ValidationResult.Success)
			{
				continue;
			}
			if (result.MemberNames == null || !result.MemberNames.Any())
			{
				yield return new ModelValidationResult
				{
					Message = result.ErrorMessage
				};
				continue;
			}
			foreach (string memberName in result.MemberNames)
			{
				yield return new ModelValidationResult
				{
					Message = result.ErrorMessage,
					MemberName = memberName
				};
			}
		}
	}
}
