using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class FilterAttributeEdmTypeConvention : AttributeEdmTypeConvention<StructuralTypeConfiguration>
{
	public FilterAttributeEdmTypeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(FilterAttribute)), allowMultiple: true)
	{
	}

	public override void Apply(StructuralTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model, Attribute attribute)
	{
		if (edmTypeConfiguration == null)
		{
			throw Error.ArgumentNull("edmTypeConfiguration");
		}
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (edmTypeConfiguration.AddedExplicitly)
		{
			return;
		}
		FilterAttribute filterAttribute = attribute as FilterAttribute;
		ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmTypeConfiguration.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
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
