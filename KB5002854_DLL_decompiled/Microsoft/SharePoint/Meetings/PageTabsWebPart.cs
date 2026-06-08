using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PageTabsWebPart : Microsoft.SharePoint.WebPartPages.WebPart, IDesignTimeHtmlProvider
{
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public PageTabsWebPart()
	{
		ChromeType = (SPMeeting.IsMeetingWorkspaceWeb(base.Web) ? PartChromeType.None : PartChromeType.Default);
		Title = WebPartPageResource.GetString("MeetingTabs");
	}

	private void RenderV4Tabs(HtmlTextWriter output, SPListItemCollection spListItems)
	{
		bool flag = false;
		string text = null;
		string text2 = null;
		string openToolPaneQuery = MtgUtility.GetOpenToolPaneQuery(Page);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-quickLaunch", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "s4-ql s4-mws-ql", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "menu vertical menu-vertical", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "root static", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Ul);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "static", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Li);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "static menu-item", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Href, SPUtility.GetServerRelativeUrlFromPrefixedUrl("~site/" + SPUtility.GetLayoutsFolder(spListItems.List.ParentWeb) + "/viewlsts.aspx"));
		output.RenderBeginTag(HtmlTextWriterTag.A);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "additional-background", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Span);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "menu-item-text", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Span);
		output.WriteEncodedText(WebPartPageResource.GetString("MtgPages"));
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "static", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Ul);
		for (int i = 0; i < spListItems.Count; i++)
		{
			text = spListItems[i].GetValue("FileRef").ToString();
			text2 = MtgUtility.GetLeafName(spListItems[i]);
			if (Page != null && !base.DesignMode)
			{
				string serverRelativeUrlFromUrl = base.Web.GetServerRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(Page.Request, base.Web.Request).ToString(), includeQueryString: false, canonicalizeUrl: false);
				flag = SPUtility.StsCompareStrings(serverRelativeUrlFromUrl, text);
			}
			if (flag)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "static selected", fEncode: false);
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "static", fEncode: false);
			}
			output.RenderBeginTag(HtmlTextWriterTag.Li);
			if (flag)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "static selected menu-item", fEncode: false);
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "static menu-item", fEncode: false);
			}
			output.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(text + openToolPaneQuery, allowHashParameter: true)), fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "additional-background", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "menu-item-text", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.Write(text2);
			output.RenderEndTag();
			if (flag)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-hidden", fEncode: false);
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		SPWeb web = base.Web;
		if (!SPMeeting.IsMeetingWorkspaceWeb(web))
		{
			output.Write(SPHttpUtility.NoEncode(MtgUtility.NonMWSWPHtml));
			ChromeType = PartChromeType.Default;
			return;
		}
		SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(web);
		if (homepageLib != null)
		{
			string text = MtgUtility.GetServerRelativeUrl(web).Substring(1) + homepageLib.RootFolder.Url;
			string strSubFolder = base.Web.MeetingInformation.MakeInstanceFolder(text);
			SPFolder rootFolder = homepageLib.RootFolder;
			SPListItemCollection allPages = MtgUtility.GetAllPages(homepageLib, rootFolder, text, strSubFolder);
			if (allPages.Count > 0)
			{
				RenderV4Tabs(output, allPages);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return RenderWebPartForDesign();
	}
}
