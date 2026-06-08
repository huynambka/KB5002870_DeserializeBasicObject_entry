using System;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal class SqlAzureExecuteScriptStreamCommand : SqlAzureCommand
{
	private Stream scriptStream;

	public Stream ScriptStream
	{
		get
		{
			return scriptStream;
		}
		set
		{
			scriptStream = value;
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.ToString());
		stringBuilder.Append("ScriptStream: " + ((ScriptStream == null) ? "Empty" : "NotEmpty"));
		return stringBuilder.ToString();
	}

	protected override void OnRun()
	{
		ExecuteScript(GetUserDbConnectionString(), ScriptStream);
	}

	protected override void OnValidate()
	{
		if (string.IsNullOrWhiteSpace(base.ServerName))
		{
			ULS.SendTraceTag(1353306u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", "ServerName cannot be null", TaskContext.Current.TaskId, TaskContext.Current.JobId);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", "ServerName"));
		}
		if (string.IsNullOrWhiteSpace(base.DbAdminName))
		{
			ULS.SendTraceTag(1353307u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", "DbAdminName cannot be null", TaskContext.Current.TaskId, TaskContext.Current.JobId);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", "DbAdminName"));
		}
		if (string.IsNullOrWhiteSpace(base.DbAdminPassword))
		{
			ULS.SendTraceTag(1353308u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", "DbAdminPassword cannot be null", TaskContext.Current.TaskId, TaskContext.Current.JobId);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", "DbAdminPassword"));
		}
		if (string.IsNullOrWhiteSpace(base.DbName))
		{
			ULS.SendTraceTag(1353309u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", "DbName cannot be null", TaskContext.Current.TaskId, TaskContext.Current.JobId);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", "DbName"));
		}
		if (ScriptStream == null)
		{
			ULS.SendTraceTag(1353310u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Executing SQL Azure script failed with the following error: {0}. TaskId={1}, JobId={2}", "ScriptStream cannot be null", TaskContext.Current.TaskId, TaskContext.Current.JobId);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "AppDeploymentOperationArgumentsInvalid", "ScriptStream"));
		}
	}
}
