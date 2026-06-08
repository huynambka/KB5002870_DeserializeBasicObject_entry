using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal abstract class AttributeEdmPropertyConvention<TPropertyConfiguration> : AttributeConvention, IEdmPropertyConvention<TPropertyConfiguration>, IEdmPropertyConvention, IConvention where TPropertyConfiguration : PropertyConfiguration
{
	protected AttributeEdmPropertyConvention(Func<Attribute, bool> attributeFilter, bool allowMultiple)
		: base(attributeFilter, allowMultiple)
	{
	}

	public void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (structuralTypeConfiguration == null)
		{
			throw Error.ArgumentNull("structuralTypeConfiguration");
		}
		if (edmProperty is TPropertyConfiguration edmProperty2)
		{
			Apply(edmProperty2, structuralTypeConfiguration, model);
		}
	}

	public void Apply(TPropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, ODataConventionModelBuilder model)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (structuralTypeConfiguration == null)
		{
			throw Error.ArgumentNull("structuralTypeConfiguration");
		}
		Attribute[] attributes = GetAttributes(edmProperty.PropertyInfo);
		foreach (Attribute attribute in attributes)
		{
			Apply(edmProperty, structuralTypeConfiguration, attribute, model);
		}
	}

	public abstract void Apply(TPropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, Attribute attribute, ODataConventionModelBuilder model);
}
