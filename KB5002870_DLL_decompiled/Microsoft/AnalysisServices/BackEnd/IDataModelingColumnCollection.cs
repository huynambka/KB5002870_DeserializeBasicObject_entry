using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingColumnCollection : ICollection<DataModelingColumn>, IEnumerable<DataModelingColumn>, IEnumerable
{
	DataModelingColumn this[int index] { get; }

	DataModelingColumn this[string name] { get; }

	DataModelingTable Table { get; }

	IList<IDataModelingColumn> ColumnsView { get; }

	bool ContainsID(string columnID);

	void RefreshFromMetadata();

	bool ContainsName(string columnName);

	DataModelingColumn GetByDBColumnName(string dbColumnName);

	DataModelingColumn GetByID(string columnId);

	string GetNewName(string name);

	void RemoveColumnUnsafe(DataModelingColumn column);

	void ColumnRenamed(string oldName, string value);

	bool Remove(IEnumerable<DataModelingColumn> items);

	bool Remove(DataModelingColumn column, bool fromFailedAdd);

	IEnumerable<string> GetAllExistingNames();
}
