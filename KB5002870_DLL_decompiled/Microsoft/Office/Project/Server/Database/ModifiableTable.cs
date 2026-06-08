using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableTable : ITableDefinition
{
	private IEnumerable<IColumnDefinition> _columns;

	private IDictionary<string, ModifiableColumnDefinition> _modifiableColumns;

	private IEnumerable<IIndexDefinition> _indices;

	private IDictionary<string, ModifiableIndexDefinition> _modifiableIndices;

	public string Name { get; set; }

	public string Schema { get; set; }

	public bool IsPartitioned => Columns.Any((IColumnDefinition c) => c.ColumnIdentifier == "SiteId");

	public IEnumerable<IColumnDefinition> Columns
	{
		get
		{
			if (_modifiableColumns != null)
			{
				return _modifiableColumns.Values;
			}
			if (_columns != null)
			{
				return _columns;
			}
			return new ModifiableColumnDefinition[0];
		}
	}

	public IDictionary<string, ModifiableColumnDefinition> ModifiableColumns
	{
		get
		{
			if (_modifiableColumns == null)
			{
				_modifiableColumns = _columns.ToCaseInsensitiveDictionary((IColumnDefinition c) => c.ColumnIdentifier, (IColumnDefinition c) => new ModifiableColumnDefinition(c));
			}
			return _modifiableColumns;
		}
	}

	public IEnumerable<IIndexDefinition> Indices
	{
		get
		{
			if (_modifiableIndices != null)
			{
				return _modifiableIndices.Values;
			}
			if (_indices != null)
			{
				return _indices;
			}
			return new ModifiableIndexDefinition[0];
		}
	}

	public IDictionary<string, ModifiableIndexDefinition> ModifiableIndices
	{
		get
		{
			if (_modifiableIndices == null)
			{
				_modifiableIndices = _indices.ToCaseInsensitiveDictionary((IIndexDefinition i) => i.Name, (IIndexDefinition i) => new ModifiableIndexDefinition(i));
			}
			return _modifiableIndices;
		}
	}

	private ModifiableTable()
	{
	}

	public ModifiableTable(ITableDefinition tableDefinition)
	{
		Name = tableDefinition.Name;
		Schema = tableDefinition.Schema;
		_columns = tableDefinition.Columns;
		_indices = tableDefinition.Indices;
	}

	public ModifiableTable(string name, string schema)
	{
		Name = name;
		Schema = schema;
	}
}
