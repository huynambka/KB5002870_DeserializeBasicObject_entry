using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ActivityTemplatesCollection : IEnumerable<ActivityTemplate>, IEnumerable
{
	internal ActivityType m_ActivityType;

	internal ActivityManager m_objManager;

	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ActivityTemplate this[long activityTemplateId]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ActivityTemplate this[string multivalued]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal void Initialize(ActivityManager objManager, ActivityType activityType)
	{
	}

	internal void Populate()
	{
	}

	internal ActivityTemplatesCollection(ActivityManager objManager, ActivityType activityType)
	{
	}

	public static string CreateKey(bool isMultivalued)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Clear()
	{
	}

	public void Refresh()
	{
	}

	public ActivityTemplate Create(bool isMultivalued)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Add(ActivityTemplate activityTemplate)
	{
	}

	public void Remove(ActivityTemplate activityTemplate)
	{
	}

	internal void RemoveAt(int i)
	{
	}

	public void Commit()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<ActivityTemplate> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
