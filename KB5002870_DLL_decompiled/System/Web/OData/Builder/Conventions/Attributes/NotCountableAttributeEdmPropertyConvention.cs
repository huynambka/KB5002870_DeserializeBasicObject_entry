using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class NotCountableAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public NotCountableAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(NotCountableAttribute)), allowMultiple: false)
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
			edmProperty.IsNotCountable();
		}
	}
}
