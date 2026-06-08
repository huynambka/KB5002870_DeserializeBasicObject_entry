using System;
using System.DirectoryServices.Protocols;
using System.Net;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal class UserProfileADImportJob : Microsoft.Office.Server.Administration.UserProfileApplicationJob
{
	internal enum TerminationCode
	{
		Completed = 0,
		FailureDuringDirsync = 2,
		FailureDuringRetry = 3,
		Paused = 1
	}

	internal int daysBetweenFullImports;

	internal DateTime lastFullImport;

	public int DaysBetweenFullImports
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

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

	protected override string JobNotRunRecentlyAlertTypeId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int LdapTimeoutSeconds
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public long MaximumFailuresPerDirSyncScan
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int MaximumPayloadsPerBatch
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int MaximumTermsPerLdapFilter
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool ShouldStop
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileADImportJob()
	{
	}

	internal UserProfileADImportJob(Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
	}

	internal static bool IsTimerJobRunning(Microsoft.Office.Server.Administration.UserProfileApplicationJob timerJob)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void AlertIfImportTooOld(long limitInSeconds, DateTime? lastModified, string title, string description)
	{
	}

	protected override DateTime LastForwardProgressTime()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override long MinimumExecutionAgeSeconds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void Execute()
	{
	}

	internal static LdapConnection CreateLdapConnection(Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping mapping, string dcName, NetworkCredential cred, int ldapTimeoutSeconds)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static LdapConnection SetupLdapImportDomain(Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping mapping, Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, string spssPassword, NetworkCredential cred)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
