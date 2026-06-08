using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePostsListNavigation : SPMobileListNavigation
{
	public override string DefaultPrefix
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "Adv_Moblog";
		}
	}

	public override string Suffix
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string empty = string.Empty;
			int viewType = MoblogUtility.GetViewType();
			empty = ((viewType != 2) ? MoblogViewTypes.MyPosts.ToString() : MoblogViewTypes.AllPosts.ToString());
			return empty + ElementSeparator + "Navigation";
		}
	}

	public override string DefaultTemplateName => Prefix + ElementSeparator + Suffix;
}
