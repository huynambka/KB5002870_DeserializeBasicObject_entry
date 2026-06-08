namespace Microsoft.AnalysisServices.BackEnd;

public static class DataModelingUserMeasureExtensions
{
	public static IDataModelingObjectCollection<DataModelingUserMeasure> User(this IDataModelingObjectCollection<DataModelingMeasure> thisCollection)
	{
		return new FilteredView<DataModelingUserMeasure, DataModelingMeasure>(thisCollection, (DataModelingUserMeasure item) => true);
	}
}
