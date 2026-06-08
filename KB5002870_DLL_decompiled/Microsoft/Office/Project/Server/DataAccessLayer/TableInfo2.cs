using System;
using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class TableInfo2 : TableInfo
{
	public TableInfo2(string tableName, string[] columnNames, ValidationType[] columnValidationTypes, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(tableName, columnNames, columnValidationTypes, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo2(string tableName, ColumnInfo[] columns, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(tableName, columns, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo2(string tableName, string[] columnNames, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(tableName, columnNames, null, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo2(string logicalTableName, string physicalTableName, ColumnInfo[] columns, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(logicalTableName, physicalTableName, columns, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo2(string logicalTableName, string physicalTableName, string[] columnNames, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(logicalTableName, physicalTableName, columnNames, null, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo2(string logicalTableName, string physicalTableName, string[] columnNames, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(logicalTableName, physicalTableName, columnNames, null, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps);
	}

	public TableInfo2(string logicalTableName, string physicalTableName, ColumnInfo[] columns, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(logicalTableName, physicalTableName, columns, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps);
	}

	public TableInfo2(string logicalTableName, string physicalTableName, string[] columnNames, string[] keyColumnNames, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(logicalTableName, physicalTableName, columnNames, null, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: true, hasTimestamps: true);
	}

	public TableInfo2(string tableName, string[] columnNames, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(tableName, columnNames, null, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps);
	}

	public TableInfo2(string tableName, string[] columnNames, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps, bool hasPerRowRevisionCounters, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		_hasPerRowRevisionCounters = hasPerRowRevisionCounters;
		Initialize(tableName, columnNames, null, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps);
	}

	public TableInfo2(string tableName, ColumnInfo[] columns, string[] keyColumnNames, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(tableName, columns, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: true, hasTimestamps: true);
	}

	public TableInfo2(string tableName, string[] columnNames, ValidationType[] columnValidationTypes, string[] keyColumnNames, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(tableName, columnNames, columnValidationTypes, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: true, hasTimestamps: true);
	}

	public TableInfo2(string tableName, string[] columnNames, string[] keyColumnNames, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(tableName, columnNames, null, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: true, hasTimestamps: true);
	}

	public TableInfo2(string tableName, ColumnInfo[] columns, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps, bool isModDateAllowed)
	{
		_isModDateAllowed = isModDateAllowed;
		Initialize(tableName, columns, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps);
	}
}
