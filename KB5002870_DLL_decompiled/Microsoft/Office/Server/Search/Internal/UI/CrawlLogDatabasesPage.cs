using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CrawlLogDatabasesPage : CrawlLogPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected Literal StatusMessageLiteral;

	protected Literal ErrorsLiteral;

	protected Literal EstimateLiteral;

	protected Literal ActionLiteral;

	protected InputFormButtonSection ControlsSection;

	protected InputFormButtonAtBottom OKButton;

	protected InputFormButtonAtBottom CancelButton;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	internal Dictionary<Guid, CrawlDatabaseInfo> currentCrawlDatabases;

	internal Dictionary<Guid, CrawlDatabaseInfo> proposedCrawlDatabases;

	public static string PageUrl => "CrawlLogDatabases.aspx";

	protected override void OnLoad(EventArgs e)
	{
		SetActiveToolbar(CrawlLogPageType.DatabasesPage);
		pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_Title), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		defaultSortExpression = $"{CrawlLog.Strings.CrawlDBName} {CrawlLog.Strings.SortOrder_Ascending}";
		emptyDataText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesGridview_EmptyDataText));
		((Control)(object)crawlLogGridView).Visible = true;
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
		base.OnPreRender(e);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		StatusMessageLiteral.Text = string.Empty;
		ErrorsLiteral.Text = string.Empty;
		EstimateLiteral.Text = string.Empty;
		ActionLiteral.Text = string.Empty;
		((Control)(object)ControlsSection).Visible = false;
		if (UserVerification.IsAdminWithReadOnlyAccess(base.CurrentSearchApplication))
		{
			return;
		}
		proposedCrawlDatabases = new Dictionary<Guid, CrawlDatabaseInfo>();
		IDictionary<int, CrawlDatabasePartitionInfo> dictionary = new Dictionary<int, CrawlDatabasePartitionInfo>();
		foreach (CrawlDatabaseInfo value in currentCrawlDatabases.Values)
		{
			CrawlDatabaseInfo crawlDatabaseInfo = value.Clone();
			proposedCrawlDatabases.Add(crawlDatabaseInfo.ID, crawlDatabaseInfo);
			foreach (CrawlDatabasePartitionInfo partition in crawlDatabaseInfo.Partitions)
			{
				if (!dictionary.ContainsKey(partition.ID))
				{
					dictionary.Add(partition.ID, partition);
				}
			}
		}
		PartitionChangeController partitionChangeController = new PartitionChangeController(base.CurrentSearchApplication);
		PartitionChangeType changeType = partitionChangeController.GetChangeType();
		if (changeType != PartitionChangeType.None && changeType != PartitionChangeType.Move)
		{
			return;
		}
		if (changeType == PartitionChangeType.Move)
		{
			PartitionMoveStateAccessor partitionMoveStateAccessor = new PartitionMoveStateAccessor(base.CurrentSearchApplication);
			List<PartitionMove> partitionMoveStates = partitionMoveStateAccessor.GetPartitionMoveStates();
			switch ((PartitionMoveJobState)partitionChangeController.GetChangeState(PartitionChangeType.Move))
			{
			case PartitionMoveJobState.WaitingForJob:
				StatusMessageLiteral.Visible = true;
				StatusMessageLiteral.Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_StatusMessage_Waiting);
				break;
			case PartitionMoveJobState.Executing:
			{
				int num3 = 0;
				int num4 = 0;
				TimeSpan timeSpan2 = new TimeSpan(0L);
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (PartitionMove item in partitionMoveStates)
				{
					num4 += item.DocumentCount;
					num3 += item.CurrentWorkItemStatus.PercentProgress * item.DocumentCount / 100;
					timeSpan2 = timeSpan2.Add(item.CurrentWorkItemStatus.TimeToCompletion);
					if (item.CurrentWorkItemStatus.State == WorkItemState.Failed)
					{
						stringBuilder2.AppendLine(string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_FormatString_RetryErrorMessage), item.DocumentCount, item.CurrentWorkItemStatus.Message));
					}
				}
				StatusMessageLiteral.Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_StatusMessage_Executing);
				ErrorsLiteral.Text = string.Empty;
				if (stringBuilder2.Length > 0)
				{
					ErrorsLiteral.Text = stringBuilder2.ToString();
				}
				string arg3 = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_FormatString_CurrentRebalanceStatus), (int)((double)num3 / (double)num4 * 100.0), num3, num4);
				string arg4 = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_FormatString_CurrentExecutionEstimate), timeSpan2.ToString("g", CultureInfo.CurrentUICulture));
				EstimateLiteral.Text = $"{arg3} {arg4}";
				ActionLiteral.Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_ActionMessage_ClickCancelToStop);
				((Control)(object)ControlsSection).Visible = true;
				((Control)(object)OKButton).Visible = false;
				((Control)(object)CancelButton).Visible = true;
				((Button)(object)CancelButton).Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_ButtonText_Stop);
				break;
			}
			case PartitionMoveJobState.Stopping:
			{
				int num = 0;
				int num2 = 0;
				TimeSpan timeSpan = new TimeSpan(0L);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (PartitionMove item2 in partitionMoveStates)
				{
					if (item2.Location != PartitionLocation.Source || item2.CurrentWorkItemStatus.State != WorkItemState.Complete || item2.CurrentWorkItemType != WorkItemType.None)
					{
						num2 += item2.DocumentCount;
						num += item2.CurrentWorkItemStatus.PercentProgress * item2.DocumentCount / 100;
						timeSpan.Add(item2.CurrentWorkItemStatus.TimeToCompletion);
						if (item2.CurrentWorkItemStatus.State == WorkItemState.Failed)
						{
							stringBuilder.AppendLine(string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_FormatString_RetryErrorMessage), item2.DocumentCount, item2.CurrentWorkItemStatus.Message));
						}
					}
				}
				StatusMessageLiteral.Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_StatusMessage_Cancelling);
				ErrorsLiteral.Text = string.Empty;
				if (stringBuilder.Length > 0)
				{
					ErrorsLiteral.Text = stringBuilder.ToString();
				}
				string arg = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_FormatString_CurrentRebalanceStatus), num / num2 * 100, num, num2);
				string arg2 = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_FormatString_CurrentStoppingEstimate), timeSpan.ToString("g", CultureInfo.CurrentUICulture));
				EstimateLiteral.Text = $"{arg} {arg2}";
				ActionLiteral.Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_ActionMessage_CurrentlyCancelling);
				break;
			}
			case PartitionMoveJobState.WaitingForDeleteJob:
				break;
			}
			return;
		}
		RebalancerConfiguration config = RebalancerConfiguration.ReadFromRegistry(base.CurrentSearchApplication);
		Rebalancer rebalancer = new Rebalancer(base.CurrentSearchApplication, config);
		List<CrawlDatabaseInfo> crawlDatabases = new List<CrawlDatabaseInfo>(currentCrawlDatabases.Values);
		if (!rebalancer.CrawlStoresAreUnbalanced(crawlDatabases))
		{
			return;
		}
		List<CrawlDatabaseInfo> crawlDatabases2 = new List<CrawlDatabaseInfo>(proposedCrawlDatabases.Values);
		List<PartitionMove> list = rebalancer.Rebalance(crawlDatabases2);
		if (list.Count == 0)
		{
			return;
		}
		StatusMessageLiteral.Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_StatusMessage_CrawlStoresUnbalanced);
		TimeSpan timeSpan3 = new TimeSpan(0L);
		int num5 = 0;
		foreach (PartitionMove item3 in list)
		{
			timeSpan3 += item3.CurrentWorkItemStatus.TimeToCompletion;
			num5 += item3.DocumentCount;
		}
		EstimateLiteral.Text = string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_FormatString_ProposedEstimate), num5, timeSpan3.ToString("g"));
		if (SearchAdminUtils.IsTopologyChangeInProgress(base.CurrentSearchApplication))
		{
			ActionLiteral.Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_ActionMessage_TopologyChangeInProgress);
			return;
		}
		ActionLiteral.Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_ActionMessage_ClickRebalanceToStart);
		((Control)(object)ControlsSection).Visible = true;
		((Control)(object)OKButton).Visible = true;
		((Button)(object)OKButton).Text = StringResourceManager.GetString(LocStringId.CrawlLog_DatabasesPage_ButtonText_Rebalance);
		((Control)(object)CancelButton).Visible = false;
	}

	protected override void InitializeGridView(bool isPostBack)
	{
		SetSPGridViewProperties();
		if (!isPostBack)
		{
			DataTable dataTable = GetDataTable();
			DataView defaultView = dataTable.DefaultView;
			if (defaultView.Count > 0)
			{
				defaultView.Sort = GetSortExpression();
			}
			if (defaultView.Count > 0)
			{
				defaultView.Sort = GetSortExpression();
			}
			((BaseDataBoundControl)(object)crawlLogGridView).DataSource = defaultView;
			((Control)(object)crawlLogGridView).DataBind();
			crawlLogGridView.DataBoundHasBeenRaised = true;
			if (PagingToolBar != null && Pager != null)
			{
				((Control)(object)Pager).Visible = crawlLogGridView != null && (((GridView)(object)crawlLogGridView).PageIndex > 0 || ((GridView)(object)crawlLogGridView).PageIndex < ((GridView)(object)crawlLogGridView).PageCount - 1);
			}
			if (PagingToolBar1 != null && Pager1 != null)
			{
				((Control)(object)Pager1).Visible = crawlLogGridView != null && (((GridView)(object)crawlLogGridView).PageIndex > 0 || ((GridView)(object)crawlLogGridView).PageIndex < ((GridView)(object)crawlLogGridView).PageCount - 1);
			}
		}
	}

	protected override DataTable GetDataTable()
	{
		CrawlDatabaseInfoAccessor crawlDatabaseInfoAccessor = new CrawlDatabaseInfoAccessor(base.CurrentSearchApplication);
		currentCrawlDatabases = crawlDatabaseInfoAccessor.GetCrawlDatabaseInfo();
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("CrawlDBName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("DocumentCount", typeof(int)));
		foreach (CrawlDatabaseInfo value in currentCrawlDatabases.Values)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["CrawlDBName"] = value.Name;
			dataRow["DocumentCount"] = value.DocumentCount;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	protected override void SetSPGridViewProperties()
	{
		crawlLogGridView.AllowGrouping = false;
		((GridView)(object)crawlLogGridView).AllowSorting = true;
		((GridView)(object)crawlLogGridView).AutoGenerateColumns = false;
		((Control)(object)crawlLogGridView).EnableViewState = false;
		((GridView)(object)crawlLogGridView).PageIndexChanging += base.PageIndexChanging;
		((GridView)(object)crawlLogGridView).PagerSettings.Mode = PagerButtons.Numeric;
		((GridView)(object)crawlLogGridView).PagerSettings.PageButtonCount = 10;
		((GridView)(object)crawlLogGridView).Sorting += base.SortGridView;
	}

	protected void OnClickRedistribute(object sender, EventArgs e)
	{
		PartitionChangeController partitionChangeController = new PartitionChangeController(base.CurrentSearchApplication);
		if (!partitionChangeController.RegisterPartitionChange(PartitionChangeType.Move, 0, out var failureMessage).HasValue)
		{
			ActionLiteral.Text = SPHttpUtility.HtmlEncode(failureMessage);
		}
		else
		{
			SPUtility.Redirect(FormatPageUrlWithSSAId("CrawlLogDatabases.aspx"), (SPRedirectFlags)65, HttpContext.Current);
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		PartitionChangeController partitionChangeController = new PartitionChangeController(base.CurrentSearchApplication);
		partitionChangeController.SetChangeState(PartitionChangeType.Move, 3);
		SPUtility.Redirect(FormatPageUrlWithSSAId("CrawlLogDatabases.aspx"), (SPRedirectFlags)65, HttpContext.Current);
	}
}
