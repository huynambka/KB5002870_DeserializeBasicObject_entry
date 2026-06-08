using System;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CD5 RID: 3285
	internal abstract class SqlAzureCommand : Command
	{
		// Token: 0x17002A46 RID: 10822
		// (get) Token: 0x06008D28 RID: 36136 RVA: 0x003DFA06 File Offset: 0x003DDC06
		// (set) Token: 0x06008D29 RID: 36137 RVA: 0x003DFA0E File Offset: 0x003DDC0E
		public string MasterDbAdminName { get; set; }

		// Token: 0x17002A47 RID: 10823
		// (get) Token: 0x06008D2A RID: 36138 RVA: 0x003DFA17 File Offset: 0x003DDC17
		// (set) Token: 0x06008D2B RID: 36139 RVA: 0x003DFA1F File Offset: 0x003DDC1F
		public string MasterDbAdminPassword { get; set; }

		// Token: 0x17002A48 RID: 10824
		// (get) Token: 0x06008D2C RID: 36140 RVA: 0x003DFA28 File Offset: 0x003DDC28
		// (set) Token: 0x06008D2D RID: 36141 RVA: 0x003DFA30 File Offset: 0x003DDC30
		public string ServerName { get; set; }

		// Token: 0x17002A49 RID: 10825
		// (get) Token: 0x06008D2E RID: 36142 RVA: 0x003DFA39 File Offset: 0x003DDC39
		// (set) Token: 0x06008D2F RID: 36143 RVA: 0x003DFA41 File Offset: 0x003DDC41
		public string DbName { get; set; }

		// Token: 0x17002A4A RID: 10826
		// (get) Token: 0x06008D30 RID: 36144 RVA: 0x003DFA4A File Offset: 0x003DDC4A
		// (set) Token: 0x06008D31 RID: 36145 RVA: 0x003DFA52 File Offset: 0x003DDC52
		public string DbAdminName { get; set; }

		// Token: 0x17002A4B RID: 10827
		// (get) Token: 0x06008D32 RID: 36146 RVA: 0x003DFA5B File Offset: 0x003DDC5B
		// (set) Token: 0x06008D33 RID: 36147 RVA: 0x003DFA63 File Offset: 0x003DDC63
		public string DbAdminPassword { get; set; }

		// Token: 0x06008D34 RID: 36148 RVA: 0x003DFA6C File Offset: 0x003DDC6C
		public override void Run()
		{
			this.OnValidate();
			this.OnRun();
		}

		// Token: 0x06008D35 RID: 36149
		protected abstract void OnValidate();

		// Token: 0x06008D36 RID: 36150 RVA: 0x003DFA7C File Offset: 0x003DDC7C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ServerName: " + (this.ServerName ?? string.Empty) + ", ");
			stringBuilder.Append("MasterDbAdminName: " + (this.MasterDbAdminName ?? string.Empty) + ", ");
			stringBuilder.Append("MasterDbAdminPassword: " + ((this.MasterDbAdminPassword == null) ? "null" : "non null") + ", ");
			stringBuilder.Append("DbName: " + (this.DbName ?? string.Empty) + ", ");
			stringBuilder.Append("DbAdminName: " + (this.DbAdminName ?? string.Empty) + ", ");
			stringBuilder.Append("DbAdminPassword: " + ((this.DbAdminPassword == null) ? "null" : "non null"));
			return stringBuilder.ToString();
		}

		// Token: 0x06008D37 RID: 36151 RVA: 0x003DFB78 File Offset: 0x003DDD78
		protected string GetUserDbConnectionString()
		{
			return SqlAzureCommand.GetConnectionString(this.ServerName, this.DbAdminName, this.DbAdminPassword, this.DbName);
		}

		// Token: 0x06008D38 RID: 36152 RVA: 0x003DFB98 File Offset: 0x003DDD98
		internal static string GetConnectionString(string serverName, string loginName, string password, string databaseName)
		{
			return new SqlConnectionStringBuilder
			{
				DataSource = serverName,
				InitialCatalog = databaseName,
				UserID = loginName,
				Password = password,
				Pooling = true,
				TrustServerCertificate = true
			}.ToString();
		}

		// Token: 0x06008D39 RID: 36153 RVA: 0x003DFBDC File Offset: 0x003DDDDC
		protected void ExecuteScriptFile(string connectionString, string scriptPath)
		{
			if (string.IsNullOrEmpty(scriptPath))
			{
				throw new ArgumentNullException("scriptPath");
			}
			using (Stream stream = SPAppFileSystemUtility.ElevateToReadStream(scriptPath))
			{
				this.ExecuteScript(connectionString, stream);
			}
		}

		// Token: 0x06008D3A RID: 36154 RVA: 0x003DFC28 File Offset: 0x003DDE28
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
				SqlSession sqlSession = new SqlSession(connectionString, SqlSessionIdentity.Process, 600, false, null);
				using (StreamReader streamReader = new StreamReader(scriptStream))
				{
					using (new SPSimpleUsageAndULSMonitoredScope("OnRun: " + base.Name))
					{
						sqlSession.ExecuteScript(streamReader, 30);
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1118670U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}  cmd = {1}. TaskId={2}, JobId={3}", new object[]
				{
					ex,
					this.ToString(),
					TaskContext.Current.TaskId,
					TaskContext.Current.JobId
				});
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1118671U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}  cmd = {1}. TaskId={2}, JobId={3}", new object[]
				{
					ex2,
					this.ToString(),
					TaskContext.Current.TaskId,
					TaskContext.Current.JobId
				});
				throw;
			}
		}
	}
}
