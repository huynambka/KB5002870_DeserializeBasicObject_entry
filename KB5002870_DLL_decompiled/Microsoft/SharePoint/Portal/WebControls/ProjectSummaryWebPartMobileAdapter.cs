using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.Adapters;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProjectSummaryWebPartMobileAdapter : WebPartMobileAdapter
{
	private const string ThemeStyle = "ms-rteThemeForeColor-5-0";

	public ProjectSummaryWebPart Control
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return ((WebPartMobileAdapter)this).Control as ProjectSummaryWebPart;
		}
	}

	protected override void OnInitForMobile(EventArgs e)
	{
		((SPMobilePage)((WebPartMobileAdapter)this).MobileWebPage).ActivateScriptOnDemandSupport();
		((WebPartMobileAdapter)this).OnInitForMobile(e);
	}

	protected override void OnPreRenderForMobile(EventArgs e)
	{
		ScriptLink.RegisterOnDemand(((ControlAdapter)this).Page, "SP.UI.Timeline.js", false);
		ScriptLink.RegisterOnDemand(((ControlAdapter)this).Page, "ProfileBrowserScriptRes.resx", false);
		ScriptLink.RegisterOnDemand(((ControlAdapter)this).Page, "hierarchytaskslist.js", false);
		ScriptLink.RegisterOnDemand(((ControlAdapter)this).Page, "sp.js", false);
		CssRegistration.Register("Timeline.css");
		CssRegistration.Register("mblrte.css");
		CssRegistration.Register("mblprojectsummary.css");
		((WebPartMobileAdapter)this).OnPreRenderForMobile(e);
	}

	protected override void CreateControlsForSummaryViewAdv()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		TimelineControl val = new TimelineControl();
		val.DataSourceVariableName = "tds_" + ((Control)(object)Control).UniqueID;
		IEnumerable<ProjectSummaryPanelInfo> allActivePanelsInfo = Control.Info.GetAllActivePanelsInfo(val);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl(HtmlConstants.Div);
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl(HtmlConstants.Div);
		htmlGenericControl2.ID = ((Control)(object)Control).ID + "_Header";
		htmlGenericControl2.Style.Add(HtmlTextWriterStyle.MarginTop, "5px");
		htmlGenericControl2.Style.Add(HtmlTextWriterStyle.WhiteSpace, "normal");
		htmlGenericControl.Controls.Add(htmlGenericControl2);
		checked
		{
			if (Control.Info.PrimaryTaskList != null)
			{
				HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl(HtmlConstants.Div);
				if (Control.Info.IsTimelineVisible)
				{
					htmlGenericControl3.ID = ((Control)(object)Control).UniqueID + "_timelineViewPort";
					htmlGenericControl3.Attributes.Add("class", "ms-ps-timelineViewPort");
					HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl(HtmlConstants.Div);
					htmlGenericControl4.ID = ((Control)(object)Control).UniqueID + "_timeline";
					htmlGenericControl4.Attributes.Add("class", "ms-ps-timelineContainer");
					htmlGenericControl3.Controls.Add(htmlGenericControl4);
					string timelineScript = Control.Info.TimelineScript;
					string text = string.Format(CultureInfo.InvariantCulture, "SP.UI.ProjectSummary.MobileLoadTimeline('{0}', '{1}', '{2}', {3})", Control.Info.PrimaryTaskList.ID, htmlGenericControl4.ID, htmlGenericControl3.ID, val.DataSourceVariableName);
					string text2 = "\r\n                                        function mobileLoadTimeline" + ((Control)(object)Control).UniqueID + "()\r\n                                        {\r\n                                            ExecuteOrDelayUntilScriptLoaded(\r\n                                                function()\r\n                                                {\r\n                                                    ExecuteOrDelayUntilScriptLoaded(\r\n                                                        function()\r\n                                                        {\r\n                                                            " + timelineScript + "\r\n\r\n                                                            " + text + "\r\n                                                        },\r\n                                                        'SP.UI.Timeline.js'\r\n                                                    );\r\n                                                },\r\n                                                'projectsummary.js'\r\n                                            );\r\n                                            EnsureScriptFunc('profilebrowserscriptres.resx', null, null);\r\n                                            EnsureScriptFunc('SP.UI.Timeline.js', null, null);\r\n                                            EnsureScriptFunc('projectsummary.js', null, null);\r\n                                        }\r\n                         _spBodyOnLoadFunctionNames.push('mobileLoadTimeline" + ((Control)(object)Control).UniqueID + "');\r\n                    ";
					SPPageContentManager.RegisterStartupScript(((ControlAdapter)this).Page, ((object)Control).GetType(), "mobileLoadTimeline" + ((Control)(object)Control).UniqueID, text2);
				}
				HtmlGenericControl htmlGenericControl5 = new HtmlGenericControl(HtmlConstants.Div);
				htmlGenericControl2.Controls.Add(htmlGenericControl5);
				HtmlGenericControl htmlGenericControl6 = new HtmlGenericControl(HtmlConstants.Span);
				htmlGenericControl6.Attributes.Add("class", "ms-psum-heading-task-text");
				htmlGenericControl6.Style.Add(HtmlTextWriterStyle.WhiteSpace, "normal");
				htmlGenericControl6.Style.Add(HtmlTextWriterStyle.MarginTop, "15px");
				htmlGenericControl6.Style.Add(HtmlTextWriterStyle.MarginBottom, "20px");
				if (!string.IsNullOrEmpty(Control.Info.CountDownPanelTitleHtml))
				{
					htmlGenericControl6.InnerHtml = Control.Info.CountDownPanelTitleHtml.Replace("<br/>", " ");
				}
				htmlGenericControl5.Controls.Add(htmlGenericControl6);
				if (!string.IsNullOrEmpty(Control.Info.CountDownPanelDueInfoText))
				{
					htmlGenericControl5.Controls.Add(CreateBlankSpace());
					HtmlGenericControl htmlGenericControl7 = new HtmlGenericControl(HtmlConstants.Span);
					htmlGenericControl7.Attributes.Add("class", "mb-list-1tier");
					htmlGenericControl7.Style.Add(HtmlTextWriterStyle.WhiteSpace, "normal");
					htmlGenericControl7.InnerText = Control.Info.CountDownPanelDueInfoText;
					htmlGenericControl5.Controls.Add(htmlGenericControl7);
				}
				if (!string.IsNullOrEmpty(Control.Info.CountDownPanelMainDueDateText))
				{
					HtmlGenericControl htmlGenericControl8 = new HtmlGenericControl(HtmlConstants.Span);
					htmlGenericControl8.InnerText = Control.Info.CountDownPanelMainDueDateText;
					htmlGenericControl8.ID = ((Control)(object)Control).ID + "_DueMain";
					htmlGenericControl8.Attributes.Add("class", "ms-rteThemeForeColor-5-0 ms-ps-countdown");
					htmlGenericControl2.Controls.Add(htmlGenericControl8);
					if (!string.IsNullOrEmpty(Control.Info.CountDownPanelSecondaryDueDateText))
					{
						htmlGenericControl2.Controls.Add(CreateBlankSpace());
						HtmlGenericControl htmlGenericControl9 = new HtmlGenericControl(HtmlConstants.Span);
						htmlGenericControl9.InnerText = Control.Info.CountDownPanelSecondaryDueDateText;
						htmlGenericControl9.Attributes.Add("class", "ms-rteThemeForeColor-5-0 ms-ps-countdown");
						htmlGenericControl2.Controls.Add(htmlGenericControl9);
					}
				}
				if (Control.Info.IsTimelineVisible)
				{
					htmlGenericControl.Controls.Add(htmlGenericControl3);
				}
				int num = 0;
				foreach (ProjectSummaryPanelInfo item in allActivePanelsInfo)
				{
					HtmlGenericControl htmlGenericControl10 = new HtmlGenericControl(HtmlConstants.Input);
					htmlGenericControl10.Attributes.Add("type", "hidden");
					htmlGenericControl10.ID = ((Control)(object)Control).ID + "_" + item.PanelInternalName + "_ItemCount";
					htmlGenericControl10.Attributes.Add("value", item.ItemCount.ToString(CultureInfo.InvariantCulture));
					htmlGenericControl.Controls.Add(htmlGenericControl10);
					int num2 = 0;
					bool flag = true;
					foreach (SPListItem item2 in item.Items.Take((int)item.AllowedItems))
					{
						if (flag)
						{
							flag = false;
							HtmlGenericControl htmlGenericControl11 = new HtmlGenericControl(HtmlConstants.Div);
							htmlGenericControl11.Attributes.Add("class", "ms-ps-panelTitle");
							htmlGenericControl11.Style.Add(HtmlTextWriterStyle.FontSize, "26px");
							htmlGenericControl11.InnerHtml = item.FormattedPanelTitle;
							htmlGenericControl.Controls.Add(htmlGenericControl11);
						}
						htmlGenericControl.Controls.Add(CreateTaskControl(item2, item, num2++));
					}
					num++;
				}
				SPView mobileDefaultView = Control.Info.PrimaryTaskList.MobileDefaultView;
				if (mobileDefaultView != null)
				{
					HtmlAnchor htmlAnchor = new HtmlAnchor();
					htmlAnchor.ID = ((Control)(object)Control).ID + "_TaskList";
					htmlAnchor.HRef = mobileDefaultView.ServerRelativeUrl + "?mobile=1";
					htmlAnchor.InnerText = StringResourceManager.GetString((LocStringId)8256);
					htmlAnchor.Attributes.Add("class", "ms-ps-defaultViewLink mb-wp-title-link");
					htmlAnchor.Style.Add("display", "inline");
					htmlAnchor.Style.Add("border-bottom-width", "0px");
					htmlGenericControl.Controls.Add(htmlAnchor);
				}
			}
			else
			{
				htmlGenericControl2.InnerText = StringResourceManager.GetString((LocStringId)8255);
			}
			((WebPartMobileAdapter)this).Controls.Add(htmlGenericControl);
		}
	}

	private static Literal CreateBlankSpace()
	{
		Literal literal = new Literal();
		literal.Text = "&nbsp;";
		return literal;
	}

	private HtmlControl CreateTaskControl(SPListItem task, ProjectSummaryPanelInfo panelInfo, int panelIndex)
	{
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		htmlAnchor.HRef = SPMobileUtility.AppendSourceQueryString(SPMobileUtility.GetDispFormUrl(task), ((ControlAdapter)this).Page.Request.RawUrl);
		htmlAnchor.Attributes.Add("class", "ms-ps-taskItemLink");
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl(HtmlConstants.Div);
		htmlGenericControl.ID = ((Control)(object)Control).ID + "_" + panelInfo.PanelInternalName + "_TaskName_" + panelIndex;
		htmlGenericControl.Attributes.Add("class", "mb-list-1tier");
		htmlGenericControl.InnerText = task.Title;
		htmlAnchor.Controls.Add(htmlGenericControl);
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl(HtmlConstants.Div);
		htmlGenericControl2.Attributes.Add("class", "mb-list-2tier");
		string dateTextForItem = panelInfo.GetDateTextForItem(task);
		string text = " " + panelInfo.GetAssignedToTextForItem(task);
		text = text.Replace("<a", "<span class='ms-rteThemeForeColor-5-0'").Replace("</a", "</span");
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl(HtmlConstants.Span);
		htmlGenericControl3.InnerHtml = dateTextForItem;
		htmlGenericControl3.ID = ((Control)(object)Control).ID + "_" + panelInfo.PanelInternalName + "_TaskFriendlyDate_" + panelIndex;
		htmlGenericControl2.Controls.Add(htmlGenericControl3);
		HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl(HtmlConstants.Span);
		htmlGenericControl4.InnerHtml = text;
		htmlGenericControl4.ID = ((Control)(object)Control).ID + "_" + panelInfo.PanelInternalName + "_TaskAssignedTo_" + panelIndex;
		htmlGenericControl2.Controls.Add(htmlGenericControl4);
		htmlAnchor.Controls.Add(htmlGenericControl2);
		return htmlAnchor;
	}
}
