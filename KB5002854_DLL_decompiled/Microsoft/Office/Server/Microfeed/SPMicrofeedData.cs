using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client.Microfeed;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPMicrofeedData
{
	internal SPListItem AttachedExternalItem
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public DateTime Created
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public IDictionary<string, object> Data
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int DefinitionId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public object this[string key]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public MicroBlogType ItemType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPListItem ListItem
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public DateTime Modified
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool NewPost
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Owner
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool PromoteDefinitionToPrivateFolder
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal IList<string> PropsChanged
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier StoreIdentifier
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string TargetIdentifier
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string UrlPrefix
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string Version
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public void AddAttachment(string name, byte[] bytes)
	{
	}

	internal List<string> GetLikers(int max = 0)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetLiker(string liker, Microsoft.Office.Server.Microfeed.SPMicrofeedLikeOperation likeOp, int currentPeopleCount, int peopleListMax)
	{
	}

	internal void SetLike(SPListItem item)
	{
	}

	internal void SetListItemFields(SPListItem item)
	{
	}

	internal void UpdateFromListItem(SPListItem item, string[] fieldList)
	{
	}

	internal void RefreshTargetIdentifier(SPListItem item)
	{
	}

	public void IncrementUnreadAtMentionCount(string account)
	{
	}

	public SPMicrofeedData(Microsoft.Office.Server.Microfeed.SPMicrofeedStore store)
	{
	}

	public SPMicrofeedData(Microsoft.Office.Server.Microfeed.SPMicrofeedStore store, IDictionary<string, object> props)
	{
	}

	public void Update()
	{
	}

	public void SystemUpdate()
	{
	}

	public void Delete()
	{
	}

	internal static Microsoft.Office.Server.Microfeed.SPMicrofeedData ToServer(Microsoft.Office.Server.Microfeed.SPMicrofeedStore store, MicrofeedData postData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
