using System.ComponentModel.DataAnnotations;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class RequiredAttributeEdmPropertyConvention : AttributeEdmPropertyConvention<PropertyConfiguration>
{
	public RequiredAttributeEdmPropertyConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(RequiredAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (!edmProperty.AddedExplicitly)
		{
			if (edmProperty is StructuralPropertyConfiguration structuralPropertyConfiguration)
			{
				structuralPropertyConfiguration.OptionalProperty = false;
			}
			if (edmProperty is NavigationPropertyConfiguration navigationPropertyConfiguration && (int)navigationPropertyConfiguration.Multiplicity != 3)
			{
				navigationPropertyConfiguration.Required();
			}
		}
	}
}
