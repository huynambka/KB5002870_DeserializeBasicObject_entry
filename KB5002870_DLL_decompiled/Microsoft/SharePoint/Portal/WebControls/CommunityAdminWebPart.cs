using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CommunityAdminWebPart : WebPart
{
	private bool m_hideWebPart;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public CommunityAdminWebPart()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
		m_hideWebPart = true;
		try
		{
			m_hideWebPart = !CommunityUtils.HasModeratorRights();
		}
		catch (ArgumentException)
		{
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		CssRegistration.Register(CommunitiesConstants.CommunitiesCssFile);
		CommunityUtils.SetWebPartVisibility(m_hideWebPart, (WebPart)(object)this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (m_hideWebPart)
		{
			return;
		}
		SPWeb web = SPContext.Current.Web;
		if (!CommunityUtils.IsCommunitySiteFeatureActivated(web))
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.WriteEncodedText(StringResourceManager.GetString((LocStringId)8147));
			writer.RenderEndTag();
			return;
		}
		writer.AddAttribute("class", CommunitiesConstants.AdminLinksContainerDivClass);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute("class", "ms-webpart-titleText");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.WriteEncodedText(StringResourceManager.GetString((LocStringId)8169));
		writer.RenderEndTag();
		string[] array = new string[7]
		{
			StringResourceManager.GetString((LocStringId)8170),
			StringResourceManager.GetString((LocStringId)8171),
			StringResourceManager.GetString((LocStringId)8173),
			StringResourceManager.GetString((LocStringId)8172),
			StringResourceManager.GetString((LocStringId)8174),
			StringResourceManager.GetString((LocStringId)8176),
			StringResourceManager.GetString((LocStringId)8175)
		};
		string[] array2 = new string[7] { "ManageDiscussions", "ManageCategories", "ManageBadges", "ManageMembers", "ReputationSettings", "ManageReportedContent", "CommunitySettings" };
		string text = web.ServerRelativeUrl;
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		checked
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", (uint)web.UICulture.LCID);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,communityDiscussions_Folder;", "core", (uint)web.UICulture.LCID);
			string localizedString3 = SPUtility.GetLocalizedString("$Resources:spscore,badges_Folder;", "spscore", (uint)web.UICulture.LCID);
			string localizedString4 = SPUtility.GetLocalizedString("$Resources:spscore,members_Folder;", "core", (uint)web.UICulture.LCID);
			string localizedString5 = SPUtility.GetLocalizedString("$Resources:spscore,categories_Folder;", "core", (uint)web.UICulture.LCID);
			string[] array3 = new string[7]
			{
				string.Format(CultureInfo.CurrentCulture, "{0}{1}/{2}/Management.aspx", new object[3] { text, localizedString, localizedString2 }),
				string.Format(CultureInfo.CurrentCulture, "{0}{1}/{2}/AdminView.aspx", new object[3] { text, localizedString, localizedString5 }),
				string.Format(CultureInfo.CurrentCulture, "{0}{1}/{2}/AllItems.aspx", new object[3] { text, localizedString, localizedString3 }),
				string.Format(CultureInfo.CurrentCulture, "{0}{1}/{2}/AdminView.aspx", new object[3] { text, localizedString, localizedString4 }),
				CommunityUtils.GetLayoutsPageUrl(web, CommunitiesConstants.CommunityReputationSettingsPage) + "?Source=" + SPHttpUtility.UrlKeyValueEncode(((Control)(object)this).Page.Request.RawUrl),
				CommunityUtils.GetMonitorReportedContentUrl(web),
				CommunityUtils.GetLayoutsPageUrl(web, CommunitiesConstants.CommunitySettingsPage) + "?Source=" + SPHttpUtility.UrlKeyValueEncode(((Control)(object)this).Page.Request.RawUrl)
			};
			if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				writer.AddAttribute("dir", "rtl", fEndode: false);
			}
			writer.AddAttribute("class", "ms-comm-adminLinksList");
			writer.RenderBeginTag(HtmlTextWriterTag.Ul);
			for (int i = 0; i < array.Length; i++)
			{
				switch (array2[i])
				{
				case "CommunitySettings":
					if (!((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)1073741824))
					{
						continue;
					}
					break;
				case "ManageReportedContent":
					if (!CommunityUtils.IsReportAbuseEnabled(web))
					{
						continue;
					}
					break;
				case "ReputationSettings":
					if (!((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)1073741824))
					{
						continue;
					}
					break;
				}
				AddLink(writer, array2[i], array3[i], array[i]);
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	private void AddLink(HtmlTextWriter writer, string linkIdSuffix, string linkHref, string linkText)
	{
		writer.WriteLine();
		writer.AddAttribute("class", "ms-comm-adminLinksListItem");
		writer.RenderBeginTag(HtmlTextWriterTag.Li);
		writer.WriteLine();
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			writer.AddAttribute("style", "margin:0px 8px 0px 0px;");
		}
		writer.AddAttribute("id", ((Control)(object)this).ClientID + linkIdSuffix);
		writer.AddAttribute("class", "ms-link");
		writer.AddAttribute("href", SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(linkHref, true, true)), fEndode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.WriteEncodedText(linkText);
		writer.RenderEndTag();
		writer.RenderEndTag();
	}
}
