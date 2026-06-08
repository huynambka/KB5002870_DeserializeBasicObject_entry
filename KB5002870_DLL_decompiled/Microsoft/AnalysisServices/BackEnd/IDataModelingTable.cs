namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingTable : IDataModelingObject, ITranslatableObject
{
	string Id { get; }

	int ColumnCount { get; }

	int MeasureCount { get; }

	int NoneEmptyHierarchyAndLevelCount { get; }
}
