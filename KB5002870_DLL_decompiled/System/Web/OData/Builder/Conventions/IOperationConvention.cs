namespace System.Web.OData.Builder.Conventions;

internal interface IOperationConvention : IConvention
{
	void Apply(OperationConfiguration configuration, ODataModelBuilder model);
}
