using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.OracleClient;
using System.Data.SqlClient;

namespace Microsoft.Data.ConnectionUI;

public class DataProvider
{
	private static DataProvider _sqlDataProvider;

	private static DataProvider _oracleDataProvider;

	private static DataProvider _oleDBDataProvider;

	private static DataProvider _odbcDataProvider;

	private string _name;

	private string _displayName;

	private string _shortDisplayName;

	private string _description;

	private Type _targetConnectionType;

	private IDictionary<string, string> _dataSourceDescriptions;

	private IDictionary<string, Type> _connectionUIControlTypes;

	private IDictionary<string, Type> _connectionPropertiesTypes;

	public static DataProvider SqlDataProvider
	{
		get
		{
			if (_sqlDataProvider == null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(DataSource.SqlDataSource.Name, SR.GetString("DataProvider_Sql_DataSource_Description"));
				dictionary.Add(DataSource.SqlFileDataSource.Name, SR.GetString("DataProvider_Sql_FileDataSource_Description"));
				Dictionary<string, Type> dictionary2 = new Dictionary<string, Type>();
				dictionary2.Add(DataSource.SqlDataSource.Name, typeof(SqlConnectionUIControl));
				dictionary2.Add(DataSource.SqlFileDataSource.Name, typeof(SqlFileConnectionUIControl));
				dictionary2.Add(string.Empty, typeof(SqlConnectionUIControl));
				Dictionary<string, Type> dictionary3 = new Dictionary<string, Type>();
				dictionary3.Add(DataSource.SqlFileDataSource.Name, typeof(SqlFileConnectionProperties));
				dictionary3.Add(string.Empty, typeof(SqlConnectionProperties));
				_sqlDataProvider = new DataProvider("System.Data.SqlClient", SR.GetString("DataProvider_Sql"), SR.GetString("DataProvider_Sql_Short"), SR.GetString("DataProvider_Sql_Description"), typeof(SqlConnection), dictionary, dictionary2, dictionary3);
			}
			return _sqlDataProvider;
		}
	}

	public static DataProvider OracleDataProvider
	{
		get
		{
			if (_oracleDataProvider == null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(DataSource.OracleDataSource.Name, SR.GetString("DataProvider_Oracle_DataSource_Description"));
				Dictionary<string, Type> dictionary2 = new Dictionary<string, Type>();
				dictionary2.Add(string.Empty, typeof(OracleConnectionUIControl));
				_oracleDataProvider = new DataProvider("System.Data.OracleClient", SR.GetString("DataProvider_Oracle"), SR.GetString("DataProvider_Oracle_Short"), SR.GetString("DataProvider_Oracle_Description"), typeof(OracleConnection), dictionary, dictionary2, typeof(OracleConnectionProperties));
			}
			return _oracleDataProvider;
		}
	}

	public static DataProvider OleDBDataProvider
	{
		get
		{
			if (_oleDBDataProvider == null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(DataSource.SqlDataSource.Name, SR.GetString("DataProvider_OleDB_SqlDataSource_Description"));
				dictionary.Add(DataSource.OracleDataSource.Name, SR.GetString("DataProvider_OleDB_OracleDataSource_Description"));
				dictionary.Add(DataSource.AccessDataSource.Name, SR.GetString("DataProvider_OleDB_AccessDataSource_Description"));
				Dictionary<string, Type> dictionary2 = new Dictionary<string, Type>();
				dictionary2.Add(DataSource.SqlDataSource.Name, typeof(SqlConnectionUIControl));
				dictionary2.Add(DataSource.OracleDataSource.Name, typeof(OracleConnectionUIControl));
				dictionary2.Add(DataSource.AccessDataSource.Name, typeof(AccessConnectionUIControl));
				dictionary2.Add(string.Empty, typeof(OleDBConnectionUIControl));
				Dictionary<string, Type> dictionary3 = new Dictionary<string, Type>();
				dictionary3.Add(DataSource.SqlDataSource.Name, typeof(OleDBSqlConnectionProperties));
				dictionary3.Add(DataSource.OracleDataSource.Name, typeof(OleDBOracleConnectionProperties));
				dictionary3.Add(DataSource.AccessDataSource.Name, typeof(OleDBAccessConnectionProperties));
				dictionary3.Add(string.Empty, typeof(OleDBConnectionProperties));
				_oleDBDataProvider = new DataProvider("System.Data.OleDb", SR.GetString("DataProvider_OleDB"), SR.GetString("DataProvider_OleDB_Short"), SR.GetString("DataProvider_OleDB_Description"), typeof(OleDbConnection), dictionary, dictionary2, dictionary3);
			}
			return _oleDBDataProvider;
		}
	}

	public static DataProvider OdbcDataProvider
	{
		get
		{
			if (_odbcDataProvider == null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(DataSource.OdbcDataSource.Name, SR.GetString("DataProvider_Odbc_DataSource_Description"));
				Dictionary<string, Type> dictionary2 = new Dictionary<string, Type>();
				dictionary2.Add(string.Empty, typeof(OdbcConnectionUIControl));
				_odbcDataProvider = new DataProvider("System.Data.Odbc", SR.GetString("DataProvider_Odbc"), SR.GetString("DataProvider_Odbc_Short"), SR.GetString("DataProvider_Odbc_Description"), typeof(OdbcConnection), dictionary, dictionary2, typeof(OdbcConnectionProperties));
			}
			return _odbcDataProvider;
		}
	}

