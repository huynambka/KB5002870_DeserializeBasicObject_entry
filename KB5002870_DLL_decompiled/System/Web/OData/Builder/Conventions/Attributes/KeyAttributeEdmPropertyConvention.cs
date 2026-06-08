using System.ComponentModel.DataAnnotations;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class KeyAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<StructuralPropertyConfiguration>
{
	public KeyAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(KeyAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(StructuralPropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if ((edmProperty.Kind == PropertyKind.Primitive || edmProperty.Kind == PropertyKind.Enum) && structuralTypeConfiguration is EntityTypeConfiguration entityTypeConfiguration)
		{
			entityTypeConfiguration.HasKey(edmProperty.PropertyInfo);
		}
	}
}
