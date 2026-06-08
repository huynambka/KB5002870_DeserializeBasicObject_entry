using System.Linq;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class ActionOnDeleteAttributeConvention : AttributeEdmPropertyConvention<NavigationPropertyConfiguration>
{
	public ActionOnDeleteAttributeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(ActionOnDeleteAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(NavigationPropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (attribute is ActionOnDeleteAttribute actionOnDeleteAttribute && !edmProperty.AddedExplicitly && edmProperty.DependentProperties.Any())
		{
			edmProperty.OnDeleteAction = actionOnDeleteAttribute.OnDeleteAction;
		}
	}
}
