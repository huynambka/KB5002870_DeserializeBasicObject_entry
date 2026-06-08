namespace Microsoft.AnalysisServices.BackEnd;

public interface IOfficeDataSource
{
	DataModelingDataSource ModelDataSource { get; }

	bool IsOData { get; }

	IDataStorage DataStorage { get; }
}
