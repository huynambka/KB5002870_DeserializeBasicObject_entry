using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:contactlinkspublic")]
public class ContactLinksPublicView : PrivacyItemViewer
{
	public ContactLinksPublicView()
		: base(new ContactLinkProvider())
	{
		_ResultListID = "SPS_CLPUBMIC";
	}

	protected override void RenderItemImage(PrivacyItem item, HtmlTextWriter writer)
	{
		string strEmail = null;
		string sipAddress = null;
		if (item is Colleague colleague)
		{
			strEmail = (string)colleague.Profile["WorkEmail"].Value;
			sipAddress = (string)colleague.Profile["SPS-SipAddress"].Value;
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		AdminUIGlobal.RenderIMPawn(writer, ((Control)(object)this).ID + item.ID, strEmail, sipAddress, fShowOfflinePawn: true);
		writer.RenderEndTag();
	}

	protected override void RenderItemLink(PrivacyItem item, HtmlTextWriter writer)
	{
		if (item is SamplePrivacyItem)
		{
			writer.WriteEncodedText(item.Title);
			return;
		}
		Colleague colleague = (Colleague)item;
		string userProfileURL = UserProfileGlobal.GetUserProfileURL("?accountname=", (string)colleague.Profile["AccountName"].Value);
		writer.AddAttribute(HtmlTextWriterAttribute.Href, userProfileURL);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb");
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.WriteEncodedText(item.Title);
		writer.RenderEndTag();
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		_TextForNoResults = StringResourceManager.GetString((LocStringId)1972);
		base.OnInit(sender, e);
	}
}
