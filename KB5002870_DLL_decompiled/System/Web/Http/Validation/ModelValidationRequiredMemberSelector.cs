using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Reflection;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation;

public sealed class ModelValidationRequiredMemberSelector : IRequiredMemberSelector
{
	private readonly ModelMetadataProvider _metadataProvider;

	private readonly List<ModelValidatorProvider> _validatorProviders;

	public ModelValidationRequiredMemberSelector(ModelMetadataProvider metadataProvider, IEnumerable<ModelValidatorProvider> validatorProviders)
	{
		if (metadataProvider == null)
		{
			throw Error.ArgumentNull("metadataProvider");
		}
		if (validatorProviders == null)
		{
			throw Error.ArgumentNull("validatorProviders");
		}
		_metadataProvider = metadataProvider;
		_validatorProviders = validatorProviders.ToList();
	}

	public bool IsRequiredMember(MemberInfo member)
	{
		if (member == null)
		{
			throw Error.ArgumentNull("member");
		}
		if (_validatorProviders == null || !_validatorProviders.Any())
		{
			return false;
		}
		PropertyInfo propertyInfo = member as PropertyInfo;
		if (propertyInfo == null || propertyInfo.GetGetMethod() == null)
		{
			return false;
		}
		ModelMetadata metadataForProperty = _metadataProvider.GetMetadataForProperty(() => (object)null, member.DeclaringType, member.Name);
		if (metadataForProperty.ModelType.IsNullable())
		{
			return false;
		}
		IEnumerable<ModelValidator> validators = metadataForProperty.GetValidators(_validatorProviders);
		return validators.Any((ModelValidator validator) => validator.IsRequired);
	}
}
