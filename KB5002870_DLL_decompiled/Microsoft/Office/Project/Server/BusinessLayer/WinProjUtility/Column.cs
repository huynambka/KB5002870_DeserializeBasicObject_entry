using System;
using System.Data;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

[Serializable]
internal class Column
{
	private string _colName;

	private string _paramName;

	private object _propValue;

	private DbType _dbType;

	private string _dbTypeStr;

	private bool _isImageType;

	private bool _isNTextType;

	internal string ColumnName => _colName;

	internal string ParamName => _paramName;

	internal DbType DbType => _dbType;

	internal object Value
	{
		get
		{
			return _propValue;
		}
		set
		{
			_propValue = ((value != null) ? value : DBNull.Value);
		}
	}

	internal string DbTypeStr => _dbTypeStr;

	internal bool IsImageType => _isImageType;

	internal bool IsNTextType => _isNTextType;

	internal bool IsNull
	{
		get
		{
			if (_propValue != null)
			{
				return DBNull.Value == _propValue;
			}
			return true;
		}
	}

	internal Column(string colName, string paramName, DbType dbType, string dbTypeStr, object propValue)
	{
		_colName = colName;
		_paramName = paramName;
		_dbType = dbType;
		_dbTypeStr = dbTypeStr;
		_propValue = propValue;
		if (_propValue == null)
		{
			_propValue = DBNull.Value;
		}
		_isImageType = 0 == string.Compare("image", dbTypeStr, StringComparison.OrdinalIgnoreCase);
		_isNTextType = 0 == string.Compare("ntext", dbTypeStr, StringComparison.OrdinalIgnoreCase);
	}
}
internal class column
{
	private object _defaultValue;

	public column(object defaultValueCol)
	{
		_defaultValue = defaultValueCol;
	}

	public object defaultValue()
	{
		return _defaultValue;
	}
}
