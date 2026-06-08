using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class SelectAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public SelectAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(SelectAttribute)), allowMultiple: true)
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
		SelectAttribute selectAttribute = attribute as SelectAttribute;
		ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmProperty.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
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
