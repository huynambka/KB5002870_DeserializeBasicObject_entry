using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E87 RID: 11911
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class PageTabsWebPart : Microsoft.SharePoint.WebPartPages.WebPart, IDesignTimeHtmlProvider
	{
		// Token: 0x0601CCFB RID: 118011 RVA: 0x009D5BB2 File Offset: 0x009D3DB2
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public PageTabsWebPart()
		{
			this.ChromeType = (SPMeeting.IsMeetingWorkspaceWeb(base.Web) ? PartChromeType.None : PartChromeType.Default);
			this.Title = WebPartPageResource.GetString("MeetingTabs");
		}

		// Token: 0x0601CCFC RID: 118012 RVA: 0x009D5BE4 File Offset: 0x009D3DE4
		private void RenderV4Tabs(HtmlTextWriter output, SPListItemCollection spListItems)
		{
			bool flag = false;
			string openToolPaneQuery = MtgUtility.GetOpenToolPaneQuery(this.Page);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-quickLaunch", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "s4-ql s4-mws-ql", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "menu vertical menu-vertical", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "root static", false);
			output.RenderBeginTag(HtmlTextWriterTag.Ul);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "static", false);
			output.RenderBeginTag(HtmlTextWriterTag.Li);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "static menu-item", false);
			output.AddAttribute(HtmlTextWriterAttribute.Href, SPUtility.GetServerRelativeUrlFromPrefixedUrl("~site/" + SPUtility.GetLayoutsFolder(spListItems.List.ParentWeb) + "/viewlsts.aspx"));
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "additional-background", false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "menu-item-text", false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.WriteEncodedText(WebPartPageResource.GetString("MtgPages"));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "static", false);
			output.RenderBeginTag(HtmlTextWriterTag.Ul);
			for (int i = 0; i < spListItems.Count; i++)
			{
				string text = spListItems[i].GetValue("FileRef").ToString();
				string leafName = MtgUtility.GetLeafName(spListItems[i]);
				if (this.Page != null && !base.DesignMode)
				{
					string serverRelativeUrlFromUrl = base.Web.GetServerRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(this.Page.Request, base.Web.Request).ToString(), false, false);
					flag = SPUtility.StsCompareStrings(serverRelativeUrlFromUrl, text);
				}
				if (flag)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Class, "static selected", false);
				}
				else
				{
					output.AddAttribute(HtmlTextWriterAttribute.Class, "static", false);
				}
				output.RenderBeginTag(HtmlTextWriterTag.Li);
				if (flag)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Class, "static selected menu-item", false);
				}
				else
				{
					output.AddAttribute(HtmlTextWriterAttribute.Class, "static menu-item", false);
				}
				output.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(text + openToolPaneQuery, true)), false);
				output.RenderBeginTag(HtmlTextWriterTag.A);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "additional-background", false);
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "menu-item-text", false);
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				output.Write(leafName);
				output.RenderEndTag();
				if (flag)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-hidden", false);
					output.RenderBeginTag(HtmlTextWriterTag.Span);
					output.Write(WebPartPageResource.GetString("CurrentlySelected"));
					output.RenderEndTag();
				}
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0601CCFD RID: 118013 RVA: 0x009D5EAC File Offset: 0x009D40AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			SPWeb web = base.Web;
			if (!SPMeeting.IsMeetingWorkspaceWeb(web))
			{
				output.Write(SPHttpUtility.NoEncode(MtgUtility.NonMWSWPHtml));
				this.ChromeType = PartChromeType.Default;
				return;
			}
			SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(web);
			if (homepageLib == null)
			{
				return;
			}
			string text = MtgUtility.GetServerRelativeUrl(web).Substring(1) + homepageLib.RootFolder.Url;
			string text2 = base.Web.MeetingInformation.MakeInstanceFolder(text);
			SPFolder rootFolder = homepageLib.RootFolder;
			SPListItemCollection allPages = MtgUtility.GetAllPages(homepageLib, rootFolder, text, text2);
			if (allPages.Count > 0)
			{
				this.RenderV4Tabs(output, allPages);
			}
		}

		// Token: 0x0601CCFE RID: 118014 RVA: 0x009D5F41 File Offset: 0x009D4141
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return base.RenderWebPartForDesign();
		}
	}
}
