using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D61 RID: 11617
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:BlogLinksWebPart")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class BlogLinksWebPart : WebPart
	{
		// Token: 0x170092A2 RID: 37538
		// (get) Token: 0x0601C27E RID: 115326 RVA: 0x00998301 File Offset: 0x00996501
		// (set) Token: 0x0601C27F RID: 115327 RVA: 0x00998309 File Offset: 0x00996509
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		[DefaultValue("")]
		public string ListUrl { get; set; }

		// Token: 0x170092A3 RID: 37539
		// (get) Token: 0x0601C280 RID: 115328 RVA: 0x00998312 File Offset: 0x00996512
		// (set) Token: 0x0601C281 RID: 115329 RVA: 0x0099831A File Offset: 0x0099651A
		[DefaultValue("")]
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public Guid ListId { get; set; }

		// Token: 0x170092A4 RID: 37540
		// (get) Token: 0x0601C282 RID: 115330 RVA: 0x00998323 File Offset: 0x00996523
		// (set) Token: 0x0601C283 RID: 115331 RVA: 0x0099832B File Offset: 0x0099652B
		[DefaultValue(false)]
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public bool HideAlertMeLink { get; set; }

		// Token: 0x0601C284 RID: 115332 RVA: 0x00998348 File Offset: 0x00996548
		protected override void OnInit(EventArgs e)
		{
			Exception ex = null;
			string text = string.Empty;
			this.links = new List<SPLinkButton>();
			try
			{
				if (this.ListId == Guid.Empty && !string.IsNullOrEmpty(this.ListUrl))
				{
					text = SPUrlUtility.CombineUrl(base.Web.Url, SPUtility.GetLocalizedString(this.ListUrl, "core", base.Web.Language));
					SPList list = base.Web.GetList(text);
					if (list != null)
					{
						this.ListId = list.ID;
						if (base.WebPartManager.Scope != PersonalizationScope.User)
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								base.WebPartManager.SaveChanges(base.StorageKey);
							});
						}
					}
				}
				if (this.ListId != Guid.Empty)
				{
					this.links.Add(new ClusteredSPLinkButton
					{
						ID = "diidRSSFeed",
						CssClass = "ms-calloutLink",
						ImageClass = "ms-blog-linkCommandImage",
						ImageUrl = "/_layouts/15/images/spcommon.png?rev=43",
						ImageWidth = 16,
						ImageHeight = 16,
						OffsetX = 236,
						OffsetY = 66,
						Text = WebPartPageResource.GetString("blog_rss_link"),
						ThemeKey = "spcommon",
						NavigateUrl = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(base.Web.ServerRelativeUrl, SPUtility.GetLayoutsFolder(base.Web)), "listfeed.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(this.ListId))
					});
					if (!this.HideAlertMeLink && SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.CreateAlerts))
					{
						this.links.Add(new ClusteredSPLinkButton
						{
							ID = "diidAlertMe",
							CssClass = "ms-calloutLink",
							ImageClass = "ms-blog-linkCommandImage",
							ImageUrl = "/_layouts/15/images/spcommon.png?rev=43",
							ImageWidth = 16,
							ImageHeight = 16,
							OffsetX = 236,
							OffsetY = 30,
							Text = WebPartPageResource.GetString("blog_alertme_link"),
							ThemeKey = "spcommon",
							NavigateUrl = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(base.Web.ServerRelativeUrl, SPUtility.GetLayoutsFolder(base.Web)), "SubNew.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(this.ListId) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.AbsolutePath))
						});
					}
				}
			}
			catch (DirectoryNotFoundException ex2)
			{
				ex = ex2;
			}
			catch (FileNotFoundException ex3)
			{
				ex = ex3;
			}
			catch (ArgumentException ex4)
			{
				ex = ex4;
			}
			catch (SPException ex5)
			{
				ex = ex5;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(2209757U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogLinksWebPart.Failed to render links for list at {0}. {1}", new object[] { text, ex });
			}
		}

		// Token: 0x0601C285 RID: 115333 RVA: 0x00998674 File Offset: 0x00996874
		protected override void CreateChildControls()
		{
			foreach (SPLinkButton splinkButton in this.links)
			{
				this.Controls.Add(splinkButton);
			}
			base.CreateChildControls();
		}

		// Token: 0x0601C286 RID: 115334 RVA: 0x009986D4 File Offset: 0x009968D4
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			int num = this.links.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				SPLinkButton splinkButton = this.links[i];
				string text = "";
				if (i != 0)
				{
					text += "ms-blog-linkCommandSeparator";
				}
				if (i == num)
				{
					text += " ms-blog-linkCommandBottom";
				}
				writer.AddAttribute("class", text);
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				splinkButton.RenderControl(writer);
				writer.RenderEndTag();
			}
		}

		// Token: 0x0401779E RID: 96158
		private List<SPLinkButton> links;
	}
}
