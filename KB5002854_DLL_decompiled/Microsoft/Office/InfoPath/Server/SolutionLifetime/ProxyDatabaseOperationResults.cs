using System;
using System.Data;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class ProxyDatabaseOperationResults : ProxyOperationResult
{
	private DataSet _adapterDataSet;

	private DataTable _literals;

	private DataTable _dataSourceInformation;

	internal DataSet AdapterDataSet
	{
		get
		{
			return _adapterDataSet;
		}
		set
		{
			_adapterDataSet = value;
		}
	}

	internal DataTable Literals
	{
		get
		{
			return _literals;
		}
		set
		{
			_literals = value;
		}
	}

	internal DataTable DataSourceInformation
	{
		get
		{
			return _dataSourceInformation;
		}
		set
		{
			_dataSourceInformation = value;
		}
	}

	internal ProxyDatabaseOperationResults()
	{
	}
}
