using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MyMembershipWebPart : WebPart, IPostBackEventHandler
{
	private const string strLeaveSuccessNotificationJSKey = "__LeaveSuccessNotificationJS_";

	private bool m_hideWebPart;

	private SPListItem m_memberItem;

	private SPList m_membersList;

	private HtmlGenericControl m_leaveContainer;

	private SPWeb m_web;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
		m_hideWebPart = true;
		try
		{
			m_web = SPContext.Current.Web;
			if (CommunityUtils.IsCommunitySiteFeatureActivated(m_web))
			{
				EventChangeRecord record = new EventChangeRecord(m_web);
				SPListItem membersListItemForUser = CommunityUtils.GetMembersListItemForUser(record, m_web.CurrentUser);
				if (membersListItemForUser != null && CommunityUtils.IsMemberActive(membersListItemForUser))
				{
					m_memberItem = membersListItemForUser;
					m_membersList = membersListItemForUser.ParentList;
					m_hideWebPart = false;
				}
			}
		}
		catch (ArgumentException)
		{
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		CssRegistration.Register(CommunitiesConstants.CommunitiesCssFile);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		CommunityUtils.SetWebPartVisibility(m_hideWebPart, (WebPart)(object)this);
		if (m_hideWebPart || !CommunityUtils.IsCommunitySiteFeatureActivated(m_web))
		{
			return;
		}
		((Control)(object)this).Controls.Clear();
		if (m_memberItem != null && m_membersList != null)
		{
			SPView viewByBaseViewID = CommunityUtils.GetViewByBaseViewID(m_membersList, "5");
			XsltListViewWebPart val = (XsltListViewWebPart)SPWebPartManager.CreateWebPartFromList(m_membersList);
			((Control)(object)val).ID = "idMyMembershipWebPart";
			((DataFormWebPart)val).XmlDefinition = viewByBaseViewID.HtmlSchemaXml;
			((BaseXsltListWebPart)val).ViewGuid = viewByBaseViewID.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			((DataFormWebPart)val).ListDisplayName = m_membersList.Title;
			((DataFormWebPart)val).ListUrl = SPUrlUtility.CombineUrl(m_membersList.ParentWeb.ServerRelativeUrl, m_membersList.RootFolder.Url);
			((Part)(object)val).ChromeType = PartChromeType.None;
			if (m_web.CurrentUser != null)
			{
				((DataFormWebPart)val).ParameterValues.Set("UserID", ((SPMember)m_web.CurrentUser).ID.ToString(CultureInfo.InvariantCulture));
			}
			val.DisableColumnFiltering = true;
			val.DisableViewSelectorMenu = true;
			val.InplaceSearchEnabled = false;
			((Control)(object)this).Controls.Add((Control)(object)val);
			string text = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)8141), new object[1] { m_web.Title });
			text = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
			string text2 = "if (!confirm('" + text + "')) return false; __doPostBack('" + ((Control)(object)this).UniqueID + "','LeaveCommand')";
			m_leaveContainer = new HtmlGenericControl("div");
			m_leaveContainer.ID = "LeaveContainer";
			m_leaveContainer.Attributes["class"] = "ms-metadata ms-comm-joinButtonContainer";
			string text3 = "<a id=\"LeaveButton\" class=\"ms-secondaryCommandLink\"\r\n                                        onclick=\"" + text2 + "\">";
			m_leaveContainer.InnerHtml = string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)8139), new object[2] { text3, "</a>" });
			((Control)(object)this).Controls.Add(m_leaveContainer);
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (!CommunityUtils.IsCommunitySiteFeatureActivated(m_web))
		{
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteEncodedText(StringResourceManager.GetString((LocStringId)8147));
			output.RenderEndTag();
			return;
		}
		RenderCustomizedValues(output);
		output.AddAttribute("class", "ms-webpart-titleText");
		output.RenderBeginTag("div");
		output.WriteEncodedText(SPUtility.GetLocalizedString("$Resources:spscore,MyMembership_WebPart_Title", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)));
		output.RenderEndTag();
		((WebPart)this).RenderWebPart(output);
	}

	private static string _GenerateLeaveSuccessNotificationJS()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = StringResourceManager.GetString((LocStringId)8140);
		stringBuilder.Append("\r\n                    function ShowCommunityNotification()\r\n                    {\r\n                        SP.UI.Notify.addNotification('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(text)) + "', false);\r\n                    }\r\n                    function CommunityDelayUntilCoreLoaded()\r\n                    {\r\n                        ExecuteOrDelayUntilScriptLoaded(ShowCommunityNotification, \"core.js\");\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('CommunityDelayUntilCoreLoaded');\r\n            ");
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "LeaveCommand")
		{
			OnLeaveButtonClicked();
		}
	}

	private void OnLeaveButtonClicked()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		CommunityUtils.MarkUserAsInactiveInMembersList(m_web, m_web.CurrentUser);
		CommunityUtils.SetWebPartVisibility(hideWebPart: true, (WebPart)(object)this);
		SPPageContentManager.RegisterClientScriptBlock((Control)(object)this, ((object)this).GetType(), "__LeaveSuccessNotificationJS_", _GenerateLeaveSuccessNotificationJS());
	}

	private void RenderCustomizedValues(HtmlTextWriter output)
	{
		checked
		{
			if (SPContext.Current != null && SPContext.Current.Web != null && m_membersList != null)
			{
				Hashtable properties = m_membersList.RootFolder.Properties;
				bool result = true;
				bool result2 = true;
				int level = CommunitiesConstants.PeopleReputation_Level1;
				int level2 = CommunitiesConstants.PeopleReputation_Level2;
				int level3 = CommunitiesConstants.PeopleReputation_Level3;
				int level4 = CommunitiesConstants.PeopleReputation_Level4;
				int level5 = CommunitiesConstants.PeopleReputation_Level5;
				string text = SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level1Text", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text2 = SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level2Text", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text3 = SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level3Text", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text4 = SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level4Text", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text5 = SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level5Text", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				if (properties.ContainsKey(CommunitiesConstants.displayAchievementAsImage) && !bool.TryParse(properties[CommunitiesConstants.displayAchievementAsImage].ToString(), out result))
				{
					ULS.SendTraceTag(2195910u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Missing or invalid custom property: {0}", CommunitiesConstants.displayAchievementAsImage);
				}
				if (properties.ContainsKey(CommunitiesConstants.achievementPointsEnabled) && !bool.TryParse(properties[CommunitiesConstants.achievementPointsEnabled].ToString(), out result2))
				{
					ULS.SendTraceTag(2404508u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Missing or invalid custom property: {0}", CommunitiesConstants.achievementPointsEnabled);
				}
				ParseLevelThresholds(properties, ref level, ref level2, ref level3, ref level4, ref level5);
				if (properties.ContainsKey(CommunitiesConstants.level1Text) && properties[CommunitiesConstants.level1Text] != null)
				{
					text = properties[CommunitiesConstants.level1Text].ToString();
				}
				if (properties.ContainsKey(CommunitiesConstants.level2Text) && properties[CommunitiesConstants.level2Text] != null)
				{
					text2 = properties[CommunitiesConstants.level2Text].ToString();
				}
				if (properties.ContainsKey(CommunitiesConstants.level3Text) && properties[CommunitiesConstants.level3Text] != null)
				{
					text3 = properties[CommunitiesConstants.level3Text].ToString();
				}
				if (properties.ContainsKey(CommunitiesConstants.level4Text) && properties[CommunitiesConstants.level4Text] != null)
				{
					text4 = properties[CommunitiesConstants.level4Text].ToString();
				}
				if (properties.ContainsKey(CommunitiesConstants.level5Text) && properties[CommunitiesConstants.level5Text] != null)
				{
					text5 = properties[CommunitiesConstants.level5Text].ToString();
				}
				string text6 = "var g_ListReputationProperties = {";
				text6 += $"{CommunitiesConstants.displayAchievementAsImage}:\"{result.ToString()}\",{CommunitiesConstants.levelThresholds}:\"{level.ToString(CultureInfo.InvariantCulture)};{level2.ToString(CultureInfo.InvariantCulture)};{level3.ToString(CultureInfo.InvariantCulture)};{level4.ToString(CultureInfo.InvariantCulture)};{level5.ToString(CultureInfo.InvariantCulture)}\",{CommunitiesConstants.level1Text}:\"{SPHttpUtility.EcmaScriptStringLiteralEncode(text)}\",{CommunitiesConstants.level2Text}:\"{SPHttpUtility.EcmaScriptStringLiteralEncode(text2)}\",{CommunitiesConstants.level3Text}:\"{SPHttpUtility.EcmaScriptStringLiteralEncode(text3)}\",{CommunitiesConstants.level4Text}:\"{SPHttpUtility.EcmaScriptStringLiteralEncode(text4)}\",{CommunitiesConstants.level5Text}:\"{SPHttpUtility.EcmaScriptStringLiteralEncode(text5)}\",{CommunitiesConstants.achievementPointsEnabled}:\"{result2.ToString(CultureInfo.InvariantCulture)}\"";
				text6 += "};";
				SPPageContentManager.RegisterClientScriptBlock((Control)(object)this, ((object)this).GetType(), "", text6);
			}
		}
	}

	private static void ParseLevelThresholds(Hashtable properties, ref int level1, ref int level2, ref int level3, ref int level4, ref int level5)
	{
		if (!properties.ContainsKey(CommunitiesConstants.levelThresholds) || properties[CommunitiesConstants.levelThresholds] == null)
		{
			return;
		}
		string[] array = properties[CommunitiesConstants.levelThresholds].ToString().Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		if (array != null && array.Length == 5)
		{
			if (!int.TryParse(array[0], out level1))
			{
				ULS.SendTraceTag(2195911u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Missing or invalid threshold for level 1: {0}", array[0]);
			}
			if (!int.TryParse(array[1], out level2))
			{
				ULS.SendTraceTag(2195912u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Missing or invalid threshold for level 2: {0}", array[1]);
			}
			if (!int.TryParse(array[2], out level3))
			{
				ULS.SendTraceTag(2195913u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Missing or invalid threshold for level 3: {0}", array[2]);
			}
			if (!int.TryParse(array[3], out level4))
			{
				ULS.SendTraceTag(2195914u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Missing or invalid threshold for level 4: {0}", array[3]);
			}
			if (!int.TryParse(array[4], out level5))
			{
				ULS.SendTraceTag(2195915u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Missing or invalid threshold for level 5: {0}", array[4]);
			}
		}
		else
		{
			ULS.SendTraceTag(2195916u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "Missing or invalid custom property: {0}", CommunitiesConstants.levelThresholds);
		}
	}
}
