using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingMeasureCollection : IDataModelingObjectCollection<DataModelingMeasure>, ICollection<DataModelingMeasure>, IEnumerable<DataModelingMeasure>, IEnumerable
{
	DataModelingMeasure this[int index] { get; }

	void CopyExplicitMeasures(IDataModelingMeasureCollection srcMeasures, Dictionary<string, string> tableMap, List<string> skippedMeasures);

	int UpdateTableName(string oldName, string newName);

	void DeleteMeasuresInTable(string tableName);

	object GetDefaultScript(bool createIfNotFound);

	IEnumerable<string> GetAllExistingNames();

	DataModelingImplicitMeasure GetImplicitMeasure(string tableName, string columnName, DAXAggregation aggregation);
}
