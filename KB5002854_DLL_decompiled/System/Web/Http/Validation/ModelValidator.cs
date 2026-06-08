using System.Collections.Generic;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Validation;

public abstract class ModelValidator
{
	private class CompositeModelValidator : ModelValidator
	{
		public CompositeModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders)
			: base(validatorProviders)
		{
		}

		public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
		{
			bool propertiesValid = true;
			foreach (ModelMetadata propertyMetadata in metadata.Properties)
			{
				foreach (ModelValidator propertyValidator in propertyMetadata.GetValidators(base.ValidatorProviders))
				{
					foreach (ModelValidationResult propertyResult in propertyValidator.Validate(metadata, container))
					{
						propertiesValid = false;
						yield return new ModelValidationResult
						{
							MemberName = ModelBindingHelper.CreatePropertyModelName(propertyMetadata.PropertyName, propertyResult.MemberName),
							Message = propertyResult.Message
						};
					}
				}
			}
			if (!propertiesValid)
			{
				yield break;
			}
			foreach (ModelValidator typeValidator in metadata.GetValidators(base.ValidatorProviders))
			{
				foreach (ModelValidationResult item in typeValidator.Validate(metadata, container))
				{
					yield return item;
				}
			}
		}
	}

	protected internal IEnumerable<ModelValidatorProvider> ValidatorProviders { get; private set; }

	public virtual bool IsRequired => false;

	protected ModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders)
	{
		if (validatorProviders == null)
		{
			throw Error.ArgumentNull("validatorProviders");
		}
		ValidatorProviders = validatorProviders;
	}

	public static ModelValidator GetModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders)
	{
		return new CompositeModelValidator(validatorProviders);
	}

	public abstract IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container);
}
