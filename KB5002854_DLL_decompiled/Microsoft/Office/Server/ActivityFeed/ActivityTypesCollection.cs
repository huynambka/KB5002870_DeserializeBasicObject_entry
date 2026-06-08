using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ActivityTypesCollection : IEnumerable<ActivityType>, IEnumerable
{
	internal ActivityApplication m_Application;

	internal ActivityManager m_objManager;

	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ActivityType this[long activityTypeId]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ActivityType this[string activityTypeName]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal void Initialize(ActivityManager objManager, ActivityApplication application)
	{
	}

	internal void Populate()
	{
	}

	internal ActivityTypesCollection(ActivityManager objManager, ActivityApplication application)
	{
	}

	public void Clear()
	{
	}

	public void Refresh()
	{
	}

	public ActivityType Create(string activityTypeName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Add(ActivityType activityType)
	{
	}

	public void Remove(ActivityType activityType)
	{
	}

	internal void RemoveAt(int i)
	{
	}

	public void Commit()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<ActivityType> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
