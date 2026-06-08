using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalWelcomeWebPart : WebPartLoc
{
	protected override string DesignTimeHtml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			StringWriter writer = new StringWriter(stringBuilder, CultureInfo.CurrentCulture);
			HtmlTextWriter writer2 = new HtmlTextWriter(writer);
			((Control)(object)this).Render(writer2);
			return stringBuilder.ToString();
		}
	}

	public PersonalWelcomeWebPart()
	{
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)6650);
	}

	private static void RenderLink(HtmlTextWriter writer, LocStringId stringId, string targetUrl, bool useUrlAttributeEncoder)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		empty = ((!useUrlAttributeEncoder) ? HttpEncodingUtility.HtmlAttributeEncode(targetUrl) : SPHttpUtility.HtmlUrlAttributeEncode(targetUrl));
		string text = string.Format(CultureInfo.InvariantCulture, "<a href='{0}'>", new object[1] { empty });
		string text2 = "</a>";
		string value = string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(stringId)), new object[2] { text, text2 });
		writer.Write("<div style='padding: 3px 0px;'><span class='ms-vb'>");
		writer.Write("  <img style='vertical-align: middle; padding-right: 2px;' src='/_layouts/images/discbul.gif' alt=''/>  ");
		writer.Write("</span><span>");
		writer.Write(value);
		writer.Write("</span></div>");
	}

	protected override void Render(HtmlTextWriter writer)
	{
		UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		string mySitePortalLayoutsUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(userProfile, string.Empty);
		writer.Write("<div>");
		RenderLink(writer, (LocStringId)6651, mySitePortalLayoutsUrl + "EditProfile.aspx", useUrlAttributeEncoder: true);
		RenderLink(writer, (LocStringId)6652, mySitePortalLayoutsUrl + "MyContactLinks.aspx", useUrlAttributeEncoder: true);
		RenderLink(writer, (LocStringId)6653, mySitePortalLayoutsUrl + "EditProfile.aspx", useUrlAttributeEncoder: true);
		RenderLink(writer, (LocStringId)6654, "?DisplayMode=Design", useUrlAttributeEncoder: true);
		RenderLink(writer, (LocStringId)6656, "javascript:HelpWindowKey(\"MySite\")", useUrlAttributeEncoder: false);
		writer.Write("</div>");
	}
}
