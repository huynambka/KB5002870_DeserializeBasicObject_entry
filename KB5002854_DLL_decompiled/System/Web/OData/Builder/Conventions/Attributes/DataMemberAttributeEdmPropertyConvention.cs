using System.Linq;
using System.Runtime.Serialization;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class DataMemberAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public DataMemberAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(DataMemberAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		if (structuralTypeConfiguration == null)
		{
			throw Error.ArgumentNull("structuralTypeConfiguration");
		}
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		bool flag = structuralTypeConfiguration.ClrType.GetCustomAttributes(typeof(DataContractAttribute), inherit: true).Any();
		DataMemberAttribute dataMemberAttribute = attribute as DataMemberAttribute;
		if (!flag || dataMemberAttribute == null || edmProperty.AddedExplicitly)
		{
			return;
		}
		if (model.ModelAliasingEnabled && !string.IsNullOrWhiteSpace(dataMemberAttribute.Name))
		{
			edmProperty.Name = dataMemberAttribute.Name;
		}
		if (edmProperty is StructuralPropertyConfiguration structuralPropertyConfiguration)
		{
			structuralPropertyConfiguration.OptionalProperty = !dataMemberAttribute.IsRequired;
		}
		if (edmProperty is NavigationPropertyConfiguration navigationPropertyConfiguration && (int)navigationPropertyConfiguration.Multiplicity != 3)
		{
			if (dataMemberAttribute.IsRequired)
			{
				navigationPropertyConfiguration.Required();
			}
			else
			{
				navigationPropertyConfiguration.Optional();
			}
		}
	}
}
