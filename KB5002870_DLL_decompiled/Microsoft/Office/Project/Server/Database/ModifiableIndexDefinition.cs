using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableIndexDefinition : IIndexDefinition
{
	private IEnumerable<string> _columns;

	private IList<string> _modifiableColumns;

	private IEnumerable<string> _includedColumns;

	private IList<string> _modifiableIncludedColumns;

	public string Name { get; set; }

	public bool IsPrimaryKey { get; set; }

	public bool IsClustered { get; set; }

	public bool IsUnique { get; set; }

	public IEnumerable<string> Columns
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
			return new string[0];
		}
	}

	public IList<string> ModifiableColumns
	{
		get
		{
			if (_modifiableColumns == null)
			{
				_modifiableColumns = _columns.ToListAcceptingNull();
			}
			return _modifiableColumns;
		}
	}

	public IEnumerable<string> IncludedColumns
	{
		get
		{
			if (_modifiableIncludedColumns != null)
			{
				return _modifiableIncludedColumns;
			}
			if (_includedColumns != null)
			{
				return _includedColumns;
			}
			return new string[0];
		}
	}

	public IList<string> ModifiableIncludedColumns
	{
		get
		{
			if (_modifiableIncludedColumns == null)
			{
				_modifiableIncludedColumns = _includedColumns.ToListAcceptingNull();
			}
			return _modifiableIncludedColumns;
		}
	}

	public ModifiableIndexDefinition(IIndexDefinition indexDefinition)
	{
		Name = indexDefinition.Name;
		_columns = indexDefinition.Columns;
		_includedColumns = indexDefinition.IncludedColumns;
		IsPrimaryKey = indexDefinition.IsPrimaryKey;
		IsClustered = indexDefinition.IsClustered;
		IsUnique = indexDefinition.IsUnique;
	}

	public ModifiableIndexDefinition(string name, string[] columns, string[] includedColumns, bool isPrimary, bool isClustered, bool isUnique)
	{
		Name = name;
		_columns = columns;
		_includedColumns = includedColumns;
		IsPrimaryKey = isPrimary;
		IsClustered = isClustered;
		IsUnique = isUnique;
	}
}
