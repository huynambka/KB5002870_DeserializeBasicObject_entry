using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingFilteredRelationshipCollection : DataModelingFilteredCollection<Relationship, IDataModelingRelationshipCollection>, IDataModelingRelationshipCollection, IEnumerable<Relationship>, IEnumerable
{
	private HashSet<DataModelingTable> tables;

	private object tablesLock = new object();

	private bool isTablesDirty;

	public IEnumerable<DataModelingTable> FromTables
	{
		get
		{
			lock (tablesLock)
			{
				if (tables == null || isTablesDirty)
				{
					tables = new HashSet<DataModelingTable>();
					foreach (Relationship item in base.Filtered)
					{
						tables.Add(item.FromColumn.Table);
					}
					isTablesDirty = false;
				}
				return tables;
			}
		}
	}

	public IDataModelingRelationshipCollection Original => base.Source;

	internal DataModelingFilteredRelationshipCollection(IDataModelingCompatibilityFilter filter)
		: base(filter, (IDataModelingRelationshipCollection)new DataModelingRelationshipCollection())
	{
		tables = null;
	}

	protected override void ResetFilteredList()
	{
		lock (tablesLock)
		{
			base.ResetFilteredList();
			isTablesDirty = true;
		}
	}

	protected override bool IsValid(IDataModelingCompatibilityObject obj)
	{
		Relationship relationship = (Relationship)obj;
		bool flag = base.IsValid(relationship);
		if (flag)
		{
			DataModelingColumn fromColumn = relationship.FromColumn;
			DataModelingTable table = fromColumn.Table;
			flag = base.IsValid(fromColumn) && base.IsValid(table);
			if (flag)
			{
				DataModelingColumn toColumn = relationship.ToColumn;
				DataModelingTable table2 = toColumn.Table;
				flag = base.IsValid(toColumn) && base.IsValid(table2);
			}
		}
		return flag;
	}

	public IEnumerable<Relationship> GetRelationshipsFromTable(DataModelingTable table)
	{
		return base.Source.GetRelationshipsFromTable(table).Intersect(base.Filtered);
	}

	public void Add(Relationship relationship)
	{
		ExecuteAndReset(delegate
		{
			base.Source.Add(relationship);
		});
	}

	public void Remove(Relationship relationship)
	{
		ExecuteAndReset(delegate
		{
			base.Source.Remove(relationship);
		});
	}

	public IEnumerator<Relationship> GetEnumerator()
	{
		return base.Filtered.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return base.Filtered.GetEnumerator();
	}
}
