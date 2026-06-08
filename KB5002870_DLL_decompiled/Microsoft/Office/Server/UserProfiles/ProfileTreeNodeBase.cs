using System.Collections;
using System.Web.UI;

namespace Microsoft.Office.Server.UserProfiles;

internal class ProfileTreeNodeBase : IHierarchyData
{
	protected int m_IsFullyCached;

	protected string m_displayName;

	protected long m_parentRecordId;

	protected Microsoft.Office.Server.UserProfiles.ProfileTreeBase m_profileTree;

	protected long m_recordId;

	public ArrayList Children
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public virtual string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool HasChildren
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsFullyCached
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public object Item
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public long ParentRecordId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string Path
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string PictureUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public virtual string ProfileId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Microsoft.Office.Server.UserProfiles.ProfileTreeBase ProfileTree
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public long RecordId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string Type
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileTreeNodeBase(Microsoft.Office.Server.UserProfiles.ProfileTree profileTree, Microsoft.Office.Server.UserProfiles.ProfileTreeNodeBase node)
	{
	}

	public ProfileTreeNodeBase(Microsoft.Office.Server.UserProfiles.ProfileTreeCache profileTree, long recordId, long parentRecordId, string displayName)
	{
	}

	public ProfileTreeNodeBase(Microsoft.Office.Server.UserProfiles.ProfileTreeCache profileTree)
	{
	}

	public override string ToString()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual IHierarchyData GetParent()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IHierarchicalEnumerable GetChildren()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SetIsFullyCached(out bool wasAlreadyFullyCached)
	{
	}

	public void AddChild(Microsoft.Office.Server.UserProfiles.ProfileTreeNodeBase node)
	{
	}

	public bool Update(ProfileBase profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual Microsoft.Office.Server.UserProfiles.ProfileTreeNodeBase Clone(Microsoft.Office.Server.UserProfiles.ProfileTree profileTree)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
