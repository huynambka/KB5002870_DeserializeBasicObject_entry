using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class PageAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public PageAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(PageAttribute)), allowMultiple: false)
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
			PageAttribute pageAttribute = attribute as PageAttribute;
			ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmProperty.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
			if (pageAttribute.MaxTop < 0)
			{
				modelBoundQuerySettingsOrDefault.MaxTop = null;
			}
			else
			{
				modelBoundQuerySettingsOrDefault.MaxTop = pageAttribute.MaxTop;
			}
			if (pageAttribute.PageSize > 0)
			{
				modelBoundQuerySettingsOrDefault.PageSize = pageAttribute.PageSize;
			}
		}
	}
}
