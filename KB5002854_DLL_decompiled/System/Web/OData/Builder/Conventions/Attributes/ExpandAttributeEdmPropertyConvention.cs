using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class ExpandAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public ExpandAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(ExpandAttribute)), allowMultiple: true)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (edmProperty.AddedExplicitly)
		{
			return;
		}
		ExpandAttribute expandAttribute = attribute as ExpandAttribute;
		ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmProperty.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
		if (modelBoundQuerySettingsOrDefault.ExpandConfigurations.Count == 0)
		{
			modelBoundQuerySettingsOrDefault.CopyExpandConfigurations(expandAttribute.ExpandConfigurations);
		}
		else
		{
			foreach (string key in expandAttribute.ExpandConfigurations.Keys)
			{
				modelBoundQuerySettingsOrDefault.ExpandConfigurations[key] = expandAttribute.ExpandConfigurations[key];
			}
		}
		if (expandAttribute.ExpandConfigurations.Count == 0)
		{
			modelBoundQuerySettingsOrDefault.DefaultExpandType = expandAttribute.DefaultExpandType;
			modelBoundQuerySettingsOrDefault.DefaultMaxDepth = expandAttribute.DefaultMaxDepth ?? 2;
		}
	}
}
