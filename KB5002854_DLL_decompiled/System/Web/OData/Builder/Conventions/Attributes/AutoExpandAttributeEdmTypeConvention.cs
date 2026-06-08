using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class AutoExpandAttributeEdmTypeConvention : AttributeEdmTypeConvention<StructuralTypeConfiguration>
{
	public AutoExpandAttributeEdmTypeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(AutoExpandAttribute)), allowMultiple: false)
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
		EntityTypeConfiguration entityTypeConfiguration = edmTypeConfiguration as EntityTypeConfiguration;
		AutoExpandAttribute autoExpandAttribute = attribute as AutoExpandAttribute;
		foreach (NavigationPropertyConfiguration navigationProperty in entityTypeConfiguration.NavigationProperties)
		{
			if (!navigationProperty.AddedExplicitly)
			{
				navigationProperty.AutomaticallyExpand(autoExpandAttribute.DisableWhenSelectPresent);
			}
		}
	}
}
