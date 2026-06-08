using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RecentChangesMenu : TemplateBasedControl
{
	protected override string DefaultTemplateName
	{
		get
		{
			if (Version < 15)
			{
				return "RecentChangesMenuV4";
			}
			return "RecentChangesMenu";
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!base.RenderContext.IsWebWelcomePage && !WikiEditPage.IsWikiAsyncPostback(Page) && (!SPUtility.IsCompatibilityLevel15Up || !base.RenderContext.RootFolderUrl.EndsWith("/SitePages", StringComparison.OrdinalIgnoreCase)))
			{
				return base.Visible;
			}
			return false;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SPList list = base.RenderContext.List;
		if (list == null || SPListTemplateType.WebPageLibrary != list.BaseTemplate)
		{
			Visible = false;
			return;
		}
		base.CreateChildControls();
		string text = Web.ServerRelativeUrl;
		if (text.EndsWith("/"))
		{
			text = text.Substring(0, text.Length - 1);
		}
		string value = SPHttpUtility.UrlKeyValueEncode(list.ID);
		int itemId = base.RenderContext.ItemId;
		string value2 = SPHttpUtility.UrlKeyValueEncode(itemId);
		HyperLink hyperLink = (HyperLink)TemplateContainer.FindControl("WikiDiffLink");
		if (hyperLink != null)
		{
			if (itemId > 0)
			{
				StringBuilder stringBuilder = new StringBuilder(text);
				stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(Web) + "/VersionDiff.aspx?List=");
				stringBuilder.Append(value);
				stringBuilder.Append("&ID=");
				stringBuilder.Append(value2);
				string navigateUrl = SPHttpUtility.UrlPathEncodeEx(stringBuilder.ToString(), allowHashParameter: true);
				hyperLink.NavigateUrl = navigateUrl;
			}
			else
			{
				hyperLink.Enabled = false;
			}
		}
		HyperLink hyperLink2 = (HyperLink)TemplateContainer.FindControl("IncomingLinksLink");
		if (hyperLink2 != null)
		{
			if (itemId > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder(text);
				stringBuilder2.Append("/" + SPUtility.GetLayoutsFolder(Web) + "/BackLinks.aspx?List=");
				stringBuilder2.Append(value);
				stringBuilder2.Append("&ID=");
				stringBuilder2.Append(value2);
				hyperLink2.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(stringBuilder2.ToString(), allowHashParameter: true);
			}
			else
			{
				hyperLink2.Enabled = false;
			}
		}
		HyperLink hyperLink3 = (HyperLink)TemplateContainer.FindControl("RecentChangesHeaderLink");
		if (hyperLink3 != null)
		{
			StringBuilder stringBuilder3 = new StringBuilder(text);
			stringBuilder3.Append("/" + SPUtility.GetLayoutsFolder(Web) + "/RecentWikiPages.aspx?List=");
			stringBuilder3.Append(value);
			hyperLink3.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(stringBuilder3.ToString(), allowHashParameter: true);
			if (DeltaPage.IsRenderingDelta(Page))
			{
				hyperLink3.Attributes["onclick"] = "return STSNavigate(this.href);";
			}
		}
		SPLinkButton sPLinkButton = (SPLinkButton)TemplateContainer.FindControl("ViewAllPagesLink");
		if (sPLinkButton != null)
		{
			string text2 = list.DefaultView?.Title;
			sPLinkButton.NavigateUrl = list.DefaultViewUrl;
			sPLinkButton.Text = SPResource.GetString("ViewDefaultView", string.IsNullOrEmpty(text2) ? "" : text2);
			if (DeltaPage.IsRenderingDelta(Page))
			{
				sPLinkButton.Attributes["onclick"] = "return STSNavigate(this.href);";
			}
		}
	}
}
