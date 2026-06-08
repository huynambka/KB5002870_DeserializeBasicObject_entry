using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListContentSourcesControl : UserControl, IPostBackEventHandler
{
	private enum StatusId
	{
		IdleStatusId,
		CrawlingStatusId
	}

	protected ToolBarButton createToolbarButton;

	protected ToolBarButton createCustomToolbarButton;

	protected ToolBarButton refreshToolbarButton;

	protected ToolBarButton startAllCrawlsToolbarButton;

	protected ToolBarButton stopAllCrawlsToolbarButton;

	protected ToolBarButton pauseAllCrawlsToolbarButton;

	protected ToolBarButton resumeAllCrawlsToolbarButton;

	protected SPGridView gridView;

	protected MenuItemTemplate editMenuItemTemplate;

	protected MenuItemTemplate viewLogMenuItemTemplate;

	protected MenuItemTemplate startFullMenuItemTemplate;

	protected MenuItemTemplate startIncMenuItemTemplate;

	protected MenuItemTemplate resumeMenuItemTemplate;

	protected MenuItemTemplate pauseMenuItemTemplate;

	protected MenuItemTemplate stopMenuItemTemplate;

	protected MenuItemTemplate disableContinuousMenuItemTemplate;

	protected MenuItemTemplate deleteMenuItemTemplate;

	private SearchServiceApplication searchApp;

	private SearchUserControlMode userControlMode;

	private SPTimeZone timeZone;

	public SearchUserControlMode UserControlMode
	{
		get
		{
			return userControlMode;
		}
		set
		{
			userControlMode = value;
		}
	}

	public SearchServiceApplication SearchApp
	{
		get
		{
			return searchApp;
		}
		set
		{
			searchApp = value;
		}
	}

	private SPTimeZone GetTimeZone()
	{
		if (timeZone == null)
		{
			SPContext current = SPContext.Current;
			timeZone = current.RegionalSettings.TimeZone;
		}
		return timeZone;
	}

	private static void SetToolBarButton(ToolBarButton button, bool visibility, string action)
	{
		((Control)(object)button).Visible = visibility;
		if (visibility)
		{
			button.NavigateUrl = action;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)createToolbarButton).Focus();
		createToolbarButton.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSettings_AddNewCS_Text);
		createToolbarButton.ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSettings_AddNewCS_Text);
		switch (UserControlMode)
		{
		case SearchUserControlMode.Regular:
			createToolbarButton.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("addcontentsource.aspx", (IBackupRestore)(object)SearchApp);
			break;
		default:
			throw new ArgumentOutOfRangeException("UserControlMode", UserControlMode.ToString(), string.Empty);
		case SearchUserControlMode.InSearchConfigWizard:
			break;
		}
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(SearchApp);
		if (!string.IsNullOrEmpty(content.ContentSources.Tag))
		{
			createCustomToolbarButton.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ListContentSources_CreateCustomContentSource_Text);
			createCustomToolbarButton.ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ListContentSources_CreateCustomContentSource_Text);
			createCustomToolbarButton.NavigateUrl = content.ContentSources.Tag;
		}
		else
		{
			((Control)(object)createCustomToolbarButton).Visible = false;
		}
		refreshToolbarButton.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.OWAWebPart_Refresh_Text);
		refreshToolbarButton.ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.OWAWebPart_Refresh_Text);
		refreshToolbarButton.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("listcontentsources.aspx", (IBackupRestore)(object)SearchApp);
		switch (UserControlMode)
		{
		case SearchUserControlMode.Regular:
			refreshToolbarButton.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("listcontentsources.aspx", (IBackupRestore)(object)SearchApp);
			break;
		case SearchUserControlMode.InSearchConfigWizard:
			refreshToolbarButton.NavigateUrl = "javascript:window.location.reload();";
			break;
		default:
			throw new ArgumentOutOfRangeException("UserControlMode", UserControlMode.ToString(), string.Empty);
		}
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "%1");
		if (UserControlMode == SearchUserControlMode.InSearchConfigWizard)
		{
			((Control)(object)editMenuItemTemplate).Visible = false;
			((Control)(object)viewLogMenuItemTemplate).Visible = false;
			((Control)(object)startFullMenuItemTemplate).Visible = false;
			((Control)(object)startIncMenuItemTemplate).Visible = false;
			((Control)(object)resumeMenuItemTemplate).Visible = false;
			((Control)(object)pauseMenuItemTemplate).Visible = false;
			((Control)(object)disableContinuousMenuItemTemplate).Visible = false;
			((Control)(object)stopMenuItemTemplate).Visible = false;
		}
		else
		{
			editMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAdminAction_Edit_Label);
			viewLogMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAdminAction_LogView_Label);
			startFullMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAdminAction_StartFull_Label);
			startIncMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAdminAction_StartIncremental_Label);
			resumeMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAdminAction_Resume_Label);
			pauseMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAdminAction_Pause_Label);
			disableContinuousMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAdminAction_DisableContinuous_Label);
			stopMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAdminAction_Stop_Label);
		}
		deleteMenuItemTemplate.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageCrawlRules_DeleteMenuItem_Label);
		RegisterScripts();
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Icon"));
		dataTable.Columns.Add(new DataColumn("Priority"));
		dataTable.Columns.Add(new DataColumn("Name"));
		dataTable.Columns.Add(new DataColumn("Status"));
		dataTable.Columns.Add(new DataColumn("StatusId"));
		dataTable.Columns.Add(new DataColumn("FullCrawl"));
		dataTable.Columns.Add(new DataColumn("IncCrawl"));
		dataTable.Columns.Add(new DataColumn("EditLink"));
		dataTable.Columns.Add(new DataColumn("LogLink"));
		dataTable.Columns.Add(new DataColumn("StartFullScript"));
		dataTable.Columns.Add(new DataColumn("StartIncScript"));
		dataTable.Columns.Add(new DataColumn("ResumeScript"));
		dataTable.Columns.Add(new DataColumn("PauseScript"));
		dataTable.Columns.Add(new DataColumn("StopScript"));
		dataTable.Columns.Add(new DataColumn("DisableContinuousScript"));
		dataTable.Columns.Add(new DataColumn("DeleteScript"));
		dataTable.Columns.Add(new DataColumn("DisabledMenuItems"));
		dataTable.Columns.Add(new DataColumn("HiddenMenuItems"));
		dataTable.Columns.Add(new DataColumn("CurrentCrawlDuration"));
		dataTable.Columns.Add(new DataColumn("LastCrawlDuration"));
		dataTable.Columns.Add(new DataColumn("LastCrawlCompleted"));
		dataTable.Columns.Add(new DataColumn("ContentSourceID", typeof(int)));
		_ = content.ContentSources.Count;
		bool visibility = false;
		bool visibility2 = false;
		bool visibility3 = false;
		bool visibility4 = false;
		bool flag = SearchApp.IsPaused() != 0;
		foreach (ContentSource contentSource in content.ContentSources)
		{
			int num = 1;
			if (contentSource.CrawlStatus == CrawlStatus.Idle)
			{
				num = 0;
			}
			string locContentSourceStatus = SearchAdminUtils.GetLocContentSourceStatus(contentSource, SearchApp);
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			if (!flag)
			{
				if (contentSource.CrawlStatus == CrawlStatus.Idle)
				{
					flag2 = (visibility = true);
				}
				if (contentSource.CrawlStatus == CrawlStatus.Paused)
				{
					flag4 = (visibility3 = true);
				}
				if (contentSource.ContinuousCrawlStatus == ContinuousCrawlStatus.Idle)
				{
					if (contentSource.CrawlStatus == CrawlStatus.CrawlingFull || contentSource.CrawlStatus == CrawlStatus.CrawlingIncremental)
					{
						flag5 = (visibility4 = true);
						flag3 = (visibility2 = true);
					}
					if (contentSource.CrawlStatus == CrawlStatus.Paused)
					{
						flag3 = (visibility2 = true);
					}
				}
				else
				{
					flag6 = true;
				}
				if (contentSource.ContinuousCrawlStatus == ContinuousCrawlStatus.Crawling)
				{
					flag7 = true;
				}
			}
			string empty = string.Empty;
			empty = ((!(contentSource is CustomContentSource)) ? SearchApplicationAdminPageBase.FormatPageUrl("editcontentsource.aspx?cid=" + contentSource.Id.ToString(CultureInfo.InvariantCulture), (IBackupRestore)(object)SearchApp) : contentSource.Tag);
			List<string> list = new List<string>();
			if (!flag2)
			{
				list.Add("startFullMenuItemTemplate");
				list.Add("startIncMenuItemTemplate");
			}
			if (!flag4)
			{
				list.Add("resumeMenuItemTemplate");
			}
			if (!flag5)
			{
				list.Add("pauseMenuItemTemplate");
			}
			if (!flag3)
			{
				list.Add("stopMenuItemTemplate");
			}
			if (!flag7)
			{
				list.Add("disableContinuousMenuItemTemplate");
			}
			if (string.IsNullOrEmpty(empty))
			{
				list.Add("editMenuItemTemplate");
			}
			if (contentSource.SystemCreated || contentSource.CrawlStatus != CrawlStatus.Idle || contentSource.ContinuousCrawlStatus != ContinuousCrawlStatus.Idle)
			{
				list.Add("deleteMenuItemTemplate");
			}
			string value = string.Join(",", list);
			string value2 = "disableContinuousMenuItemTemplate";
			if (flag6)
			{
				value2 = "pauseMenuItemTemplate,stopMenuItemTemplate";
			}
			DataRow dataRow = dataTable.NewRow();
			dataRow["ContentSourceID"] = contentSource.Id;
			dataRow["Icon"] = GenerateIconHtml(contentSource);
			dataRow["Priority"] = GetPriorityString(contentSource);
			dataRow["Name"] = contentSource.Name;
			dataRow["Status"] = locContentSourceStatus;
			dataRow["StatusId"] = "<div id='" + num.ToString(CultureInfo.InvariantCulture) + "' style='display:none'></div>";
			dataRow["FullCrawl"] = ((contentSource.FullCrawlSchedule == null) ? Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.DmWorkspace_None_Text) : SearchAdminUtils.FormatDateTime(contentSource.FullCrawlSchedule.NextRunTime));
			dataRow["IncCrawl"] = ((contentSource.IncrementalCrawlSchedule == null) ? Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.DmWorkspace_None_Text) : SearchAdminUtils.FormatDateTime(contentSource.IncrementalCrawlSchedule.NextRunTime));
			if (UserControlMode == SearchUserControlMode.Regular)
			{
				dataRow["DisabledMenuItems"] = value;
				dataRow["HiddenMenuItems"] = value2;
				dataRow["EditLink"] = HttpEncodingUtility.UrlPathEncode(empty);
				dataRow["LogLink"] = HttpEncodingUtility.UrlPathEncode(SearchApplicationAdminPageBase.FormatPageUrl("CrawlLogContentSources.aspx?csid=" + contentSource.Id.ToString(CultureInfo.InvariantCulture), (IBackupRestore)(object)SearchApp));
				dataRow["StartFullScript"] = "if(IsAccessibilityFeatureEnabled()){" + postBackEventReference.Replace("%1", "startfull;" + contentSource.Id.ToString(CultureInfo.InvariantCulture)) + ";} else{ConfirmStartFullCrawl('startfull;" + SPHttpUtility.EcmaScriptStringLiteralEncode(contentSource.Id.ToString(CultureInfo.InvariantCulture)) + "');}";
				dataRow["StartIncScript"] = postBackEventReference.Replace("%1", "startinc;" + contentSource.Id.ToString(CultureInfo.InvariantCulture));
				dataRow["ResumeScript"] = postBackEventReference.Replace("%1", "resume;" + contentSource.Id.ToString(CultureInfo.InvariantCulture));
				dataRow["PauseScript"] = postBackEventReference.Replace("%1", "pause;" + contentSource.Id.ToString(CultureInfo.InvariantCulture));
				dataRow["DisableContinuousScript"] = "ConfirmCrawlDisable('disablecontinuous;" + SPHttpUtility.EcmaScriptStringLiteralEncode(contentSource.Id.ToString(CultureInfo.InvariantCulture)) + "')";
				dataRow["StopScript"] = "if(IsAccessibilityFeatureEnabled()){" + postBackEventReference.Replace("%1", "stop;" + contentSource.Id.ToString(CultureInfo.InvariantCulture)) + ";} else {ConfirmCrawlStop('stop;" + SPHttpUtility.EcmaScriptStringLiteralEncode(contentSource.Id.ToString(CultureInfo.InvariantCulture)) + "');}";
				dataRow["DeleteScript"] = "ConfirmDelete('deletecontentsource;" + SPHttpUtility.EcmaScriptStringLiteralEncode(contentSource.Id.ToString(CultureInfo.InvariantCulture)) + "')";
			}
			else
			{
				dataRow["HiddenMenuItems"] = string.Empty;
				dataRow["DisabledMenuItems"] = value;
				dataRow["EditLink"] = string.Empty;
				dataRow["LogLink"] = string.Empty;
				dataRow["StartFullScript"] = string.Empty;
				dataRow["StartIncScript"] = string.Empty;
				dataRow["ResumeScript"] = string.Empty;
				dataRow["PauseScript"] = string.Empty;
				dataRow["DisableContinuousScript"] = string.Empty;
				dataRow["StopScript"] = string.Empty;
				string b = StringResourceManager.GetString(LocStringId.Configuration_DefaultContentSource_Name);
				if (string.Equals(contentSource.Name, b, StringComparison.CurrentCultureIgnoreCase))
				{
					dataRow["DeleteScript"] = string.Empty;
				}
				else
				{
					dataRow["DeleteScript"] = "ConfirmDelete('deletecontentsource;" + SPHttpUtility.EcmaScriptStringLiteralEncode(contentSource.Id.ToString(CultureInfo.InvariantCulture)) + "')";
				}
			}
			dataTable.Rows.Add(dataRow);
		}
		if (SearchUserControlMode.InSearchConfigWizard == UserControlMode)
		{
			visibility = false;
			visibility2 = false;
			visibility3 = false;
			visibility4 = false;
		}
		SetToolBarButton(startAllCrawlsToolbarButton, visibility, "javascript:" + postBackEventReference.Replace("%1", "startall;"));
		SetToolBarButton(stopAllCrawlsToolbarButton, visibility2, "javascript:ConfirmCrawlStop('stopall;');");
		SetToolBarButton(resumeAllCrawlsToolbarButton, visibility3, "javascript:" + postBackEventReference.Replace("%1", "resumeall;"));
		SetToolBarButton(pauseAllCrawlsToolbarButton, visibility4, "javascript:" + postBackEventReference.Replace("%1", "pauseall;"));
		if (!((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Local.SearchApplications).IsEmpty)
		{
			List<int> list2 = new List<int>();
			SortedList<int, string> contentSourcesSortedById = new SortedList<int, string>();
			SearchAdminUtils.InitContentSourceCollections(searchApp, list2, contentSourcesSortedById);
			if (list2.Count > 0)
			{
				CrawlLog crawlLog = new CrawlLog(searchApp);
				crawlLog.TimeZone = GetTimeZone();
				DataTable recentCrawlsForContentSource = crawlLog.GetRecentCrawlsForContentSource(list2, 2);
				PopulateHistoryData(recentCrawlsForContentSource, dataTable);
			}
		}
		((BaseDataBoundControl)(object)gridView).DataSource = dataTable;
		((Control)(object)gridView).DataBind();
	}

	private void PopulateHistoryData(DataTable crawlHistoryData, DataTable contentSourceData)
	{
		Dictionary<int, DataRow> dictionary = new Dictionary<int, DataRow>();
		Dictionary<int, DataRow> dictionary2 = new Dictionary<int, DataRow>();
		foreach (DataRow row in crawlHistoryData.Rows)
		{
			int num = (int)row["ContentSourceID"];
			if (num < 0)
			{
				throw new ArgumentException($"Data table 'logHistoryData' contained a content source ID ({num}) that was less than zero.");
			}
			if (row["StartTime"] == DBNull.Value)
			{
				continue;
			}
			if (row["EndTime"] == DBNull.Value)
			{
				if (dictionary2.ContainsKey(num))
				{
					throw new ArgumentException(string.Format("Got multiple completed crawl rows for content source ID", num));
				}
				dictionary2.Add(num, row);
			}
			else if (dictionary.ContainsKey(num))
			{
				DataRow dataRow2 = dictionary[num];
				if ((DateTime)row["StartTime"] > (DateTime)dataRow2["StartTime"])
				{
					dictionary[num] = row;
				}
			}
			else
			{
				dictionary.Add(num, row);
			}
		}
		foreach (DataRow row2 in contentSourceData.Rows)
		{
			int key = (int)row2["ContentSourceID"];
			if (dictionary2.ContainsKey(key))
			{
				DataRow dataRow4 = dictionary2[key];
				DateTime value = (DateTime)dataRow4["StartTime"];
				row2["CurrentCrawlDuration"] = SearchAdminUtils.FormatTimeSpan(DateTime.UtcNow.Subtract(value));
			}
			if (dictionary.ContainsKey(key))
			{
				DataRow dataRow5 = dictionary[key];
				DateTime value2 = (DateTime)dataRow5["StartTime"];
				DateTime dateTime = (DateTime)dataRow5["EndTime"];
				TimeSpan ts = dateTime.Subtract(value2);
				row2["LastCrawlDuration"] = SearchAdminUtils.FormatTimeSpan(ts);
				row2["LastCrawlCompleted"] = GetTimeZone().UTCToLocalTime(dateTime);
			}
		}
	}

	private string GetPriorityString(ContentSource cs)
	{
		if (cs.CrawlPriority == CrawlPriority.High)
		{
			return StringResourceManager.GetString(LocStringId.AddContentSource_PriorityHigh_Text);
		}
		return StringResourceManager.GetString(LocStringId.AddContentSource_PriorityNormal_Text);
	}

	private static string GenerateIconHtml(ContentSource cs)
	{
		string text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSourceList_TypeFmt_Text);
		string text2 = "";
		string empty = string.Empty;
		if (cs.GetType() == typeof(ExchangePublicFolderContentSource))
		{
			text2 = ResourceFilePath.SharedImageUrl("csExch.gif");
			empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CsTypes_Exchange2000_Text);
		}
		else if (cs.GetType() == typeof(FileShareContentSource))
		{
			text2 = ResourceFilePath.SharedImageUrl("csFlshr.gif");
			empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CsTypes_FileShare_Text);
		}
		else if (cs.GetType() == typeof(WebContentSource))
		{
			text2 = ResourceFilePath.SharedImageUrl("csWeb.gif");
			empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CsTypes_Web_Text);
		}
		else if (cs.GetType() == typeof(LotusNotesContentSource))
		{
			text2 = ResourceFilePath.SharedImageUrl("csNotes.gif");
			empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CsTypes_Notes_Text);
		}
		else if (cs.GetType() == typeof(SharePointContentSource))
		{
			text2 = ResourceFilePath.SharedImageUrl("stsicon.gif");
			empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CsTypes_Sharepoint_Text);
		}
		else if (cs.GetType() == typeof(CustomContentSource))
		{
			text2 = ResourceFilePath.SharedImageUrl("csMisc.gif");
			empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CsTypes_Generic_Text);
		}
		else if (cs.GetType() == typeof(BusinessDataContentSource) || cs.GetType() == typeof(O12BusinessDataContentSource))
		{
			text2 = ResourceFilePath.SharedImageUrl("bizdatacontentsource.gif");
			empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CsTypes_Bdc_Text);
		}
		else
		{
			if (!(cs.GetType() == typeof(CustomConnectorContentSource)))
			{
				return string.Empty;
			}
			text2 = ResourceFilePath.SharedImageUrl("bizdatacontentsource.gif");
			empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CsTypes_Custom_Connector_Text);
		}
		empty = HttpEncodingUtility.HtmlAttributeEncode(text.Replace("%1", empty));
		return "<img src=\"" + text2 + "\" alt=\"" + empty + "\" title=\"" + empty + "\"/>";
	}

	public void RaisePostBackEvent(string argsString)
	{
		if (!string.IsNullOrEmpty(argsString) && SearchApp.IsPaused() == 0)
		{
			int num = argsString.IndexOf(';');
			if (num != -1)
			{
				string text = argsString.Substring(0, num);
				if (string.Equals(text, "deletecrawlrule", StringComparison.InvariantCultureIgnoreCase))
				{
					return;
				}
				string text2 = argsString.Substring(num + 1);
				Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(SearchApp);
				if (!string.IsNullOrEmpty(text2))
				{
					ContentSource contentSource = content.ContentSources[int.Parse(text2, NumberFormatInfo.CurrentInfo)];
					switch (text)
					{
					case "startfull":
						contentSource.StartFullCrawl();
						break;
					case "startinc":
						contentSource.StartIncrementalCrawl();
						break;
					case "resume":
						contentSource.ResumeCrawl();
						break;
					case "pause":
						contentSource.PauseCrawl();
						break;
					case "stop":
						contentSource.StopCrawl();
						break;
					case "disablecontinuous":
						if (contentSource is SharePointContentSource { EnableContinuousCrawls: not false } sharePointContentSource)
						{
							sharePointContentSource.EnableContinuousCrawls = false;
							sharePointContentSource.Update();
						}
						break;
					case "deletecontentsource":
						contentSource.Delete();
						break;
					}
				}
				else
				{
					switch (text)
					{
					case "startall":
						foreach (ContentSource contentSource5 in content.ContentSources)
						{
							if (contentSource5.CrawlStatus == CrawlStatus.Idle)
							{
								contentSource5.StartIncrementalCrawl();
							}
							else if (contentSource5.CrawlStatus == CrawlStatus.Paused)
							{
								contentSource5.ResumeCrawl();
							}
						}
						break;
					case "stopall":
						foreach (ContentSource contentSource6 in content.ContentSources)
						{
							if (contentSource6.ContinuousCrawlStatus == ContinuousCrawlStatus.Idle)
							{
								contentSource6.StopCrawl();
							}
						}
						break;
					case "pauseall":
						foreach (ContentSource contentSource7 in content.ContentSources)
						{
							if (contentSource7.ContinuousCrawlStatus == ContinuousCrawlStatus.Idle)
							{
								contentSource7.PauseCrawl();
							}
						}
						break;
					case "resumeall":
						foreach (ContentSource contentSource8 in content.ContentSources)
						{
							if (contentSource8.CrawlStatus == CrawlStatus.Paused)
							{
								contentSource8.ResumeCrawl();
							}
						}
						break;
					}
				}
			}
		}
		if (UserControlMode == SearchUserControlMode.Regular)
		{
			SPUtility.Redirect(SearchApplicationAdminPageBase.FormatPageUrl("listcontentsources.aspx", (IBackupRestore)(object)SearchApp), (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	private void RegisterScripts()
	{
		string value = SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSourceList_DeletePrompt_Text));
		string value2 = SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSourceList_DisableContinuous_Text));
		string value3 = SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSourceList_StartFullCrawl_Text));
		string value4 = SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSourceList_CrawlStopPrompt_Text));
		string value5 = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.ContentSourceList_ResumePrompt_Text));
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "%1");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script language='javascript'>\r\n                    function ConfirmDelete(params)\r\n                    {\r\n                        if(confirm('");
		stringBuilder.Append(value);
		stringBuilder.Append("'))\r\n                        {\r\n                            ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "params"));
		stringBuilder.Append(";\r\n                        }\r\n                    }\r\n                    function ConfirmStartFullCrawl(params)\r\n                    {\r\n                        if(confirm('");
		stringBuilder.Append(value3);
		stringBuilder.Append("'))\r\n                        {\r\n                            ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "params"));
		stringBuilder.Append(";\r\n                        }\r\n                    }\r\n                    function ConfirmCrawlDisable(params)\r\n                    {\r\n                        if(confirm('");
		stringBuilder.Append(value2);
		stringBuilder.Append("'))\r\n                        {\r\n                            ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "params"));
		stringBuilder.Append(";\r\n                        }\r\n                    }\r\n                    function ConfirmCrawlStop(params)\r\n                    {\r\n                        if(confirm('");
		stringBuilder.Append(value4);
		stringBuilder.Append("'))\r\n                        {\r\n                            ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "params"));
		stringBuilder.Append(";\r\n                        }\r\n                    }\r\n                    function ConfirmCatalogResume(params)\r\n                    {\r\n                        if(confirm('");
		stringBuilder.Append(value5);
		stringBuilder.Append("'))\r\n                        {\r\n                            ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "params"));
		if (UserControlMode == SearchUserControlMode.Regular)
		{
			stringBuilder.Append(";\r\n                        }\r\n                        else\r\n                        {\r\n                            window.navigate('");
			stringBuilder.Append(SearchApplicationAdminPageBase.FormatPageUrl("listcontentsources.aspx", (IBackupRestore)(object)SearchApp));
			stringBuilder.Append("');\r\n                        }\r\n                    }\r\n                </script>");
		}
		else
		{
			stringBuilder.Append(";\r\n                        }\r\n                        else\r\n                        {\r\n                            window.location.reload();\r\n                        }\r\n                    }\r\n                </script>");
		}
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "__ListContentSourcesScripts__", stringBuilder.ToString());
	}
}
