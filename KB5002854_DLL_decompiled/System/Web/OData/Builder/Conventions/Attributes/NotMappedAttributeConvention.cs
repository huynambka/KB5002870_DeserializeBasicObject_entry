using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class NotMappedAttributeConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	private const string EntityFrameworkNotMappedAttributeTypeName = "System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute";

	private static Func<Attribute, bool> _filter = (Attribute attribute) => attribute.GetType().FullName.Equals("System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute", StringComparison.Ordinal);

	public NotMappedAttributeConvention()
		: base(_filter, allowMultiple: false)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (structuralTypeConfiguration == null)
		{
			throw Error.ArgumentNull("structuralTypeConfiguration");
		}
		if (!edmProperty.AddedExplicitly)
		{
			structuralTypeConfiguration.RemoveProperty(edmProperty.PropertyInfo);
		}
	}
}
