namespace Microsoft.AnalysisServices.BackEnd;

public interface ITranslationHolder
{
	bool IsFullOrPartialSuccess { get; }

	void WriteDataModelingPerspective(IDataModelingPerspective perspective);

	void WriteDataModelingTable(IDataModelingTable dataModelingTable);

	void WriteDataModelingColumn(IDataModelingColumn dataModelingColumn);

	void WriteDataModelingMeasure(IDataModelingMeasure dataModelingMeasure);

	void WriteDataModelingKpi(IDataModelingMeasure dataModelingKpi);

	void WriteDataModelingHierarchy(IDataModelingHierarchy dataModelingHierarchy);

	void WriteDataModelingHierarchyLevel(IDataModelingHierarchyLevel dataModelingHierarchyLevel);
}
