namespace Microsoft.AnalysisServices.BackEnd;

public interface ITranslationCollector
{
	void ParseDataModelingPerspective(IDataModelingPerspective perspective);

	void ParseDataModelingTable(IDataModelingTable dataModelingTable);

	void ParseDataModelingColumn(IDataModelingColumn dataModelingColumn);

	void ParseDataModelingMeasure(IDataModelingMeasure dataModelingMeasure);

	void ParseDataModelingKpi(IDataModelingMeasure dataModelingKpi);

	void ParseDataModelingHierarchy(IDataModelingHierarchy dataModelingHierarchy);

	void ParseDataModelingHierarchyLevel(IDataModelingHierarchyLevel dataModelingHierarchyLevel);
}
