using System.Linq;
using System.Runtime.Serialization;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class IgnoreDataMemberAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public IgnoreDataMemberAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(IgnoreDataMemberAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		if (structuralTypeConfiguration == null)
		{
			throw Error.ArgumentNull("structuralTypeConfiguration");
		}
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (!edmProperty.AddedExplicitly)
		{
			bool flag = structuralTypeConfiguration.ClrType.GetCustomAttributes(typeof(DataContractAttribute), inherit: true).Any();
			bool flag2 = edmProperty.PropertyInfo.GetCustomAttributes(typeof(DataMemberAttribute), inherit: true).Any();
			if (!flag || !flag2)
			{
				structuralTypeConfiguration.RemoveProperty(edmProperty.PropertyInfo);
			}
		}
	}
}
