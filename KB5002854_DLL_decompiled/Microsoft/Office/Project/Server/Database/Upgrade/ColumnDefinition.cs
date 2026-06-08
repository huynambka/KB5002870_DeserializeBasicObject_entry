using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class ColumnDefinition : IEquatable<ColumnDefinition>
{
	private List<Constraint> _constraints = new List<Constraint>();

	public string ColumnIdentifier { get; private set; }

	public IEnumerable<Constraint> Constraints => _constraints;

	public DataType DataType { get; private set; }

	public ColumnDefinition(IColumnDefinition columnDefinition)
	{
		ColumnIdentifier = columnDefinition.ColumnIdentifier;
		_constraints.AddRange(columnDefinition.Constraints.Select((IConstraint c) => Constraint.CreateInstance(c)));
		DataType = DataType.CreateInstance(columnDefinition.DataType);
	}

	public ColumnDefinition(string columnIdentifier, string columnTypeSchemaName, string columnTypeName, bool isNullable, int maxLength, int precision, int scale, string defaultValue)
	{
		ColumnIdentifier = columnIdentifier;
		_constraints.Add(new NullableConstraint(isNullable, null));
		if (!string.IsNullOrEmpty(defaultValue))
		{
			_constraints.Add(new DefaultConstraint(defaultValue, null));
		}
		DataType = DataType.CreateInstance(columnTypeSchemaName, columnTypeName, maxLength, precision, scale);
	}

	public bool Equals(ColumnDefinition other)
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
		if (!DataType.Equals((object)other.DataType))
		{
			return false;
		}
		if (!PSUtility.SetEqual((IEnumerable<object>)Constraints, (IEnumerable<object>)other.Constraints))
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		ColumnDefinition other = obj as ColumnDefinition;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int hashCode = ColumnIdentifier.GetHashCode();
		hashCode ^= DataType.GetHashCode();
		foreach (Constraint constraint in Constraints)
		{
			hashCode ^= constraint.GetHashCode();
		}
		return hashCode;
	}
}
