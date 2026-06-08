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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:BlogLinksWebPart")]
public sealed class BlogLinksWebPart : WebPart
{
	private List<SPLinkButton> links;

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string ListUrl { get; set; }

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public Guid ListId { get; set; }

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool HideAlertMeLink { get; set; }

	protected override void OnInit(EventArgs e)
	{
		Exception ex = null;
		string text = string.Empty;
		links = new List<SPLinkButton>();
		try
		{
			if (ListId == Guid.Empty && !string.IsNullOrEmpty(ListUrl))
			{
				text = SPUrlUtility.CombineUrl(base.Web.Url, SPUtility.GetLocalizedString(ListUrl, "core", base.Web.Language));
				SPList list = base.Web.GetList(text);
				if (list != null)
				{
					ListId = list.ID;
					if (base.WebPartManager.Scope != PersonalizationScope.User)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							base.WebPartManager.SaveChanges(base.StorageKey);
						});
					}
				}
			}
			if (ListId != Guid.Empty)
			{
				links.Add(new ClusteredSPLinkButton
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
					NavigateUrl = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(base.Web.ServerRelativeUrl, SPUtility.GetLayoutsFolder(base.Web)), "listfeed.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(ListId))
				});
				if (!HideAlertMeLink && SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.CreateAlerts))
				{
					links.Add(new ClusteredSPLinkButton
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
						NavigateUrl = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(base.Web.ServerRelativeUrl, SPUtility.GetLayoutsFolder(base.Web)), "SubNew.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(ListId) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.AbsolutePath))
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
			ULS.SendTraceTag(2209757u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogLinksWebPart.Failed to render links for list at {0}. {1}", text, ex);
		}
	}

	protected override void CreateChildControls()
	{
		foreach (SPLinkButton link in links)
		{
			Controls.Add(link);
		}
		base.CreateChildControls();
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		int num = links.Count - 1;
		for (int i = 0; i <= num; i++)
		{
			SPLinkButton sPLinkButton = links[i];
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
			sPLinkButton.RenderControl(writer);
			writer.RenderEndTag();
		}
	}
}
