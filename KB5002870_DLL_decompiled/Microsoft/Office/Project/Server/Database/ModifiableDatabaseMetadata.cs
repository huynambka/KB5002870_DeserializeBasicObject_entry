using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableDatabaseMetadata : IDatabaseMetadata, IModifiableDatabaseMetadata
{
	private IEnumerable<ITableDefinition> _tables;

	private IDictionary<string, ModifiableTable> _modifiableTables;

	private IEnumerable<IForeignKeyDefinition> _foreignKeys;

	private IDictionary<string, ModifiableForeignKeyDefinition> _modifiableForeignKeys;

	private IEnumerable<IUserDefinedDataTypeDefinition> _UserDefinedDataTypes;

	private IDictionary<string, ModifiableUserDefinedDataTypeDefinition> _modifiableUserDefinedDataTypes;

	public IEnumerable<ITableDefinition> Tables
	{
		get
		{
			if (_modifiableTables != null)
			{
				return _modifiableTables.Values;
			}
			if (_tables != null)
			{
				return _tables;
			}
			return new ModifiableTable[0];
		}
	}

	public IDictionary<string, ModifiableTable> ModifiableTables
	{
		get
		{
			if (_modifiableTables == null)
			{
				_modifiableTables = _tables.ToCaseInsensitiveDictionary((ITableDefinition t) => GetDictionaryKeyForSchemaObject(t.Schema, t.Name), (ITableDefinition t) => new ModifiableTable(t));
			}
			return _modifiableTables;
		}
	}

	public IEnumerable<IForeignKeyDefinition> ForeignKeys
	{
		get
		{
			if (_modifiableForeignKeys != null)
			{
				return _modifiableForeignKeys.Values;
			}
			if (_foreignKeys != null)
			{
				return _foreignKeys;
			}
			return new ModifiableForeignKeyDefinition[0];
		}
	}

	public IDictionary<string, ModifiableForeignKeyDefinition> ModifiableForeignKeys
	{
		get
		{
			if (_modifiableForeignKeys == null)
			{
				_modifiableForeignKeys = _foreignKeys.ToCaseInsensitiveDictionary((IForeignKeyDefinition f) => GetDictionaryKeyForSchemaObject(f.Schema, f.Name), (IForeignKeyDefinition f) => new ModifiableForeignKeyDefinition(f));
			}
			return _modifiableForeignKeys;
		}
	}

	public IEnumerable<IUserDefinedDataTypeDefinition> UserDefinedDataTypes
	{
		get
		{
			if (_modifiableUserDefinedDataTypes != null)
			{
				return _modifiableUserDefinedDataTypes.Values;
			}
			if (_UserDefinedDataTypes != null)
			{
				return _UserDefinedDataTypes;
			}
			return new ModifiableUserDefinedDataTypeDefinition[0];
		}
	}

	public IDictionary<string, ModifiableUserDefinedDataTypeDefinition> ModifiableUserDefinedDataTypes
	{
		get
		{
			if (_modifiableUserDefinedDataTypes == null)
			{
				_modifiableUserDefinedDataTypes = _UserDefinedDataTypes.ToCaseInsensitiveDictionary((IUserDefinedDataTypeDefinition u) => u.Name, (IUserDefinedDataTypeDefinition u) => new ModifiableUserDefinedDataTypeDefinition(u));
			}
			return _modifiableUserDefinedDataTypes;
		}
	}

	public IEnumerable<IFunctionDefinition> Functions
	{
		get
		{
			yield break;
		}
	}

	public IEnumerable<IStoredProcedureDefinition> Procedures
	{
		get
		{
			yield break;
		}
	}

	public IEnumerable<IUserDefinedTableTypeDefinition> UserDefinedTableTypes
	{
		get
		{
			yield break;
		}
	}

	public IEnumerable<IViewDefinition> Views
	{
		get
		{
			yield break;
		}
	}

	public IEnumerable<IViewIndexDefinition> ViewIndexes
	{
		get
		{
			yield break;
		}
	}

	public IEnumerable<StatisticsDefinition> Statistics
	{
		get
		{
			yield break;
		}
	}

	private ModifiableDatabaseMetadata()
	{
	}

	public ModifiableDatabaseMetadata(IDatabaseMetadata metadata)
	{
		if (metadata == null)
		{
			throw new ArgumentNullException("metadata");
		}
		_tables = metadata.Tables;
		_foreignKeys = metadata.ForeignKeys;
		_UserDefinedDataTypes = metadata.UserDefinedDataTypes;
	}

	private static string GetDictionaryKeyForSchemaObject(string schemaName, string name)
	{
		return schemaName + "." + name;
	}

	public void AddTable(string schemaName, string tableName)
	{
		ModifiableTables.Add(GetDictionaryKeyForSchemaObject(schemaName, tableName), new ModifiableTable(tableName, schemaName));
	}

	public void RemoveTable(string schemaName, string tableName)
	{
		ModifiableTables.Remove(GetDictionaryKeyForSchemaObject(schemaName, tableName));
		List<ModifiableForeignKeyDefinition> list = new List<ModifiableForeignKeyDefinition>(ModifiableForeignKeys.Values.Where((ModifiableForeignKeyDefinition f) => string.Compare(schemaName, f.Schema, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(tableName, f.PrimaryTable, StringComparison.OrdinalIgnoreCase) == 0));
		foreach (ModifiableForeignKeyDefinition item in list)
		{
			ModifiableForeignKeys.Remove(GetDictionaryKeyForSchemaObject(item.Schema, item.Name));
		}
	}

	public void AddTableColumn(string schemaName, string tableName, string columnIdentifier, string dataType, bool isIdentity, bool isComputed, bool isNullable, string defaultExpression)
	{
		ModifiableColumnDefinition modifiableColumnDefinition = new ModifiableColumnDefinition(columnIdentifier, DataTypeUtil.DataTypeFromText(dataType), isIdentity, isComputed);
		modifiableColumnDefinition.ModifiableConstraints.Add(new ModifiableNullableConstraint(null, isNullable));
		if (defaultExpression != null)
		{
			modifiableColumnDefinition.ModifiableConstraints.Add(new ModifiableDefaultConstraint(null, defaultExpression));
		}
		ModifiableTables[GetDictionaryKeyForSchemaObject(schemaName, tableName)].ModifiableColumns.Add(modifiableColumnDefinition.ColumnIdentifier, modifiableColumnDefinition);
	}

	public void RemoveTableColumn(string schemaName, string tableName, string columnIdentifier)
	{
		ModifiableTable modifiableTable = ModifiableTables[GetDictionaryKeyForSchemaObject(schemaName, tableName)];
		modifiableTable.ModifiableColumns.Remove(columnIdentifier);
	}

	public void RenameTableColumn(string schemaName, string tableName, string columnIdentifierOld, string columnIdentifierNew)
	{
		ModifiableTable modifiableTable = ModifiableTables[GetDictionaryKeyForSchemaObject(schemaName, tableName)];
		ModifiableColumnDefinition modifiableColumnDefinition = modifiableTable.ModifiableColumns[columnIdentifierOld];
		modifiableTable.ModifiableColumns.Remove(columnIdentifierOld);
		modifiableColumnDefinition.ColumnIdentifier = columnIdentifierNew;
		modifiableTable.ModifiableColumns.Add(modifiableColumnDefinition.ColumnIdentifier, modifiableColumnDefinition);
	}

	public void AddTableIndex(string schemaName, string tableName, string indexName, string[] columns, string[] includedColumns, bool isPrimary, bool isClustered, bool isUnique)
	{
		ModifiableIndexDefinition modifiableIndexDefinition = new ModifiableIndexDefinition(indexName, columns, includedColumns, isPrimary, isClustered, isUnique);
		ModifiableTables[GetDictionaryKeyForSchemaObject(schemaName, tableName)].ModifiableIndices.Add(modifiableIndexDefinition.Name, modifiableIndexDefinition);
	}

	public void RemoveTableIndex(string schemaName, string tableName, string indexName)
	{
		ModifiableTable modifiableTable = ModifiableTables[GetDictionaryKeyForSchemaObject(schemaName, tableName)];
		modifiableTable.ModifiableIndices.Remove(indexName);
	}

	public void AddForeignKeyConstraint(string schemaName, string foreignKeyName, string primaryTable, string referencedTable, string[] primaryColumns, string[] referencedColumns)
	{
		ModifiableForeignKeyDefinition value = new ModifiableForeignKeyDefinition(schemaName, foreignKeyName, primaryTable, referencedTable, primaryColumns, referencedColumns);
		ModifiableForeignKeys.Add(GetDictionaryKeyForSchemaObject(schemaName, foreignKeyName), value);
	}

	public void RemoveForeignKeyConstraint(string schemaName, string foreignKeyName)
	{
		ModifiableForeignKeys.Remove(GetDictionaryKeyForSchemaObject(schemaName, foreignKeyName));
	}

	public void AddTablePrimaryKeyConstraint(string schemaName, string tableName, string primaryKeyName, string[] columns, bool isClustered)
	{
		ModifiableIndexDefinition value = new ModifiableIndexDefinition(primaryKeyName, columns, null, isPrimary: true, isClustered, isUnique: true);
		ModifiableTables[GetDictionaryKeyForSchemaObject(schemaName, tableName)].ModifiableIndices.Add(primaryKeyName, value);
	}

	public void RemoveTablePrimaryKeyConstraint(string schemaName, string tableName, string primaryKeyName)
	{
		RemoveTableIndex(schemaName, tableName, primaryKeyName);
	}

	public void AddTableUniqueConstraint(string schemaName, string tableName, string uniqueConstraintName, string[] columns, bool isClustered)
	{
		ModifiableIndexDefinition modifiableIndexDefinition = new ModifiableIndexDefinition(uniqueConstraintName, columns, null, isPrimary: false, isClustered, isUnique: true);
		ModifiableTables[GetDictionaryKeyForSchemaObject(schemaName, tableName)].ModifiableIndices.Add(modifiableIndexDefinition.Name, modifiableIndexDefinition);
	}

	public void RemoveTableUniqueConstraint(string schemaName, string tableName, string uniqueConstraintName)
	{
		ModifiableTable modifiableTable = ModifiableTables[GetDictionaryKeyForSchemaObject(schemaName, tableName)];
		modifiableTable.ModifiableIndices.Remove(uniqueConstraintName);
	}

	public void AddUserDefinedDataType(string name, string fullText, string dataType, bool isNullable)
	{
		ModifiableUserDefinedDataTypeDefinition modifiableUserDefinedDataTypeDefinition = new ModifiableUserDefinedDataTypeDefinition(name, fullText, DataTypeUtil.DataTypeFromText(dataType), new NullableConstraint(null, isNullable));
		ModifiableUserDefinedDataTypes.Add(modifiableUserDefinedDataTypeDefinition.Name, modifiableUserDefinedDataTypeDefinition);
	}
}
