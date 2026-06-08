using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class ColumnAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public ColumnAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(ColumnAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (!edmProperty.AddedExplicitly && edmProperty is PrimitivePropertyConfiguration property && attribute is ColumnAttribute { TypeName: not null, TypeName: var typeName })
		{
			if (string.Compare(typeName, "date", StringComparison.OrdinalIgnoreCase) == 0)
			{
				property.AsDate();
			}
			else if (string.Compare(typeName, "time", StringComparison.OrdinalIgnoreCase) == 0)
			{
				property.AsTimeOfDay();
			}
		}
	}
}
