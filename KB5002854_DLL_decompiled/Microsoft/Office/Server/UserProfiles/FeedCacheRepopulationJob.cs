using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("E8B098D2-292F-44A9-9B91-0926D66FDE18")]
internal class FeedCacheRepopulationJob : Microsoft.Office.Server.Administration.UserProfileApplicationProxyJob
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

	public int MaxEntitiesPerTenantPerDB
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public FeedCacheRepopulationJob()
	{
	}

	internal FeedCacheRepopulationJob(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy)
	{
	}

	internal static Microsoft.Office.Server.UserProfiles.FeedCacheRepopulationJob GetJob(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void Execute()
	{
	}

	internal static void SetFeedCacheRepopulationRunMode(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, bool shouldRun)
	{
	}
}
