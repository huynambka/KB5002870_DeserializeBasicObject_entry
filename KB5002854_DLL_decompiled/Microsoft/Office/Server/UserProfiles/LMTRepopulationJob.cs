using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("2B28E9E5-DDD2-426B-81FC-91E76D32515E")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class LMTRepopulationJob : Microsoft.Office.Server.Administration.UserProfileApplicationProxyJob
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

	internal DateTime LastsuccessfullRunTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool RepopulationNeeded
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public LMTRepopulationJob()
	{
	}

	internal LMTRepopulationJob(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy)
	{
	}

	internal static Microsoft.Office.Server.UserProfiles.LMTRepopulationJob GetLMTRepopulationJob(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void Execute()
	{
	}

	internal bool DoRepopulation(bool fullRepopulation, DateTime lastSuccessfullRunTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsRepopulationNeeded(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, SPPersistedObject parent)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
