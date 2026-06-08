using System.Collections.Generic;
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
public class ReportedCommentsControl : Control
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
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (discussionItem == null)
		{
			return;
		}
		object obj = ((SPItem)discussionItem)[CommunitiesConstants.AbuseReportsReporterLookupFieldName];
		SPFieldLookupValueCollection val = (SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null);
		object obj2 = ((SPItem)discussionItem)[CommunitiesConstants.AbuseReportsCommentsLookupFieldName];
		SPFieldLookupValueCollection val2 = (SPFieldLookupValueCollection)((obj2 is SPFieldLookupValueCollection) ? obj2 : null);
		output.AddAttribute("class", "ms-noList");
		output.RenderBeginTag("ul");
		int count = ((List<SPFieldLookupValue>)(object)val2).Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			SPFieldLookupValue val3 = ((List<SPFieldLookupValue>)(object)val)[i];
			SPFieldLookupValue val4 = ((List<SPFieldLookupValue>)(object)val2)[i];
			if (val3 != null && val4 != null && int.TryParse(val3.LookupValue, out var result))
			{
				output.AddAttribute("class", "ms-comm-ReportCommentItem");
				output.AddAttribute("id", ClientID + "_ReporterItem" + i);
				output.RenderBeginTag("li");
				SPUser byID = contextWeb.SiteUsers.GetByID(result);
				output.AddAttribute("class", "ms-comm-Reporter");
				output.RenderBeginTag("div");
				output.Write(SPHttpUtility.HtmlEncode(((SPPrincipal)byID).Name + ":"));
				output.RenderEndTag();
				output.AddAttribute("class", "ms-comm-ReportedComments ms-metadata");
				output.RenderBeginTag("div");
				output.Write(SPHttpUtility.HtmlEncode(val4.LookupValue));
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}
		output.RenderEndTag();
	}
}
