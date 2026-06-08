using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class UniqueConstraint : Constraint, IEquatable<UniqueConstraint>
{
	private List<ColumnWithSortOrder> _columns = new List<ColumnWithSortOrder>();

	public bool Clustered { get; private set; }

	public IEnumerable<ColumnWithSortOrder> Columns => _columns;

	public bool IsPrimaryKey { get; private set; }

	public UniqueConstraint(IUniqueConstraint uniqueConstraint)
		: base(uniqueConstraint)
	{
		Clustered = uniqueConstraint.Clustered.HasValue && uniqueConstraint.Clustered.Value;
		_columns.AddRange(uniqueConstraint.Columns.Select((IColumnWithSortOrder c) => new ColumnWithSortOrder(c)));
		IsPrimaryKey = uniqueConstraint.IsPrimaryKey;
	}

	public UniqueConstraint(int indexType, bool isPrimaryKey)
		: base((string)null)
	{
		switch (indexType)
		{
		case 1:
			Clustered = true;
			break;
		case 2:
			Clustered = false;
			break;
		default:
			throw new NotSupportedException("unsupported index type: " + indexType);
		}
		IsPrimaryKey = isPrimaryKey;
	}

	public void AddColumn(string columnName, bool isAscending)
	{
		ColumnWithSortOrder item = new ColumnWithSortOrder(columnName, isAscending);
		_columns.Add(item);
	}

	public bool Equals(UniqueConstraint other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (Clustered != other.Clustered)
		{
			return false;
		}
		if (IsPrimaryKey != other.IsPrimaryKey)
		{
			return false;
		}
		if (!Columns.SequenceEqual(other.Columns))
		{
			return false;
		}
		return Equals((Constraint)other);
	}

	public override bool Equals(object obj)
	{
		UniqueConstraint other = obj as UniqueConstraint;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int hashCode = base.GetHashCode();
		hashCode ^= IsPrimaryKey.GetHashCode();
		hashCode ^= Clustered.GetHashCode();
		foreach (ColumnWithSortOrder column in Columns)
		{
			hashCode <<= 1;
			hashCode ^= column.GetHashCode();
		}
		return hashCode;
	}
}
