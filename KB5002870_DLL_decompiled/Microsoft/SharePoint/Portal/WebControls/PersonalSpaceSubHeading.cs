using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSpaceSubHeading : WebControl, IDesignTimeHtmlProvider
{
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return StringResourceManager.GetString((LocStringId)2892);
	}

	protected override void Render(HtmlTextWriter output)
	{
		UserProfile profile = ((IPersonalPage)Page).Profile;
		if (profile == null)
		{
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4439), (TextWriter)output);
			return;
		}
		string text = (string)profile["PreferredName"].Value;
		text = SearchCommon.TrimAndChopStringBySize(text, 50);
		SPHttpUtility.HtmlEncode(text, (TextWriter)output);
	}
}
