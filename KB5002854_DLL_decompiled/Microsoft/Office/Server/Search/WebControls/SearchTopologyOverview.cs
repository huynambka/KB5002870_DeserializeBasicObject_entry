using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

public class SearchTopologyOverview : SearchAdminDashboardWebPart
{
	private class ComponentStatusTemplate : ITemplate
	{
		private readonly string dataColumnNameComponentCount;

		private readonly string dataColumnNameComponentState;

		public ComponentStatusTemplate(string dataColumnNameComponentCount, string dataColumnNameComponentState)
		{
			this.dataColumnNameComponentCount = dataColumnNameComponentCount;
			this.dataColumnNameComponentState = dataColumnNameComponentState;
		}

		public void InstantiateIn(Control container)
		{
			Image image = new Image();
			image.DataBinding += BindImage;
			container.Controls.Add(image);
			Label label = new Label();
			label.DataBinding += BindLabel;
			container.Controls.Add(label);
		}

		private void BindImage(object sender, EventArgs e)
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected I4, but got Unknown
			Image image = (Image)sender;
			GridViewRow gridViewRow = (GridViewRow)image.NamingContainer;
			uint num = (uint)DataBinder.Eval(gridViewRow.DataItem, dataColumnNameComponentCount);
			HealthCheckState val = (HealthCheckState)DataBinder.Eval(gridViewRow.DataItem, dataColumnNameComponentState);
			if (num != 0)
			{
				HealthCheckState val2 = val;
				string imageUrl = (val2 - 1) switch
				{
					0 => "_layouts/15/images/componentactive.png", 
					1 => "_layouts/15/images/componentdegraded.png", 
					_ => "_layouts/15/images/componenterror.png", 
				};
				image.ImageAlign = ImageAlign.Bottom;
				image.ImageUrl = imageUrl;
			}
			else
			{
				image.Visible = false;
			}
		}

