using System;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal abstract class SqlAzureCommand : Command
{
	public string MasterDbAdminName { get; set; }

	public string MasterDbAdminPassword { get; set; }

	public string ServerName { get; set; }

	public string DbName { get; set; }

	public string DbAdminName { get; set; }

	public string DbAdminPassword { get; set; }

	public override void Run()
	{
		OnValidate();
		OnRun();
	}

	protected abstract void OnValidate();

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerName: " + (ServerName ?? string.Empty) + ", ");
		stringBuilder.Append("MasterDbAdminName: " + (MasterDbAdminName ?? string.Empty) + ", ");
		stringBuilder.Append("MasterDbAdminPassword: " + ((MasterDbAdminPassword == null) ? "null" : "non null") + ", ");
		stringBuilder.Append("DbName: " + (DbName ?? string.Empty) + ", ");
		stringBuilder.Append("DbAdminName: " + (DbAdminName ?? string.Empty) + ", ");
		stringBuilder.Append("DbAdminPassword: " + ((DbAdminPassword == null) ? "null" : "non null"));
		return stringBuilder.ToString();
	}

	protected string GetUserDbConnectionString()
	{
		return GetConnectionString(ServerName, DbAdminName, DbAdminPassword, DbName);
	}

	internal static string GetConnectionString(string serverName, string loginName, string password, string databaseName)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = serverName;
		sqlConnectionStringBuilder.InitialCatalog = databaseName;
		sqlConnectionStringBuilder.UserID = loginName;
		sqlConnectionStringBuilder.Password = password;
		sqlConnectionStringBuilder.Pooling = true;
		sqlConnectionStringBuilder.TrustServerCertificate = true;
		return sqlConnectionStringBuilder.ToString();
	}

	protected void ExecuteScriptFile(string connectionString, string scriptPath)
	{
		if (string.IsNullOrEmpty(scriptPath))
		{
			throw new ArgumentNullException("scriptPath");
		}
		using Stream scriptStream = SPAppFileSystemUtility.ElevateToReadStream(scriptPath);
		ExecuteScript(connectionString, scriptStream);
	}

	protected void ExecuteScript(string connectionString, Stream scriptStream)
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			throw new ArgumentNullException("connectionString");
		}
		if (scriptStream == null)
		{
			throw new ArgumentNullException("scriptStream");
		}
		try
		{
			SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 600, bindReqGuid: false);
			using StreamReader textReader = new StreamReader(scriptStream);
			using (new SPSimpleUsageAndULSMonitoredScope("OnRun: " + base.Name))
			{
				sqlSession.ExecuteScript(textReader, 30);
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1118670u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}  cmd = {1}. TaskId={2}, JobId={3}", ex, ToString(), TaskContext.Current.TaskId, TaskContext.Current.JobId);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1118671u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}  cmd = {1}. TaskId={2}, JobId={3}", ex2, ToString(), TaskContext.Current.TaskId, TaskContext.Current.JobId);
			throw;
		}
	}
}
