using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200232E RID: 9006
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class RecentChangesMenu : TemplateBasedControl
	{
		// Token: 0x17006966 RID: 26982
		// (get) Token: 0x06016196 RID: 90518 RVA: 0x00874641 File Offset: 0x00872841
		protected override string DefaultTemplateName
		{
			get
			{
				if (this.Version < 15)
				{
					return "RecentChangesMenuV4";
				}
				return "RecentChangesMenu";
			}
		}

		// Token: 0x17006967 RID: 26983
		// (get) Token: 0x06016197 RID: 90519 RVA: 0x00874658 File Offset: 0x00872858
		// (set) Token: 0x06016198 RID: 90520 RVA: 0x008746A6 File Offset: 0x008728A6
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.RenderContext.IsWebWelcomePage && !WikiEditPage.IsWikiAsyncPostback(this.Page) && (!SPUtility.IsCompatibilityLevel15Up || !base.RenderContext.RootFolderUrl.EndsWith("/SitePages", StringComparison.OrdinalIgnoreCase)) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06016199 RID: 90521 RVA: 0x008746B0 File Offset: 0x008728B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPList list = base.RenderContext.List;
			if (list == null || SPListTemplateType.WebPageLibrary != list.BaseTemplate)
			{
				this.Visible = false;
				return;
			}
			base.CreateChildControls();
			string text = this.Web.ServerRelativeUrl;
			if (text.EndsWith("/"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			string text2 = SPHttpUtility.UrlKeyValueEncode(list.ID);
			int itemId = base.RenderContext.ItemId;
			string text3 = SPHttpUtility.UrlKeyValueEncode(itemId);
			HyperLink hyperLink = (HyperLink)this.TemplateContainer.FindControl("WikiDiffLink");
			if (hyperLink != null)
			{
				if (itemId > 0)
				{
					StringBuilder stringBuilder = new StringBuilder(text);
					stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(this.Web) + "/VersionDiff.aspx?List=");
					stringBuilder.Append(text2);
					stringBuilder.Append("&ID=");
					stringBuilder.Append(text3);
					string text4 = SPHttpUtility.UrlPathEncodeEx(stringBuilder.ToString(), true);
					hyperLink.NavigateUrl = text4;
				}
				else
				{
					hyperLink.Enabled = false;
				}
			}
			HyperLink hyperLink2 = (HyperLink)this.TemplateContainer.FindControl("IncomingLinksLink");
			if (hyperLink2 != null)
			{
				if (itemId > 0)
				{
					StringBuilder stringBuilder2 = new StringBuilder(text);
					stringBuilder2.Append("/" + SPUtility.GetLayoutsFolder(this.Web) + "/BackLinks.aspx?List=");
					stringBuilder2.Append(text2);
					stringBuilder2.Append("&ID=");
					stringBuilder2.Append(text3);
					hyperLink2.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(stringBuilder2.ToString(), true);
				}
				else
				{
					hyperLink2.Enabled = false;
				}
			}
			HyperLink hyperLink3 = (HyperLink)this.TemplateContainer.FindControl("RecentChangesHeaderLink");
			if (hyperLink3 != null)
			{
				StringBuilder stringBuilder3 = new StringBuilder(text);
				stringBuilder3.Append("/" + SPUtility.GetLayoutsFolder(this.Web) + "/RecentWikiPages.aspx?List=");
				stringBuilder3.Append(text2);
				hyperLink3.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(stringBuilder3.ToString(), true);
				if (DeltaPage.IsRenderingDelta(this.Page))
				{
					hyperLink3.Attributes["onclick"] = "return STSNavigate(this.href);";
				}
			}
			SPLinkButton splinkButton = (SPLinkButton)this.TemplateContainer.FindControl("ViewAllPagesLink");
			if (splinkButton != null)
			{
				SPView defaultView = list.DefaultView;
				string text5 = ((defaultView == null) ? null : defaultView.Title);
				splinkButton.NavigateUrl = list.DefaultViewUrl;
				splinkButton.Text = SPResource.GetString("ViewDefaultView", new object[] { string.IsNullOrEmpty(text5) ? "" : text5 });
				if (DeltaPage.IsRenderingDelta(this.Page))
				{
					splinkButton.Attributes["onclick"] = "return STSNavigate(this.href);";
				}
			}
		}
	}
}
