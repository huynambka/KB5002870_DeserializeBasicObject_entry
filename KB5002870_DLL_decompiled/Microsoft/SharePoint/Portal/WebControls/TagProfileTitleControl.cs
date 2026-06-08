using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TagProfileTitleControl : WebControl, IDesignTimeHtmlProvider
{
	private Guid _termID;

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		writer.Write("<span>");
		writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7537)));
		writer.Write("</span>");
		if (Enabled)
		{
			Term term = SocialTagUtility.GetTerm(_termID);
			writer.Write("<span style=\"padding-left:5px;padding-right:5px;\">&gt;</span>");
			writer.Write("<span>");
			writer.Write(SPHttpUtility.HtmlEncode(term.Name));
			writer.Write("</span>");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!(Page is TagProfileWebPartPage))
		{
			Enabled = false;
			return;
		}
		try
		{
			_termID = new Guid(Page.Request[SocialTagUtility.TermIDQueryString]);
		}
		catch (ArgumentNullException)
		{
			Visible = false;
		}
		catch (FormatException)
		{
			Visible = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7537));
	}
}