	public string Name => _name;

	public string DisplayName
	{
		get
		{
			if (_displayName == null)
			{
				return _name;
			}
			return _displayName;
		}
	}

	public string ShortDisplayName => _shortDisplayName;

	public string Description => GetDescription(null);

	public Type TargetConnectionType => _targetConnectionType;

	public DataProvider(string name, string displayName, string shortDisplayName)
		: this(name, displayName, shortDisplayName, null, null)
	{
	}

	public DataProvider(string name, string displayName, string shortDisplayName, string description)
		: this(name, displayName, shortDisplayName, description, null)
	{
	}

	public DataProvider(string name, string displayName, string shortDisplayName, string description, Type targetConnectionType)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		_name = name;
		_displayName = displayName;
		_shortDisplayName = shortDisplayName;
		_description = description;
		_targetConnectionType = targetConnectionType;
	}

	public DataProvider(string name, string displayName, string shortDisplayName, string description, Type targetConnectionType, Type connectionPropertiesType)
		: this(name, displayName, shortDisplayName, description, targetConnectionType)
	{
		if (connectionPropertiesType == null)
		{
			throw new ArgumentNullException("connectionPropertiesType");
		}
		_connectionPropertiesTypes = new Dictionary<string, Type>();
		_connectionPropertiesTypes.Add(string.Empty, connectionPropertiesType);
	}

	public DataProvider(string name, string displayName, string shortDisplayName, string description, Type targetConnectionType, Type connectionUIControlType, Type connectionPropertiesType)
		: this(name, displayName, shortDisplayName, description, targetConnectionType, connectionPropertiesType)
	{
		if (connectionUIControlType == null)
		{
			throw new ArgumentNullException("connectionUIControlType");
		}
		_connectionUIControlTypes = new Dictionary<string, Type>();
		_connectionUIControlTypes.Add(string.Empty, connectionUIControlType);
	}

	[CLSCompliant(false)]
	public DataProvider(string name, string displayName, string shortDisplayName, string description, Type targetConnectionType, IDictionary<string, Type> connectionUIControlTypes, Type connectionPropertiesType)
		: this(name, displayName, shortDisplayName, description, targetConnectionType, connectionPropertiesType)
	{
		_connectionUIControlTypes = connectionUIControlTypes;
	}

	[CLSCompliant(false)]
	public DataProvider(string name, string displayName, string shortDisplayName, string description, Type targetConnectionType, IDictionary<string, string> dataSourceDescriptions, IDictionary<string, Type> connectionUIControlTypes, Type connectionPropertiesType)
		: this(name, displayName, shortDisplayName, description, targetConnectionType, connectionUIControlTypes, connectionPropertiesType)
	{
		_dataSourceDescriptions = dataSourceDescriptions;
	}

	[CLSCompliant(false)]
	public DataProvider(string name, string displayName, string shortDisplayName, string description, Type targetConnectionType, IDictionary<string, string> dataSourceDescriptions, IDictionary<string, Type> connectionUIControlTypes, IDictionary<string, Type> connectionPropertiesTypes)
		: this(name, displayName, shortDisplayName, description, targetConnectionType)
	{
		_dataSourceDescriptions = dataSourceDescriptions;
		_connectionUIControlTypes = connectionUIControlTypes;
		_connectionPropertiesTypes = connectionPropertiesTypes;
	}

	public virtual string GetDescription(DataSource dataSource)
	{
		if (_dataSourceDescriptions != null && dataSource != null && _dataSourceDescriptions.ContainsKey(dataSource.Name))
		{
			return _dataSourceDescriptions[dataSource.Name];
		}
		return _description;
	}

	public IDataConnectionUIControl CreateConnectionUIControl()
	{
		return CreateConnectionUIControl(null);
	}

	public virtual IDataConnectionUIControl CreateConnectionUIControl(DataSource dataSource)
	{
		string text = null;
		if ((_connectionUIControlTypes != null && dataSource != null && _connectionUIControlTypes.ContainsKey(text = dataSource.Name)) || _connectionUIControlTypes.ContainsKey(text = string.Empty))
		{
			object obj = Activator.CreateInstance(_connectionUIControlTypes[text]);
			return (IDataConnectionUIControl)((obj is IDataConnectionUIControl) ? obj : null);
		}
		return null;
	}

	public IDataConnectionProperties CreateConnectionProperties()
	{
		return CreateConnectionProperties(null);
	}

	public virtual IDataConnectionProperties CreateConnectionProperties(DataSource dataSource)
	{
		string text = null;
		if ((_connectionPropertiesTypes != null && dataSource != null && _connectionPropertiesTypes.ContainsKey(text = dataSource.Name)) || _connectionPropertiesTypes.ContainsKey(text = string.Empty))
		{
			object obj = Activator.CreateInstance(_connectionPropertiesTypes[text]);
			return (IDataConnectionProperties)((obj is IDataConnectionProperties) ? obj : null);
		}
		return null;
	}
}
