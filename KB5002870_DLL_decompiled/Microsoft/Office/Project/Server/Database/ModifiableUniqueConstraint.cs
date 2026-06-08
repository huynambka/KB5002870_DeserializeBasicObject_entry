using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableUniqueConstraint : ModifiableConstraint, IUniqueConstraint, IConstraint
{
	private IEnumerable<IColumnWithSortOrder> _columns;

	private IList<ModifiableColumnWithSortOrder> _modifiableColumns;

	public bool? Clustered { get; set; }

	public bool IsPrimaryKey { get; set; }

	public IEnumerable<IColumnWithSortOrder> Columns
	{
		get
		{
			if (_modifiableColumns != null)
			{
				return _modifiableColumns;
			}
			if (_columns != null)
			{
				return _columns;
			}
			return new ModifiableColumnWithSortOrder[0];
		}
	}

	public IList<ModifiableColumnWithSortOrder> ModifiableColumns
	{
		get
		{
			if (_modifiableColumns == null)
			{
				_modifiableColumns = _columns.ToListWithDifferentValue((IColumnWithSortOrder column) => new ModifiableColumnWithSortOrder(column));
			}
			return _modifiableColumns;
		}
	}

	public ModifiableUniqueConstraint(IConstraint constraint)
		: base(constraint)
	{
		if (constraint is IUniqueConstraint uniqueConstraint)
		{
			Clustered = uniqueConstraint.Clustered;
			_columns = uniqueConstraint.Columns;
			IsPrimaryKey = uniqueConstraint.IsPrimaryKey;
			return;
		}
		throw new ArgumentException("Object inheriting IUniqueConstraint is expected", "constraint");
	}

	public ModifiableUniqueConstraint(bool? clustered, string constraintIdentifier, bool isPrimaryKey)
		: base(constraintIdentifier)
	{
		Clustered = clustered;
		IsPrimaryKey = isPrimaryKey;
	}
}
