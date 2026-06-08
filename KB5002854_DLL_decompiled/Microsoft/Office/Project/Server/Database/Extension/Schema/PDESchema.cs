using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Database.Extension.Upgrade;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.Office.Project.Server.Database.Extension.Schema;

internal sealed class PDESchema : SqlSchema
{
	private static readonly System.Version NullVersion = new System.Version(0, 0);

	private Dictionary<string, Table> _tables;

	private Dictionary<string, Dictionary<string, Column>> _tableColumns;

	public static SqlSchema GetInstance(string schemaName, System.Version schemaVersion, IDatabaseMetadata dbMetaData)
	{
		return (SqlSchema)(object)new PDESchema(schemaName, schemaVersion, dbMetaData);
	}

	private void ValidateIndices(IEnumerable<ITableDefinition> tables)
	{
		if (tables == null)
		{
			return;
		}
		HashSet<string> indices = new HashSet<string>();
		int indexCount = 0;
		tables.Apply(delegate(ITableDefinition t)
		{
			if (t.Indices != null)
			{
				t.Indices.Apply(delegate(IIndexDefinition i)
				{
					indices.Add(i.Name);
					indexCount++;
				});
			}
		});
		if (indices.Count == indexCount)
		{
			return;
		}
		throw new ArgumentException("DatabaseMetadata parameter has duplicate index names.", "tables");
	}

	private void ValidateForeignKeys(IEnumerable<IForeignKeyDefinition> foreignKeys)
	{
		if (foreignKeys == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(foreignKeys.Select(delegate(IForeignKeyDefinition fk)
		{
			if (string.IsNullOrEmpty(fk.Name))
			{
				throw new ArgumentException("DatabaseMetaData parameter has invalid foreign key names.", "fk");
			}
			return fk.Name;
		}));
		if (hashSet.Count != foreignKeys.Count())
		{
			throw new ArgumentException("DatabaseMetaData parameter has duplicate foreign key names.", "foreignKeys");
		}
		foreignKeys.Apply(delegate(IForeignKeyDefinition fk)
		{
			string primaryTable = PDEForeignKey.RemoveSchemaFromTableName(fk, primaryTable: true);
			string foreignTable = PDEForeignKey.RemoveSchemaFromTableName(fk);
			if (!_tables.ContainsKey(primaryTable))
			{
				throw new ArgumentException("DatabaseMetaData parameter has foreign keys with unknown primary table.", "fk");
			}
			if (!_tables.ContainsKey(foreignTable))
			{
				throw new ArgumentException("DatabaseMetaData parameter has foreign keys with unknown foreign table.", "fk");
			}
			if (fk.PrimaryColumns.Any((string pc) => !_tableColumns[primaryTable].ContainsKey(pc)))
			{
				throw new ArgumentException("DatabaseMetaData parameter has foreign keys with unknown primary columns.", "fk");
			}
			if (fk.ReferencedColumns.Any((string fc) => !_tableColumns[foreignTable].ContainsKey(fc)))
			{
				throw new ArgumentException("DatabaseMetaData parameter has foreign keys with unknown primary columns.", "fk");
			}
		});
	}

	private void ValidateTablesColumns(IEnumerable<ITableDefinition> tables, IEnumerable<IUserDefinedDataTypeDefinition> userDefinedTypes)
	{
		if (tables == null)
		{
			throw new ArgumentNullException("tables");
		}
		_tables = new Dictionary<string, Table>();
		_tableColumns = new Dictionary<string, Dictionary<string, Column>>();
		tables.Apply(delegate(ITableDefinition t)
		{
			Dictionary<string, Column> _columns = new Dictionary<string, Column>();
			if (t.Columns != null)
			{
				t.Columns.Apply(delegate(IColumnDefinition c)
				{
					if (!c.IsComputed)
					{
						Column instance2 = PDEColumn.GetInstance(c, userDefinedTypes);
						_columns.Add(c.ColumnIdentifier, instance2);
					}
				});
			}
			_tableColumns.Add(PDETable.RemoveSchemaFromName(t), _columns);
			Table instance = PDETable.GetInstance(t, _columns);
			_tables.Add(PDETable.RemoveSchemaFromName(t), instance);
		});
	}

	private PDESchema(string schemaName, System.Version schemaVersion, IDatabaseMetadata dbMetaData)
		: base(schemaName, true)
	{
		PDESchema pDESchema = this;
		if (schemaVersion != NullVersion)
		{
			dbMetaData = MetadataReverseUpgrader.RevertToVersion(dbMetaData, schemaVersion);
		}
		IEnumerable<ITableDefinition> enumerable = dbMetaData.Tables.Where((ITableDefinition t) => t.Schema == schemaName);
		IEnumerable<IForeignKeyDefinition> enumerable2 = dbMetaData.ForeignKeys.Where((IForeignKeyDefinition fk) => fk.Schema == schemaName);
		ValidateTablesColumns(enumerable, dbMetaData.UserDefinedDataTypes);
		ValidateForeignKeys(enumerable2);
		ValidateIndices(enumerable);
		_tables.Apply(delegate(KeyValuePair<string, Table> t)
		{
			((SqlSchema)this).AddTable(t.Value);
		});
		enumerable2.Apply(delegate(IForeignKeyDefinition fk)
		{
			((SqlSchema)this).AddForeignKeyConstraint(PDEForeignKey.GetInstance(fk, _tables[PDEForeignKey.RemoveSchemaFromTableName(fk, primaryTable: true)], _tables[PDEForeignKey.RemoveSchemaFromTableName(fk)], _tableColumns[PDEForeignKey.RemoveSchemaFromTableName(fk, primaryTable: true)], _tableColumns[PDEForeignKey.RemoveSchemaFromTableName(fk)]));
		});
		enumerable.Apply(delegate(ITableDefinition t)
		{
			if (t.Indices != null)
			{
				t.Indices.Apply(delegate(IIndexDefinition index)
				{
					((SqlSchema)this).AddIndex(PDEIndex.GetInstance(index, _tables[PDETable.RemoveSchemaFromName(t)], _tableColumns[PDETable.RemoveSchemaFromName(t)]));
				});
			}
		});
	}

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		return (int)copyType == 1;
	}
}
