using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingRelationshipCollection : IDataModelingRelationshipCollection, IEnumerable<Relationship>, IEnumerable
{
	private static List<Relationship> emptyList = new List<Relationship>();

	private object relationshipsLock = new object();

	private Dictionary<DataModelingTable, List<Relationship>> relationships;

	public IEnumerable<DataModelingTable> FromTables
	{
		get
		{
			lock (relationshipsLock)
			{
				return relationships.Keys;
			}
		}
	}

	public IDataModelingRelationshipCollection Original => this;

	internal DataModelingRelationshipCollection()
	{
		relationships = new Dictionary<DataModelingTable, List<Relationship>>();
	}

	public IEnumerable<Relationship> GetRelationshipsFromTable(DataModelingTable table)
	{
		List<Relationship> value;
		lock (relationshipsLock)
		{
			if (!relationships.TryGetValue(table, out value))
			{
				value = emptyList;
				return value;
			}
		}
		return value;
	}

	public void Add(Relationship relationship)
	{
		DataModelingTable table = relationship.FromColumn.Table;
		lock (relationshipsLock)
		{
			if (!relationships.TryGetValue(table, out var value))
			{
				value = new List<Relationship>();
				relationships.Add(table, value);
			}
			value.Add(relationship);
		}
	}

	public void Remove(Relationship relationship)
	{
		DataModelingTable table = relationship.FromColumn.Table;
		lock (relationshipsLock)
		{
			if (relationships.ContainsKey(table) && relationships[table].Contains(relationship))
			{
				relationships[table].Remove(relationship);
				if (relationships[table].Count == 0)
				{
					relationships.Remove(table);
				}
			}
		}
	}

	public IEnumerator<Relationship> GetEnumerator()
	{
		object obj2;
		object obj = (obj2 = relationshipsLock);
		Monitor.Enter(obj2);
		try
		{
			foreach (List<Relationship> rels in relationships.Values)
			{
				foreach (Relationship item in rels)
				{
					yield return item;
				}
			}
		}
		finally
		{
			Monitor.Exit(obj);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
