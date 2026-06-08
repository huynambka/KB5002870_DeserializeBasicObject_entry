namespace System.Web.OData.Builder.Conventions;

internal interface IEdmPropertyConvention : IConvention
{
	void Apply(PropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, ODataConventionModelBuilder model);
}
internal interface IEdmPropertyConvention<TPropertyConfiguration> : IEdmPropertyConvention, IConvention where TPropertyConfiguration : PropertyConfiguration
{
	void Apply(TPropertyConfiguration edmProperty, StructuralTypeConfiguration structuralTypeConfiguration, ODataConventionModelBuilder model);
}
