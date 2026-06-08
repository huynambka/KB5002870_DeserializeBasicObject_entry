using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Reflection;
using System.Web.Http.Metadata;
using System.Web.Http.Validation.Validators;

namespace System.Web.Http.Validation.Providers;

public class RequiredMemberModelValidatorProvider : ModelValidatorProvider
{
	private IRequiredMemberSelector _requiredMemberSelector;

	public RequiredMemberModelValidatorProvider(IRequiredMemberSelector requiredMemberSelector)
	{
		_requiredMemberSelector = requiredMemberSelector;
	}

	public override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders)
	{
		string propertyName = metadata.PropertyName;
		if (propertyName != null)
		{
			PropertyInfo property = metadata.ContainerType.GetProperty(propertyName);
			if (_requiredMemberSelector.IsRequiredMember((MemberInfo)property))
			{
				return new ModelValidator[1]
				{
					new RequiredMemberModelValidator(validatorProviders)
				};
			}
		}
		return Enumerable.Empty<ModelValidator>();
	}
}
