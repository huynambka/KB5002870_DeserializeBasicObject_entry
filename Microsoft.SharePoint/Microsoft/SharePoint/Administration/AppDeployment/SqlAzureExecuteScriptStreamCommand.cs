using System;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CD7 RID: 3287
	internal class SqlAzureExecuteScriptStreamCommand : SqlAzureCommand
	{
		// Token: 0x17002A4C RID: 10828
		// (get) Token: 0x06008D41 RID: 36161 RVA: 0x003DFDC7 File Offset: 0x003DDFC7
		// (set) Token: 0x06008D42 RID: 36162 RVA: 0x003DFDCF File Offset: 0x003DDFCF
		public Stream ScriptStream
		{
			get
			{
				return this.scriptStream;
			}
			set
			{
				this.scriptStream = value;
			}
		}

		// Token: 0x06008D43 RID: 36163 RVA: 0x003DFDD8 File Offset: 0x003DDFD8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.ToString());
			stringBuilder.Append("ScriptStream: " + ((this.ScriptStream == null) ? "Empty" : "NotEmpty"));
			return stringBuilder.ToString();
		}

		// Token: 0x06008D44 RID: 36164 RVA: 0x003DFE23 File Offset: 0x003DE023
		protected override void OnRun()
		{
			base.ExecuteScript(base.GetUserDbConnectionString(), this.ScriptStream);
		}

		// Token: 0x06008D45 RID: 36165 RVA: 0x003DFE38 File Offset: 0x003DE038
		protected override void OnValidate()
		{
			if (string.IsNullOrWhiteSpace(base.ServerName))
			{
				ULS.SendTraceTag(1353306U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", new object[]
				{
					"ServerName cannot be null",
					TaskContext.Current.TaskId,
					TaskContext.Current.JobId
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", new object[] { "ServerName" }));
			}
			if (string.IsNullOrWhiteSpace(base.DbAdminName))
			{
				ULS.SendTraceTag(1353307U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", new object[]
				{
					"DbAdminName cannot be null",
					TaskContext.Current.TaskId,
					TaskContext.Current.JobId
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", new object[] { "DbAdminName" }));
			}
			if (string.IsNullOrWhiteSpace(base.DbAdminPassword))
			{
				ULS.SendTraceTag(1353308U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", new object[]
				{
					"DbAdminPassword cannot be null",
					TaskContext.Current.TaskId,
					TaskContext.Current.JobId
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", new object[] { "DbAdminPassword" }));
			}
			if (string.IsNullOrWhiteSpace(base.DbName))
			{
				ULS.SendTraceTag(1353309U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", new object[]
				{
					"DbName cannot be null",
					TaskContext.Current.TaskId,
					TaskContext.Current.JobId
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", new object[] { "DbName" }));
			}
			if (this.ScriptStream == null)
			{
				ULS.SendTraceTag(1353310U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", new object[]
				{
					"ScriptStream cannot be null",
					TaskContext.Current.TaskId,
					TaskContext.Current.JobId
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", new object[] { "ScriptStream" }));
			}
		}

		// Token: 0x04004F06 RID: 20230
		private Stream scriptStream;
	}
}
