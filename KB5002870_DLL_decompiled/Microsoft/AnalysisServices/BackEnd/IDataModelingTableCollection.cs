using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingTableCollection : IEnumerable<DataModelingTable>, IEnumerable
{
	DataModelingTable this[string name] { get; }

	int Count { get; }

	bool ContainsName(string tableName);

	bool ContainsID(string tableId);

	DataModelingTable GetTableByID(string tableId);

	string GetNewName(string name);

	string GetSyntacticallyValidName(string name);

	void Refresh();

	void Add(DataModelingTable item);

	bool RemoveByExcel(DataModelingTable item);

	bool Remove(DataModelingTable item);

	bool Remove(DataModelingTable item, SandboxUpdateOptions updateOptions);

	IEnumerable<string> GetAllExistingNames();
}
