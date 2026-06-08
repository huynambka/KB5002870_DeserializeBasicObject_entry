using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Data.ConnectionUI;

public class DataSource
{
	private class DataProviderCollection : ICollection<DataProvider>, IEnumerable<DataProvider>, IEnumerable
	{
		private ICollection<DataProvider> _list;

		private DataSource _source;

		public int Count => _list.Count;

		public bool IsReadOnly => false;

		public DataProviderCollection(DataSource source)
		{
			_list = new List<DataProvider>();
			_source = source;
		}

		public void Add(DataProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (!_list.Contains(item))
			{
				_list.Add(item);
			}
		}

		public bool Contains(DataProvider item)
		{
			return _list.Contains(item);
		}

		public bool Remove(DataProvider item)
		{
			bool result = _list.Remove(item);
			if (item == _source._defaultProvider)
			{
				_source._defaultProvider = null;
			}
			return result;
		}

		public void Clear()
		{
			_list.Clear();
			_source._defaultProvider = null;
		}

		public void CopyTo(DataProvider[] array, int arrayIndex)
		{
			_list.CopyTo(array, arrayIndex);
		}

		public IEnumerator<DataProvider> GetEnumerator()
		{
			return _list.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _list.GetEnumerator();
		}
	}

	private static DataSource _sqlDataSource;

	private static DataSource _sqlFileDataSource;

	private static DataSource _oracleDataSource;

	private static DataSource _accessDataSource;

	private static DataSource _odbcDataSource;

	private string _name;

	private string _displayName;

	private DataProvider _defaultProvider;

	private ICollection<DataProvider> _providers;

	public static DataSource SqlDataSource
	{
		get
		{
			if (_sqlDataSource == null)
			{
				_sqlDataSource = new DataSource("MicrosoftSqlServer", SR.GetString("DataSource_MicrosoftSqlServer"));
				_sqlDataSource.Providers.Add(DataProvider.SqlDataProvider);
				_sqlDataSource.Providers.Add(DataProvider.OleDBDataProvider);
			}
			return _sqlDataSource;
		}
	}

	public static DataSource SqlFileDataSource
	{
		get
		{
			if (_sqlFileDataSource == null)
			{
				_sqlFileDataSource = new DataSource("MicrosoftSqlServerFile", SR.GetString("DataSource_MicrosoftSqlServerFile"));
				_sqlFileDataSource.Providers.Add(DataProvider.SqlDataProvider);
			}
			return _sqlFileDataSource;
		}
	}

	public static DataSource OracleDataSource
	{
		get
		{
			if (_oracleDataSource == null)
			{
				_oracleDataSource = new DataSource("Oracle", SR.GetString("DataSource_Oracle"));
				_oracleDataSource.Providers.Add(DataProvider.OracleDataProvider);
				_oracleDataSource.Providers.Add(DataProvider.OleDBDataProvider);
			}
			return _oracleDataSource;
		}
	}

	public static DataSource AccessDataSource
	{
		get
		{
			if (_accessDataSource == null)
			{
				_accessDataSource = new DataSource("MicrosoftAccess", SR.GetString("DataSource_MicrosoftAccess"));
				_accessDataSource.Providers.Add(DataProvider.OleDBDataProvider);
			}
			return _accessDataSource;
		}
	}

	public static DataSource OdbcDataSource
	{
		get
		{
			if (_odbcDataSource == null)
			{
				_odbcDataSource = new DataSource("OdbcDsn", SR.GetString("DataSource_MicrosoftOdbcDsn"));
				_odbcDataSource.Providers.Add(DataProvider.OdbcDataProvider);
			}
			return _odbcDataSource;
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

	public DataProvider DefaultProvider
	{
		get
		{
			switch (_providers.Count)
			{
			case 0:
				return null;
			case 1:
			{
				IEnumerator<DataProvider> enumerator = _providers.GetEnumerator();
				enumerator.MoveNext();
				return enumerator.Current;
			}
			default:
				if (_name == null)
				{
					return null;
				}
				return _defaultProvider;
			}
		}
		set
		{
			if (_providers.Count == 1 && _defaultProvider != value)
			{
				throw new InvalidOperationException(SR.GetString("DataSource_CannotChangeSingleDataProvider"));
			}
			if (value != null && !_providers.Contains(value))
			{
				throw new InvalidOperationException(SR.GetString("DataSource_DataProviderNotFound"));
			}
			_defaultProvider = value;
		}
	}

	[CLSCompliant(false)]
	public ICollection<DataProvider> Providers => _providers;

	private DataSource()
	{
		_displayName = SR.GetString("DataSource_UnspecifiedDisplayName");
		_providers = new DataProviderCollection(this);
	}

	public DataSource(string name, string displayName)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		_name = name;
		_displayName = displayName;
		_providers = new DataProviderCollection(this);
	}

	public static void AddStandardDataSources(DataConnectionDialog dialog)
	{
		dialog.DataSources.Add(SqlDataSource);
		dialog.DataSources.Add(SqlFileDataSource);
		dialog.DataSources.Add(OracleDataSource);
		dialog.DataSources.Add(AccessDataSource);
		dialog.DataSources.Add(OdbcDataSource);
		dialog.UnspecifiedDataSource.Providers.Add(DataProvider.SqlDataProvider);
		dialog.UnspecifiedDataSource.Providers.Add(DataProvider.OracleDataProvider);
		dialog.UnspecifiedDataSource.Providers.Add(DataProvider.OleDBDataProvider);
		dialog.UnspecifiedDataSource.Providers.Add(DataProvider.OdbcDataProvider);
		dialog.DataSources.Add(dialog.UnspecifiedDataSource);
	}

	internal static DataSource CreateUnspecified()
	{
		return new DataSource();
	}
}
