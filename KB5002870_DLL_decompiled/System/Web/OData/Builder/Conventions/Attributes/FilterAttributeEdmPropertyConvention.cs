using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class FilterAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public FilterAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(FilterAttribute)), allowMultiple: true)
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
		FilterAttribute filterAttribute = attribute as FilterAttribute;
		ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmProperty.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
		if (modelBoundQuerySettingsOrDefault.FilterConfigurations.Count == 0)
		{
			modelBoundQuerySettingsOrDefault.CopyFilterConfigurations(filterAttribute.FilterConfigurations);
		}
		else
		{
			foreach (string key in filterAttribute.FilterConfigurations.Keys)
			{
				modelBoundQuerySettingsOrDefault.FilterConfigurations[key] = filterAttribute.FilterConfigurations[key];
			}
		}
		if (filterAttribute.FilterConfigurations.Count == 0)
		{
			modelBoundQuerySettingsOrDefault.DefaultEnableFilter = filterAttribute.DefaultEnableFilter;
		}
	}
}
