namespace System.Web.OData.Builder.Conventions;

internal abstract class EntityTypeConvention : IEdmTypeConvention, IConvention
{
	public void Apply(IEdmTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model)
	{
		if (edmTypeConfiguration is EntityTypeConfiguration entity)
		{
			Apply(entity, model);
		}
	}

	public abstract void Apply(EntityTypeConfiguration entity, ODataConventionModelBuilder model);
}
