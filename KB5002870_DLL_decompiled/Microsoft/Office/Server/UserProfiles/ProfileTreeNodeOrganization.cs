using System;
using System.Collections;
using System.Web.UI;

namespace Microsoft.Office.Server.UserProfiles;

[Obsolete("This class is no longer supported.")]
internal class ProfileTreeNodeOrganization : Microsoft.Office.Server.UserProfiles.ProfileTreeNodeBase
{
	public override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileType ParentType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public override string ProfileId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ArrayList SearchResult
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileTreeNodeOrganization(Microsoft.Office.Server.UserProfiles.ProfileTree profileTree, Microsoft.Office.Server.UserProfiles.ProfileTreeNodeOrganization node)
	{
	}

	public ProfileTreeNodeOrganization(Microsoft.Office.Server.UserProfiles.ProfileTreeCache profileTree, long recordId, long parentRecordId, string displayName, ProfileType parentType)
	{
	}

	public IEnumerable FindChildren()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override IHierarchyData GetParent()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void AddSearchResult(Microsoft.Office.Server.UserProfiles.ProfileTreeNodeBase node)
	{
	}

	public override Microsoft.Office.Server.UserProfiles.ProfileTreeNodeBase Clone(Microsoft.Office.Server.UserProfiles.ProfileTree profileTree)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
