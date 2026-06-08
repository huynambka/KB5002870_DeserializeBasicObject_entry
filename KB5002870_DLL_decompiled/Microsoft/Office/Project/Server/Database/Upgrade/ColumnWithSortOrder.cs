using System;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class ColumnWithSortOrder : IEquatable<ColumnWithSortOrder>
{
	public string ColumnIdentifier { get; private set; }

	public bool IsAscending { get; private set; }

	public ColumnWithSortOrder(IColumnWithSortOrder columnWithSortOrder)
	{
		ColumnIdentifier = columnWithSortOrder.ColumnIdentifier;
		IsAscending = columnWithSortOrder.IsAscending;
	}

	public ColumnWithSortOrder(string column, bool isAscending)
	{
		ColumnIdentifier = column;
		IsAscending = isAscending;
	}

	public bool Equals(ColumnWithSortOrder other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (!ColumnIdentifier.Equals(other.ColumnIdentifier))
		{
			return false;
		}
		if (IsAscending != other.IsAscending)
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		ColumnWithSortOrder other = obj as ColumnWithSortOrder;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int hashCode = ColumnIdentifier.GetHashCode();
		return hashCode ^ IsAscending.GetHashCode();
	}
}
