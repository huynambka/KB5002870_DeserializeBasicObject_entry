using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Search;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QueryProvider
{
	private string _strAppName;

	private int _maxRows;

	private int _startRow;

	private int _timeout;

	private bool _ignoreNoiseOnly;

	public QueryProvider(string strAppName)
	{
		_strAppName = strAppName;
		_maxRows = 10;
		_ignoreNoiseOnly = true;
		_timeout = 10000;
	}

	public void SetProperty(string strPropertyName, string strPropertyValue)
	{
		if (string.Equals(strPropertyName, "Maximum Rows", StringComparison.InvariantCultureIgnoreCase))
		{
			_maxRows = Convert.ToInt32(strPropertyValue, CultureInfo.InvariantCulture);
		}
		else if (string.Equals(strPropertyName, "StartRow", StringComparison.InvariantCultureIgnoreCase))
		{
			_startRow = Convert.ToInt32(strPropertyValue, CultureInfo.InvariantCulture);
		}
		else if (string.Equals(strPropertyName, "Ignore noise only clauses", StringComparison.InvariantCultureIgnoreCase))
		{
			_ignoreNoiseOnly = Convert.ToBoolean(strPropertyValue, CultureInfo.InvariantCulture);
		}
		else if (string.Equals(strPropertyName, "Command Time Out", StringComparison.InvariantCultureIgnoreCase))
		{
			_timeout = Convert.ToInt32(strPropertyValue, CultureInfo.InvariantCulture);
		}
	}

	public DataSet Execute(string strQuery)
	{
		string strMachineNameOut;
		return Execute(strQuery, out strMachineNameOut);
	}

	public DataSet Execute(string strQuery, out string strMachineNameOut)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		strMachineNameOut = string.Empty;
		DataSet dataSet = new DataSet("Results");
		ResultTable val = DoExecute(strQuery);
		try
		{
			DataTable dataTable = new DataTable(((object)val.ResultType).ToString());
			dataTable.Load((IDataReader)val);
			dataSet.Merge(dataTable);
			return dataSet;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void QueryStatistics(string strQuery, out uint cMaxHits, out uint cTotalDocs)
	{
		ResultTable val = DoExecute(strQuery);
		cMaxHits = (uint)val.TotalRows;
		cTotalDocs = uint.MaxValue;
	}

	internal ResultTable DoExecute(string strQuery)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		FullTextSqlQuery val = new FullTextSqlQuery(_strAppName);
		try
		{
			((Query)val).RowLimit = _maxRows;
			((Query)val).StartRow = _startRow;
			((Query)val).Timeout = _timeout;
			((Query)val).IgnoreAllNoiseQuery = _ignoreNoiseOnly;
			((Query)val).QueryText = strQuery;
			((Query)val).ResultTypes = (ResultType)1;
			ResultTableCollection val2 = ((Query)val).Execute();
			return val2[(ResultType)1];
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static string[] CatalogNames(string strSiteName, out long lCatListVersion)
	{
		lCatListVersion = -1L;
		return new string[1] { "portal_content" };
	}

	public static Array Scopes(string strSiteName)
	{
		return new object[0];
	}

	public static void RebuildCatalogList(string strSiteName)
	{
	}
}
