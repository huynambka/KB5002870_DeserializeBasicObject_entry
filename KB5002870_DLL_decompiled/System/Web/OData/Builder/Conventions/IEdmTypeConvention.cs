namespace System.Web.OData.Builder.Conventions;

internal interface IEdmTypeConvention : IConvention
{
	void Apply(IEdmTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model);
}
