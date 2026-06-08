using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class ExpandAttributeEdmTypeConvention : AttributeEdmTypeConvention<StructuralTypeConfiguration>
{
	public ExpandAttributeEdmTypeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(ExpandAttribute)), allowMultiple: true)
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
		ExpandAttribute expandAttribute = attribute as ExpandAttribute;
		ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmTypeConfiguration.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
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
