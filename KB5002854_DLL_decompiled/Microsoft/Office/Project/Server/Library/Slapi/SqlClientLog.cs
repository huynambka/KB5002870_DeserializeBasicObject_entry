using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SqlClientLog : SPSimpleUsageEvent
{
	internal string SqlServerName;

	internal string DatabaseName;

	internal int IsSqlAzure;

	internal int IsReadOnlyIntent;

	internal int IsSproc;

	internal string Name;

	internal long LatencyMs;

	internal long ConnectionDurationMs;

	internal string ErrorType;

	internal string ErrorCode;

	internal string ProcessName;

	internal string CallerName;

	internal string AppTitle;

	internal string RequestType;

	internal string ServerUrl;

	internal string DocumentPath;

	internal string UserAgent;

	internal string Referrer;

	internal string RequestId;

	internal string Props;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SqlServerName", SqlServerName);
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("IsSqlAzure", IsSqlAzure);
			dictionary.Add("IsReadOnlyIntent", IsReadOnlyIntent);
			dictionary.Add("IsSproc", IsSproc);
			dictionary.Add("Name", Name);
			dictionary.Add("LatencyMs", LatencyMs);
			dictionary.Add("ConnectionDurationMs", ConnectionDurationMs);
			dictionary.Add("ErrorType", ErrorType);
			dictionary.Add("ErrorCode", ErrorCode);
			dictionary.Add("ProcessName", ProcessName);
			dictionary.Add("CallerName", CallerName);
			dictionary.Add("AppTitle", AppTitle);
			dictionary.Add("RequestType", RequestType);
			dictionary.Add("ServerUrl", ServerUrl);
			dictionary.Add("DocumentPath", DocumentPath);
			dictionary.Add("UserAgent", UserAgent);
			dictionary.Add("Referrer", Referrer);
			dictionary.Add("RequestId", RequestId);
			dictionary.Add("Props", Props);
			return dictionary;
		}
	}

	public SqlClientLog(string pSqlServerName, string pDatabaseName, int pIsSqlAzure, int pIsReadOnlyIntent, int pIsSproc, string pName, long pLatencyMs, long pConnectionDurationMs, string pErrorType, string pErrorCode, string pProcessName, string pCallerName, string pAppTitle, string pRequestType, string pServerUrl, string pDocumentPath, string pUserAgent, string pReferrer, string pRequestId, string pProps)
	{
		SqlServerName = pSqlServerName;
		DatabaseName = pDatabaseName;
		IsSqlAzure = pIsSqlAzure;
		IsReadOnlyIntent = pIsReadOnlyIntent;
		IsSproc = pIsSproc;
		Name = pName;
		LatencyMs = pLatencyMs;
		ConnectionDurationMs = pConnectionDurationMs;
		ErrorType = pErrorType;
		ErrorCode = pErrorCode;
		ProcessName = pProcessName;
		CallerName = pCallerName;
		AppTitle = pAppTitle;
		RequestType = pRequestType;
		ServerUrl = pServerUrl;
		DocumentPath = pDocumentPath;
		UserAgent = pUserAgent;
		Referrer = pReferrer;
		RequestId = pRequestId;
		Props = pProps;
	}

	internal SqlClientLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SqlClientLog", PropertyDictionary);
	}

	public static void WriteLog(string pSqlServerName, string pDatabaseName, int pIsSqlAzure, int pIsReadOnlyIntent, int pIsSproc, string pName, long pLatencyMs, long pConnectionDurationMs, string pErrorType, string pErrorCode, string pProcessName, string pCallerName, string pAppTitle, string pRequestType, string pServerUrl, string pDocumentPath, string pUserAgent, string pReferrer, string pRequestId, string pProps)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SqlServerName", pSqlServerName);
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("IsSqlAzure", pIsSqlAzure);
		dictionary.Add("IsReadOnlyIntent", pIsReadOnlyIntent);
		dictionary.Add("IsSproc", pIsSproc);
		dictionary.Add("Name", pName);
		dictionary.Add("LatencyMs", pLatencyMs);
		dictionary.Add("ConnectionDurationMs", pConnectionDurationMs);
		dictionary.Add("ErrorType", pErrorType);
		dictionary.Add("ErrorCode", pErrorCode);
		dictionary.Add("ProcessName", pProcessName);
		dictionary.Add("CallerName", pCallerName);
		dictionary.Add("AppTitle", pAppTitle);
		dictionary.Add("RequestType", pRequestType);
		dictionary.Add("ServerUrl", pServerUrl);
		dictionary.Add("DocumentPath", pDocumentPath);
		dictionary.Add("UserAgent", pUserAgent);
		dictionary.Add("Referrer", pReferrer);
		dictionary.Add("RequestId", pRequestId);
		dictionary.Add("Props", pProps);
		SPSimpleUsageEventLog.WriteLog("SqlClientLog", dictionary);
	}
}
