using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation.Validators;

public class DataAnnotationsModelValidator : ModelValidator
{
	protected internal ValidationAttribute Attribute { get; private set; }

	public override bool IsRequired => Attribute is RequiredAttribute;

	public DataAnnotationsModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders, ValidationAttribute attribute)
		: base(validatorProviders)
	{
		if (attribute == null)
		{
			throw Error.ArgumentNull("attribute");
		}
		Attribute = attribute;
	}

	public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
	{
		string displayName = metadata.GetDisplayName();
		ValidationContext validationContext = new ValidationContext(container ?? metadata.Model);
		validationContext.DisplayName = displayName;
		validationContext.MemberName = displayName;
		ValidationContext validationContext2 = validationContext;
		ValidationResult validationResult = Attribute.GetValidationResult(metadata.Model, validationContext2);
		if (validationResult != ValidationResult.Success)
		{
			string text = validationResult.MemberNames.FirstOrDefault();
			if (string.Equals(text, displayName, StringComparison.Ordinal))
			{
				text = null;
			}
			ModelValidationResult modelValidationResult = new ModelValidationResult();
			modelValidationResult.Message = validationResult.ErrorMessage;
			modelValidationResult.MemberName = text;
			ModelValidationResult modelValidationResult2 = modelValidationResult;
			return new ModelValidationResult[1] { modelValidationResult2 };
		}
		return Enumerable.Empty<ModelValidationResult>();
	}
}
