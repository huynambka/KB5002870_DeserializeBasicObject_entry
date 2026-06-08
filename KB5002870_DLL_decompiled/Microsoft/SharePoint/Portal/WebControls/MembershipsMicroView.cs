using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:memberships")]
public class MembershipsMicroView : PrivacyItemViewer
{
	private Dictionary<long, object> highlightedMemberships;

	public MembershipsMicroView()
		: base(new MembershipLinkProvider())
	{
		_ResultListID = "SPS_MEMMIC";
	}

	protected override bool IsHighlighted(PrivacyItem item)
	{
		if (item is SamplePrivacyItem)
		{
			return false;
		}
		long id = ((Membership)item).MembershipGroup.Id;
		if (highlightedMemberships != null && highlightedMemberships.ContainsKey(id))
		{
			return true;
		}
		return false;
	}

	protected override void RenderItemLink(PrivacyItem item, HtmlTextWriter writer)
	{
		if (item is SamplePrivacyItem)
		{
			writer.WriteEncodedText(item.Title);
			return;
		}
		Membership membership = (Membership)item;
		string value = "mailto:" + membership.MembershipGroup.MailNickName;
		if (membership.MembershipGroup.Source == MembershipSource.SharePointSite)
		{
			value = membership.MembershipGroup.Url;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb");
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.WriteEncodedText(item.Title);
		writer.RenderEndTag();
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		CssRegistration.Register("Themable/portal.css");
		base.OnInit(sender, e);
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
		if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Highlight") != null && profilePropertyLoader != null && !profilePropertyLoader.IsError)
		{
			highlightedMemberships = profilePropertyLoader.HighlightedMemberships;
		}
		_TextForNoResults = StringResourceManager.GetString((LocStringId)4550);
		if (profilePropertyLoader != null && profilePropertyLoader.DisplayMemberships.Count > 0)
		{
			_TextForNoResults = StringResourceManager.GetString((LocStringId)4551);
		}
	}

	protected override void RenderItemImage(PrivacyItem item, HtmlTextWriter writer)
	{
		string strDescription = string.Empty;
		string text = null;
		if (item is SamplePrivacyItem)
		{
			text = MembershipLinkProvider.GetIconUrlFromSource(PrivacyPolicyIdConstants.MembershipsFromDistributionLists, out strDescription);
		}
		else
		{
			MemberGroup membershipGroup = ((Membership)item).MembershipGroup;
			text = MembershipLinkProvider.GetIconUrlFromSource(membershipGroup.SourceInternal, out strDescription);
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Alt, strDescription);
		writer.AddAttribute(HtmlTextWriterAttribute.Title, strDescription);
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Src, text);
		writer.RenderBeginTag(HtmlTextWriterTag.Img);
		writer.RenderEndTag();
	}
}
