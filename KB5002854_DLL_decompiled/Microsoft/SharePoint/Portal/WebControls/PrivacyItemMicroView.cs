using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:quicklinks")]
public abstract class PrivacyItemMicroView : PrivacyItemView
{
	public PrivacyItemMicroView(LinkProvider linkProvider)
		: base(linkProvider)
	{
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		((DataResultBase)this).ColumnWidths = "100%;";
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportActionsMenu = false;
		((DataResultBase)this).ColumnURIs = "Title";
		((DataResultBase)this).ColumnNumberForEachItem = 1;
		((DataResultBase)this).GroupByList = StringResourceManager.GetString((LocStringId)4333) + " , Group";
		((DataResultBase)this).MaxMatchingItemsNumber = 0;
		((DataResultBase)this).MaxGroupPreviewNum = 10;
		((DataResultBase)this).EnableSmartGrouping = false;
		((DataResultBase)this).IncludeManagementControls = false;
		((DataResultBase)this).RenderRowSeparatorAfterTheGroupTitle = false;
		((DataResultBase)this).SupportRowSeparator = false;
		((WebPart)this).UseDefaultStyles = false;
		((DataResultBase)this).SupportPaging = false;
		((DataResultBase)this).FixLayout = true;
		((DataResultBase)this).SpacingStyleSheetID = 41;
		((QueryResultBase)this).OnInit(sender, e);
	}

	internal override string GenerateHtmlResultFooter()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)(object)this).Page is IPersonalPage personalPage && personalPage.Profile.IsSelf)
		{
			SPServiceContext current = SPServiceContext.Current;
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(current);
			string mySitePortalUrl = proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, current);
			bool flag = m_nTotalMatches != 0;
			bool flag2 = mySitePortalUrl != null && m_LinkProvider.ShowNewLink;
			StringBuilder stringBuilder = ((DataResultBase)this).AcquireStringBuilder(512);
			if (flag || flag2)
			{
				stringBuilder.Append("<TR><TD colspan=\"3\" class=\"ms-partline\"  style=\"height: 1px;\"><img src=\"" + ((DataResultBase)this).SafeGetResourceFileUrl(ResourceFileContext.SharedImage, "blank.gif") + "\" alt=\"\" width=\"1\" height=\"1\"></TD></TR>");
				if (flag2)
				{
					stringBuilder.Append("<TR><TD></td>");
					stringBuilder.Append("<td colspan=2 nowrap class='ms-addnew' style='white-space: nowrap'><nobr><img src='/_layouts/images/rect.gif' alt=''>&nbsp;");
					string text = ((DataResultBase)this).GenerateHtmlElementID("_addNewQuickLink");
					stringBuilder.Append("<A class='ms-addnew' id =\"" + text + "\" href=");
					string text2 = PersonalSpaceGlobal.EnsureTrailingSlash(mySitePortalUrl) + "_layouts/QuickLinks.aspx";
					stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(text2));
					stringBuilder.Append("?");
					stringBuilder.Append("Mode");
					stringBuilder.Append("=");
					stringBuilder.Append(m_LinkProvider.LinkMode);
					stringBuilder.Append(">");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(m_LinkProvider.CreateNewLocId)));
					stringBuilder.Append("</A>");
					stringBuilder.Append("</nobr></TD></TR>");
				}
				if (flag)
				{
					stringBuilder.Append("<TR><TD></td>");
					stringBuilder.Append("<td colspan=2 nowrap class='ms-addnew' style='white-space: nowrap'><nobr><img src='/_layouts/images/rect.gif' alt=''>&nbsp;");
					string text3 = ((DataResultBase)this).GenerateHtmlElementID("_showMoreQuickLink");
					stringBuilder.Append("<A class='ms-addnew' id=\"" + text3 + "\" href=\"");
					stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(m_LinkProvider.GetDetailLink()));
					stringBuilder.Append("\">");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(m_LinkProvider.AdminPageLocId)));
					stringBuilder.Append("</A>");
					stringBuilder.Append("</nobr></TD></TR>");
				}
			}
			string result = stringBuilder.ToString();
			((DataResultBase)this).ReleaseStringBuilder(stringBuilder);
			return result;
		}
		return ((DataResultBase)this).GenerateHtmlResultFooter();
	}
}
