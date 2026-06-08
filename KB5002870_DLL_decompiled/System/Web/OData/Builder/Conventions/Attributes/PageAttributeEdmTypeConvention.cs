using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class PageAttributeEdmTypeConvention : AttributeEdmTypeConvention<StructuralTypeConfiguration>
{
	public PageAttributeEdmTypeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(PageAttribute)), allowMultiple: false)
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
		if (!edmTypeConfiguration.AddedExplicitly)
		{
			PageAttribute pageAttribute = attribute as PageAttribute;
			ModelBoundQuerySettings modelBoundQuerySettingsOrDefault = edmTypeConfiguration.QueryConfiguration.GetModelBoundQuerySettingsOrDefault();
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
