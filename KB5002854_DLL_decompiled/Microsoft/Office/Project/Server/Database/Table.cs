using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class Table : ITableDefinition
{
	private Lazy<IEnumerable<IColumnDefinition>> _columns;

	private Lazy<IEnumerable<IIndexDefinition>> _indices;

	public string Name { get; private set; }

	public string Schema { get; private set; }

	public IEnumerable<IColumnDefinition> Columns
	{
		get
		{
			if (_columns != null)
			{
				return _columns.Value;
			}
			return null;
		}
	}

	public IEnumerable<IIndexDefinition> Indices
	{
		get
		{
			if (_indices != null)
			{
				return _indices.Value;
			}
			return null;
		}
	}

	public bool IsPartitioned { get; private set; }

	public Table(string name, string schema, bool isPartitined, Func<IEnumerable<IColumnDefinition>> columnGenerator, Func<IEnumerable<IIndexDefinition>> indexGenerator)
	{
		Name = name;
		Schema = schema;
		IsPartitioned = isPartitined;
		_columns = ((columnGenerator == null) ? null : new Lazy<IEnumerable<IColumnDefinition>>(columnGenerator));
		_indices = ((indexGenerator == null) ? null : new Lazy<IEnumerable<IIndexDefinition>>(indexGenerator));
	}
}
