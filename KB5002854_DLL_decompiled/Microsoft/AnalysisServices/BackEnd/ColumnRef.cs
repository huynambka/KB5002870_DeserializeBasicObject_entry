using System;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ColumnRef : IEquatable<ColumnRef>, IDataModelingObjectReference<DataModelingColumn>, IDataModelingObjectReference
{
	internal string ColumnName { get; private set; }

	internal string TableName { get; private set; }

	public string LastKnownName => ColumnName;

	public ObjectPath ObjectPath => new ObjectPath(new string[4] { "Tables", TableName, "Columns", ColumnName });

	public ColumnRef(DataModelingColumn column)
	{
		TableName = column.Table.Name;
		ColumnName = column.Name;
	}

	internal ColumnRef(string tableName, string columnName)
	{
		TableName = tableName;
		ColumnName = columnName;
	}

	public DataModelingColumn Resolve(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		return sandbox.Tables[TableName].Columns[ColumnName];
	}

	public bool TryResolve(DataModelingSandbox sandbox, out DataModelingColumn result)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		if (!sandbox.Tables.ContainsName(TableName))
		{
			result = null;
			return false;
		}
		DataModelingTable dataModelingTable = sandbox.Tables[TableName];
		if (!dataModelingTable.Columns.ContainsName(ColumnName))
		{
			result = null;
			return false;
		}
		result = dataModelingTable.Columns[ColumnName];
		return true;
	}

	public bool IsValid(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		if (sandbox.Tables.ContainsName(TableName))
		{
			return sandbox.Tables[TableName].Columns.ContainsName(ColumnName);
		}
		return false;
	}

	public bool Equals(ColumnRef other)
	{
		if (other == null)
		{
			return false;
		}
		if (string.CompareOrdinal(ColumnName, other.ColumnName) == 0)
		{
			return string.CompareOrdinal(TableName, other.TableName) == 0;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		ColumnRef columnRef = obj as ColumnRef;
		if (columnRef == null)
		{
			return false;
		}
		return Equals(columnRef);
	}

	public override int GetHashCode()
	{
		return ColumnName.GetHashCode() / 2 + TableName.GetHashCode() / 2;
	}

	public override string ToString()
	{
		return TableName + "[" + ColumnName + "]";
	}

	public static bool operator ==(ColumnRef a, ColumnRef b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Equals(b);
	}

	public static bool operator !=(ColumnRef a, ColumnRef b)
	{
		return !(a == b);
	}
}
