using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ActivityPreferencesCollection : IEnumerable<ActivityPreference>, IEnumerable
{
	internal ActivityManager m_objManager;

	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ActivityPreference this[long activityTypeId]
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

	internal ActivityPreferencesCollection(ActivityManager objManager)
	{
	}

	public void Clear()
	{
	}

	public void Refresh()
	{
	}

	public ActivityPreference Create(long activityTypeId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Add(ActivityPreference activityPreference)
	{
	}

	public void Remove(ActivityPreference activityPreference)
	{
	}

	internal void RemoveAt(int i)
	{
	}

	public void Commit()
	{
	}

	public List<ActivityPreferencePerType> GetActivityPreferencesPerType()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SetActivityPreferencesPerType(List<ActivityPreferencePerType> alist)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<ActivityPreference> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
