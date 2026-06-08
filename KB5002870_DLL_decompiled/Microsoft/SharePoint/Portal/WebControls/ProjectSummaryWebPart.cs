using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls.SharePointJsApiUtils;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProjectSummaryWebPart : WebPart, IWebPartPageComponentProvider
{
	private class DateCountDown : Panel
	{
		private ProjectSummaryInfo _info;

		private ProjectSummaryWebPart _parentControl;

		public DateCountDown(ProjectSummaryInfo info, ProjectSummaryWebPart parentControl)
		{
			_info = info;
			_parentControl = parentControl;
		}

		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			Panel panel = new Panel();
			Controls.Add(panel);
			ID = ((Control)(object)_parentControl).ClientID + "_CountDown";
			ClientIDMode = ClientIDMode.Static;
			if (_info.IsCountDownWithMessage)
			{
				CssClass = "ms-psum-countdown-firstRun";
				panel.CssClass = "ms-psum-countdown-firstRun-contents ms-attractMode";
				panel.Controls.Add(new Literal
				{
					Text = _info.CountDownPanelTitleHtml
				});
				return;
			}
			CssClass = "ms-psum-countdown";
			panel.CssClass = "ms-psum-countdown-contents";
			Panel panel2 = new Panel();
			panel2.CssClass = "ms-psum-heading-task-text";
			Panel panel3 = panel2;
			panel3.Controls.Add(new Literal
			{
				Text = _info.CountDownPanelTitleHtml
			});
			panel.Controls.Add(panel3);
			if (!string.IsNullOrEmpty(_info.CountDownPanelDueInfoText))
			{
				Panel panel4 = new Panel();
				panel4.CssClass = "ms-psum-heading-text";
				Panel panel5 = panel4;
				panel5.Controls.Add(new Literal
				{
					Text = _info.CountDownPanelDueInfoText
				});
				panel.Controls.Add(panel5);
			}
			if (!string.IsNullOrEmpty(_info.CountDownPanelMainDueDateText))
			{
				Panel panel6 = new Panel();
				panel6.CssClass = "ms-accentText";
				Panel panel7 = panel6;
				Label label = new Label();
				label.ID = ((Control)(object)_parentControl).ClientID + "_CountDownDueDate";
				label.ClientIDMode = ClientIDMode.Static;
				label.CssClass = "ms-psum-countdown-number";
				label.Text = _info.CountDownPanelMainDueDateText;
				Label child = label;
				panel7.Controls.Add(child);
				if (!string.IsNullOrEmpty(_info.CountDownPanelSecondaryDueDateText))
				{
					panel7.Controls.Add(new Literal
					{
						Text = "&nbsp;"
					});
					Label label2 = new Label();
					label2.CssClass = "ms-psum-countdown-days";
					label2.Text = _info.CountDownPanelSecondaryDueDateText;
					Label child2 = label2;
					panel7.Controls.Add(child2);
				}
				panel.Controls.Add(panel7);
			}
		}
	}

	private class Headline : Panel
	{
		private const uint MaxPanels = 2u;

		private IList<ListItemPanel> _panels;

		public bool CanContainAnotherPanel => (long)_panels.Count < 2L;

		public bool IsFirstHeadline
		{
			get
			{
				if (Parent != null)
				{
					return this == Parent.Controls[0];
				}
				return false;
			}
		}

		public Headline()
		{
			_panels = new List<ListItemPanel>(2);
		}

		public void AddPanel(ListItemPanel panel)
		{
			_panels.Add(panel);
		}

		private static string GetCssClassForPanel(ListItemPanel previousPanel)
		{
			if (previousPanel == null)
			{
				return "ms-psum-headline-first-panel";
			}
			return "ms-psum-headline-others-panel";
		}

		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			CssClass = (IsFirstHeadline ? "ms-psum-headline-visible" : "ms-psum-headline-hidden");
			SetAllowedColumnsOnPanels();
			Panel panel = new Panel();
			panel.CssClass = "ms-psum-headline";
			Panel panel2 = panel;
			Controls.Add(panel2);
			ListItemPanel previousPanel = null;
			foreach (ListItemPanel panel5 in _panels)
			{
				Panel panel3 = new Panel();
				panel3.CssClass = GetCssClassForPanel(previousPanel);
				Panel panel4 = panel3;
				panel4.ID = panel5.GeneratePanelID();
				panel4.ClientIDMode = ClientIDMode.Static;
				panel4.Style.Add(HtmlTextWriterStyle.Display, "none");
				panel4.Controls.Add(panel5);
				panel2.Controls.Add(panel4);
				previousPanel = panel5;
			}
		}

		private void SetAllowedColumnsOnPanels()
		{
			if (_panels.Count != 2)
			{
				return;
			}
			ListItemPanel listItemPanel;
			ListItemPanel listItemPanel2;
			if (_panels[1].PanelInfo is ProjectSummaryUpcomingPanel)
			{
				listItemPanel = _panels[1];
				listItemPanel2 = _panels[0];
			}
			else
			{
				listItemPanel = _panels[0];
				listItemPanel2 = _panels[1];
			}
			checked
			{
				int num = _panels.Sum((ListItemPanel panel) => (int)panel.PanelInfo.DesiredColumns);
				int num2 = num - 6;
				if (num2 > 0)
				{
					while (num2 > 0)
					{
						bool flag = false;
						if (listItemPanel2.PanelInfo.AllowedColumns > 1)
						{
							listItemPanel2.PanelInfo.AllowedColumns--;
							flag = true;
							num2--;
						}
						if (num2 > 0 && listItemPanel.PanelInfo.AllowedColumns > 1)
						{
							listItemPanel.PanelInfo.AllowedColumns--;
							flag = true;
							num2--;
						}
						if (!flag)
						{
							ULS.SendTraceTag(1410777u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Unexpected, "In ProjectSummaryHeadline.SetAllowedColumnsOnPanels, we had to break out of an infinite loop because we were never removing any panels.");
							break;
						}
					}
				}
				else if (num2 < 0)
				{
					listItemPanel.PanelInfo.AllowedColumns += (uint)(-num2);
				}
			}
		}
	}

	private class ListItemPanel : Panel
	{
		private ProjectSummaryWebPart _parentControl;

		public ProjectSummaryPanelInfo PanelInfo { get; private set; }

		internal ListItemPanel(ProjectSummaryPanelInfo panelInfo, ProjectSummaryWebPart parentControl)
		{
			_parentControl = parentControl;
			PanelInfo = panelInfo;
		}

		protected static string GenerateTitleLink(SPListItem item)
		{
			string text = ProjectSummaryPanelInfo.GenerateItemAddress(item);
			if (item.ParentList.NavigateForFormsPages)
			{
				return string.Format(CultureInfo.InvariantCulture, "<a class=\"ms-listlink\" href=\"{0}\">{1}</a>", new object[2]
				{
					text,
					SPHttpUtility.HtmlEncode(item.Title)
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "<a class=\"ms-listlink\" href=\"{0}\" onclick=\"OpenPopUpPage('{0}', RefreshPage); return false;\" target=\"_self\">{1}</a>", new object[2]
			{
				text,
				SPHttpUtility.HtmlEncode(item.Title)
			});
		}

		private Panel GetMetaDataForItem(SPListItem item, uint itemIndex)
		{
			Panel panel = new Panel();
			panel.CssClass = "ms-psum-item-details";
			Panel panel2 = panel;
			panel2.Controls.Add(new Label
			{
				ID = GeneratePanelID() + "_TaskFriendlyDate_" + itemIndex,
				ClientIDMode = ClientIDMode.Static,
				Text = PanelInfo.GetDateTextForItem(item)
			});
			string assignedToTextForItem = PanelInfo.GetAssignedToTextForItem(item);
			if (!string.IsNullOrEmpty(assignedToTextForItem))
			{
				panel2.Controls.Add(new Literal
				{
					Text = "&nbsp;"
				});
				panel2.Controls.Add(new Label
				{
					ID = GeneratePanelID() + "_TaskAssignedTo_" + itemIndex,
					ClientIDMode = ClientIDMode.Static,
					Text = assignedToTextForItem
				});
			}
			return panel2;
		}

		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			CssClass = "ms-psum-inner-panel";
			Panel panel = new Panel();
			panel.CssClass = "ms-psum-panel-heading";
			Panel panel2 = panel;
			panel2.Controls.Add(new Label
			{
				CssClass = "ms-psum-heading-text",
				Text = PanelInfo.FormattedPanelTitle
			});
			Controls.Add(panel2);
			if (PanelInfo.Items.Count() == 0)
			{
				Panel panel3 = new Panel();
				panel3.CssClass = "ms-psum-panel-empty";
				Panel panel4 = panel3;
				panel4.Controls.Add(new Literal
				{
					Text = PanelInfo.NoItemsText
				});
				Controls.Add(panel4);
				return;
			}
			Panel panel5 = new Panel();
			panel5.CssClass = "ms-psum-item-columns";
			Panel panel6 = panel5;
			panel6.ID = GeneratePanelID() + "_ColumnsContainer";
			panel6.ClientIDMode = ClientIDMode.Static;
			Controls.Add(panel6);
			Panel panel7 = null;
			uint num = 0u;
			foreach (SPListItem item in PanelInfo.Items.Take(checked((int)PanelInfo.AllowedItems)))
			{
				if (panel7 == null || (long)panel7.Controls.Count >= 3L)
				{
					Panel panel8 = new Panel();
					panel8.CssClass = "ms-psum-item-column";
					panel7 = panel8;
					panel6.Controls.Add(panel7);
				}
				Panel panel9 = new Panel();
				panel9.CssClass = "ms-psum-item";
				Panel panel10 = panel9;
				panel7.Controls.Add(panel10);
				Panel panel11 = new Panel();
				panel11.CssClass = "ms-psum-item-title ms-psum-truncated";
				Panel panel12 = panel11;
				panel12.Controls.Add(new Label
				{
					ID = GeneratePanelID() + "_TaskName_" + num,
					ClientIDMode = ClientIDMode.Static,
					Text = GenerateTitleLink(item),
					ToolTip = item.Title
				});
				panel10.Controls.Add(panel12);
				panel10.Controls.Add(GetMetaDataForItem(item, num));
				num = checked(num + 1);
			}
			Panel panel13 = new Panel();
			panel13.CssClass = "ms-psum-panel-footer";
			Panel child = panel13;
			Controls.Add(child);
		}

		internal string GeneratePanelID()
		{
			return ((Control)(object)_parentControl).ClientID + "_" + PanelInfo.PanelInternalName;
		}
	}

	private const int SqlErrorCode = -2146232060;

	private const string ProjectSummaryJavaScriptType = "SP.UI.ProjectSummary";

	private const string ProjectSummaryMobileJavaScriptType = "SP.UI.ProjectSummaryMobile";

	private TimelineControl _timeline;

	private DateCountDown _countdown;

	private Exception _exception;

	private IEnumerable<ProjectSummaryPanelInfo> _allActivePanels;

	internal ProjectSummaryInfo Info { get; private set; }

	public WebPartContextualInfo WebPartContextualInfo => TimelineControl.GetWebPartContextualInfo((WebPart)(object)this);

	private string InitScript => string.Format(CultureInfo.InvariantCulture, "\r\n                        SP.SOD.executeFunc(\r\n                            '{0}',\r\n                            '{1}',\r\n                            function()\r\n                            {{\r\n                                if ({2} == null)\r\n                                {{\r\n                                    {2} = new {1}();\r\n                                }}\r\n                                {2}.Init('{3}', '{4}', '{5}', '{6}', {7});\r\n                            }});\r\n                    ", "ProjectSummary.js", "SP.UI.ProjectSummary", JavaScriptVariableName, ((Control)(object)this).ClientID, OuterPanelClientID, RotatingPanelClientID, ButtonsPanelClientID, (_timeline != null && Info.IsTimelineVisible) ? _timeline.TimelineVariableName : "undefined");

	private string MobileInitScript => string.Format(CultureInfo.InvariantCulture, "\r\n                        SP.SOD.executeFunc(\r\n                            '{0}',\r\n                            '{1}',\r\n                            function()\r\n                            {{\r\n                                if ({2} == null)\r\n                                {{\r\n                                    {2} = new {1}();\r\n                                }}\r\n                                {2}.Init('{3}');\r\n                            }});\r\n                    ", "ProjectSummary.js", "SP.UI.ProjectSummaryMobile", JavaScriptVariableName, ((Control)(object)this).ID);

	private bool IsMobilePage => ((Control)(object)this).Page is WebPartMobileWebPage;

	private string JavaScriptVariableName => "ProjectSummary_" + ((Control)(object)this).ClientID;

	[Personalizable(PersonalizationScope.Shared)]
	public string PrimaryTaskListUrl
	{
		get
		{
			return Info.PrimaryTaskListUrl;
		}
		set
		{
			Info.PrimaryTaskListUrl = value;
			((WebPart)(object)this).TitleUrl = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	public bool ShowTimeline
	{
		get
		{
			return Info.ShowTimeline;
		}
		set
		{
			Info.ShowTimeline = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[TypeConverter(typeof(PanelCollectionConverter))]
	public IList<ProjectSummaryPanelConfig> Panels
	{
		get
		{
			return Info.Panels;
		}
		set
		{
			Info.Panels = value;
		}
	}

	private string ButtonsPanelClientID => "ButtonsPanel_" + ((Control)(object)this).ClientID;

	private string OuterPanelClientID => "OuterPanel_" + ((Control)(object)this).ClientID;

	private string RotatingPanelClientID => "RotatingPanel_" + ((Control)(object)this).ClientID;

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public Guid ListId
	{
		get
		{
			return Info.PrimaryTaskListId;
		}
		set
		{
			Info.PrimaryTaskListId = value;
		}
	}

	public ProjectSummaryWebPart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		Info = new ProjectSummaryInfo();
		_countdown = new DateCountDown(Info, this);
		_timeline = new TimelineControl();
	}

	public void UpdateTargetWeb(SPWeb web)
	{
		Info.TargetWeb = web;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		return ((IEnumerable<ToolPart>)(object)new ToolPart[1]
		{
			new ProjectSummaryToolPart()
		}).Concat(((WebPart)this).GetToolParts()).ToArray();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Project Summary - OnInit");
		try
		{
			bool flag = false;
			((WebPart)this).OnInit(e);
			CssRegistration.Register("Themable/ProjectSummary.css");
			if (flag)
			{
				ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "ProjectSummary.js", false);
			}
			else
			{
				ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ProjectSummary.js", false);
			}
			if (IsMobilePage && ScriptManager.GetCurrent(((Control)(object)this).Page) == null)
			{
				((Control)(object)this).Page.Form.Controls.Add(new ScriptManager());
			}
			JsApiManager.RegisterJsApiScript(((Control)(object)this).Page, ((Control)(object)this).Context);
			JsApiManager.RegisterApiOfType(ClientApi.ProjectSummary, ((Control)(object)this).Page);
			if (flag)
			{
				ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.Init.js", false);
			}
			else
			{
				ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ProjectSummary.js", false);
			}
			if (Panels != null)
			{
				return;
			}
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				SPContext.Current.Web.AllowUnsafeUpdates = true;
			}
			SPUtility.ValidateFormDigest();
			SPSite val2 = new SPSite(Info.TargetWeb.Site.ID, SPUserToken.SystemAccount);
			try
			{
				val2.AllowUnsafeUpdates = true;
				SPWeb val3 = val2.OpenWeb(Info.TargetWeb.ID);
				try
				{
					val3.ValidateFormDigest();
					CreateDefaultPanels(val3);
					SPList val4 = ProjectSite.FindDefaultTaskList(val3);
					if (val4 != null)
					{
						ListId = val4.ID;
						PrimaryTaskListUrl = val4.RootFolder.Url;
					}
					if (IsMobilePage || !((SPSecurableObject)val3).DoesUserHavePermissions((SPBasePermissions)262144))
					{
						return;
					}
					SPLimitedWebPartManager limitedWebPartManager = val3.GetLimitedWebPartManager(((Control)(object)this).Page.Request.Url.AbsoluteUri, PersonalizationScope.Shared);
					try
					{
						ProjectSummaryWebPart projectSummaryWebPart = ((IEnumerable)limitedWebPartManager.WebParts).OfType<ProjectSummaryWebPart>().FirstOrDefault((ProjectSummaryWebPart ps) => ((Control)(object)ps).ID == ((Control)(object)this).ID);
						if (projectSummaryWebPart != null)
						{
							val3.AllowUnsafeUpdates = true;
							((WebPart)projectSummaryWebPart).SaveProperties = true;
							projectSummaryWebPart.Panels = Panels;
							projectSummaryWebPart.ListId = ListId;
							projectSummaryWebPart.PrimaryTaskListUrl = PrimaryTaskListUrl;
							val3.Update();
							limitedWebPartManager.SaveChanges((WebPart)(object)projectSummaryWebPart);
						}
					}
					finally
					{
						((IDisposable)limitedWebPartManager)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			SPException ex2 = (SPException)(object)((ex is SPException) ? ex : null);
			if (ex2 != null && ex2.ErrorCode == -2146232060)
			{
				ULS.SendTraceTag(2176257u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "An sql error occurred during the ProjectSummaryWebPart.OnInit.");
			}
			else
			{
				ULS.SendExceptionTag(1372385u, ULSCat.msoulscat_SPS_WebParts, ex, "An error occurred during the ProjectSummaryWebPart.OnInit.");
			}
			_exception = ex;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Project Summary - OnPreRender");
		try
		{
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				if (_exception == null)
				{
					try
					{
						((WebPart)this).OnPreRender(e);
						if (!IsMobilePage)
						{
							_timeline.PinnacleRequiredFile = "ProjectSummary.js";
							_timeline.PinnacleRequiredType = "SP.UI.ProjectSummary";
							((Control)(object)_timeline).ClientIDMode = ClientIDMode.Static;
							((Control)(object)_timeline).ID = "Timeline_" + ((Control)(object)this).ClientID;
							_timeline.DataSourceVariableName = "tds_" + ((Control)(object)this).ClientID;
							_timeline.PostInitJavaScript = InitScript;
							_allActivePanels = Info.GetAllActivePanelsInfo(_timeline, ((Control)(object)this).ClientID);
							Panel panel = new Panel();
							((Control)(object)this).Controls.Add(panel);
							Panel panel2 = new Panel();
							panel2.ID = ButtonsPanelClientID;
							panel2.ClientIDMode = ClientIDMode.Static;
							panel2.CssClass = "ms-psum-paging-buttons";
							Panel child = panel2;
							panel.Controls.Add(child);
							Literal literal = new Literal();
							literal.Text = string.Format(CultureInfo.InvariantCulture, "<h2 class='{0}' style='padding-bottom:7px'>{1}</h2>", new object[2]
							{
								"ms-accentText2 ms-webpart-titleText",
								SPHttpUtility.HtmlEncode(((WebPart)this).DisplayTitle)
							});
							Literal child2 = literal;
							panel.Controls.Add(child2);
							Panel panel3 = new Panel();
							panel3.CssClass = "ms-psum-titleArea-footer";
							Panel child3 = panel3;
							panel.Controls.Add(child3);
							Panel panel4 = new Panel();
							panel4.ID = OuterPanelClientID;
							panel4.ClientIDMode = ClientIDMode.Static;
							panel4.CssClass = "ms-psum-outermost-area";
							Panel panel5 = panel4;
							((Control)(object)this).Controls.Add(panel5);
							panel5.Controls.Add(_countdown);
							Panel panel6 = new Panel();
							panel6.CssClass = "ms-psum-headlines-area";
							Panel panel7 = panel6;
							panel5.Controls.Add(panel7);
							RenderAddEditButtons(panel5);
							Panel panel8 = new Panel();
							panel8.ID = RotatingPanelClientID;
							panel8.ClientIDMode = ClientIDMode.Static;
							panel8.CssClass = "ms-psum-rotating-area";
							Panel panel9 = panel8;
							panel9.Attributes["OnClick"] = string.Format(CultureInfo.InvariantCulture, "javascript: SP.SOD.executeFunc('{0}', '{1}', function() {{ if({2} != null) {2}.OnHeadlineClicked(event); }});", new object[3] { "ProjectSummary.js", "SP.UI.ProjectSummary", JavaScriptVariableName });
							panel7.Controls.Add(panel9);
							if (Info.IsTimelineVisible)
							{
								Panel panel10 = new Panel();
								panel10.CssClass = "ms-psum-headline-visible";
								Panel panel11 = panel10;
								panel11.Attributes.Add("onscroll", "this.style.overflow = 'hidden'; var _this = this; window.setTimeout(function() { _this.style.overflow=''; }, 0);");
								panel9.Controls.Add(panel11);
								Panel panel12 = new Panel();
								panel12.CssClass = "ms-psum-timeline-container";
								Panel panel13 = panel12;
								panel11.Controls.Add(panel13);
								Panel panel14 = new Panel();
								panel14.CssClass = "ms-psum-heading-text";
								Panel panel15 = panel14;
								bool flag = true;
								foreach (ProjectSummaryPanelInfo allActivePanel in _allActivePanels)
								{
									if (allActivePanel.DesiredColumns != 0)
									{
										if (!flag)
										{
											Label label = new Label();
											label.CssClass = "ms-psum-preview-separator";
											label.Text = "|";
											Label child4 = label;
											panel15.Controls.Add(child4);
										}
										Label label2 = new Label();
										label2.Text = allActivePanel.FormattedPanelPreview;
										Label child5 = label2;
										panel15.Controls.Add(child5);
										flag = false;
									}
								}
								if (panel15.Controls.Count > 0)
								{
									panel13.Controls.Add(panel15);
								}
								panel13.Controls.Add((Control)(object)_timeline);
							}
							Headline headline = null;
							foreach (ProjectSummaryPanelInfo allActivePanel2 in _allActivePanels)
							{
								if (allActivePanel2.DesiredColumns != 0)
								{
									ListItemPanel panel16 = new ListItemPanel(allActivePanel2, this);
									if (headline == null || !headline.CanContainAnotherPanel)
									{
										headline = new Headline();
										panel9.Controls.Add(headline);
									}
									headline.AddPanel(panel16);
								}
							}
							if (Info.IsTimelineVisible)
							{
								_timeline.AddScriptBlockToPage(Info.TimelineScript);
							}
						}
						SetupStartupScript();
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(3761862u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "An unauthorized access error occurred during the ProjectSummaryWebPart.OnPreRenderMethod.");
					}
					catch (Exception ex2)
					{
						SPException ex3 = (SPException)(object)((ex2 is SPException) ? ex2 : null);
						if (ex3 != null && ex3.ErrorCode == -2146232060)
						{
							ULS.SendTraceTag(2176258u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "An sql error occurred during the ProjectSummaryWebPart.OnPreRenderMethod.");
						}
						else
						{
							ULS.SendExceptionTag(1372386u, ULSCat.msoulscat_SPS_WebParts, ex2, "An error occurred during the ProjectSummaryWebPart.OnPreRenderMethod.");
						}
						_exception = ex2;
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (_exception != null)
			{
				((Control)(object)this).Controls.Clear();
				Panel panel17 = new Panel();
				panel17.CssClass = "ms-error";
				Panel panel18 = panel17;
				((Control)(object)this).Controls.Add(panel18);
				panel18.Controls.Add(new Label
				{
					Text = StringResourceManager.GetString((LocStringId)8241)
				});
				panel18.Controls.Add(new Literal
				{
					Text = "<br/>"
				});
				panel18.Controls.Add(new Label
				{
					Text = StringResourceManager.GetString((LocStringId)8242)
				});
				panel18.Controls.Add(new Literal
				{
					Text = "<br/>"
				});
				panel18.Controls.Add(new Label
				{
					Text = ULS.CorrelationGet().ToString()
				});
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RenderAddEditButtons(Panel panel)
	{
		if (Info.PrimaryTaskList == null || Info.HideAddAndEditLinks)
		{
			return;
		}
		Panel panel2 = new Panel();
		panel2.CssClass = "ms-psum-add-edit-buttons";
		Panel panel3 = panel2;
		panel.Controls.Add(panel3);
		HyperLink hyperLink = new HyperLink();
		hyperLink.CssClass = "ms-psum-add-edit-link ms-calloutLink";
		hyperLink.NavigateUrl = ProjectSummaryPanelInfo.GenerateNewItemAddress(Info.PrimaryTaskList);
		hyperLink.Enabled = Info.PrimaryTaskList.DoesUserHavePermissionsForUI((SPBasePermissions)2);
		HyperLink hyperLink2 = hyperLink;
		if (!Info.PrimaryTaskList.NavigateForFormsPages)
		{
			hyperLink2.Target = "_self";
			hyperLink2.Attributes["onclick"] = string.Format(CultureInfo.InvariantCulture, "OpenPopUpPage('{0}', RefreshPage); return false;", new object[1] { hyperLink2.NavigateUrl });
		}
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
		htmlGenericControl.Attributes["class"] = "ms-psum-addIcon";
		hyperLink2.Controls.Add(htmlGenericControl);
		if (!Info.PrimaryTaskList.ReadOnlyUI)
		{
			if (((SPSecurableObject)Info.PrimaryTaskList).DoesUserHavePermissions((SPBasePermissions)2))
			{
				Label label = new Label();
				label.CssClass = "ms-psum-add-edit-button-label";
				label.Text = StringResourceManager.GetString((LocStringId)8238);
				Label child = label;
				hyperLink2.Controls.Add(child);
				panel3.Controls.Add(hyperLink2);
			}
			if (((SPSecurableObject)Info.PrimaryTaskList).DoesUserHavePermissions((SPBasePermissions)4))
			{
				HyperLink hyperLink3 = new HyperLink();
				hyperLink3.ID = ((Control)(object)this).ClientID + "_TaskListLink";
				hyperLink3.ClientIDMode = ClientIDMode.Static;
				hyperLink3.NavigateUrl = Info.AddOrEditTasksLink;
				hyperLink3.CssClass = "ms-psum-add-edit-link ms-calloutLink";
				HyperLink hyperLink4 = hyperLink3;
				hyperLink4.Enabled = ((SPSecurableObject)Info.PrimaryTaskList).DoesUserHavePermissions((SPBasePermissions)4);
				HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("span");
				htmlGenericControl2.Attributes["class"] = "ms-psum-editIcon";
				hyperLink4.Controls.Add(htmlGenericControl2);
				Label label2 = new Label();
				label2.CssClass = "ms-psum-add-edit-button-label";
				label2.Text = StringResourceManager.GetString((LocStringId)8239);
				Label child2 = label2;
				hyperLink4.Controls.Add(child2);
				panel3.Controls.Add(hyperLink4);
			}
		}
	}

	public void CreateDefaultPanels(SPWeb web)
	{
		ProjectSummaryPanelConfig projectSummaryPanelConfig = new ProjectSummaryPanelConfig();
		projectSummaryPanelConfig.IsLatePanel = true;
		ProjectSummaryPanelConfig item = projectSummaryPanelConfig;
		ProjectSummaryPanelConfig projectSummaryPanelConfig2 = new ProjectSummaryPanelConfig();
		projectSummaryPanelConfig2.IsLatePanel = false;
		ProjectSummaryPanelConfig projectSummaryPanelConfig3 = projectSummaryPanelConfig2;
		SPList val = ProjectSite.FindDefaultList(web, ProjectSite.EventListFeatureUid);
		if (val != null)
		{
			projectSummaryPanelConfig3.ListUrls = new string[1] { val.RootFolder.Url };
		}
		projectSummaryPanelConfig3.DaysToSearch = 14;
		Info.Panels = new List<ProjectSummaryPanelConfig>();
		Info.Panels.Add(item);
		Info.Panels.Add(projectSummaryPanelConfig3);
	}

	private void SetupStartupScript()
	{
		string text = string.Empty;
		if (IsMobilePage)
		{
			text = MobileInitScript;
		}
		else if (!Info.IsTimelineVisible)
		{
			text = InitScript;
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "var {0} = null; {1}", new object[2] { JavaScriptVariableName, text });
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), ((Control)(object)this).ClientID + "_ProjectSummaryStartupScript", text2);
	}
}
