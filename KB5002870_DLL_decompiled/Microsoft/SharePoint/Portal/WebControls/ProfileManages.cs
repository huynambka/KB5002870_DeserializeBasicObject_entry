using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:orgchartwebpart")]
public class ProfileManages : WebPartLoc, IDesignTimeHtmlProvider
{
	private ProfilePropertyLoader m_objLoader;

	private UserProfile[] m_objManagers;

	private UserProfile[] m_objDirectReports;

	private UserProfile[] m_objPeers;

	private int m_CompatibilityLevel = 14;

	private int CompatibilityLevel
	{
		get
		{
			return m_CompatibilityLevel;
		}
		set
		{
			m_CompatibilityLevel = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return GetNormalDesignTimeHtml();
	}

	public ProfileManages()
	{
		CssRegistration.Register("Themable/portal.css");
		((WebPart)this).UseDefaultStyles = false;
		((Control)(object)this).Load += LoadControl;
	}

	private void LoadControl(object sender, EventArgs e)
	{
		StopProcessingRequestIfNotNeeded();
		if (string.IsNullOrEmpty(((Part)(object)this).Title))
		{
			((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)1947);
		}
		_ = DesignTimeHtmlProviderHelper.IsRenderingDesignTime;
	}

	private void RenderWebPartHierarchySection(HtmlTextWriter writer)
	{
		if (m_objLoader.Type != ProfileType.User)
		{
			return;
		}
		writer.WriteLine("<table width=\"100%\" id=\"ReportingHierarchy\" cellspacing='0' cellpadding='0' border='0'>");
		UserProfile commonManager = m_objLoader.ProfileLoaded.GetCommonManager();
		if (m_objManagers != null && m_objManagers.Length > 0)
		{
			RenderMultipleRows(writer, m_objManagers, commonManager, "m");
		}
		List<UserProfile> list = new List<UserProfile>();
		if (m_objDirectReports != null)
		{
			UserProfile[] objDirectReports = m_objDirectReports;
			foreach (UserProfile item in objDirectReports)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			string s = StringResourceManager.GetString((LocStringId)1964);
			writer.Write("\n<tr height=3><td></td></tr>\n");
			writer.Write("<TR class=\"ms-orgme\"><TD width=\"100%\" colspan=2>");
			writer.Write("<table width=\"100%\" cellspacing=0 cellpadding=0 ><tr><td height='16px' width='16px' valign='middle' align='center'>");
			writer.Write("<img src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "reportsup.gif")) + "\" alt=\"" + HttpUtility.HtmlEncode(s) + "\">");
			writer.Write("</TD>");
			writer.Write("<td class=\"ms-orgme\" style='padding-left:2px;padding-right:2px;padding-bottom:3px;padding-top:3px;font-weight:bold' class='ms-textSmall ms-subtleLink' align='" + SiteInfo.GetLeftAlignValue() + "'>");
			writer.Write(HttpUtility.HtmlEncode((string)m_objLoader.ProfileLoaded["PreferredName"].Value));
			string text = (string)m_objLoader.ProfileLoaded["Title"].Value;
			if (!string.IsNullOrEmpty(text))
			{
				writer.Write("<span class='ms_metadata'>&nbsp;&nbsp;<nobr>{0}</nobr></span>", HttpUtility.HtmlEncode(text));
			}
			writer.WriteLine("</TD></TR></TABLE></td></tr>");
			RenderSubProfiles(writer, list.ToArray(), bCurrentProfileIncluded: false);
		}
		else
		{
			List<UserProfile> list2 = new List<UserProfile>();
			list2.Add(m_objLoader.ProfileLoaded);
			if (m_objPeers != null)
			{
				UserProfile[] objPeers = m_objPeers;
				foreach (UserProfile item2 in objPeers)
				{
					list2.Add(item2);
				}
			}
			RenderSubProfiles(writer, list2.ToArray(), bCurrentProfileIncluded: true);
		}
		writer.WriteLine("</table>");
	}

	private void RenderWebPartOrgBrowserLink(HtmlTextWriter writer)
	{
		string text = string.Empty;
		SPWeb val = null;
		SPContext current = SPContext.Current;
		if (current != null)
		{
			val = current.Web;
		}
		if (val != null && val.WebTemplate != null && val.WebTemplate.Contains("SPSMSITEHOST"))
		{
			text = "if (typeof(document.currentOrgBrowserLinkClickInstance) == 'undefined')\r\n{\r\n    document.currentOrgBrowserLinkClickInstance = 0;\r\n}\r\nLogRUMExtendedAction('SPImmersiveProfileOrgBrowserLinkClick', document.currentOrgBrowserLinkClickInstance++, null, (new Date()).getTime(), null);";
			text = string.Format(CultureInfo.InvariantCulture, " onclick=\"{0}\"", new object[1] { HttpEncodingUtility.HtmlAttributeEncode(text) });
		}
		string originalString = m_objLoader.LoadedProfile.PublicOrganizationViewUrl.OriginalString;
		if (m_objLoader.Type == ProfileType.User)
		{
			originalString = m_objLoader.ProfileLoaded.PublicOrganizationViewUrl.OriginalString;
		}
		if (CompatibilityLevel < 15)
		{
			string s = StringResourceManager.GetString((LocStringId)1960);
			writer.WriteLine("<table width=\"100%\"><tr><td align='" + SiteInfo.GetLeftAlignValue() + "'>");
			writer.Write("<span style=\"height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;\"><img src=\"/_layouts/15/images/mossfgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-116px !important;position:absolute;\"  /></span>");
			writer.Write(" <a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(originalString) + "\"" + text + ">" + HttpUtility.HtmlEncode(s) + "</a>");
			writer.WriteLine("</td></tr></table>");
		}
		else
		{
			string s2 = StringResourceManager.GetString((LocStringId)1961);
			writer.Write("<div class=\"ms-profile-organizationLink\">");
			writer.Write("<a class=\"ms-commandLink\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(originalString) + "\" id=\"orgBrowserLink_" + ((Control)(object)this).ClientID + "\"" + text + ">" + HttpUtility.HtmlEncode(s2) + "</a>");
			writer.Write("</div>");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		SPSite site = SPContext.Current.Site;
		if (site != null)
		{
			CompatibilityLevel = site.CompatibilityLevel;
		}
		UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(object sender, EventArgs e)
	{
		m_objLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
		IPersonalPage personalPage = ((Control)(object)this).Page as IPersonalPage;
		if (m_objLoader != null && personalPage != null)
		{
			bool flag = (((Control)(object)this).DesignMode || ((WebPart)(object)this).WebPartManager != null) && (((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.DesignDisplayMode || ((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.EditDisplayMode);
			if (!flag && personalPage.ProfilePropertyLoader.IsSelf)
			{
				((WebPart)(object)this).Hidden = true;
				return;
			}
			m_objLoader.ProfileLoaded.LoadOrganizationFromHierarchyCache(delayLoadPeersIfUserHasDirectReports: true);
			m_objManagers = m_objLoader.ProfileLoaded.GetManagersFromCache();
			bool flag2 = m_objManagers != null && m_objManagers.Length > 0;
			m_objDirectReports = m_objLoader.ProfileLoaded.GetDirectReportsFromCache();
			bool flag3 = m_objDirectReports != null && m_objDirectReports.Length > 0;
			if (!flag3)
			{
				m_objPeers = m_objLoader.ProfileLoaded.GetPeersFromCache();
			}
			bool flag4 = m_objPeers != null && m_objPeers.Length > 0;
			if (!flag && !flag2 && !flag3 && !flag4)
			{
				((WebPart)(object)this).Hidden = true;
				return;
			}
		}
		if (CompatibilityLevel >= 15)
		{
			WebPartTitleTranslator.TranslateTitle((WebPart)(object)this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		StopProcessingRequestIfNotNeeded();
		if (((WebPart)(object)this).Hidden)
		{
			return;
		}
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			writer.WriteLine("<table style=\"table-layout:fixed;word-wrap:break-word\" width=\"100%\">");
			if (((Part)(object)this).ChromeType == PartChromeType.None)
			{
				RenderSectionHeader(((Part)(object)this).Title, writer);
			}
			RenderManagerRows(writer, null, (LocStringId)1963, "m");
			writer.WriteLine("</table>");
		}
		else if (UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current) && m_objLoader != null && !m_objLoader.IsError && m_objLoader.LoadedProfile != null)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
			writer.AddAttribute("role", "region");
			writer.AddAttribute("aria-label", HttpEncodingUtility.HtmlAttributeEncode(((Part)(object)this).Title));
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			RenderWebPartHierarchySection(writer);
			RenderWebPartOrgBrowserLink(writer);
			writer.RenderEndTag();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	internal static bool IsAssistant(UserProfile myProfile, UserProfile myReport)
	{
		string text = (string)myProfile["Assistant"].Value;
		string value = (string)myReport["AccountName"].Value;
		if (!string.IsNullOrEmpty(text))
		{
			return text.Equals(value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private void RenderProfileUrl(HtmlTextWriter writer, ProfileBase profile)
	{
		UserProfile userProfile = profile as UserProfile;
		OrganizationProfile organizationProfile = profile as OrganizationProfile;
		if (userProfile != null)
		{
			writer.Write(GetPersonLink((string)userProfile["PreferredName"].Value, (string)userProfile["AccountName"].Value, userProfile.ID, string.Empty));
		}
		else if (organizationProfile != null)
		{
			writer.Write("<a id=\"" + organizationProfile.RecordId + "_2\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(organizationProfile.PublicUrl.ToString()) + "\">" + HttpUtility.HtmlEncode(organizationProfile.DisplayName) + "</a>");
		}
	}

	private void RenderProfileAdditionalData(HtmlTextWriter writer, ProfileBase profile)
	{
		if (profile is UserProfile userProfile)
		{
			string text = (string)userProfile["Title"].Value;
			if (!string.IsNullOrEmpty(text))
			{
				writer.Write("<span class=\"ms_metadata \">&nbsp;&nbsp;<nobr>{0}</nobr></span>", HttpUtility.HtmlEncode(text));
			}
		}
	}

	private void RenderSubProfiles(HtmlTextWriter writer, ProfileBase[] objSubProfiles, bool bCurrentProfileIncluded)
	{
		writer.WriteLine("<tr><td width=\"8px;\">&nbsp;</td><td><table cellSpacing=0 cellPadding=0 width='100%'>");
		checked
		{
			for (int i = 0; i < objSubProfiles.Length; i++)
			{
				ProfileBase profile = objSubProfiles[i];
				writer.Write("<tr height='100%'><td><table height='100%' width='16' cellpadding=0 cellspacing=0 border='0'>");
				writer.Write("<tr height='9'><td valign='top' ");
				writer.Write("style='background-image: url(");
				writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "hierbottom.gif")));
				writer.Write(")'></td></tr>");
				string text = StringResourceManager.GetString((LocStringId)1966);
				writer.Write("<tr height='1px'><td alt='" + text + "' style='background-image: url(");
				if (SiteInfo.IsUICultureRTL)
				{
					writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "hiertoprtl.gif")));
				}
				else
				{
					writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "hiertop.gif")));
				}
				writer.Write(")'/></tr><tr height='9'><td ");
				if (i < objSubProfiles.Length - 1)
				{
					writer.Write("style='background-image: url(");
					writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "hierbottom.gif")));
					writer.Write(")'");
				}
				writer.Write("><IMG SRC='/_layouts/images/blank.gif' width=1 height=1 alt=''></td></tr></table></td>");
				if (bCurrentProfileIncluded && i == 0)
				{
					writer.Write("<td width='100%' class=\"ms-orgme ms-orgname\" align='" + SiteInfo.GetLeftAlignValue() + "'>");
				}
				else
				{
					writer.Write("<td width='100%' class=\"ms-orgname\" align='" + SiteInfo.GetLeftAlignValue() + "'>");
				}
				RenderProfileUrl(writer, profile);
				RenderProfileAdditionalData(writer, profile);
				writer.Write("</td></tr>");
			}
			writer.Write("</table></td></tr>");
		}
	}

	private void RenderSectionHeader(string sectionTitle, HtmlTextWriter writer)
	{
		writer.Write("<tr class='ms-profilehierarchysectionheader'><td height='16px' colspan=2><div class=\"ms-profilehierarchysectionheader\"><nobr>");
		SPHttpUtility.HtmlEncode(sectionTitle, (TextWriter)writer);
		writer.WriteLine("</nobr></div></td></tr>");
	}

	private void RenderManagerRows(HtmlTextWriter writer, Colleague objLink, LocStringId locid, string prefix)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		StringResourceManager.GetString((LocStringId)1963);
		writer.WriteLine("<TR>");
		writer.WriteLine("<TD valign=middle align=center height='16px' width='16px' style=\"font-family:Wingdings 3;font-size:8px\">");
		writer.Write("&#211;");
		writer.WriteLine("</TD>");
		writer.WriteLine("<TD CLASS=\"ms-announcementtitle\" WIDTH=\"100%\" style=\"vertical-align: middle\"><span class=\"ms-profilesection\">");
		writer.WriteLine(HttpUtility.HtmlEncode(StringResourceManager.GetString(locid)));
		writer.WriteLine("</span></TD></TR>");
		if (objLink != null)
		{
			string strAccountName = (string)objLink.Profile["AccountName"].Value;
			string strPreferredName = (string)objLink.Profile["PreferredName"].Value;
			string strEmail = (string)objLink.Profile["WorkEmail"].Value;
			string strSipAddress = (string)objLink.Profile["SPS-SipAddress"].Value;
			Guid iD = objLink.Profile.ID;
			RenderOnePersonRow(writer, prefix, strEmail, strSipAddress, string.Empty, GetPersonLink(strPreferredName, strAccountName, iD, prefix));
		}
		else
		{
			writer.Write("<TR><td width=\"100%\" colspan=2><span>");
			writer.Write(HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1967)));
			writer.WriteLine("</span></TD></TR>");
		}
	}

	private void RenderMultipleRows(HtmlTextWriter writer, UserProfile[] objProfiles, UserProfile objStartProfile, string prefix)
	{
		bool flag = objStartProfile == null;
		for (int i = 0; i < objProfiles.Length; i = checked(i + 1))
		{
			UserProfile userProfile = objProfiles[i];
			if (objStartProfile != null && objStartProfile.ID == userProfile.ID)
			{
				flag = true;
			}
			if (flag)
			{
				Guid iD = userProfile.ID;
				string strAccountName = (string)userProfile["AccountName"].Value;
				string strPreferredName = (string)userProfile["PreferredName"].Value;
				string strTitle = (string)userProfile["Title"].Value;
				string strEmail = (string)userProfile["WorkEmail"].Value;
				string strSipAddress = (string)userProfile["SPS-SipAddress"].Value;
				RenderOnePersonRow(writer, prefix + i.ToString(CultureInfo.InvariantCulture), strEmail, strSipAddress, strTitle, GetPersonLink(strPreferredName, strAccountName, iD, prefix + i.ToString(CultureInfo.InvariantCulture)));
			}
		}
	}

	private void RenderOnePersonRow(HtmlTextWriter writer, string strId, string strEmail, string strSipAddress, string strTitle, string strPersonLink)
	{
		if (strId == null)
		{
			strId = string.Empty;
		}
		if (strEmail == null)
		{
			strEmail = string.Empty;
		}
		writer.Write("<TR><TD width=\"100%\" colspan=2>");
		writer.Write("<table width=\"100%\" cellspacing=0 cellpadding=0><tr><td height='16px' width='16px' valign='middle' align='center'>");
		if (strId.StartsWith("r", StringComparison.OrdinalIgnoreCase))
		{
			writer.Write("<SPAN>");
			AdminUIGlobal.RenderIMPawn(writer, strId, strEmail, strSipAddress, fShowOfflinePawn: true);
			writer.Write("</SPAN>");
		}
		else if (strId.StartsWith("m", StringComparison.OrdinalIgnoreCase))
		{
			string s = StringResourceManager.GetString((LocStringId)1963);
			writer.Write("<img border='0' src='{0}' alt='{1}'/>", ResourceFilePath.SharedImageUrl("reportsup.gif"), HttpUtility.HtmlAttributeEncode(s));
		}
		writer.Write("</td><td align='" + SiteInfo.GetLeftAlignValue() + "'");
		if (strId.StartsWith("r", StringComparison.OrdinalIgnoreCase))
		{
			writer.Write(" style='padding-left: 21px; padding-top: 3px; padding-bottom: 3px' ");
		}
		else
		{
			writer.Write(" style='padding-top: 3px; padding-bottom: 3px'");
		}
		writer.Write(">");
		writer.Write(strPersonLink);
		if (!string.IsNullOrEmpty(strTitle))
		{
			writer.Write("<span>&nbsp;&nbsp;<nobr>{0}</nobr></span>", HttpUtility.HtmlEncode(strTitle));
		}
		writer.Write("</td></tr></table>");
		writer.WriteLine("</TD></TR>");
	}

	private string GetPersonLink(string strPreferredName, string strAccountName, Guid guid, string idPrefix)
	{
		string s = strAccountName;
		if (strPreferredName != null && strPreferredName.Length > 0)
		{
			s = strPreferredName;
		}
		string text = (string.IsNullOrEmpty(strAccountName) ? UserProfileGlobal.GetUserProfileURL("?guid=", guid.ToString()) : UserProfileGlobal.GetUserProfileURL("?accountname=", strAccountName));
		return "<a class=\"ms-link ms-textSmall ms-subtleLink\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(idPrefix + "_l") + "\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(text) + "\"><b>" + HttpUtility.HtmlEncode(s) + "</b></a>";
	}
}
