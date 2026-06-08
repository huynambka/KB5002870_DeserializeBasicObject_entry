using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Administration;

[Guid("D1FAAEDE-7787-4519-9404-A180A7E4AAA2")]
internal abstract class UserProfileApplicationProxyJob : SPFirstAvailableServiceJobDefinition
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

	protected Microsoft.Office.Server.Administration.UserProfileApplicationProxy UserProfileApplicationProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid UserProfileApplicationProxyId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileApplicationProxyJob()
	{
	}

	internal UserProfileApplicationProxyJob(Microsoft.Office.Server.Administration.UserProfileApplicationProxy appProxy, string jobName)
	{
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public abstract void Execute();

	public sealed override void Execute(SPJobState jobState)
	{
	}
}
