using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ActivityPreference
{
	public long ActivityTypeId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public long EntityId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Guid PartitionId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal void Initialize(ActivityManager objManager, bool isNew)
	{
	}

	public void Dispose()
	{
	}

	internal ActivityPreference(ActivityManager objManager, long activityTypeId)
	{
	}

	internal ActivityPreference(ActivityManager objManager, SqlDataReader sqlRecord)
	{
	}

	public void Remove()
	{
	}

	public void Commit()
	{
	}

	public void Refresh(bool discardChanges)
	{
	}
}
