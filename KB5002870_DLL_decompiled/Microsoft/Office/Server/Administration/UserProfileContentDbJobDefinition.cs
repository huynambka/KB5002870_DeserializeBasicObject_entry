using System.Runtime.InteropServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Guid("B548669A-F454-4A8B-B4DC-2FB062A511BA")]
internal abstract class UserProfileContentDbJobDefinition : SPContentDatabaseJobDefinition
{
	protected SPContentDatabase ContentDatabase
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string ContentDatabaseName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal abstract SPSchedule DefaultSchedule { get; }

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

	public abstract string JobDescription { get; }

	public abstract string JobDisplayName { get; }

	protected SPJobState JobState
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy UserProfileApplicationProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileContentDbJobDefinition()
	{
	}

	internal UserProfileContentDbJobDefinition(string name, SPWebApplication webApp)
	{
	}

	public abstract void Execute();

	public sealed override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
	}

	protected bool IsJobThrottled(Microsoft.Office.Server.Administration.UserProfileApplication upaApp, int maximumJobsPerTimerServiceServer, int maximumJobsPerSQLServer, int maximumJobsPerFarm)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual bool IsJobCountAgainstFarmLimit(Microsoft.Office.Server.Administration.UserProfileApplication upaApp, SPContentDatabase cdb)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
