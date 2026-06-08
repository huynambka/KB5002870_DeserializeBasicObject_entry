using System.ComponentModel.DataAnnotations;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class ConcurrencyCheckAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public ConcurrencyCheckAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(ConcurrencyCheckAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		EntityTypeConfiguration entityTypeConfiguration = structuralTypeConfiguration as EntityTypeConfiguration;
		PrimitivePropertyConfiguration primitivePropertyConfiguration = edmProperty as PrimitivePropertyConfiguration;
		if (entityTypeConfiguration != null && primitivePropertyConfiguration != null)
		{
			primitivePropertyConfiguration.ConcurrencyToken = true;
		}
	}
}
