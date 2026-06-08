using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000AD RID: 173
	internal class SqlClientLog : SPSimpleUsageEvent
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x000823C0 File Offset: 0x000805C0
		public SqlClientLog(string pSqlServerName, string pDatabaseName, int pIsSqlAzure, int pIsReadOnlyIntent, int pIsSproc, string pName, long pLatencyMs, long pConnectionDurationMs, string pErrorType, string pErrorCode, string pProcessName, string pCallerName, string pAppTitle, string pRequestType, string pServerUrl, string pDocumentPath, string pUserAgent, string pReferrer, string pRequestId, string pProps)
		{
			this.SqlServerName = pSqlServerName;
			this.DatabaseName = pDatabaseName;
			this.IsSqlAzure = pIsSqlAzure;
			this.IsReadOnlyIntent = pIsReadOnlyIntent;
			this.IsSproc = pIsSproc;
			this.Name = pName;
			this.LatencyMs = pLatencyMs;
			this.ConnectionDurationMs = pConnectionDurationMs;
			this.ErrorType = pErrorType;
			this.ErrorCode = pErrorCode;
			this.ProcessName = pProcessName;
			this.CallerName = pCallerName;
			this.AppTitle = pAppTitle;
			this.RequestType = pRequestType;
			this.ServerUrl = pServerUrl;
			this.DocumentPath = pDocumentPath;
			this.UserAgent = pUserAgent;
			this.Referrer = pReferrer;
			this.RequestId = pRequestId;
			this.Props = pProps;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00082470 File Offset: 0x00080670
		internal SqlClientLog()
		{
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00082478 File Offset: 0x00080678
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SqlServerName", this.SqlServerName },
					{ "DatabaseName", this.DatabaseName },
					{ "IsSqlAzure", this.IsSqlAzure },
					{ "IsReadOnlyIntent", this.IsReadOnlyIntent },
					{ "IsSproc", this.IsSproc },
					{ "Name", this.Name },
					{ "LatencyMs", this.LatencyMs },
					{ "ConnectionDurationMs", this.ConnectionDurationMs },
					{ "ErrorType", this.ErrorType },
					{ "ErrorCode", this.ErrorCode },
					{ "ProcessName", this.ProcessName },
					{ "CallerName", this.CallerName },
					{ "AppTitle", this.AppTitle },
					{ "RequestType", this.RequestType },
					{ "ServerUrl", this.ServerUrl },
					{ "DocumentPath", this.DocumentPath },
					{ "UserAgent", this.UserAgent },
					{ "Referrer", this.Referrer },
					{ "RequestId", this.RequestId },
					{ "Props", this.Props }
				};
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x000825F9 File Offset: 0x000807F9
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SqlClientLog", this.PropertyDictionary);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0008260C File Offset: 0x0008080C
		public static void WriteLog(string pSqlServerName, string pDatabaseName, int pIsSqlAzure, int pIsReadOnlyIntent, int pIsSproc, string pName, long pLatencyMs, long pConnectionDurationMs, string pErrorType, string pErrorCode, string pProcessName, string pCallerName, string pAppTitle, string pRequestType, string pServerUrl, string pDocumentPath, string pUserAgent, string pReferrer, string pRequestId, string pProps)
		{
			SPSimpleUsageEventLog.WriteLog("SqlClientLog", new Dictionary<string, object>
			{
				{ "SqlServerName", pSqlServerName },
				{ "DatabaseName", pDatabaseName },
				{ "IsSqlAzure", pIsSqlAzure },
				{ "IsReadOnlyIntent", pIsReadOnlyIntent },
				{ "IsSproc", pIsSproc },
				{ "Name", pName },
				{ "LatencyMs", pLatencyMs },
				{ "ConnectionDurationMs", pConnectionDurationMs },
				{ "ErrorType", pErrorType },
				{ "ErrorCode", pErrorCode },
				{ "ProcessName", pProcessName },
				{ "CallerName", pCallerName },
				{ "AppTitle", pAppTitle },
				{ "RequestType", pRequestType },
				{ "ServerUrl", pServerUrl },
				{ "DocumentPath", pDocumentPath },
				{ "UserAgent", pUserAgent },
				{ "Referrer", pReferrer },
				{ "RequestId", pRequestId },
				{ "Props", pProps }
			});
		}

		// Token: 0x040004E4 RID: 1252
		internal string SqlServerName;

		// Token: 0x040004E5 RID: 1253
		internal string DatabaseName;

		// Token: 0x040004E6 RID: 1254
		internal int IsSqlAzure;

		// Token: 0x040004E7 RID: 1255
		internal int IsReadOnlyIntent;

		// Token: 0x040004E8 RID: 1256
		internal int IsSproc;

		// Token: 0x040004E9 RID: 1257
		internal string Name;

		// Token: 0x040004EA RID: 1258
		internal long LatencyMs;

		// Token: 0x040004EB RID: 1259
		internal long ConnectionDurationMs;

		// Token: 0x040004EC RID: 1260
		internal string ErrorType;

		// Token: 0x040004ED RID: 1261
		internal string ErrorCode;

		// Token: 0x040004EE RID: 1262
		internal string ProcessName;

		// Token: 0x040004EF RID: 1263
		internal string CallerName;

		// Token: 0x040004F0 RID: 1264
		internal string AppTitle;

		// Token: 0x040004F1 RID: 1265
		internal string RequestType;

		// Token: 0x040004F2 RID: 1266
		internal string ServerUrl;

		// Token: 0x040004F3 RID: 1267
		internal string DocumentPath;

		// Token: 0x040004F4 RID: 1268
		internal string UserAgent;

		// Token: 0x040004F5 RID: 1269
		internal string Referrer;

		// Token: 0x040004F6 RID: 1270
		internal string RequestId;

		// Token: 0x040004F7 RID: 1271
		internal string Props;
	}
}
