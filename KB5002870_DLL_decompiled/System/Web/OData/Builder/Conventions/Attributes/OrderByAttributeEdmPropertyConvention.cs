using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class OrderByAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public OrderByAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(OrderByAttribute)), allowMultiple: true)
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
		OrderByAttribute orderByAttribute = attribute as OrderByAttribute;
		ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmProperty.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
		if (modelBoundQuerySettingsOrDefault.OrderByConfigurations.Count == 0)
		{
			modelBoundQuerySettingsOrDefault.CopyOrderByConfigurations(orderByAttribute.OrderByConfigurations);
		}
		else
		{
			foreach (string key in orderByAttribute.OrderByConfigurations.Keys)
			{
				modelBoundQuerySettingsOrDefault.OrderByConfigurations[key] = orderByAttribute.OrderByConfigurations[key];
			}
		}
		if (orderByAttribute.OrderByConfigurations.Count == 0)
		{
			modelBoundQuerySettingsOrDefault.DefaultEnableOrderBy = orderByAttribute.DefaultEnableOrderBy;
		}
	}
}
