using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.DataMacros;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal static class TsqlWriter
{
	internal static SqlString WriteTableTSql(Table table)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(4096);
		sqlStringBuilder.AppendLine(SqlScript.CreateTableClause("Access", table.Name) + SqlScript.EncloseInParens(GetColumnDescriptions(table, skipNullableAttribute: false), ",\r\n\t"));
		sqlStringBuilder.Append(AddAllConstraints(table.Name, table.Constraints.Values));
		Application application = ContextScope.Current.Application;
		if (application.Properties.NewImageStorage && !table.Name.Equals(ApplicationDatabase.TraceTableName, StringComparison.OrdinalIgnoreCase))
		{
			string imageTableName = ImageDataProvider.GetImageTableName(table.Name);
			if (new AccessFeature(AccessFeatureId.AccessODataETag).IsFeatureFlighted() && application.IsAlchemy)
			{
				sqlStringBuilder.AppendLine(SqlString.Format("IF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = {0} and [schema_id] = SCHEMA_ID({1})) BEGIN CREATE TABLE {2}([ID] int IDENTITY, [Image] varbinary(MAX), [SrcID] int, [ETag] timestamp) ALTER TABLE {2} ADD CONSTRAINT {3} PRIMARY KEY ([ID]) END", SqlString.Value(imageTableName), SqlString.Value("Access"), SqlString.QualifiedIdentifier("Access", imageTableName), SqlString.Identifier(Guid.NewGuid().ToString())));
			}
			else
			{
				sqlStringBuilder.AppendLine(SqlString.Format("IF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = {0} and [schema_id] = SCHEMA_ID({1})) BEGIN CREATE TABLE {2}([ID] int IDENTITY, [Image] varbinary(MAX), [SrcID] int) ALTER TABLE {2} ADD CONSTRAINT {3} PRIMARY KEY ([ID]) END", SqlString.Value(imageTableName), SqlString.Value("Access"), SqlString.QualifiedIdentifier("Access", imageTableName), SqlString.Identifier(Guid.NewGuid().ToString())));
			}
		}
		return sqlStringBuilder.ToString();
	}

	internal static SqlString WriteTableIndexTSql(Table table)
	{
		if (table.PrimaryKey != null)
		{
			return FtsCatalogManager.TryCreateFulltextIndex(table.Name, table.PrimaryKey.Name, table.Columns.Values);
		}
		return SqlString.Empty;
	}

	internal static SqlString AddColumns(IEnumerable<Column> columns, string tableName)
	{
		return AddColumns(columns, tableName, skipNullableAttribute: false);
	}

	internal static SqlString AddColumns(IEnumerable<Column> columns, string tableName, bool skipNullableAttribute)
	{
		if (columns.Count() <= 0)
		{
			return SqlString.Empty;
		}
		return SqlScript.Statement(SqlScript.AlterTableClause("Access", tableName), SqlScript.AddClause(GetColumnDescriptions(columns, skipNullableAttribute), ", ")) + SqlString.LineBreak;
	}

	internal static SqlString UpdateColumns(IEnumerable<Column> columns, string tableName)
	{
		return UpdateColumns(columns, tableName, skipNullableAttribute: false);
	}

	internal static SqlString UpdateColumns(IEnumerable<Column> columns, string tableName, bool skipNullableAttribute)
	{
		return columns.Select((Column column) => SqlScript.Statement(SqlScript.AlterTableClause("Access", tableName), SqlScript.AlterColumnClause(GetColumnDescription(column, skipNullableAttribute)))).SeparateBy("\r\n") + SqlString.LineBreak;
	}

	internal static SqlString DropColumns(IEnumerable<Column> columns, string tableName)
	{
		if (columns.Count() <= 0)
		{
			return SqlString.Empty;
		}
		return SqlScript.Statement(SqlScript.AlterTableClause("Access", tableName), SqlScript.DropColumnClause(columns.Select((Column column) => SqlString.Identifier(column.Name)), ", ")) + SqlString.LineBreak;
	}

	internal static SqlString UpdateAddedNonnullDefaultColumnData(IEnumerable<Column> columns, string tableName)
	{
		return columns.Select((Column column) => SqlScript.Statement(SqlScript.UpdateClause("Access", tableName), SqlScript.SetClause(SqlString.Identifier(column.Name), column.DefaultValue.SqlExpression), SqlScript.WhereClause(SqlScript.IsNullClause(column.Name)))).SeparateBy("\r\n") + SqlString.LineBreak;
	}

	private static IEnumerable<SqlString> GetColumnDescriptions(Table table, bool skipNullableAttribute)
	{
		return GetColumnDescriptions(table.Columns.Values, skipNullableAttribute);
	}

	private static IEnumerable<SqlString> GetColumnDescriptions(IEnumerable<Column> columns, bool skipNullableAttribute)
	{
		foreach (Column column in columns)
		{
			yield return GetColumnDescription(column, skipNullableAttribute);
		}
	}

	private static SqlString GetColumnDescription(Column column, bool skipNullableAttribute)
	{
		if (column.ComputedValue == null)
		{
			return SqlScript.ColumnDescription(column.Name, column.SqlType, column.ColumnWidthString, column.IsIdentity, skipNullableAttribute || column.IsNullable, column.SqlUdt);
		}
		return SqlScript.ColumnDescription(column.Name, column.ComputedValue.SqlExpression);
	}

	internal static SqlString AddColumnProperties(IEnumerable<Column> columns, int tableID)
	{
		return (from column in columns
			where column.HasColumnProperties()
			select SqlScript.ExecStatement(SqlString.QualifiedIdentifier("AccessSystem", "ColumnPropertiesInsert"), new Tuple<SqlString, SqlString>(SqlString.Constant("@objectId"), SqlString.ValueAsConstant(tableID)), new Tuple<SqlString, SqlString>(SqlString.Constant("@columnName"), SqlString.Value(column.Name)), new Tuple<SqlString, SqlString>(SqlString.Constant("@properties"), column.Properties.HasProperties ? SqlString.Value(column.Properties.GetAccessPropertiesInXml()) : SqlString.Constant("NULL")), new Tuple<SqlString, SqlString>(SqlString.Constant("@extendedAttributes"), column.ExtendedAttributes.HasExtendedAttributes ? SqlString.Value(column.ExtendedAttributes.GetExtendedAttributesInXml()) : SqlString.Constant("NULL")), new Tuple<SqlString, SqlString>(SqlString.Constant("@defaultValue"), (column.DefaultValue != null) ? SqlString.Value(column.DefaultValue.AxlValue) : SqlString.Constant("NULL")), new Tuple<SqlString, SqlString>(SqlString.Constant("@computedValue"), (column.ComputedValue != null) ? SqlString.Value(column.ComputedValue.AxlValue) : SqlString.Constant("NULL")))).SeparateBy("\r\n") + SqlString.LineBreak;
	}

	internal static SqlString UpdateColumnProperties(IEnumerable<Column> columns, int tableID)
	{
		return (from column in columns
			where column.HasColumnProperties()
			select SqlScript.ExecStatement(SqlString.QualifiedIdentifier("AccessSystem", "ColumnPropertiesUpdate"), new Tuple<SqlString, SqlString>(SqlString.Constant("@objectId"), SqlString.ValueAsConstant(tableID)), new Tuple<SqlString, SqlString>(SqlString.Constant("@columnName"), SqlString.IdentifierAsValue(column.Name)), new Tuple<SqlString, SqlString>(SqlString.Constant("@properties"), column.Properties.HasProperties ? SqlString.Value(column.Properties.GetAccessPropertiesInXml()) : SqlString.Constant("NULL")), new Tuple<SqlString, SqlString>(SqlString.Constant("@extendedAttributes"), column.ExtendedAttributes.HasExtendedAttributes ? SqlString.Value(column.ExtendedAttributes.GetExtendedAttributesInXml()) : SqlString.Constant("NULL")), new Tuple<SqlString, SqlString>(SqlString.Constant("@defaultValue"), (column.DefaultValue != null) ? SqlString.Value(column.DefaultValue.AxlValue) : SqlString.Constant("NULL")), new Tuple<SqlString, SqlString>(SqlString.Constant("@computedValue"), (column.ComputedValue != null) ? SqlString.Value(column.ComputedValue.AxlValue) : SqlString.Constant("NULL")))).SeparateBy("\r\n") + SqlString.LineBreak;
	}

	internal static SqlString DropColumnProperties(IEnumerable<Column> columns, int tableID)
	{
		return (from column in columns
			where column.HasColumnProperties()
			select SqlScript.ExecStatement(SqlString.QualifiedIdentifier("AccessSystem", "ColumnPropertiesDelete"), new Tuple<SqlString, SqlString>(SqlString.Constant("@objectId"), SqlString.ValueAsConstant(tableID)), new Tuple<SqlString, SqlString>(SqlString.Constant("@columnName"), SqlString.Value(column.Name)))).SeparateBy("\r\n") + SqlString.LineBreak;
	}

	internal static SqlString AddTableProperties(Table table)
	{
		if (!table.ExtendedAttributes.HasExtendedAttributes)
		{
			return SqlString.Empty;
		}
		return SqlScript.ExecStatement(SqlString.QualifiedIdentifier("AccessSystem", "ObjectsUpdateProperties"), new Tuple<SqlString, SqlString>(SqlString.Constant("@id"), SqlString.ValueAsConstant(table.ID)), new Tuple<SqlString, SqlString>(SqlString.Constant("@properties"), SqlString.Value(table.ExtendedAttributes.GetExtendedAttributesInXml())));
	}

	internal static SqlString UpdateTableProperties(Table table, int objectID)
	{
		if (!table.ExtendedAttributes.HasExtendedAttributes)
		{
			return SqlString.Empty;
		}
		return SqlScript.ExecStatement(SqlString.QualifiedIdentifier("AccessSystem", "ObjectsUpdateProperties"), new Tuple<SqlString, SqlString>(SqlString.Constant("@id"), SqlString.ValueAsConstant(objectID)), new Tuple<SqlString, SqlString>(SqlString.Constant("@properties"), SqlString.Value(table.ExtendedAttributes.GetExtendedAttributesInXml())));
	}

	internal static SqlString AddAllConstraints(string tableName, ICollection<AccessConstraint> constraints)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(4096);
		foreach (AccessConstraint constraint in constraints)
		{
			if (constraint is Key primaryKey)
			{
				sqlStringBuilder.Append(AddPrimaryKeyConstraint(primaryKey, tableName));
			}
			else if (constraint is ForeignKey foreignKey)
			{
				sqlStringBuilder.Append(AddForeignKeyConstraint(foreignKey, tableName));
			}
			else if (constraint is Index index)
			{
				sqlStringBuilder.Append(AddIndexConstraint(index, tableName));
			}
			else if (constraint is AccessUniqueConstraint unique)
			{
				sqlStringBuilder.Append(AddUniqueConstraint(unique, tableName));
			}
			else if (constraint is CheckConstraint checkConstraint)
			{
				sqlStringBuilder.Append(AddCheckConstraint(checkConstraint, tableName));
			}
			else if (constraint is DefaultConstraint defaultConstraint)
			{
				sqlStringBuilder.Append(AddDefaultConstraint(defaultConstraint, tableName));
			}
		}
		return sqlStringBuilder.ToString();
	}

	internal static SqlString AddPrimaryKeyConstraint(Key primaryKey, string tableName)
	{
		if (primaryKey.KeyColumns.Count <= 0)
		{
			return SqlString.Empty;
		}
		return SqlScript.Statement(SqlScript.AlterTableClause("Access", tableName), SqlScript.AddConstraintClause(primaryKey.Name), SqlScript.PrimaryKeyClause(GetQualifiedNames(primaryKey.KeyColumns.Keys), ", ")) + SqlString.LineBreak;
	}

	internal static SqlString AddIndexConstraint(Index index, string tableName)
	{
		if (index.IndexColumns.Count <= 0)
		{
			return SqlString.Empty;
		}
		return SqlScript.Statement(SqlScript.CreateIndexClause(index.Name), SqlScript.OnClause("Access", tableName), SqlScript.EncloseInParens(GetQualifiedIndexColumnNames(index.IndexColumns), ", ")) + SqlString.LineBreak;
	}

	internal static SqlString AddUniqueConstraint(AccessUniqueConstraint unique, string tableName)
	{
		if (unique.IndexColumns.Count <= 0)
		{
			return SqlString.Empty;
		}
		return SqlScript.Statement(SqlScript.AlterTableClause("Access", tableName), SqlScript.AddConstraintClause(unique.Name), SqlScript.UniqueClause(GetQualifiedIndexColumnNames(unique.IndexColumns), ", ")) + SqlString.LineBreak;
	}

	internal static SqlString AddForeignKeyConstraint(ForeignKey foreignKey, string tableName)
	{
		return SqlScript.Statement(SqlScript.AlterTableClause("Access", tableName), SqlScript.AddConstraintClause(foreignKey.Name), SqlScript.ForeignKeyClause(GetQualifiedNames(foreignKey.DependentKey.KeyColumns.Keys), ", "), SqlScript.ReferencesClause(new string[2]
		{
			"Access",
			foreignKey.PrincipalKey.Name
		}, GetQualifiedNames(foreignKey.PrincipalKey.KeyColumns.Keys), ", "), SqlScript.OnDeleteClause(foreignKey.CascadeDelete)) + SqlString.LineBreak;
	}

	internal static SqlString AddCheckConstraint(CheckConstraint checkConstraint, string tableName)
	{
		return SqlScript.Statement(SqlScript.AlterTableClause("Access", tableName), SqlScript.AddConstraintClause(new string[1] { checkConstraint.Name }, checkConstraint.CheckData), SqlScript.CheckClause(checkConstraint.ConstraintExpression.GetSqlExpression())) + SqlString.LineBreak;
	}

	internal static SqlString AddDefaultConstraint(DefaultConstraint defaultConstraint, string tableName)
	{
		return SqlScript.Statement(SqlScript.AlterTableClause("Access", tableName), SqlScript.AddConstraintClause(defaultConstraint.Name), SqlScript.DefaultClause(defaultConstraint.DefaultValue.SqlExpression), SqlScript.ForClause(defaultConstraint.DefaultColumn.Key)) + SqlString.LineBreak;
	}

	private static IEnumerable<SqlString> GetQualifiedIndexColumnNames(IEnumerable<IndexColumn> indexColumns)
	{
		foreach (IndexColumn indexColumn in indexColumns)
		{
			yield return SqlString.Concat(SqlString.Identifier(indexColumn.ColumnName), SqlString.Constant(indexColumn.IsSortDescending ? " DESC" : " ASC"));
		}
	}

	internal static SqlString DropConstraints(IEnumerable<AccessConstraint> constraints, string tableName)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(1024);
		foreach (AccessConstraint constraint in constraints)
		{
			if (constraint is Index)
			{
				sqlStringBuilder.AppendLine(SqlScript.Statement(SqlScript.DropIndexClause(constraint.Name), SqlScript.OnClause("Access", tableName)));
			}
			else
			{
				sqlStringBuilder.AppendLine(SqlScript.Statement(SqlScript.AlterTableClause("Access", tableName), SqlScript.DropConstraintClause(constraint.Name)));
			}
		}
		return sqlStringBuilder.ToString();
	}

	internal static SqlString RenameColumnDependencies(int tableID, IList<KeyValuePair<string, string>> renameColumnSequence)
	{
		List<SqlString> list = new List<SqlString>();
		foreach (KeyValuePair<string, string> item in renameColumnSequence)
		{
			list.Add(SqlScript.ExecStatement(SqlString.QualifiedIdentifier("AccessSystem", "ColumnPropertiesColumnRename"), new Tuple<SqlString, SqlString>(SqlString.Constant("@objectId"), SqlString.ValueAsConstant(tableID)), new Tuple<SqlString, SqlString>(SqlString.Constant("@oldColumnName"), SqlString.Value(item.Key)), new Tuple<SqlString, SqlString>(SqlString.Constant("@newColumnName"), SqlString.Value(item.Value))));
		}
		return list.SeparateBy("\r\n") + SqlString.LineBreak;
	}

	internal static SqlString RenameObjects(string tableName, IList<KeyValuePair<string, string>> renameObjects, string objectType)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(1024);
		foreach (KeyValuePair<string, string> renameObject in renameObjects)
		{
			sqlStringBuilder.Append(RenameObject(tableName, renameObject.Key, renameObject.Value, objectType));
		}
		return sqlStringBuilder.ToString();
	}

	internal static SqlString RenameObject(string parentName, string oldName, string newName, string objectType)
	{
		return SqlScript.ExecStatement(SqlString.Constant("sp_rename"), new Tuple<SqlString, SqlString>(SqlString.Constant("@objName"), SqlString.IdentifierAsValue("Access", parentName, oldName)), new Tuple<SqlString, SqlString>(SqlString.Constant("@newName"), SqlString.Value(newName)), new Tuple<SqlString, SqlString>(SqlString.Constant("@objType"), SqlString.Value(objectType))) + SqlString.LineBreak;
	}

	internal static SqlString WriteRenameTable(Table table, string newTableName)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(1024);
		sqlStringBuilder.Append(RenameObject(null, table.Name, newTableName, "OBJECT"));
		if (table.PrimaryKey.KeyColumns.Count > 0)
		{
			sqlStringBuilder.Append(RenameObject(newTableName, table.PrimaryKey.Name, Table.ComposePrimaryKeyName(newTableName), "INDEX"));
		}
		foreach (AccessObject childObject in table.ChildObjects)
		{
			DataMacro dataMacro = (DataMacro)childObject;
			string eventMacroName = MacroCompilationUtility.GetEventMacroName(newTableName, dataMacro.EventType);
			sqlStringBuilder.Append(RenameObject(null, dataMacro.Name, eventMacroName, "OBJECT"));
		}
		return sqlStringBuilder.ToString();
	}

	internal static IEnumerable<SqlString> WriteAlterTableForAlchemy(TableSchemaDiff diff)
	{
		SqlString[] first = new SqlString[1] { GetEnableOrDisableTriggerCommand(diff.TableName, isEnable: false) };
		IEnumerable<SqlString> second = WriteAlterTable(diff);
		SqlString[] second2 = new SqlString[1] { GetEnableOrDisableTriggerCommand(diff.TableName, isEnable: true) };
		return first.Concat(second).Concat(second2);
	}

	private static SqlString GetEnableOrDisableTriggerCommand(string tableName, bool isEnable)
	{
		return SqlString.Format("{0} TRIGGER ALL ON {1}", SqlString.Constant(isEnable ? "ENABLE" : "DISABLE"), SqlString.QualifiedIdentifier("Access", tableName));
	}

	internal static IEnumerable<SqlString> WriteAlterTable(TableSchemaDiff diff)
	{
		List<SqlString> list = new List<SqlString>();
		list.Add(DropConstraints(diff.DropConstraints, diff.TableName));
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessDeleteImageColumnBugFix);
		SqlString sqlString = SqlString.Empty;
		if (accessFeature.IsFeatureFlighted())
		{
			sqlString = DeleteImagesForImageColumn(diff.DroppedColumns, diff.TableName);
		}
		list.Add(SqlString.Concat(DropColumnProperties(diff.DroppedColumns, diff.OldTable.ID), sqlString, DropColumns(diff.DroppedColumns, diff.TableName)));
		list.Add(SqlString.Concat(RenameObjects(diff.TableName, diff.RenameColumnSequence, "COLUMN"), RenameObjects(diff.TableName, diff.RenameConstraints, "OBJECT"), RenameColumnDependencies(diff.OldTable.ID, diff.RenameColumnSequence)));
		list.Add(SqlString.Concat(UpdateColumns(diff.AlteredColumns, diff.TableName), UpdateColumnProperties(diff.PropertiesChangedColumns, diff.OldTable.ID)));
		list.Add(SqlString.Concat(AddColumns(diff.AddedNonnullDefaultColumns, diff.TableName, skipNullableAttribute: true), AddColumnProperties(diff.AddedNonnullDefaultColumns, diff.OldTable.ID)));
		list.Add(SqlString.Concat(UpdateAddedNonnullDefaultColumnData(diff.AddedNonnullDefaultColumns, diff.TableName), UpdateColumns(diff.AddedNonnullDefaultColumns, diff.TableName)));
		list.Add(SqlString.Concat(AddColumns(diff.AddedColumns, diff.TableName), AddColumnProperties(diff.AddedColumns, diff.OldTable.ID)));
		list.Add(AddAllConstraints(diff.TableName, diff.AddConstraints));
		list.Add(UpdateTableProperties(diff.NewTable, diff.OldTable.ID));
		return list.Where((SqlString c) => !SqlString.IsNullOrEmpty(c.TrimEnd()));
	}

	internal static SqlString DeleteImagesForImageColumn(IList<Column> droppedColumns, string tableName)
	{
		if (droppedColumns == null)
		{
			return SqlString.Empty;
		}
		string imageTableName = ImageDataProvider.GetImageTableName(tableName);
		SqlString sqlString = SqlString.Empty;
		foreach (Column droppedColumn in droppedColumns)
		{
			if (droppedColumn.Properties.Image)
			{
				SqlString whereExpression = SqlString.Format("{0} in ({1})", SqlString.Identifier("ID"), SqlScript.SelectStatement(SqlString.Identifier(droppedColumn.Name), new string[2] { "Access", tableName }));
				SqlString sqlString2 = SqlScript.DeleteFromStatement(new string[2] { "Access", imageTableName }, whereExpression);
				sqlString = SqlString.Concat(sqlString, sqlString2, SqlString.LineBreak);
			}
		}
		return sqlString;
	}

	private static IEnumerable<SqlString> GetQualifiedNames(IEnumerable<string> names)
	{
		foreach (string name in names)
		{
			yield return SqlString.Identifier(name);
		}
	}
}
