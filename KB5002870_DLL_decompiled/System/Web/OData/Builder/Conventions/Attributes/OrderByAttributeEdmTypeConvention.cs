using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class OrderByAttributeEdmTypeConvention : AttributeEdmTypeConvention<StructuralTypeConfiguration>
{
	public OrderByAttributeEdmTypeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(OrderByAttribute)), allowMultiple: true)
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
		OrderByAttribute orderByAttribute = attribute as OrderByAttribute;
		ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmTypeConfiguration.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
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
