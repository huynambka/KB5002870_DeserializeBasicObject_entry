using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class SelectAttributeEdmTypeConvention : AttributeEdmTypeConvention<StructuralTypeConfiguration>
{
	public SelectAttributeEdmTypeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(SelectAttribute)), allowMultiple: true)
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
		SelectAttribute selectAttribute = attribute as SelectAttribute;
		ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmTypeConfiguration.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
		if (modelBoundQuerySettingsOrDefault.SelectConfigurations.Count == 0)
		{
			modelBoundQuerySettingsOrDefault.CopySelectConfigurations(selectAttribute.SelectConfigurations);
		}
		else
		{
			foreach (string key in selectAttribute.SelectConfigurations.Keys)
			{
				modelBoundQuerySettingsOrDefault.SelectConfigurations[key] = selectAttribute.SelectConfigurations[key];
			}
		}
		if (selectAttribute.SelectConfigurations.Count == 0)
		{
			modelBoundQuerySettingsOrDefault.DefaultSelectType = selectAttribute.DefaultSelectType;
		}
	}
}
