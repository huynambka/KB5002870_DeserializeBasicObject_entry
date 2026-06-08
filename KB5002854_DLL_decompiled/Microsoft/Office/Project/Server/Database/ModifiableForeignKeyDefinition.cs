using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableForeignKeyDefinition : IForeignKeyDefinition
{
	private IEnumerable<string> _primaryColumns;

	private IList<string> _modifiablePrimaryColumns;

	private IEnumerable<string> _referencedColumns;

	private IList<string> _modifiableReferencedColumns;

	public string Schema { get; set; }

	public string PrimaryTable { get; set; }

	public string ReferencedTable { get; set; }

	public string Name { get; set; }

	public IEnumerable<string> PrimaryColumns
	{
		get
		{
			if (_modifiablePrimaryColumns != null)
			{
				return _modifiablePrimaryColumns;
			}
			if (_primaryColumns != null)
			{
				return _primaryColumns;
			}
			return new string[0];
		}
	}

	public IList<string> ModifiablePrimaryColumns
	{
		get
		{
			if (_modifiablePrimaryColumns == null)
			{
				_modifiablePrimaryColumns = _primaryColumns.ToListAcceptingNull();
			}
			return _modifiablePrimaryColumns;
		}
	}

	public IEnumerable<string> ReferencedColumns
	{
		get
		{
			if (_modifiableReferencedColumns != null)
			{
				return _modifiableReferencedColumns;
			}
			if (_referencedColumns != null)
			{
				return _referencedColumns;
			}
			return new string[0];
		}
	}

	public IList<string> ModifiableReferencedColumns
	{
		get
		{
			if (_modifiableReferencedColumns == null)
			{
				_modifiableReferencedColumns = _referencedColumns.ToListAcceptingNull();
			}
			return _modifiableReferencedColumns;
		}
	}

	public ModifiableForeignKeyDefinition(IForeignKeyDefinition foreignKeyDefinition)
	{
		Schema = foreignKeyDefinition.Schema;
		Name = foreignKeyDefinition.Name;
		PrimaryTable = foreignKeyDefinition.PrimaryTable;
		ReferencedTable = foreignKeyDefinition.ReferencedTable;
		_primaryColumns = foreignKeyDefinition.PrimaryColumns;
		_referencedColumns = foreignKeyDefinition.ReferencedColumns;
	}

	public ModifiableForeignKeyDefinition(string schema, string name, string primaryTable, string referencedTable, string[] primaryColumns, string[] referencedColumns)
	{
		Schema = schema;
		Name = name;
		PrimaryTable = primaryTable;
		ReferencedTable = referencedTable;
		_primaryColumns = primaryColumns;
		_referencedColumns = referencedColumns;
	}
}
