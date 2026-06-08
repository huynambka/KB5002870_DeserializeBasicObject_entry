using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ReportedContentControl : Control
{
	private SPListItem discussionItem;

	public SPListItem DiscussionItem
	{
		get
		{
			return discussionItem;
		}
		set
		{
			discussionItem = value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (discussionItem != null)
		{
			SPFieldUserValue val = new SPFieldUserValue(contextWeb, (string)discussionItem[SPBuiltInFieldId.Author]);
			output.AddAttribute("class", "ms-comm-ReportedContentContainer");
			output.RenderBeginTag("div");
			if ((int)discussionItem.FileSystemObjectType == 0)
			{
				output.AddAttribute("id", ClientID + "_ReportedContentReply");
				output.RenderBeginTag("div");
				output.Write(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)8180), new object[1] { ((SPPrincipal)val.User).Name })));
				output.RenderEndTag();
				output.AddAttribute("id", ClientID + "_ReportedContentBody");
				output.RenderBeginTag("div");
				output.Write(discussionItem[SPBuiltInFieldId.Body]);
				output.RenderEndTag();
			}
			else
			{
				output.AddAttribute("id", ClientID + "_ReportedContentPost");
				output.RenderBeginTag("div");
				output.Write(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)8178), new object[1] { ((SPPrincipal)val.User).Name })));
				output.RenderEndTag();
				output.AddAttribute("id", ClientID + "_ReportedContentTitle");
				output.RenderBeginTag("div");
				output.Write(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)8179), new object[1] { discussionItem[SPBuiltInFieldId.Title] })));
				output.RenderEndTag();
				output.AddAttribute("id", ClientID + "_ReportedContentBody");
				output.RenderBeginTag("div");
				output.Write(discussionItem[SPBuiltInFieldId.Body]);
				output.RenderEndTag();
			}
			output.RenderEndTag();
		}
	}
}