		private void BindLabel(object sender, EventArgs e)
		{
			Label label = (Label)sender;
			GridViewRow gridViewRow = (GridViewRow)label.NamingContainer;
			uint num = (uint)DataBinder.Eval(gridViewRow.DataItem, dataColumnNameComponentCount);
			if (num > 1)
			{
				label.Text = $"({num})";
			}
			else
			{
				label.Visible = false;
			}
		}
	}

	private SPGridView topologyComponentGridView;

	private SPGridView topologyDatabaseGridView;

	private bool failedToRetrieveStates;

	protected override bool AllowPaging => false;

	protected override bool HasMorePages => false;

	protected override uint TotalPages => 1u;

	protected override string[] GetHeaders()
	{
		return new string[0];
	}

	protected override int GetColumnSpan()
	{
		return 1;
	}

	protected override void BindContentToTable(int pageNumber, Table contentTable)
	{
		SearchServiceApplication currentSearchApplication = SearchApplicationAdminPageBase.GetCurrentSearchApplication(HttpContext.Current.Request, cached: false);
		int rowIndex = 0;
		if (currentSearchApplication.SearchTopologyManager.IsAnyTopologyActivationInProgress)
		{
			TableRow tableRow = CreateTableRow(rowIndex++);
			contentTable.Rows.Add(tableRow);
			TableCell tableCell = CreateTableCell();
			tableCell.HorizontalAlign = HorizontalAlign.Left;
			tableRow.Cells.Add(tableCell);
			tableCell.ID = ((Control)(object)this).ID + "__SearchTopologyWebPart_Warning_Label";
			Label label = new Label();
			label.Text = StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_TopologyActivationInProgress);
			tableCell.Controls.Add(label);
		}
		TableRow tableRow2 = CreateTableRow(rowIndex++);
		contentTable.Rows.Add(tableRow2);
		TableCell tableCell2 = CreateTableCell();
		tableRow2.Cells.Add(tableCell2);
		tableCell2.ID = ((Control)(object)this).ID + "__SearchTopologyWebPart_Component_GridView";
		PopulateComponentGridView();
		if (!failedToRetrieveStates)
		{
			tableCell2.Controls.Add((Control)(object)topologyComponentGridView);
		}
		else
		{
			TableRow tableRow3 = CreateTableRow(rowIndex);
			contentTable.Rows.Add(tableRow3);
			TableCell tableCell3 = CreateTableCell();
			tableCell3.HorizontalAlign = HorizontalAlign.Left;
			tableRow3.Cells.Add(tableCell3);
			tableCell3.ID = ((Control)(object)this).ID + "__SearchTopologyWebPart_Health_Warning_Label";
			Label label2 = new Label();
			label2.Text = StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_FailedToRetrieveComponentStates);
			tableCell3.Controls.Add(label2);
		}
		TableRow tableRow4 = CreateTableRow(rowIndex++);
		contentTable.Rows.Add(tableRow4);
		TableCell tableCell4 = CreateTableCell();
		tableCell4.Controls.Add(new LiteralControl("<br />"));
		tableRow4.Cells.Add(tableCell4);
		TableRow tableRow5 = CreateTableRow(rowIndex);
		contentTable.Rows.Add(tableRow5);
		TableCell tableCell5 = CreateTableCell();
		tableRow5.Cells.Add(tableCell5);
		tableCell5.ID = ((Control)(object)this).ID + "__SearchTopologyWebPart_Database_GridView";
		PopulateDatabaseGridView();
		tableCell5.Controls.Add((Control)(object)topologyDatabaseGridView);
	}

	protected void TopologyComponentGridView_DataBound(object sender, EventArgs e)
	{
		GridView gridView = (GridView)sender;
		Table table = (Table)gridView.Controls[0];
		Unit width = new Unit(70.0, UnitType.Pixel);
		Unit width2 = new Unit(200.0, UnitType.Pixel);
		Unit width3 = new Unit(25.0, UnitType.Pixel);
		GridViewRow gridViewRow = new GridViewRow(0, -1, DataControlRowType.Header, DataControlRowState.Normal);
		for (int i = 0; i < 6; i++)
		{
			TableHeaderCell tableHeaderCell = new TableHeaderCell();
			tableHeaderCell.Text = table.Rows[0].Cells[i].Text;
			tableHeaderCell.RowSpan = 2;
			tableHeaderCell.CssClass = "ms-vh2-nofilter ms-vh2-gridview";
			tableHeaderCell.Style.Add("vertical-align", "middle");
			tableHeaderCell.Style.Add("white-space", "pre-wrap");
			if (i == 0)
			{
				tableHeaderCell.Width = width2;
			}
			else
			{
				tableHeaderCell.Width = width;
				tableHeaderCell.Style.Add("text-align", "center");
			}
			gridViewRow.Cells.Add(tableHeaderCell);
		}
		TableHeaderCell tableHeaderCell2 = new TableHeaderCell();
		tableHeaderCell2.ColumnSpan = gridView.Columns.Count - 6;
		tableHeaderCell2.Text = StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_IndexPartition_ColHeader);
		tableHeaderCell2.CssClass = "ms-vh2-nofilter ms-vh2-gridview";
		tableHeaderCell2.Style.Add("text-align", "center");
		tableHeaderCell2.Style.Add("vertical-align", "bottom");
		int num = 0;
		for (int j = 0; j < gridView.Columns.Count - 6; j++)
		{
			num = (int)((double)num + width3.Value);
		}
		tableHeaderCell2.Width = new Unit(Math.Max(num, width.Value), UnitType.Pixel);
		gridViewRow.Cells.Add(tableHeaderCell2);
		table.Rows.AddAt(0, gridViewRow);
		table.Rows[0].ApplyStyle(table.Rows[1].ControlStyle);
		for (int num2 = 5; num2 >= 0; num2--)
		{
			table.Rows[1].Cells.RemoveAt(num2);
		}
		for (int k = 0; k < gridView.Columns.Count - 6; k++)
		{
			table.Rows[1].Cells[k].Width = width3;
			table.Rows[1].Cells[k].Style.Add("text-align", "center");
			table.Rows[1].Cells[k].CssClass = "ms-vh2-nofilter ms-vh2-gridview";
		}
	}

	private IDictionary<Guid, HealthCheckState> GetComponentStates(SearchServiceApplication searchApplication)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			IDictionary<Guid, HealthCheckState> dictionary = new Dictionary<Guid, HealthCheckState>();
			IEnumerable<ISearchComponent> components = searchApplication.ActiveTopology.GetComponents();
			SystemClient systemClient = searchApplication.GetSystemClient();
			try
			{
				IAdminServiceManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAdminServiceManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "AdminService");
				using (managementAgentClient as IDisposable)
				{
					IEnumerable<HealthCheckInfo> enumerable = managementAgentClient.SystemInfo();
					foreach (HealthCheckInfo healthCheckInfo in enumerable)
					{
						Func<ISearchComponent, bool> predicate = (ISearchComponent c) => c.Name.Equals(healthCheckInfo.Name);
						ISearchComponent searchComponent = components.SingleOrDefault(predicate);
						if (searchComponent != null)
						{
							dictionary[searchComponent.ComponentId] = healthCheckInfo.State;
						}
					}
				}
			}
			finally
			{
				((IDisposable)systemClient)?.Dispose();
			}
			IEnumerable<Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent> enumerable2 = searchApplication.ActiveTopology.GetComponents().OfType<Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent>();
			CrawlComponentCollection crawlComponents = searchApplication.CrawlComponents;
			foreach (Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent crawlComponent in enumerable2)
			{
				Guid componentId = crawlComponent.ComponentId;
				Func<Microsoft.Office.Server.Search.Administration.CrawlComponent, bool> predicate2 = (Microsoft.Office.Server.Search.Administration.CrawlComponent c) => c.ServerId.Equals(crawlComponent.ServerId);
				dictionary[componentId] = SearchAdminUtils.GetSearchCrawlState(crawlComponents.SingleOrDefault(predicate2).State);
			}
			return dictionary;
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2118536u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ex3.ToString());
		}
		failedToRetrieveStates = true;
		return null;
	}

	private void PopulateComponentGridView()
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		topologyComponentGridView = CreateTopologyGridView();
		((BaseDataBoundControl)(object)topologyComponentGridView).DataBound += TopologyComponentGridView_DataBound;
		BoundField boundField = new BoundField();
		boundField.HeaderText = StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_ServerName_ColHeader);
		boundField.DataField = "ServerName";
		boundField.HeaderStyle.HorizontalAlign = ((!CultureInfo.CurrentCulture.TextInfo.IsRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		boundField.ItemStyle.HorizontalAlign = ((!CultureInfo.CurrentCulture.TextInfo.IsRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		((GridView)(object)topologyComponentGridView).Columns.Add(boundField);
		AddTemplateField("adminCount", "adminComponentState", StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_Admin_ColHeader));
		AddTemplateField("crawlerCount", "crawlComponentState", StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_Crawler_ColHeader));
		AddTemplateField("contentProcessingCount", "contentProcessingComponentState", StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_ContentProcessing_ColHeader));
		AddTemplateField("analyticsProcessingEngineCount", "analyticsProcessingComponentState", StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_AnalyticsProcessing_ColHeader));
		AddTemplateField("queryProcessingCount", "queryProcessingComponentState", StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_QueryProcessing_ColHeader));
		SearchServiceApplication searchApp = SearchApplicationAdminPageBase.GetCurrentSearchApplication(HttpContext.Current.Request, cached: false);
		ISearchTopology activeTopology = searchApp.ActiveTopology;
		CreateIndexPartitionColumns(activeTopology.GetComponents());
		IDictionary<Guid, HealthCheckState> componentStateMapping = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			componentStateMapping = GetComponentStates(searchApp);
		});
		if (componentStateMapping != null)
		{
			SearchTopologyComponentData searchTopologyComponentData = new SearchTopologyComponentData(activeTopology.GetComponents(), componentStateMapping);
			searchTopologyComponentData.PopulateComponentColumns();
			searchTopologyComponentData.PopulateIndexPartitionColumns();
			searchTopologyComponentData.ComponentDataTable.DefaultView.Sort = "ServerName ASC";
			((BaseDataBoundControl)(object)topologyComponentGridView).DataSource = searchTopologyComponentData.ComponentDataTable;
			((Control)(object)topologyComponentGridView).DataBind();
		}
	}

	private void AddTemplateField(string columnNameComponentCount, string columnNameComponentState, string colHeader)
	{
		TemplateField templateField = new TemplateField();
		templateField.ItemTemplate = new ComponentStatusTemplate(columnNameComponentCount, columnNameComponentState);
		templateField.HeaderText = colHeader;
		templateField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		((GridView)(object)topologyComponentGridView).Columns.Add(templateField);
	}

	private void CreateIndexPartitionColumns(IEnumerable<ISearchComponent> searchComponents)
	{
		for (uint num = 0u; num <= SearchTopologyComponentData.GetMaximumIndexPartitionOrdinal(searchComponents); num++)
		{
			string dataColumnNameComponentCount = $"indexPartition{num}Count";
			string dataColumnNameComponentState = $"indexComponent{num}State";
			TemplateField templateField = new TemplateField();
			templateField.ItemTemplate = new ComponentStatusTemplate(dataColumnNameComponentCount, dataColumnNameComponentState);
			templateField.HeaderText = num.ToString();
			templateField.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
			((GridView)(object)topologyComponentGridView).Columns.Add(templateField);
		}
	}

	private void PopulateDatabaseGridView()
	{
		topologyDatabaseGridView = CreateTopologyGridView();
		AddDatabaseBoundField(StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_DatabaseServerName_ColHeader), "databaseServerName");
		AddDatabaseBoundField(StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_DatabaseType_ColHeader), "databaseType");
		AddDatabaseBoundField(StringResourceManager.GetString(LocStringId.SearchTopologyWizard_TopologyOverview_DatabaseName_ColHeader), "databaseName");
		SearchServiceApplication currentSearchApplication = SearchApplicationAdminPageBase.GetCurrentSearchApplication(HttpContext.Current.Request, cached: false);
		SearchTopologyDatabaseData searchTopologyDatabaseData = new SearchTopologyDatabaseData(new TopologySettings(currentSearchApplication));
		searchTopologyDatabaseData.PopulateDatabaseData();
		((BaseDataBoundControl)(object)topologyDatabaseGridView).DataSource = searchTopologyDatabaseData.DatabaseDataTable;
		((Control)(object)topologyDatabaseGridView).DataBind();
	}

	private void AddDatabaseBoundField(string headerText, string dataField)
	{
		BoundField boundField = new BoundField();
		boundField.HeaderText = headerText;
		boundField.DataField = dataField;
		boundField.HeaderStyle.HorizontalAlign = ((!CultureInfo.CurrentCulture.TextInfo.IsRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		boundField.ItemStyle.HorizontalAlign = ((!CultureInfo.CurrentCulture.TextInfo.IsRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		((GridView)(object)topologyDatabaseGridView).Columns.Add(boundField);
	}

	private SPGridView CreateTopologyGridView()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPGridView val = new SPGridView();
		((GridView)(object)val).AutoGenerateColumns = false;
		((GridView)(object)val).AllowSorting = false;
		val.AllowGrouping = false;
		((Control)(object)val).EnableViewState = false;
		((GridView)(object)val).AlternatingRowStyle.CssClass = "ms-alternatingstrong";
		return val;
	}
}
