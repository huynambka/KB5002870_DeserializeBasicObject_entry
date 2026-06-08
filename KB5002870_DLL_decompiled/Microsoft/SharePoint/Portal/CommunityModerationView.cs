using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Xml;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CommunityModerationView : LayoutsPageBase
{
	protected ReportedContentControl ReportedContent;

	protected ReportedCommentsControl ReportedComments;

	protected HtmlGenericControl AbuseReportsCount;

	private SPWeb m_web;

	private SPList m_list;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		CssRegistration.Register(CommunitiesConstants.CommunitiesCssFile);
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "ID", (SPRequestParameterSource)2, 0);
		if (num.HasValue)
		{
			m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
			m_list = m_web.Lists.GetList(SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List", (SPRequestParameterSource)2, 0).Value, true);
			SPListItem itemById = m_list.GetItemById(num.Value);
			ReportedComments.DiscussionItem = itemById;
			ReportedContent.DiscussionItem = itemById;
			AbuseReportsCount.InnerHtml = itemById[CommunitiesConstants.AbuseReports_Count_FieldId].ToString();
		}
	}

	private static string InitializeTabXML()
	{
		checked
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,Language", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			string text = "/_layouts/15/$Resources:core,Language;/images/formatmap32x32.png?rev=43".Replace("$Resources:core,Language;", localizedString);
			string text2 = "/_layouts/15/$Resources:core,Language;/images/formatmap32x32.png?rev=43".Replace("$Resources:core,Language;", localizedString);
			string text3 = "/_layouts/15/$Resources:core,Language;/images/formatmap32x32.png?rev=43".Replace("$Resources:core,Language;", localizedString);
			return "\r\n          <Tab Id=\"Ribbon.CommunityModerationViewTab\" \r\n               Title=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationTabTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n               Description=\"\" \r\n               Sequence=\"50\">\r\n            <Scaling Id=\"Ribbon.CommunityModerationViewTab.Scaling\">\r\n              <MaxSize Id=\"Ribbon.CommunityModerationViewTab.ModerationTools.MaxSize\" \r\n                       GroupId=\"Ribbon.CommunityModerationViewTab.ModerationTools\"  \r\n                       Size=\"LargeLarge\"/>\r\n              <Scale Id=\"Ribbon.CommunityModerationViewTab.ModerationTools.Scaling.Medium\"                     \r\n                     GroupId=\"Ribbon.CommunityModerationViewTab.ModerationTools\"                     \r\n                     Size=\"MediumMedium\" />\r\n            </Scaling>\r\n            <Groups Id=\"Ribbon.CommunityModerationViewTab.Groups\">\r\n              <Group  Id=\"Ribbon.CommunityModerationViewTab.ModerationTools\"                \r\n                      Description=\"\"               \r\n                      Title=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationToolsGroupTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"                \r\n                      Sequence=\"52\"                \r\n                      Template=\"Ribbon.Templates.ModerationGroupTemplate\">\r\n                <Controls Id=\"Ribbon.CommunityModerationViewTab.ModerationTools.Controls\">\r\n                  <Button Id=\"Ribbon.CommunityModerationViewTab.ModerationTools.ModerationEditItem\"                    \r\n                          Sequence=\"20\"\r\n                          Command=\"ModerationViewTabEditItem\"\r\n                          LabelText=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationEditItem;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n                          Image32by32=\"" + text + "\"\r\n                          Image32by32Top=\"-375\"\r\n                          Image32by32Left=\"-511\"\r\n                          ToolTipTitle=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationEditItem_TooltipTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n                          ToolTipDescription=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationEditItem_TooltipDesc;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n                          Description=\"\"                    \r\n                          TemplateAlias=\"o1\"/>\r\n                  <Button Id=\"Ribbon.CommunityModerationViewTab.ModerationTools.ModerationDeleteItem\"                    \r\n                          Sequence=\"30\"\r\n                          Command=\"ModerationViewTabDeleteItem\"\r\n                          LabelText=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationDeleteItem;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n                          Image32by32=\"" + text2 + "\"\r\n                          Image32by32Top=\"-341\"\r\n                          Image32by32Left=\"-511\"\r\n                          ToolTipTitle=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationDeleteItem_TooltipTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n                          ToolTipDescription=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationDeleteItem_TooltipDesc;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n                          Description=\"\"                    \r\n                          TemplateAlias=\"o1\"/>\r\n                  <Button Id=\"Ribbon.CommunityModerationViewTab.ModerationTools.ModerationApproveItem\"                    \r\n                          Sequence=\"40\"\r\n                          Command=\"ModerationViewTabApproveItem\"\r\n                          LabelText=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationApproveItem;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n                          Image32by32=\"" + text3 + "\"\r\n                          Image32by32Top=\"-103\"\r\n                          Image32by32Left=\"-545\"\r\n                          ToolTipTitle=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationApproveItem_TooltipTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n                          ToolTipDescription=\"" + SPUtility.GetLocalizedString("$Resources:spscore,ModerationApproveItem_TooltipDesc;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "\"\r\n                          Description=\"\"                    \r\n                          TemplateAlias=\"o1\"/> \r\n                </Controls>\r\n              </Group>\r\n            </Groups>\r\n          </Tab>\r\n";
		}
	}

	private static string InitializeTabTemplateXML()
	{
		return "\r\n          <GroupTemplate Id=\"Ribbon.Templates.ModerationGroupTemplate\">\r\n            <Layout Title=\"LargeLarge\">\r\n              <OverflowSection Type=\"OneRow\" TemplateAlias=\"o1\" DisplayMode=\"Large\"/>\r\n              <OverflowSection Type=\"OneRow\" TemplateAlias=\"o2\" DisplayMode=\"Large\"/>\r\n            </Layout>\r\n            <Layout Title=\"MediumMedium\">\r\n              <OverflowSection Type=\"ThreeRow\" TemplateAlias=\"o1\" DisplayMode=\"Medium\"/>\r\n              <OverflowSection Type=\"ThreeRow\" TemplateAlias=\"o2\" DisplayMode=\"Medium\"/>\r\n            </Layout>\r\n          </GroupTemplate>";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		AddRibbonTab();
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "sp.ui.communitymoderation.js", false);
		string text = "\r\n                            function communityModerationViewRibbonInit()\r\n                            {\r\n                                SP.SOD.executeFunc('sp.ui.communitymoderation.js', 'SP.UI.CommunityModeration.CommunityModerationViewPageComponent.initialize', function () \r\n                                {\r\n                                    SP.UI.CommunityModeration.CommunityModerationViewPageComponent.initialize();\r\n                                });\r\n                            }\r\n                            SP.SOD.executeOrDelayUntilScriptLoaded(communityModerationViewRibbonInit, \"sp.ribbon.js\");";
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "CommunityModerationViewPageComponentStartupScript", text);
	}

	private void AddRibbonTab()
	{
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(InitializeTabXML())))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Parse;
			xmlDocument.Load(xmlTextReader);
			((Ribbon)(object)current).RegisterDataExtension(xmlDocument.FirstChild, "Ribbon.Tabs._children");
		}
		using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(InitializeTabTemplateXML())))
		{
			xmlTextReader2.DtdProcessing = DtdProcessing.Parse;
			xmlDocument.Load(xmlTextReader2);
			((Ribbon)(object)current).RegisterDataExtension(xmlDocument.FirstChild, "Ribbon.Templates._children");
		}
		((Ribbon)(object)current).Minimized = false;
		((Ribbon)(object)current).CommandUIVisible = true;
		if (!((Ribbon)(object)current).IsTabAvailable("Ribbon.CommunityModerationViewTab"))
		{
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.CommunityModerationViewTab");
		}
		((Ribbon)(object)current).InitialTabId = "Ribbon.CommunityModerationViewTab";
	}
}
