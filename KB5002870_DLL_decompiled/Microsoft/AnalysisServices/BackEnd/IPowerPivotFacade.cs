namespace Microsoft.AnalysisServices.BackEnd;

public interface IPowerPivotFacade
{
	DataModelingSandbox Sandbox { get; }

	IModelOperationController PowerPivotExchangeModelOperationControllers(IModelOperationController powerPivotCtl);

	string GenerateDefaultImplicitMeasureName(string columnName, DAXAggregation aggregation);

	string CreateValidConnectionName(string connectionName, DataModelingSandbox sandbox);
}
