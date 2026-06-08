using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class PersonalSpaceTitleBar : WebControl, IDesignTimeHtmlProvider
{
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return StringResourceManager.GetString((LocStringId)2892);
	}

	protected override void Render(HtmlTextWriter output)
	{
		UserProfile ownerProfile = IdentityControl.GetOwnerProfile(HttpContext.Current.Handler as Page, SPControl.GetContextWeb(HttpContext.Current));
		if (ownerProfile == null)
		{
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4439), (TextWriter)output);
			return;
		}
		bool flag = false;
		bool flag2 = false;
		string text = HttpUtility.UrlDecode(SPAlternateUrl.ContextUri.AbsoluteUri);
		if (text.ToUpperInvariant().Contains("Person.aspx".ToUpperInvariant()))
		{
			flag = true;
		}
		else if (text.ToUpperInvariant().Contains("MyPeople.aspx".ToUpperInvariant()))
		{
			flag2 = true;
		}
		if (flag)
		{
			string text2 = (string)ownerProfile["PreferredName"].Value;
			text2 = SearchCommon.TrimAndChopStringBySize(text2, 50);
			string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,GlobalQuickLaunch_ProfileNotSelf_Text;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
			localizedString = string.Format(CultureInfo.CurrentUICulture, localizedString, new object[1] { text2 });
			SPHttpUtility.HtmlEncode(localizedString, (TextWriter)output);
		}
		else if (flag2)
		{
			if (ownerProfile.IsSelf)
			{
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1760), (TextWriter)output);
			}
			else
			{
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1759), (TextWriter)output);
			}
		}
	}
}
