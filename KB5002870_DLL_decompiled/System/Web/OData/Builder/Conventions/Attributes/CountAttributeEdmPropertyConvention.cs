using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class CountAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public CountAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(CountAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (!edmProperty.AddedExplicitly)
		{
			CountAttribute countAttribute = attribute as CountAttribute;
			if (countAttribute.Disabled)
			{
				edmProperty.QueryConfiguration.GetModelBoundQuerySettingsOrDefault().Countable = false;
			}
			else
			{
				edmProperty.QueryConfiguration.GetModelBoundQuerySettingsOrDefault().Countable = true;
			}
		}
	}
}
