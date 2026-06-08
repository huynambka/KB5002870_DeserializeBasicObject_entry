using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:quicklinks")]
public class QuickLinksMicroView : PrivacyItemViewer
{
	public QuickLinksMicroView()
		: base(new QuickLinkProvider())
	{
		_ResultListID = "SPS_QLMIC";
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		_TextForNoResults = StringResourceManager.GetString((LocStringId)1971);
		base.OnInit(sender, e);
	}

	protected override void RenderItemImage(PrivacyItem item, HtmlTextWriter writer)
	{
		string value = StringResourceManager.GetString((LocStringId)1968);
		string value2 = PrivacyItemViewer.SafeGetResourceFilePath(ResourceFileContext.SharedImage, "html16.gif");
		if (item is QuickLink quickLink)
		{
			value2 = SearchCommon.GetItemIconUrl(((Control)(object)this).Page.Cache, (DataRow)null, quickLink.ContentClass, quickLink.Url, 16, ref value);
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Src, value2);
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Alt, value);
		writer.RenderBeginTag(HtmlTextWriterTag.Img);
		writer.RenderEndTag();
	}

	protected override void RenderItemLink(PrivacyItem item, HtmlTextWriter writer)
	{
		if (item is SamplePrivacyItem)
		{
			writer.WriteEncodedText(item.Title);
			return;
		}
		QuickLink quickLink = (QuickLink)item;
		writer.AddAttribute(HtmlTextWriterAttribute.Href, quickLink.Url);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb");
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.WriteEncodedText(item.Title);
		writer.RenderEndTag();
	}
}
