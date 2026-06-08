using System;
using Cil;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles.GlobalEnums;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal class ProfileAttributeSyncJob : Microsoft.Office.Server.Administration.UserProfileApplicationJob
{
	public override SPSchedule DefaultSchedule
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string JobDescription
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string JobDisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool ShouldStop
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileAttributeSyncJob()
	{
	}

	internal ProfileAttributeSyncJob(Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
	}

	public override void Execute()
	{
	}

	internal static void LogGenevaEvent(Microsoft.Office.Server.UserProfiles.GlobalEnums.SPOperationId operationId, string errorInfo = null, string errorCode = null, QosErrorType errorType = (QosErrorType)(-1), SPLogLevel level = SPLogLevel.Warning, Guid siteSubscription = default(Guid), double? duration = null)
	{
	}
}
