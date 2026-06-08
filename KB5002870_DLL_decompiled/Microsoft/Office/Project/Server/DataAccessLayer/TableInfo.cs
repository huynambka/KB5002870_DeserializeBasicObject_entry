using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class TableInfo
{
	private string _physicalTableName;

	private string _logicalTableName;

	private StringCollection _columnNames;

	private string[] _keyColumnNames;

	private bool _deletesHandledElsewhere;

	private bool _hasShadowTable;

	protected bool _hasPerRowRevisionCounters;

	private bool _hasTimestamps;

	private Guid _insertPermission;

	private Guid _updatePermission;

	private Guid _deletePermission;

	private ValidationType[] _columnValidationTypes;

	private bool _hashCodeSet;

	private int _hashCode;

	protected bool _isModDateAllowed;

	public string LogicalTableName => _logicalTableName;

	public bool DeletesHandledElsewhere
	{
		get
		{
			return _deletesHandledElsewhere;
		}
		set
		{
			_deletesHandledElsewhere = value;
		}
	}

	public string PhysicalTableName => _physicalTableName;

	public StringCollection ColumnNames => _columnNames;

	public ValidationType[] ColumnValidationTypes => _columnValidationTypes;

	public string[] KeyColumnNames => _keyColumnNames;

	public bool HasShadowTable => _hasShadowTable;

	public bool HasPerRowRevisionCounters => _hasPerRowRevisionCounters;

	public bool HasTimestamps => _hasTimestamps;

	public Guid InsertPermission => _insertPermission;

	public Guid UpdatePermission => _updatePermission;

	public Guid DeletePermission => _deletePermission;

	protected TableInfo()
	{
	}

	public TableInfo(string tableName, string[] columnNames, ValidationType[] columnValidationTypes, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps)
	{
		Initialize(tableName, columnNames, columnValidationTypes, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo(string tableName, ColumnInfo[] columns, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps)
	{
		Initialize(tableName, columns, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo(string tableName, string[] columnNames, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps)
	{
		Initialize(tableName, columnNames, null, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo(string logicalTableName, string physicalTableName, ColumnInfo[] columns, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps)
	{
		Initialize(logicalTableName, physicalTableName, columns, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo(string logicalTableName, string physicalTableName, string[] columnNames, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps)
	{
		Initialize(logicalTableName, physicalTableName, columnNames, null, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	public TableInfo(string logicalTableName, string physicalTableName, string[] columnNames, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps)
		: this(logicalTableName, physicalTableName, columnNames, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps)
	{
	}

	public TableInfo(string logicalTableName, string physicalTableName, ColumnInfo[] columns, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps)
		: this(logicalTableName, physicalTableName, columns, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps)
	{
	}

	public TableInfo(string logicalTableName, string physicalTableName, string[] columnNames, string[] keyColumnNames)
		: this(logicalTableName, physicalTableName, columnNames, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: true, hasTimestamps: true)
	{
	}

	public TableInfo(string tableName, string[] columnNames, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps)
		: this(tableName, columnNames, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps)
	{
	}

	public TableInfo(string tableName, string[] columnNames, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps, bool hasPerRowRevisionCounters)
		: this(tableName, columnNames, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps)
	{
		_hasPerRowRevisionCounters = hasPerRowRevisionCounters;
	}

	public TableInfo(string tableName, ColumnInfo[] columns, string[] keyColumnNames)
		: this(tableName, columns, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: true, hasTimestamps: true)
	{
	}

	public TableInfo(string tableName, string[] columnNames, ValidationType[] columnValidationTypes, string[] keyColumnNames)
		: this(tableName, columnNames, columnValidationTypes, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: true, hasTimestamps: true)
	{
	}

	public TableInfo(string tableName, string[] columnNames, string[] keyColumnNames)
		: this(tableName, columnNames, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: true, hasTimestamps: true)
	{
	}

	public TableInfo(string tableName, ColumnInfo[] columns, string[] keyColumnNames, bool hasShadowTable, bool hasTimestamps)
		: this(tableName, columns, keyColumnNames, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable, hasTimestamps)
	{
	}

	protected void Initialize(string tableName, ColumnInfo[] columns, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps)
	{
		Initialize(tableName, tableName, columns, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	protected void Initialize(string logicalTableName, string physicalTableName, ColumnInfo[] columns, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps)
	{
		string[] array = new string[columns.Length];
		ValidationType[] array2 = new ValidationType[columns.Length];
		for (int i = 0; i < columns.Length; i++)
		{
			ColumnInfo columnInfo = columns[i];
			array[i] = columnInfo.ColumnName;
			array2[i] = columnInfo.ColumnValidationType;
		}
		Initialize(logicalTableName, physicalTableName, array, array2, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	protected void Initialize(string tableName, string[] columnNames, ValidationType[] columnValidationTypes, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps)
	{
		Initialize(tableName, tableName, columnNames, columnValidationTypes, keyColumnNames, insertPermission, updatePermission, deletePermission, hasShadowTable, hasTimestamps);
	}

	protected void Initialize(string logicalTableName, string physicalTableName, string[] columnNames, ValidationType[] columnValidationTypes, string[] keyColumnNames, Guid insertPermission, Guid updatePermission, Guid deletePermission, bool hasShadowTable, bool hasTimestamps)
	{
		StringCollection stringCollection = new StringCollection();
		List<ValidationType> list = new List<ValidationType>();
		_logicalTableName = logicalTableName;
		_physicalTableName = physicalTableName;
		if (physicalTableName.Contains("."))
		{
			throw new ArgumentException("This class does not support schema-qualified tables", "physicalTableName");
		}
		for (int i = 0; i < columnNames.Length; i++)
		{
			string text = columnNames[i];
			bool flag = false;
			foreach (string text2 in keyColumnNames)
			{
				if (text2 == text)
				{
					flag = true;
					break;
				}
			}
			if (text == TableStrings.ModifiedDateColumn && !_isModDateAllowed)
			{
				flag = true;
			}
			if (!flag)
			{
				stringCollection.Add(text);
				if (columnValidationTypes != null)
				{
					list.Add(columnValidationTypes[i]);
				}
			}
		}
		_columnNames = stringCollection;
		if (columnValidationTypes != null)
		{
			_columnValidationTypes = list.ToArray();
		}
		else
		{
			_columnValidationTypes = null;
		}
		_keyColumnNames = keyColumnNames;
		_hasShadowTable = hasShadowTable;
		_hasTimestamps = hasTimestamps;
		_insertPermission = insertPermission;
		_updatePermission = updatePermission;
		_deletePermission = deletePermission;
		_hasPerRowRevisionCounters = false;
		_deletesHandledElsewhere = false;
	}

	public override int GetHashCode()
	{
		if (!_hashCodeSet)
		{
			lock (this)
			{
				if (!_hashCodeSet)
				{
					_hashCode = _logicalTableName.GetHashCode();
					if (_logicalTableName != _physicalTableName)
					{
						_hashCode ^= _physicalTableName.GetHashCode();
					}
					for (int i = 0; i < _keyColumnNames.Length; i++)
					{
						_hashCode ^= _keyColumnNames[i].GetHashCode();
					}
					for (int j = 0; j < _columnNames.Count; j++)
					{
						_hashCode ^= _columnNames[j].GetHashCode();
					}
					_hashCodeSet = true;
				}
			}
		}
		return _hashCode;
	}
}
