using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal abstract class AttributeEdmTypeConvention<TEdmTypeConfiguration> : AttributeConvention, IEdmTypeConvention, IConvention where TEdmTypeConfiguration : class, IEdmTypeConfiguration
{
	protected AttributeEdmTypeConvention(Func<Attribute, bool> attributeFilter, bool allowMultiple)
		: base(attributeFilter, allowMultiple)
	{
	}

	public void Apply(IEdmTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model)
	{
		if (edmTypeConfiguration is TEdmTypeConfiguration edmTypeConfiguration2)
		{
			Apply(edmTypeConfiguration2, model);
		}
	}

	public void Apply(TEdmTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model)
	{
		if (edmTypeConfiguration == null)
		{
			throw Error.ArgumentNull("edmTypeConfiguration");
		}
		Attribute[] attributes = GetAttributes(edmTypeConfiguration.ClrType);
		foreach (Attribute attribute in attributes)
		{
			Apply(edmTypeConfiguration, model, attribute);
		}
	}

	public abstract void Apply(TEdmTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model, Attribute attribute);
}
