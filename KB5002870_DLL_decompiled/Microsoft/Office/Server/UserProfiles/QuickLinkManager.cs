using System.Collections.Specialized;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QuickLinkManager : PrivacyItemManagerBase<QuickLink>
{
	public override PrivacyPolicyItem DefaultPolicy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public QuickLinkManager(UserProfile userProfile)
	{
	}

	internal override QuickLink[] GetItemsFromPrivacyItemLoader(Microsoft.Office.Server.UserProfiles.PrivacyItemLoader privacyItemLoader, Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override StringCollection GetGroupList()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal override void ModifyDataTable(DataTable dataTable)
	{
	}

	protected internal override void ModifyDataRow(DataRow dataRow, QuickLink privacyItem)
	{
	}

	public QuickLink Create(string strTitle, string strUrl, QuickLinkGroupType groupType, string strGroup, Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
