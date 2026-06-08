using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingRelationshipCollection : IEnumerable<Relationship>, IEnumerable
{
	IEnumerable<DataModelingTable> FromTables { get; }

	IDataModelingRelationshipCollection Original { get; }

	IEnumerable<Relationship> GetRelationshipsFromTable(DataModelingTable table);

	void Add(Relationship relationship);

	void Remove(Relationship relationship);
}
