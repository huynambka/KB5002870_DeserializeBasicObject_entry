using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ActivityApplicationsCollection : IEnumerable<ActivityApplication>, IEnumerable
{
	internal ActivityManager m_objManager;

	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ActivityApplication this[long applicationId]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ActivityApplication this[string applicationName]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal void Initialize(ActivityManager objManager)
	{
	}

	internal void Populate()
	{
	}

	internal ActivityApplicationsCollection(ActivityManager objManager)
	{
	}

	public void Clear()
	{
	}

	public void Refresh()
	{
	}

	public ActivityApplication Create(string applicationName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Add(ActivityApplication activityApp)
	{
	}

	public void Remove(ActivityApplication activityApp)
	{
	}

	internal void RemoveAt(int i)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<ActivityApplication> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
