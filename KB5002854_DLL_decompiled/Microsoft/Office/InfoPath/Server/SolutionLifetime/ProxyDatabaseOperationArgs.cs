using System;
using System.Data;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class ProxyDatabaseOperationArgs : ProxyOperationArgs
{
	private AdoConversionHelper.TableMappingsHelper _tableMappingsHelper;

	private DataSet _adapterDataSet;

	private string _modifiedConnectionString;

	private string _modifiedCommandText;

	private long _timeout;

	internal AdoConversionHelper.TableMappingsHelper TableMappingsHelper => _tableMappingsHelper;

	internal DataSet AdapterDataSet => _adapterDataSet;

	internal long TimeOut => _timeout;

	internal string ModifiedConnectionString => _modifiedConnectionString;

	internal string ModifiedCommandText => _modifiedCommandText;

	internal ProxyDatabaseOperationArgs(Type proxyType, DataAdapterCredentials credentials, DataAdapterInformation adapterInfo, AdoConversionHelper.TableMappingsHelper tableMappingsHelper, DataSet adapterDataSet, long timeOut, string modifiedConnectionString, string modifiedCommandText)
		: base(proxyType, adapterInfo, credentials)
	{
		_tableMappingsHelper = tableMappingsHelper;
		_adapterDataSet = adapterDataSet;
		_modifiedCommandText = modifiedCommandText;
		_modifiedConnectionString = modifiedConnectionString;
		_timeout = timeOut;
	}

	internal ProxyDatabaseOperationArgs(Type proxyType, DataAdapterCredentials credentials, DataAdapterInformation adapterInfo, string modifiedConnectionString)
		: base(proxyType, adapterInfo, credentials)
	{
		_modifiedConnectionString = modifiedConnectionString;
	}
}
