using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("E454AD41-17FB-49EB-BAA2-F50C5953F5B7")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class LanguageAndRegionPerDbSyncJob : Microsoft.Office.Server.Administration.UserProfileContentDbJobDefinition
{
	internal const string JobName = "LanguageAndRegionPerDbSyncJob";

	internal override SPSchedule DefaultSchedule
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

	public LanguageAndRegionPerDbSyncJob()
	{
	}

	public LanguageAndRegionPerDbSyncJob(SPWebApplication webApp)
	{
	}

	public override void Execute()
	{
	}
}
