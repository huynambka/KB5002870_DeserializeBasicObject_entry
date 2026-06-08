using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Administration;

[Guid("46FA06F8-A1BD-4049-81C5-58A1B38E61B1")]
internal abstract class UserProfileApplicationJob : SPFirstAvailableServiceJobDefinition
{
	protected string Data
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public abstract SPSchedule DefaultSchedule { get; }

	public sealed override string Description
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public sealed override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool EnableBackup
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected bool IsProfileDatabaseOnline
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public abstract string JobDescription { get; }

	public abstract string JobDisplayName { get; }

	protected virtual string JobNotRunRecentlyAlertTypeId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected SPJobState JobState
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static SPService ParentService
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static IEnumerable<Type> Types
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected Microsoft.Office.Server.Administration.UserProfileApplication UserProfileApplication
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid UserProfileApplicationId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileApplicationJob()
	{
	}

	internal UserProfileApplicationJob(Microsoft.Office.Server.Administration.UserProfileApplication application, string jobName)
	{
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public abstract void Execute();

	internal static void CreateAlert(string alertTypeId, string alertTitle, string description)
	{
	}

	protected virtual DateTime LastForwardProgressTime()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual long MinimumExecutionAgeSeconds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public sealed override void Execute(SPJobState jobState)
	{
	}
}
