using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSpaceMainHeading : WebControl, IDesignTimeHtmlProvider
{
	private bool m_bTitleMode;

	public bool TitleMode
	{
		get
		{
			return m_bTitleMode;
		}
		set
		{
			m_bTitleMode = value;
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		if (TitleMode)
		{
			return SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)4433), new object[1] { StringResourceManager.GetString((LocStringId)2892) }));
		}
		return SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2892));
	}

	protected override void Render(HtmlTextWriter output)
	{
		UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(Page);
		if (pageProfile == null)
		{
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4439), (TextWriter)output);
			return;
		}
		string text = (string)pageProfile["PreferredName"].Value;
		text = SearchCommon.TrimAndChopStringBySize(text, 50);
		if (TitleMode)
		{
			SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)4433), new object[1] { text }), (TextWriter)output);
			return;
		}
		AddHiddenHeading(output, text);
		output.Write("<SPAN>");
		AdminUIGlobal.RenderIMPawn(output, "user_" + ClientID, (string)pageProfile["WorkEmail"].Value, (string)pageProfile["SPS-SipAddress"].Value, fShowOfflinePawn: true);
		output.Write("</SPAN>");
		output.Write(" ");
		string text2 = (string)pageProfile["SPS-PhoneticDisplayName"].Value;
		if (string.IsNullOrEmpty(text2))
		{
			SPHttpUtility.HtmlEncode(text, (TextWriter)output);
			return;
		}
		output.Write("<RUBY><RB>");
		SPHttpUtility.HtmlEncode(text, (TextWriter)output);
		output.Write("</RB><RP>");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1827));
		output.Write("</RP><RT>");
		SPHttpUtility.HtmlEncode(text2, (TextWriter)output);
		output.Write("</RT><RP>");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1828));
		output.Write("</RP></RUBY>");
	}

	private static void AddHiddenHeading(HtmlTextWriter output, string PreferredName)
	{
		output.Write("<h1 class=\"ms-hidden\">");
		SPHttpUtility.HtmlEncode(PreferredName, (TextWriter)output);
		output.Write("</h1>");
	}
}
