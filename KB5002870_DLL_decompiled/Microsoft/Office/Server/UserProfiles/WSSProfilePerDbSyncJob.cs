using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("35D3F1E5-71E6-4E71-AF37-613D9A177F3A")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class WSSProfilePerDbSyncJob : Microsoft.Office.Server.Administration.UserProfileContentDbJobDefinition
{
	internal const string JobName = "WSSProfilePerDbSyncJob";

	internal override SPSchedule DefaultSchedule
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string[] ExcludedAccountsRegex
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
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

	public WSSProfilePerDbSyncJob()
	{
	}

	internal WSSProfilePerDbSyncJob(string name, SPWebApplication webApp)
	{
	}

	public override void Execute()
	{
	}

	protected override bool IsJobCountAgainstFarmLimit(Microsoft.Office.Server.Administration.UserProfileApplication upaApp, SPContentDatabase cdb)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
