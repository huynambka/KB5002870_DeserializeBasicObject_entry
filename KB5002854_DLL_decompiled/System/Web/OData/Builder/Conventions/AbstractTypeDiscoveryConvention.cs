namespace System.Web.OData.Builder.Conventions;

internal class AbstractTypeDiscoveryConvention : IEdmTypeConvention, IConvention
{
	public void Apply(IEdmTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model)
	{
		if (edmTypeConfiguration is StructuralTypeConfiguration { IsAbstract: null } structuralTypeConfiguration)
		{
			structuralTypeConfiguration.IsAbstract = structuralTypeConfiguration.ClrType.IsAbstract;
		}
	}
}
