using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CrawlLogURLExplorerPage : CrawlLogPageBase
{
	private static class Strings
	{
		internal static string Total = "Total";

		internal static string CrawlTimeStamp = "CrawlTimeStamp";

		internal static string ContentSourceName = "ContentSourceName";

		internal static string ImageUrl = "ImageUrl";

		internal static string StatusType = "StatusType";

		internal static string NavigateUrl = "NavigateUrl";

		internal static string TimeStampDocId = "TimeStampDocId";

		internal static string DisabledMenuItems = "DisabledMenuItems";

		internal static string HiddenMenuItems = "HiddenMenuItems";

		internal static string DatabaseName = "DatabaseName";

		internal static string OpenURLMenuItem = "ViewEntity";

		internal static string RemoveResultMenuItem = "Remove";

		internal static string RecrawlMenuItem = "ResetCrawl";

		internal static string NoResultsMessage = StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_PleaseSetFilters_Text);

		internal static string DefaultURLSearchSortExpression = "TimeStamp DESC";

		internal static string URLSearchSortExpression = "FullUrl ASC";
	}

	private enum CrawledItemStatus
	{
		Success,
		Warning,
		Error,
		Deleted,
		TopLevelError
	}

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageError;

	protected TextBox UrlSearchTextBox;

	protected CheckBox UseAsExactMatch;

	protected DropDownList StatusTypeDropDown;

	protected DropDownList LastStatusMessageDropDown;

	protected DropDownList SuccessStatusMessageDropDown;

	protected DropDownList WarningStatusMessageDropDown;

	protected DropDownList ErrorStatusMessageDropDown;

	protected DropDownList DeletedStatusMessageDropDown;

	protected DropDownList ContentSourceDropDownList;

	protected Label StatusMessageLabel;

	protected UpdatePanel URLCountUpdatePanel;

	protected Label URLCountLabel;

	protected LinkButton GetURLCountButton;

	protected Button ButtonFilter;

	protected HtmlInputHidden HiddenDropDownId;

	protected DateTimeControl dtcTimeStart;

	protected DateTimeControl dtcTimeEnd;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private Dictionary<int, string> m_arrStatusMessageStrings = new Dictionary<int, string>();

	private Dictionary<int, string> m_arrDeletedStatusMessageStrings = new Dictionary<int, string>();

	private string[] m_arrStatusStrings;

	private bool gettingURLCount;

	protected string[] StatusStrings
	{
		get
		{
			if (m_arrStatusStrings == null)
			{
				m_arrStatusStrings = new string[5]
				{
					StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_Success_Entry),
					StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_Warning_Entry),
					StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_AllErrors_Entry),
					StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_Deleted_Entry),
					StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_TopLevelErrors_Entry)
				};
			}
			return m_arrStatusStrings;
		}
	}

	protected bool IsLike
	{
		get
		{
			if (((Control)(object)this).ViewState["IsLike "] != null)
			{
				return (bool)((Control)(object)this).ViewState["IsLike "];
			}
			return false;
		}
		set
		{
			((Control)(object)this).ViewState["IsLike "] = value;
		}
	}

	protected bool IsNewQuery
	{
		get
		{
			if (((Control)(object)this).ViewState["IsNewQuery"] == null)
			{
				return true;
			}
			return (bool)((Control)(object)this).ViewState["IsNewQuery"];
		}
		set
		{
			((Control)(object)this).ViewState["IsNewQuery"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		SetActiveToolbar(CrawlLogPageType.URLExplorerPage);
		pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogViewer_Page_title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogViewer_Page_title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		defaultSortExpression = Strings.DefaultURLSearchSortExpression;
		emptyDataText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.LogUrlViewer_EmptyDataText));
		HiddenDropDownId = new HtmlInputHidden();
		HiddenDropDownId.ID = "HiddenDropDownId";
		((Control)(object)this).Controls.Add(HiddenDropDownId);
		SetDateTimeControlProperties(dtcTimeStart);
		SetDateTimeControlProperties(dtcTimeEnd);
		GetURLCountButton.Text = StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_ClickToCalculateNumberOfURLs_ButtonText);
		GetURLCountButton.OnClientClick = GetURLCountButton_OnClientClickScript();
		S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
		S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
		S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={base.SearchApplicationId.ToString()}";
		Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", base.SearchApplicationId, base.IsReadOnlyMode);
		CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", base.SearchApplicationId, base.IsReadOnlyMode);
		QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", base.SearchApplicationId, base.IsReadOnlyMode);
		Diagnostics.DataBind();
		CrawlContent.DataBind();
		QueriesAndResults.DataBind();
		if (base.IsReadOnlyMode)
		{
			CrawlContent.HeaderTemplate = null;
			CrawlContent.FooterTemplate = null;
			QueriesAndResults.HeaderTemplate = null;
			QueriesAndResults.FooterTemplate = null;
		}
		S2LeftNav_Searchfarmdashboard_Item.Visible = !base.IsReadOnlyMode;
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (gettingURLCount)
		{
			GetURLCountButton.Visible = false;
			URLCountLabel.Style.Remove("display");
			return;
		}
		GetURLCountButton.Visible = false;
		URLCountLabel.Style.Add("display", "none");
		if (((Page)(object)this).IsPostBack)
		{
			IsLike = !UseAsExactMatch.Checked;
			base.UrlSearch = UrlSearchTextBox.Text;
			StatusSelectionChanged();
			LastStatusMessageSelectionChanged();
			ContentSourceSelectionChanged();
		}
		else
		{
			UseAsExactMatch.Checked = false;
			ContentSourceDropDownList.Focus();
			if (!string.IsNullOrEmpty(base.UrlSearch))
			{
				IsLike = true;
				UseAsExactMatch.Checked = false;
				UrlSearchTextBox.Text = base.UrlSearch;
				UrlSearchTextBox.Focus();
			}
		}
		string key = "CrawlLog.StatusMessage";
		if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(key))
		{
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), key, GetJavaScript(LastStatusMessageDropDown));
		}
		CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
		SortedList<string, int> contentSourcesByName = crawlLog.GetContentSourcesByName();
		CrawlLogPageBase.InitializeDropDownList(ContentSourceDropDownList, contentSourcesByName, base.ContentSourceId);
		PopulateStatusDropDown();
		PopulateMessageDropDowns();
		if (!dtcTimeStart.IsValid)
		{
			pageError.ErrorText = dtcTimeStart.ErrorMessage;
		}
		else if (!dtcTimeEnd.IsValid)
		{
			pageError.ErrorText = dtcTimeEnd.ErrorMessage;
		}
		else if ((!dtcTimeStart.IsDateEmpty || !dtcTimeEnd.IsDateEmpty) && DateTime.Compare(dtcTimeStart.SelectedDate, dtcTimeEnd.SelectedDate) > 0)
		{
			pageError.ErrorText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Monitoring_InvalidFilterDateOrder));
		}
		else
		{
			base.OnPreRender(e);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((Control)(object)this).Page.ClientScript.RegisterForEventValidation(HiddenDropDownId.UniqueID);
		((Page)(object)this).Render(writer);
	}

	protected override string GetSortExpression()
	{
		if (!string.IsNullOrEmpty(base.UrlSearch))
		{
			return Strings.URLSearchSortExpression;
		}
		return defaultSortExpression;
	}

	protected override DataTable GetDataTable()
	{
		CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
		DataTable dataTable = new DataTable();
		if (string.IsNullOrEmpty(base.UrlSearch) && base.ContentSourceId < 0 && base.StatusTypeId < 0 && base.LastStatusMessageId < 0 && dtcTimeStart.IsDateEmpty && dtcTimeEnd.IsDateEmpty)
		{
			GetURLCountButton.Visible = false;
			URLCountLabel.Style.Remove("display");
			URLCountLabel.Text = Strings.NoResultsMessage;
			URLCountUpdatePanel.Update();
			return dataTable;
		}
		try
		{
			string urlQueryString = string.Empty;
			if (!string.IsNullOrEmpty(base.UrlSearch))
			{
				urlQueryString = base.UrlSearch;
			}
			int num = (((GridView)(object)crawlLogGridView).PageIndex + 2) * ((GridView)(object)crawlLogGridView).PageSize;
			DateTime startDateTime = (dtcTimeStart.IsDateEmpty ? DateTime.MinValue : dtcTimeStart.SelectedDate);
			DateTime endDateTime = (dtcTimeEnd.IsDateEmpty ? DateTime.MaxValue : dtcTimeEnd.SelectedDate);
			dataTable = crawlLog.GetCrawledUrls(getCountOnly: false, num, urlQueryString, IsLike, base.ContentSourceId, base.StatusTypeId, base.LastStatusMessageId, startDateTime, endDateTime);
			if (IsNewQuery)
			{
				IsNewQuery = false;
				GetURLCountButton.Visible = true;
				URLCountLabel.Style.Add("display", "none");
				URLCountLabel.Text = string.Empty;
			}
			if (!string.IsNullOrEmpty(URLCountLabel.Text))
			{
				GetURLCountButton.Visible = false;
				URLCountLabel.Style.Remove("display");
			}
			else if (dataTable.Rows.Count == 0)
			{
				GetURLCountButton.Visible = false;
				URLCountLabel.Style.Add("display", "none");
			}
			else
			{
				GetURLCountButton.Visible = true;
				URLCountLabel.Style.Add("display", "none");
			}
		}
		catch (UriFormatException)
		{
			pageError.ErrorText = StringResourceManager.GetString(LocStringId.LogUrlViewer_ErrorUrlFormatText);
			return dataTable;
		}
		catch (SqlException ex2)
		{
			ULS.SendTraceTag(799383u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetUrlCrawlLogData failed on search service application '{0}'. Error message: {1}", ((SPPersistedObject)base.CurrentSearchApplication).Name, ex2.Message);
			throw ex2;
		}
		dataTable.Columns.Add(new DataColumn(Strings.CrawlTimeStamp, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.ContentSourceName, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.ImageUrl, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.StatusType, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.NavigateUrl, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.TimeStampDocId, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.DisabledMenuItems, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.HiddenMenuItems, typeof(string)));
		SortedList<int, string> contentSourcesByID = crawlLog.GetContentSourcesByID();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (DataRow row in dataTable.Rows)
		{
			string text = (string)row[CrawlLog.Strings.FullUrl];
			if (SearchAdminUtils.CanUseAsLink(text))
			{
				row[Strings.NavigateUrl] = SearchAdminUtils.ConvertToLink(text);
			}
			else
			{
				hashSet.Add(Strings.OpenURLMenuItem);
			}
			row[CrawlLog.Strings.FullUrl] = HttpUtility.UrlDecode(text);
			int num2 = (int)row[CrawlLog.Strings.ContentSourceID];
			if (num2 < 0)
			{
				ULS.SendTraceTag(799384u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLogURLExplorerPage.GetDataTable: Report table has non-UI Content Source {0}.", num2.ToString());
				row.Delete();
				continue;
			}
			int num3 = contentSourcesByID.IndexOfKey(num2);
			if (num3 >= 0)
			{
				row[Strings.ContentSourceName] = contentSourcesByID.Values[num3];
			}
			int result = 0;
			if (!int.TryParse(row[CrawlLog.Strings.ErrorLevel].ToString(), out result))
			{
				result = 0;
			}
			int result2 = 0;
			if (!int.TryParse(row[CrawlLog.Strings.LogLevel].ToString(), out result2))
			{
				result2 = 0;
			}
			bool result3 = false;
			if (!bool.TryParse(row[CrawlLog.Strings.IsDeleted].ToString(), out result3))
			{
				result3 = false;
			}
			int num4 = result;
			if (result3 && result == 0)
			{
				num4 = 3;
			}
			if (result == 2 && result2 == 2)
			{
				num4 = 4;
			}
			switch (num4)
			{
			case 0:
				row[Strings.ImageUrl] = "/_layouts/images/kpidefault-0.gif";
				break;
			case 1:
				row[Strings.ImageUrl] = "/_layouts/images/kpidefault-1.gif";
				break;
			case 2:
				row[Strings.ImageUrl] = "/_layouts/images/kpidefault-2.gif";
				break;
			case 3:
				row[Strings.ImageUrl] = "/_layouts/images/kpipepperalarm-1.gif";
				hashSet.Add(Strings.RecrawlMenuItem);
				hashSet.Add(Strings.RemoveResultMenuItem);
				break;
			case 4:
				row[Strings.ImageUrl] = "/_layouts/images/kpidefault-2.gif";
				break;
			}
			row[Strings.StatusType] = StatusStrings[num4];
			DateTime dateTime = (DateTime)row[CrawlLog.Strings.TimeStampUtc];
			row[Strings.TimeStampDocId] = dateTime.ToString(CrawlLog.Strings.dateTimeFormat, CultureInfo.InvariantCulture) + "," + row[CrawlLog.Strings.URLID].ToString();
			DateTime dateTime2 = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
			row[CrawlLog.Strings.TimeStamp] = dateTime2;
			row[Strings.CrawlTimeStamp] = dateTime2.ToString("g", CultureInfo.CurrentUICulture);
			if (UserVerification.IsAdminWithReadOnlyAccess(base.CurrentSearchApplication))
			{
				hashSet.Add(Strings.RecrawlMenuItem);
				hashSet.Add(Strings.RemoveResultMenuItem);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in hashSet)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(item);
			}
			row[Strings.DisabledMenuItems] = stringBuilder.ToString();
		}
		dataTable.AcceptChanges();
		return dataTable;
	}

	protected override void InitializeGridView(bool isPostBack)
	{
		base.InitializeGridView(isPostBack);
	}

	protected override void ProcessPostBackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			return;
		}
		string[] array = eventArgument.Split(new char[1] { ';' }, 2);
		int num = array.Length;
		if (num > 0)
		{
			string text = array[0];
			string text2 = array[1];
			string empty = string.Empty;
			_ = string.Empty;
			string empty2 = string.Empty;
			switch (text)
			{
			case "recrawl":
			{
				string[] array4 = text2.Split(new char[1] { ';' }, 4);
				empty = array4[1];
				empty2 = array4[3];
				RecrawlDocument(empty, empty2);
				break;
			}
			case "delete":
			{
				string[] array3 = text2.Split(new char[1] { ';' }, 4);
				empty = array3[1];
				empty2 = array3[3];
				RemoveDocumentFromSearchResults(empty, empty2);
				break;
			}
			case "getstatus":
			{
				string[] array2 = text2.Split(new char[1] { ';' }, 4);
				empty = array2[1];
				empty2 = array2[3];
				GetDocumentStatusInSCS(empty, empty2);
				break;
			}
			default:
				ULS.SendTraceTag(799385u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLogURLExplorer.ProcessPostBackEvent()  Unexpected postback command : {0}.", text);
				break;
			}
		}
	}

	private string GetURLCountButton_OnClientClickScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var URLCountLabel = document.getElementById('");
		stringBuilder.Append(URLCountLabel.ClientID);
		stringBuilder.Append("');\r\n                URLCountLabel.innerHTML='");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_CountingURLs_Label)));
		stringBuilder.Append("';");
		stringBuilder.Append(" URLCountLabel.style.display='';");
		stringBuilder.Append("var GetURLCountButton = document.getElementById('");
		stringBuilder.Append(GetURLCountButton.ClientID);
		stringBuilder.Append("');\r\n                GetURLCountButton.style.display='none';");
		return stringBuilder.ToString();
	}

	protected void ButtonFilter_Click(object sender, EventArgs args)
	{
		IsNewQuery = true;
		if (crawlLogGridView != null)
		{
			((GridView)(object)crawlLogGridView).PageIndex = 0;
		}
	}

	protected void GetURLCountButton_Click(object sender, EventArgs args)
	{
		gettingURLCount = true;
		if (string.IsNullOrEmpty(base.UrlSearch) && base.ContentSourceId < 0 && base.StatusTypeId < 0 && base.LastStatusMessageId < 0 && dtcTimeStart.IsDateEmpty && dtcTimeEnd.IsDateEmpty)
		{
			return;
		}
		try
		{
			string urlQueryString = string.Empty;
			if (!string.IsNullOrEmpty(base.UrlSearch))
			{
				urlQueryString = base.UrlSearch;
			}
			DateTime startDateTime = (dtcTimeStart.IsDateEmpty ? DateTime.MinValue : dtcTimeStart.SelectedDate);
			DateTime endDateTime = (dtcTimeEnd.IsDateEmpty ? DateTime.MaxValue : dtcTimeEnd.SelectedDate);
			CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
			int crawledUrlCount = crawlLog.GetCrawledUrlCount(urlQueryString, IsLike, base.ContentSourceId, base.StatusTypeId, base.LastStatusMessageId, startDateTime, endDateTime);
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogViewer_CrawledHostTotalCount_Text), new object[1] { string.Format(CultureInfo.CurrentCulture, "{0:N0}", new object[1] { crawledUrlCount }) });
			URLCountLabel.Text = text;
		}
		catch (UriFormatException)
		{
			pageError.ErrorText = StringResourceManager.GetString(LocStringId.LogUrlViewer_ErrorUrlFormatText);
		}
		catch (SqlException ex2)
		{
			ULS.SendTraceTag(799386u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawledUrlCount failed on search service application '{0}'. Error message: {1}", ((SPPersistedObject)base.CurrentSearchApplication).Name, ex2.Message);
			if (ex2.Number != -2)
			{
				throw ex2;
			}
			URLCountLabel.Text = StringResourceManager.GetString(LocStringId.CrawlLog_Timeout_Error);
		}
		URLCountUpdatePanel.Update();
	}

	private void ContentSourceSelectionChanged()
	{
		if (ContentSourceDropDownList.SelectedIndex > -1 && ContentSourceDropDownList.SelectedItem != null && int.TryParse(ContentSourceDropDownList.SelectedItem.Value, out var result))
		{
			base.ContentSourceId = result;
		}
	}

	private void StatusSelectionChanged()
	{
		if (StatusTypeDropDown.SelectedIndex > -1 && StatusTypeDropDown.SelectedItem != null && int.TryParse(StatusTypeDropDown.SelectedItem.Value, out var result))
		{
			base.StatusTypeId = result;
		}
	}

	private void LastStatusMessageSelectionChanged()
	{
		switch (base.StatusTypeId)
		{
		case 0:
			SetMessageId(SuccessStatusMessageDropDown);
			break;
		case 1:
			SetMessageId(WarningStatusMessageDropDown);
			break;
		case 2:
			SetMessageId(ErrorStatusMessageDropDown);
			break;
		case 3:
			SetMessageId(DeletedStatusMessageDropDown);
			break;
		default:
			SetMessageId(LastStatusMessageDropDown);
			break;
		}
	}

	private void SetMessageId(DropDownList list)
	{
		if (list.SelectedIndex > -1 && list.SelectedItem != null)
		{
			if (int.TryParse(list.SelectedItem.Value, out var result))
			{
				base.LastStatusMessageId = result;
			}
			ControlParameter controlParameter = new ControlParameter();
			controlParameter.Name = "MessageId";
			controlParameter.Type = TypeCode.String;
			controlParameter.ControlID = "LastStatusMessageDropDown";
			controlParameter.PropertyName = "SelectedValue";
			controlParameter.DefaultValue = result.ToString();
		}
	}

	private void PopulateStatusDropDown()
	{
		StatusTypeDropDown.Items.Clear();
		ListItem listItem = new ListItem(StringResourceManager.GetString(LocStringId.Admin_All_Text), "-1");
		listItem.Attributes.Add("title", listItem.Text);
		StatusTypeDropDown.Items.Add(listItem);
		for (int i = 0; i < StatusStrings.Length; i++)
		{
			listItem = new ListItem(StatusStrings[i], i.ToString());
			listItem.Attributes.Add("title", listItem.Text);
			StatusTypeDropDown.Items.Add(listItem);
		}
		StatusTypeDropDown.SelectedIndex = base.StatusTypeId + 1;
		StatusTypeDropDown.Attributes.Add("onchange", $"ChangeStatusMessage('{StatusTypeDropDown.ClientID}');");
		StatusTypeDropDown.Attributes.Add("style", "vertical-align:top;");
	}

	private void PopulateMessageDropDowns()
	{
		LastStatusMessageDropDown.Items.Clear();
		SuccessStatusMessageDropDown.Items.Clear();
		WarningStatusMessageDropDown.Items.Clear();
		ErrorStatusMessageDropDown.Items.Clear();
		DeletedStatusMessageDropDown.Items.Clear();
		ListItem listItem = new ListItem(StringResourceManager.GetString(LocStringId.Admin_All_Text), "-1");
		listItem.Attributes.Add("title", listItem.Text);
		LastStatusMessageDropDown.Items.Add(listItem);
		SuccessStatusMessageDropDown.Items.Add(listItem);
		ErrorStatusMessageDropDown.Items.Add(listItem);
		DeletedStatusMessageDropDown.Items.Add(listItem);
		WarningStatusMessageDropDown.Items.Add(listItem);
		if (base.LastStatusMessageId == -1)
		{
			LastStatusMessageDropDown.SelectedIndex = 0;
			SuccessStatusMessageDropDown.SelectedIndex = 0;
			ErrorStatusMessageDropDown.SelectedIndex = 0;
			WarningStatusMessageDropDown.SelectedIndex = 0;
			DeletedStatusMessageDropDown.SelectedIndex = 0;
		}
		LastStatusMessageDropDown.Attributes.Add("onchange", string.Format(CultureInfo.InvariantCulture, "SetLabelMessage();", new object[1] { LastStatusMessageDropDown.ClientID }));
		SuccessStatusMessageDropDown.Attributes.Add("onchange", string.Format(CultureInfo.InvariantCulture, "SetLabelMessage();", new object[1] { SuccessStatusMessageDropDown.ClientID }));
		ErrorStatusMessageDropDown.Attributes.Add("onchange", string.Format(CultureInfo.InvariantCulture, "SetLabelMessage();", new object[1] { ErrorStatusMessageDropDown.ClientID }));
		WarningStatusMessageDropDown.Attributes.Add("onchange", string.Format(CultureInfo.InvariantCulture, "SetLabelMessage();", new object[1] { WarningStatusMessageDropDown.ClientID }));
		DeletedStatusMessageDropDown.Attributes.Add("onchange", string.Format(CultureInfo.InvariantCulture, "SetLabelMessage();", new object[1] { DeletedStatusMessageDropDown.ClientID }));
		CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
		IDictionary<int, ErrorInfo> seenErrors = crawlLog.GetSeenErrors();
		if (seenErrors.Count < 1)
		{
			return;
		}
		SortedDictionary<string, ErrorInfo> sortedDictionary = new SortedDictionary<string, ErrorInfo>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<int, ErrorInfo> item in seenErrors)
		{
			if (!sortedDictionary.ContainsKey(item.Value.Message))
			{
				sortedDictionary.Add(item.Value.Message, item.Value);
			}
		}
		foreach (KeyValuePair<string, ErrorInfo> item2 in sortedDictionary)
		{
			string message = item2.Value.Message;
			int iD = item2.Value.ID;
			int level = item2.Value.Level;
			_ = item2.Value.MarkDelete;
			ListItem listItem2 = new ListItem(message, iD.ToString(CultureInfo.InvariantCulture));
			listItem2.Attributes.Add("title", message);
			LastStatusMessageDropDown.Items.Add(listItem2);
			if (iD == base.LastStatusMessageId)
			{
				LastStatusMessageDropDown.SelectedIndex = LastStatusMessageDropDown.Items.Count - 1;
			}
			if (iD == ErrorInfo.DeletedByGathererErrorID)
			{
				m_arrDeletedStatusMessageStrings.Add(iD, message);
				DeletedStatusMessageDropDown.Items.Add(listItem2);
				if (iD == base.LastStatusMessageId)
				{
					DeletedStatusMessageDropDown.SelectedIndex = DeletedStatusMessageDropDown.Items.Count - 1;
				}
				continue;
			}
			m_arrStatusMessageStrings.Add(iD, message);
			switch (level)
			{
			case 0:
				SuccessStatusMessageDropDown.Items.Add(listItem2);
				if (iD == base.LastStatusMessageId)
				{
					SuccessStatusMessageDropDown.SelectedIndex = SuccessStatusMessageDropDown.Items.Count - 1;
				}
				break;
			case 1:
				WarningStatusMessageDropDown.Items.Add(listItem2);
				if (iD == base.LastStatusMessageId)
				{
					WarningStatusMessageDropDown.SelectedIndex = WarningStatusMessageDropDown.Items.Count - 1;
				}
				break;
			case 2:
				ErrorStatusMessageDropDown.Items.Add(listItem2);
				if (iD == base.LastStatusMessageId)
				{
					ErrorStatusMessageDropDown.SelectedIndex = ErrorStatusMessageDropDown.Items.Count - 1;
				}
				break;
			}
		}
		switch (base.StatusTypeId)
		{
		case 0:
			LastStatusMessageDropDown.Attributes.Add("style", "display:none");
			ErrorStatusMessageDropDown.Attributes.Add("style", "display:none");
			WarningStatusMessageDropDown.Attributes.Add("style", "display:none");
			DeletedStatusMessageDropDown.Attributes.Add("style", "display:none");
			SuccessStatusMessageDropDown.Attributes.Add("style", "display:");
			HiddenDropDownId.Value = SuccessStatusMessageDropDown.ClientID;
			break;
		case 1:
			LastStatusMessageDropDown.Attributes.Add("style", "display:none");
			SuccessStatusMessageDropDown.Attributes.Add("style", "display:none");
			ErrorStatusMessageDropDown.Attributes.Add("style", "display:none");
			DeletedStatusMessageDropDown.Attributes.Add("style", "display:none");
			WarningStatusMessageDropDown.Attributes.Add("style", "display:");
			HiddenDropDownId.Value = WarningStatusMessageDropDown.ClientID;
			break;
		case 2:
			LastStatusMessageDropDown.Attributes.Add("style", "display:none");
			SuccessStatusMessageDropDown.Attributes.Add("style", "display:none");
			WarningStatusMessageDropDown.Attributes.Add("style", "display:none");
			DeletedStatusMessageDropDown.Attributes.Add("style", "display:none");
			ErrorStatusMessageDropDown.Attributes.Add("style", "display:");
			HiddenDropDownId.Value = ErrorStatusMessageDropDown.ClientID;
			break;
		case 3:
			LastStatusMessageDropDown.Attributes.Add("style", "display:none");
			SuccessStatusMessageDropDown.Attributes.Add("style", "display:none");
			WarningStatusMessageDropDown.Attributes.Add("style", "display:none");
			ErrorStatusMessageDropDown.Attributes.Add("style", "display:none");
			DeletedStatusMessageDropDown.Attributes.Add("style", "display:");
			HiddenDropDownId.Value = DeletedStatusMessageDropDown.ClientID;
			break;
		default:
			SuccessStatusMessageDropDown.Attributes.Add("style", "display:none");
			ErrorStatusMessageDropDown.Attributes.Add("style", "display:none");
			WarningStatusMessageDropDown.Attributes.Add("style", "display:none");
			DeletedStatusMessageDropDown.Attributes.Add("style", "display:none");
			LastStatusMessageDropDown.Attributes.Add("style", "display:");
			HiddenDropDownId.Value = LastStatusMessageDropDown.ClientID;
			break;
		}
	}

	private string GetJavaScript(DropDownList currentSelectionDropDown)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("   \r\n            <script defer language='javascript'>\r\n                function DisableControl(ControlID)\r\n                {\r\n                    var objCtrl = document.getElementById(ControlID);\r\n                    if (objCtrl == null)\r\n                    {\r\n                       return;\r\n                    }       \r\n                    objCtrl.disabled = true;    \r\n                }\r\n                function EnableControl(ControlID)\r\n                {\r\n                    var objCtrl = document.getElementById(ControlID);  \r\n                    if (objCtrl == null)\r\n                    {\r\n                       return;\r\n                    }       \r\n                    objCtrl.disabled = false;    \r\n                }\r\n\r\n                function SetLabelMessage()\r\n                {\r\n                   var hdnId = document.getElementById('");
		stringBuilder.Append(HiddenDropDownId.ClientID);
		stringBuilder.Append("');\r\n                   var ddl = document.getElementById(hdnId.value);\r\n                   if (ddl == null)\r\n                   {\r\n                      return;\r\n                   }       \r\n                   var label = document.getElementById('");
		stringBuilder.Append(StatusMessageLabel.ClientID);
		stringBuilder.Append("');\r\n                    label.innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.LogViewer_StatusMessage_Text)));
		stringBuilder.Append("' + ddl.options[ddl.selectedIndex].text;        \r\n                }   \r\n\r\n                function ChangeStatusMessage(ddlID)\r\n                {    \r\n                   var ddl = document.getElementById(ddlID);\r\n                   if (ddl == null)\r\n                   {\r\n                      return;\r\n                   }\r\n                   var statusID = ddl.selectedIndex;       \r\n                   var hdnId = document.getElementById('");
		stringBuilder.Append(HiddenDropDownId.ClientID);
		stringBuilder.Append("');\r\n                   var allDDL = document.getElementById('");
		stringBuilder.Append(LastStatusMessageDropDown.ClientID);
		stringBuilder.Append("');\r\n                   var sDDL = document.getElementById('");
		stringBuilder.Append(SuccessStatusMessageDropDown.ClientID);
		stringBuilder.Append("');\r\n                   var eDDL = document.getElementById('");
		stringBuilder.Append(ErrorStatusMessageDropDown.ClientID);
		stringBuilder.Append("');\r\n                   var wDDL = document.getElementById('");
		stringBuilder.Append(WarningStatusMessageDropDown.ClientID);
		stringBuilder.Append("');\r\n                   var dDDL = document.getElementById('");
		stringBuilder.Append(DeletedStatusMessageDropDown.ClientID);
		stringBuilder.Append("');\r\n                    if(allDDL != null)\r\n                    {              \r\n                      allDDL.style.display = 'none';\r\n                    }  \r\n                    if(sDDL != null)\r\n                    {              \r\n                      sDDL.style.display = 'none';\r\n                    }  \r\n                    if(eDDL != null)\r\n                    {              \r\n                      eDDL.style.display = 'none';\r\n                    }                          \r\n                    if(wDDL != null)\r\n                    {              \r\n                      wDDL.style.display = 'none';\r\n                    }         \r\n                    if(dDDL != null)\r\n                    {              \r\n                      dDDL.style.display = 'none';\r\n                    }         \r\n                    if(statusID==1)\r\n                    {          \r\n                      if(sDDL != null)\r\n                      {              \r\n                          sDDL.style.display = '';\r\n                          hdnId.value = sDDL.id;\r\n                      }\r\n                    }\r\n                    else if(statusID==2)\r\n                    {\r\n                      if(wDDL != null)\r\n                      {              \r\n                          wDDL.style.display = '';              \r\n                          hdnId.value = wDDL.id;\r\n                      }  \r\n                    }\r\n                    else if(statusID==3 ||statusID==5 ||statusID==6)\r\n                    {\r\n                      if(eDDL != null)\r\n                      {              \r\n                          eDDL.style.display = '';\r\n                          hdnId.value = eDDL.id;\r\n                      }               \r\n                    }\r\n                    else if(statusID==4)\r\n                    {\r\n                      if(dDDL != null)\r\n                      {              \r\n                          dDDL.style.display = '';\r\n                          hdnId.value = dDDL.id;\r\n                      }               \r\n                    }\r\n                    else \r\n                    {\r\n                      if(allDDL != null)\r\n                      {              \r\n                          allDDL.style.display = '';\r\n                          hdnId.value = allDDL.id;\r\n                      }          \r\n                    }\r\n            \r\n                    SetLabelMessage();\r\n                }\r\n            \r\n                if (_spBodyOnLoadFunctionNames == null)\r\n                { \r\n                    _spBodyOnLoadFunctionNames = new Array();\r\n                }\r\n\r\n                _spBodyOnLoadFunctionNames.push('SetLabelMessage');\r\n                var postInProgress = false;\r\n                var deleteConfirmationMessage='");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.LogViewer_DeleteUrlConfirmation)));
		stringBuilder.Append("';\r\n                var serverBusyMessage='");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.LogViewer_ServerBusy)));
		stringBuilder.Append("';\r\n                function RemoveDocumentFromSearchResults(NavUrl,ID)\r\n                {\r\n                    if (!postInProgress)\r\n                    {               \r\n                        if (confirm(deleteConfirmationMessage))\r\n                        {\r\n                             postInProgress=true;\r\n                             __doPostBack('__Page', 'delete;navurl;' + NavUrl + ';id;' + ID);\r\n                        }\r\n                    }\r\n                    else\r\n                    {\r\n                        window.status = serverBusyMessage;\r\n                    }\r\n                }    \r\n        \r\n                function RecrawlDocument(NavUrl,ID)\r\n                {\r\n                    if (!postInProgress)\r\n                    {               \r\n                        postInProgress=true;\r\n                        __doPostBack('__Page', 'recrawl;navurl;' + NavUrl + ';id;' + ID);\r\n                    }\r\n                    else\r\n                    {\r\n                        window.status = serverBusyMessage;\r\n                    }\r\n                }\r\n                function GetDocumentStatusInSCS(NavUrl,ID)\r\n                {\r\n                    if (!postInProgress)\r\n                    {               \r\n                        postInProgress=true;\r\n                        __doPostBack('__Page', 'getstatus;navurl;' + NavUrl + ';id;' + ID);\r\n                    }\r\n                    else\r\n                    {\r\n                        window.status = serverBusyMessage;\r\n                    }\r\n                } \r\n            </script>");
		return stringBuilder.ToString();
	}

	private void SetDateTimeControlProperties(DateTimeControl dtcDateTime)
	{
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		dtcDateTime.LocaleId = (int)regionalSettings.LocaleId;
		dtcDateTime.UseTimeZoneAdjustment = true;
		dtcDateTime.HijriAdjustment = regionalSettings.AdjustHijriDays;
		dtcDateTime.HoursMode24 = regionalSettings.Time24;
		dtcDateTime.FirstDayOfWeek = (int)regionalSettings.FirstDayOfWeek;
		dtcDateTime.FirstWeekOfYear = regionalSettings.FirstWeekOfYear;
		dtcDateTime.ShowWeekNumber = regionalSettings.ShowWeeks;
		dtcDateTime.Calendar = (SPCalendarType)regionalSettings.CalendarType;
	}

	private void RecrawlDocument(string documentURL, string docIDString)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (!int.TryParse(docIDString, out result))
		{
			ULS.SendTraceTag(1599509u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLogURLExplorer.DeleteUrl() Invalid doc ID string {0}", docIDString);
			pageError.Image = (PageLevelErrorImage)0;
			pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_SetRecrawlFailed_Text), documentURL);
			return;
		}
		CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
		if (crawlLog.RecrawlDocument(result))
		{
			pageError.Image = (PageLevelErrorImage)1;
			pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_SetRecrawlSucceeded_Text), documentURL);
		}
		else
		{
			pageError.Image = (PageLevelErrorImage)0;
			pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_SetRecrawlFailed_Text), documentURL);
		}
	}

	private void RemoveDocumentFromSearchResults(string documentURL, string docIDString)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (!int.TryParse(docIDString, out result))
		{
			ULS.SendTraceTag(1599511u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLogURLExplorer.DeleteUrl() Invalid doc ID string {0}", docIDString);
			pageError.Image = (PageLevelErrorImage)0;
			pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_SearchResultRemovalFailed_Text), documentURL);
			return;
		}
		CrawlLog crawlLog = new CrawlLog(GetCurrentSearchApplication(cached: false));
		bool flag = false;
		try
		{
			flag = crawlLog.RemoveDocumentFromSearchResults(result);
		}
		catch (UpdatedConcurrencyException)
		{
			flag = crawlLog.RemoveDocumentFromSearchResults(result);
			ULS.SendTraceTag(799389u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CrawlLogURLExplorer.DeleteUrl() - UpdatedConcurrencyException in '{0}'.", ((SPPersistedObject)GetCurrentSearchApplication(cached: false)).Name);
		}
		if (flag)
		{
			pageError.Image = (PageLevelErrorImage)1;
			pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_SearchResultRemovalSucceeded_Text), documentURL);
		}
		else
		{
			pageError.Image = (PageLevelErrorImage)0;
			pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_SearchResultRemovalFailed_Text), documentURL);
		}
	}

	private void GetDocumentStatusInSCS(string documentURL, string docIDString)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (!int.TryParse(docIDString, out result))
		{
			ULS.SendTraceTag(18911878u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLogURLExplorer.GetDocumentStatusInSCS() Invalid doc ID string {0}", docIDString);
			pageError.Image = (PageLevelErrorImage)0;
			pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_GetStatusInSCSFailed_Text), documentURL);
			return;
		}
		CrawlLog crawlLog = new CrawlLog(GetCurrentSearchApplication(cached: false));
		bool indexing = false;
		bool searchable = false;
		bool flag = false;
		try
		{
			flag = crawlLog.GetDocumentStatusInSCS(result, out indexing, out searchable);
		}
		catch (UpdatedConcurrencyException)
		{
			flag = crawlLog.GetDocumentStatusInSCS(result, out indexing, out searchable);
		}
		if (flag)
		{
			pageError.Image = (PageLevelErrorImage)1;
			if (indexing && !searchable)
			{
				pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_GetStatusInSCSSucceededIndexing_Text), documentURL);
			}
			else if (indexing && searchable)
			{
				pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_GetStatusInSCSSucceededIndexingSearchable_Text), documentURL);
			}
			else if (!indexing && searchable)
			{
				pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_GetStatusInSCSSucceededSearchable_Text), documentURL);
			}
			else
			{
				pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_GetStatusInSCSSucceededNotFound_Text), documentURL);
			}
		}
		else
		{
			pageError.Image = (PageLevelErrorImage)0;
			pageError.ErrorText = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_URLExplorerPage_GetStatusInSCSFailed_Text), documentURL);
		}
	}
}
