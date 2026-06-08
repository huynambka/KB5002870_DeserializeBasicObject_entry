using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.Validation.Validators;

namespace System.Web.Http.Validation.Providers;

public class DataMemberModelValidatorProvider : AssociatedValidatorProvider
{
	protected override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders, IEnumerable<Attribute> attributes)
	{
		if (metadata.ContainerType == null || string.IsNullOrEmpty(metadata.PropertyName))
		{
			return Enumerable.Empty<ModelValidator>();
		}
		if (IsRequiredDataMember(metadata.ContainerType, attributes))
		{
			return new RequiredMemberModelValidator[1]
			{
				new RequiredMemberModelValidator(validatorProviders)
			};
		}
		return Enumerable.Empty<ModelValidator>();
	}

	internal static bool IsRequiredDataMember(Type containerType, IEnumerable<Attribute> attributes)
	{
		DataMemberAttribute dataMemberAttribute = attributes.OfType<DataMemberAttribute>().FirstOrDefault();
		if (dataMemberAttribute != null && TypeDescriptorHelper.Get(containerType).GetAttributes().OfType<DataContractAttribute>()
			.Any() && dataMemberAttribute.IsRequired)
		{
			return true;
		}
		return false;
	}
}
