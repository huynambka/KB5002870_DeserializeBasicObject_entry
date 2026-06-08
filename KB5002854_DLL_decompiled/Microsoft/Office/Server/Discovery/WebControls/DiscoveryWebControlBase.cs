using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.WebControls;

[DefaultProperty("Text")]
[ToolboxData("<{0}:DiscoverySourcesWebControl runat=server></{0}:DiscoverySourcesWebControl>")]
public abstract class DiscoveryWebControlBase : WebControl, INamingContainer
{
	private const char SelectedSourceSeparator = ',';

	internal const string SharePointDPString = "Discovery_Sharepoint";

	internal const string SharePointStatsDPString = "Discovery_Sharepoint_Stats";

	internal const string ExchangeDPString = "Discovery_Exchange";

	internal const string ExchangeStatsDPString = "Discovery_Exchange_Stats";

	internal const string DiscoverySources = "Discovery_Sources";

	internal const string DiscoverySourceValidationQuery = "Discovery_Source_Query";

	private const string DiscoverySourcesDisplay = "Discovery_Sources_Display";

	private const string HiddenConstraints = "HiddenConstraints";

	internal const string DiscoveryProperties = "Discovery_Properties";

	internal const string SharePointDPSourcesXmlString = "Discovery_Sharepoint_Xml";

	internal const string DiscoverySourcesCount = "Discovery_Sources_Count";

	internal const string DiscoverySourcesAdvancedSearchInfo = "Discovery_Sources_AdvancedSearch_Info";

	internal const string DiscoverySourcesSearchEverything = "Discovery_Sources_Search_Everything";

	private const string Items = "Items";

	private const string Size = "Size";

	private const string CellType = "CellType";

	internal const char propertyBagDelimiter = '~';

	private HtmlGenericControl m_controlContainer;

	private HtmlGenericControl m_topItemsMessageContainer;

	private HtmlTable m_dataTable;

	private HtmlTable m_totalTable;

	private HiddenField m_itemCount;

	private HiddenField m_sizeTotal;

	private HiddenField m_sharePointQuery;

	private HiddenField m_sharePointSourcesXml;

	private HiddenField m_originalSharePointQuery;

	private HiddenField m_exchangeQuery;

	private HiddenField m_exchangeDisplayQuery;

	private HiddenField m_numberOfSPSources;

	private HiddenField m_numberOfExSources;

	private HiddenField m_searchEverythingOnSP;

	private HiddenField m_searchEverythingOnEX;

	private HiddenField m_sharePointSourceIdControl;

	private HiddenField m_exchangeSourceIdControl;

	private HiddenField m_discoverySearchInfoControl;

	private HiddenField m_disableSearchOnSourcesChange;

	private HiddenField m_disableSearchOnInitialLoad;

	private HiddenField m_disableSearchOnRefinersChange;

	private HiddenField m_enableSearchEverything;

	private HiddenField m_disableGroupMembershipExpansion;

	private HiddenField m_discoveryType;

	private HiddenField m_discoverySiteId;

	private HiddenField m_discoveryCaseId;

	private HiddenField m_discoverySourceOption;

	private HiddenField m_selectedExchangeLocationIds;

	private HiddenField m_selectedSharepointLocationIds;

	private int m_numberOfSPSourcesCount;

	private int m_numberOfExSourcesCount;

	private int m_itemId = -1;

	private DiscoveryTypeOption discoveryTypeOption;

	private List<int> selectedExchangeLocations;

	private List<int> selectedSharepointLocations;

	protected HiddenField m_newSources;

	protected HiddenField m_selectionType;

	protected HiddenField m_addSourcesPropertyBag;

	protected Case m_currentCase;

	public DiscoveryTypeOption DiscoveryType
	{
		get
		{
			return discoveryTypeOption;
		}
		set
		{
			discoveryTypeOption = value;
		}
	}

	private string ManageUrl
	{
		get
		{
			Control parent = Parent;
			string text = string.Empty;
			while (parent != null)
			{
				if (parent is UpdatePanel)
				{
					text = parent.ClientID;
					break;
				}
				parent = parent.Parent;
			}
			return "javascript:Discovery.SourcePickerControl.openNewSourcesDialog('" + text + "','" + m_newSources.ClientID + "','" + m_selectionType.ClientID + "','" + m_addSourcesPropertyBag.ClientID + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(ManageSourcesUrl.AbsoluteUri) + "'); return false;";
		}
	}

	protected abstract string TooManySourcesErrorMessage { get; }

	protected abstract string ManageSourcesLink { get; }

	protected abstract string NoSourcesSelectedMessage { get; }

	protected abstract Uri ManageSourcesUrl { get; }

	protected abstract string TableCss { get; }

	protected abstract string ContainerCss { get; }

	protected abstract SourceManagementType InitialSourceManagement { get; }

	protected abstract string InitialQuery { get; }

	protected abstract List<int> InitialSelection { get; }

	protected abstract bool IncludePreservationStatus { get; }

	protected abstract bool ShowSourceType { get; }

	protected virtual bool ShowItems => true;

	protected virtual bool ShowSize => true;

	protected abstract double InitialTotalItemCount { get; }

	protected abstract double InitialTotalSizeCount { get; }

	protected abstract Guid SharePointSourceId { get; }

	protected abstract string SharePointFilters { get; }

	protected abstract string SharePointQuery { get; }

	protected virtual string SharePointSourcesXml => string.Empty;

	protected abstract Guid ExchangeSourceId { get; }

	protected abstract string ExchangeFilters { get; }

	protected abstract string ExchangeQuery { get; }

	protected virtual Dictionary<string, string> AddSourcesPropertyBag => new Dictionary<string, string>();

	protected virtual string ExchangeQueryForDisplay => ExchangeQuery;

	protected virtual string SourcesAdvancedSearchInfo => string.Empty;

	public int TotalCount
	{
		get
		{
			if (!int.TryParse(m_itemCount.Value, out var result))
			{
				return 0;
			}
			return result;
		}
	}

	public double TotalSize
	{
		get
		{
			if (double.TryParse(m_sizeTotal.Value, out var result))
			{
				return result / 1048576.0;
			}
			return 0.0;
		}
	}

	public SourceManagementType SourceManagement
	{
		get
		{
			if (int.TryParse(m_selectionType.Value, out var result))
			{
				return (SourceManagementType)result;
			}
			return InitialSourceManagement;
		}
	}

	public IList<int> SelectedSources
	{
		get
		{
			List<int> list = new List<int>();
			string[] array = m_newSources.Value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string s in array2)
			{
				if (int.TryParse(s, out var result))
				{
					list.Add(result);
				}
			}
			return list;
		}
	}

	public int ItemId
	{
		get
		{
			return m_itemId;
		}
		set
		{
			m_itemId = value;
		}
	}

	private void DataProvider_BeforeSerializeToClient(object sender, BeforeSerializeToClientEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		DataProviderScriptWebPart val = (DataProviderScriptWebPart)sender;
		val.Properties["EnableStacking"] = false;
		val.EnableQueryRules = false;
		val.InitialQueryState.l = m_currentCase.CaseWeb.Locale.LCID;
		if (val.QueryGroupName == "Discovery_Sharepoint")
		{
			val.Properties["Discovery_Sources_Search_Everything"] = m_searchEverythingOnSP.Value;
			val.Properties["Discovery_Sources_Count"] = m_numberOfSPSources.Value;
			val.Properties["HiddenConstraints"] = SharePointQuery;
			val.Properties["Discovery_Sharepoint_Xml"] = SharePointSourcesXml;
			val.SourceID = SharePointSourceId.ToString();
			if (!string.IsNullOrEmpty(InitialQuery))
			{
				val.InitialQueryState.k = InitialQuery;
			}
			if (!string.IsNullOrEmpty(SharePointFilters))
			{
				val.Properties["Discovery_Properties"] = SharePointFilters;
			}
		}
		else if (val.QueryGroupName == "Discovery_Exchange")
		{
			val.Properties["Discovery_Sources_Search_Everything"] = m_searchEverythingOnEX.Value;
			val.Properties["Discovery_Sources_Count"] = m_numberOfExSources.Value;
			val.Properties["Discovery_Sources"] = ExchangeQuery;
			val.Properties["Discovery_Sources_Display"] = ExchangeQueryForDisplay;
			val.SourceID = ExchangeSourceId.ToString();
			if (!string.IsNullOrEmpty(InitialQuery))
			{
				val.InitialQueryState.k = InitialQuery;
			}
			if (!string.IsNullOrEmpty(ExchangeFilters))
			{
				val.Properties["Discovery_Properties"] = ExchangeFilters;
			}
			Utility.SetExchangeSettings(val);
		}
		val.Properties["Discovery_Sources_AdvancedSearch_Info"] = SourcesAdvancedSearchInfo;
		val.Properties["Timeout"] = 600000;
		val.UpdateAjaxNavigate = false;
	}

	private void ExchangeStatsDataProvider_BeforeSerializeToClient(object sender, BeforeSerializeToClientEventArgs e)
	{
		DataProviderScriptWebPart val = (DataProviderScriptWebPart)((sender is DataProviderScriptWebPart) ? sender : null);
		if (val != null)
		{
			val.InitialQueryState.l = m_currentCase.CaseWeb.Locale.LCID;
			Utility.SetExchangeSettings(val);
		}
	}

	private void SharePointStatsDataProvider_BeforeSerializeToClient(object sender, BeforeSerializeToClientEventArgs e)
	{
		DataProviderScriptWebPart val = (DataProviderScriptWebPart)((sender is DataProviderScriptWebPart) ? sender : null);
		if (val != null)
		{
			val.InitialQueryState.l = m_currentCase.CaseWeb.Locale.LCID;
		}
	}

	private void DataProvider_QueryIssuing(object sender, QueryIssuingEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		DataProviderScriptWebPart val = (DataProviderScriptWebPart)sender;
		if (Page.IsPostBack)
		{
			e.Result = new ResultTableCollection();
		}
		else if (val.QueryGroupName == "Discovery_Sharepoint")
		{
			if (SharePointSourceId == Guid.Empty)
			{
				e.Result = new ResultTableCollection();
			}
		}
		else if (val.QueryGroupName == "Discovery_Exchange" && ExchangeSourceId == Guid.Empty)
		{
			e.Result = new ResultTableCollection();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		base.OnLoad(e);
		ScriptApplicationManager current = ScriptApplicationManager.GetCurrent(Page);
		QueryGroup val = current.QueryGroups["Discovery_Sharepoint"];
		QueryGroup val2 = current.QueryGroups["Discovery_Exchange"];
		m_currentCase = Case.Current;
		((ScriptWebPart)val.DataProvider).BeforeSerializeToClient += new BeforeSerializeToClientEventHandler(DataProvider_BeforeSerializeToClient);
		((ScriptWebPart)val2.DataProvider).BeforeSerializeToClient += new BeforeSerializeToClientEventHandler(DataProvider_BeforeSerializeToClient);
		val.DataProvider.QueryIssuing += new QueryIssuingEventHandler(DataProvider_QueryIssuing);
		val2.DataProvider.QueryIssuing += new QueryIssuingEventHandler(DataProvider_QueryIssuing);
		SetupForSharePointStats(current);
		SetupForExchangeStats(current);
		m_newSources = new HiddenField();
		Controls.Add(m_newSources);
		m_selectionType = new HiddenField();
		Controls.Add(m_selectionType);
		m_addSourcesPropertyBag = new HiddenField();
		Controls.Add(m_addSourcesPropertyBag);
		m_sharePointQuery = new HiddenField();
		Controls.Add(m_sharePointQuery);
		m_sharePointSourcesXml = new HiddenField();
		Controls.Add(m_sharePointSourcesXml);
		m_originalSharePointQuery = new HiddenField();
		Controls.Add(m_originalSharePointQuery);
		m_exchangeQuery = new HiddenField();
		Controls.Add(m_exchangeQuery);
		m_exchangeDisplayQuery = new HiddenField();
		Controls.Add(m_exchangeDisplayQuery);
		m_itemCount = new HiddenField();
		Controls.Add(m_itemCount);
		m_sizeTotal = new HiddenField();
		Controls.Add(m_sizeTotal);
		m_numberOfSPSources = new HiddenField();
		Controls.Add(m_numberOfSPSources);
		m_numberOfExSources = new HiddenField();
		Controls.Add(m_numberOfExSources);
		m_searchEverythingOnSP = new HiddenField();
		Controls.Add(m_searchEverythingOnSP);
		m_searchEverythingOnEX = new HiddenField();
		Controls.Add(m_searchEverythingOnEX);
		m_sharePointSourceIdControl = new HiddenField();
		Controls.Add(m_sharePointSourceIdControl);
		m_exchangeSourceIdControl = new HiddenField();
		Controls.Add(m_exchangeSourceIdControl);
		m_discoverySearchInfoControl = new HiddenField();
		Controls.Add(m_discoverySearchInfoControl);
		m_discoveryType = new HiddenField();
		Controls.Add(m_discoveryType);
		m_discoverySourceOption = new HiddenField();
		Controls.Add(m_discoverySourceOption);
		m_discoverySiteId = new HiddenField();
		Controls.Add(m_discoverySiteId);
		m_discoveryCaseId = new HiddenField();
		Controls.Add(m_discoveryCaseId);
		m_selectedExchangeLocationIds = new HiddenField();
		Controls.Add(m_selectedExchangeLocationIds);
		m_selectedSharepointLocationIds = new HiddenField();
		Controls.Add(m_selectedSharepointLocationIds);
		m_numberOfSPSourcesCount = 0;
		m_numberOfExSourcesCount = 0;
		InitSearchConfigFields();
		if (Page.IsPostBack)
		{
			m_newSources.Value = Page.Request.Form[m_newSources.UniqueID];
			m_selectionType.Value = Page.Request.Form[m_selectionType.UniqueID];
			m_addSourcesPropertyBag.Value = Page.Request.Form[m_addSourcesPropertyBag.UniqueID];
		}
		else
		{
			PopulateInitialSelection();
			PopulateAddSourcesPropertyBag();
		}
		m_controlContainer = new HtmlGenericControl("DIV");
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("H2");
		htmlGenericControl.Attributes["class"] = "ms-bodyText";
		htmlGenericControl.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySourcesContentType_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("SPAN");
		htmlGenericControl2.Attributes["class"] = "discovery-manage-link";
		m_controlContainer.Controls.Add(htmlGenericControl);
		m_topItemsMessageContainer = new HtmlGenericControl("DIV");
		m_topItemsMessageContainer.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryTopItemsMessage;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		m_topItemsMessageContainer.Attributes["class"] = "ms-hide";
		m_controlContainer.Controls.Add(m_topItemsMessageContainer);
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		string title = (htmlAnchor.InnerHtml = ManageSourcesLink);
		htmlAnchor.Title = title;
		htmlAnchor.HRef = "javascript:{}";
		htmlAnchor.Attributes["onClick"] = ManageUrl;
		htmlGenericControl2.Controls.Add(htmlAnchor);
		htmlGenericControl.Controls.Add(htmlGenericControl2);
		m_dataTable = new HtmlTable();
		m_dataTable.Attributes["class"] = TableCss;
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		HtmlTableCell htmlTableCell = new HtmlTableCell("TD");
		htmlTableCell.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		htmlTableRow.Cells.Add(htmlTableCell);
		if (ShowSourceType)
		{
			HtmlTableCell htmlTableCell2 = new HtmlTableCell("TD");
			htmlTableCell2.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoverySourceType;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			htmlTableRow.Cells.Add(htmlTableCell2);
		}
		if (IncludePreservationStatus)
		{
			HtmlTableCell htmlTableCell3 = new HtmlTableCell("TD");
			htmlTableCell3.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryPreservationStatus;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			htmlTableRow.Cells.Add(htmlTableCell3);
		}
		if (ShowItems)
		{
			HtmlTableCell htmlTableCell4 = new HtmlTableCell("TD");
			htmlTableCell4.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryItemCount;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			htmlTableCell4.Attributes["class"] = "discovery-fixed-col discovery-count-col";
			htmlTableRow.Cells.Add(htmlTableCell4);
		}
		if (ShowSize)
		{
			HtmlTableCell htmlTableCell5 = new HtmlTableCell("TD");
			htmlTableCell5.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySizeCount;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			htmlTableCell5.Attributes["class"] = "discovery-fixed-col discovery-count-col";
			htmlTableRow.Cells.Add(htmlTableCell5);
		}
		m_dataTable.Rows.Add(htmlTableRow);
		bool flag = true;
		selectedExchangeLocations = new List<int>();
		selectedSharepointLocations = new List<int>();
		foreach (Source source in m_currentCase.Sources)
		{
			if (!IncludeSource(source))
			{
				continue;
			}
			if (flag)
			{
				flag = false;
			}
			HtmlTableRow sourceRow = GetSourceRow(source);
			if (source.IsMailbox)
			{
				m_dataTable.Rows.Insert(1, sourceRow);
				if (SourceManagement == SourceManagementType.Source || SourceManagement == SourceManagementType.SourceGroup)
				{
					selectedExchangeLocations.Add(source.ItemId);
				}
			}
			else
			{
				m_dataTable.Rows.Add(sourceRow);
				if (SourceManagement == SourceManagementType.Source || SourceManagement == SourceManagementType.SourceGroup)
				{
					selectedSharepointLocations.Add(source.ItemId);
				}
			}
		}
		if (flag)
		{
			HtmlTableRow htmlTableRow2 = new HtmlTableRow();
			HtmlTableCell htmlTableCell6 = new HtmlTableCell();
			htmlTableCell6.ColSpan = htmlTableRow.Cells.Count;
			htmlTableRow2.Cells.Add(htmlTableCell6);
			htmlTableRow2.Attributes["class"] = "ms-list-emptyText discovery-source-table-empty";
			m_dataTable.Rows.Add(htmlTableRow2);
			if (SourceManagement == SourceManagementType.SearchEverything && SelectedSources.Count != 0)
			{
				htmlTableCell6.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryRunSearchMessage;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			else
			{
				htmlTableCell6.InnerText = NoSourcesSelectedMessage;
			}
		}
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("DIV");
		htmlGenericControl3.Attributes["class"] = ContainerCss;
		htmlGenericControl3.Controls.Add(m_dataTable);
		m_controlContainer.Controls.Add(htmlGenericControl3);
		m_totalTable = new HtmlTable();
		m_totalTable.Attributes["Discovery_SharepointItems"] = "0";
		m_totalTable.Attributes["Discovery_ExchangeItems"] = "0";
		m_totalTable.Attributes["Discovery_SharepointSize"] = "0";
		m_totalTable.Attributes["Discovery_ExchangeSize"] = "0";
		m_totalTable.Attributes["class"] = TableCss;
		HtmlTableRow htmlTableRow3 = new HtmlTableRow();
		HtmlTableCell htmlTableCell7 = new HtmlTableCell("TD");
		HtmlAnchor htmlAnchor2 = new HtmlAnchor();
		htmlAnchor2.HRef = "javascript:{}";
		htmlAnchor2.Attributes["onClick"] = "javascript:Discovery.SourcePickerControl.showSearchErrorsDialog()";
		string innerHtml = (htmlAnchor2.Title = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExchangeMailboxErrors;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		htmlAnchor2.InnerHtml = innerHtml;
		htmlTableCell7.Controls.Add(htmlAnchor2);
		htmlTableCell7.Attributes["class"] = "ms-hide";
		htmlTableRow3.Cells.Add(htmlTableCell7);
		HtmlTableCell htmlTableCell8 = new HtmlTableCell("TD");
		htmlTableCell8.Attributes["class"] = "ms-alignRight";
		htmlTableCell8.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryTotalsCount;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		htmlTableRow3.Cells.Add(htmlTableCell8);
		HtmlTableCell htmlTableCell9 = new HtmlTableCell("TD");
		htmlTableCell9.Attributes["class"] = "discovery-fixed-col discovery-count-col";
		if (!Page.IsPostBack)
		{
			UpdateTotalCountCell(htmlTableCell9);
		}
		htmlTableRow3.Cells.Add(htmlTableCell9);
		HtmlTableCell htmlTableCell10 = new HtmlTableCell("TD");
		htmlTableCell10.Attributes["class"] = "discovery-fixed-col discovery-count-col";
		if (!Page.IsPostBack)
		{
			UpdateTotalSizeCell(htmlTableCell10);
		}
		htmlTableRow3.Cells.Add(htmlTableCell10);
		m_totalTable.Rows.Add(htmlTableRow3);
		m_controlContainer.Controls.Add(m_totalTable);
		if (m_numberOfSPSourcesCount > 100 || m_numberOfExSourcesCount > 1500)
		{
			HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl("DIV");
			htmlGenericControl4.InnerText = TooManySourcesErrorMessage;
			htmlGenericControl4.Attributes["class"] = "error-text-shown";
			m_controlContainer.Controls.Add(htmlGenericControl4);
		}
		Controls.Add(m_controlContainer);
		CssRegistration.Register("EDiscovery.css");
	}

	private HtmlTableRow GetSourceRow(Source source)
	{
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTableRow.Attributes["Discovery_Sources"] = SourceQuery(source);
		switch (source.SourceType)
		{
		case SourceType.SharePointLegacy:
		case SourceType.SharePoint15:
			m_numberOfSPSourcesCount++;
			if (source.HasSiteIdField)
			{
				htmlTableRow.Attributes["Discovery_Source_Query"] = string.Format(CultureInfo.InvariantCulture, "SiteId:\"{0}\" AND WebId:\"{1}\" AND (contentclass=\"STS_Web\" OR contentclass=\"STS_Site\")", new object[2]
				{
					source.SiteId.ToString("D"),
					source.WebId.ToString("D")
				});
			}
			else
			{
				htmlTableRow.Attributes["Discovery_Source_Query"] = string.Format(CultureInfo.InvariantCulture, "WebId:\"{0}\" AND (contentclass=\"STS_Web\" OR contentclass=\"STS_Site\")", new object[1] { source.WebId.ToString("D") });
			}
			break;
		case SourceType.FileShare:
			m_numberOfSPSourcesCount++;
			htmlTableRow.Attributes["Discovery_Source_Query"] = string.Format(CultureInfo.InvariantCulture, "Path:\"{0}\"", new object[1] { source.ContainerId });
			break;
		case SourceType.Exchange:
			m_numberOfExSourcesCount++;
			htmlTableRow.Attributes["Discovery_Source_Query"] = string.Empty;
			break;
		}
		htmlTableRow.Attributes["SourceId"] = source.ItemId.ToString(CultureInfo.InvariantCulture);
		htmlTableRow.Attributes["Provider"] = (source.IsLocation ? "Discovery_Sharepoint" : "Discovery_Exchange");
		htmlTableRow.Attributes["UniqueId"] = source.ContainerId;
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		htmlAnchor.HRef = source.Item.Web.Url + "/" + source.Item.ParentList.Forms[(PAGETYPE)4].Url + "?ID=" + source.ItemId.ToString(CultureInfo.InvariantCulture);
		htmlAnchor.Target = "_blank";
		htmlAnchor.InnerText = source.Name;
		htmlTableCell.Controls.Add(htmlAnchor);
		htmlTableRow.Cells.Add(htmlTableCell);
		if (ShowSourceType)
		{
			HtmlTableCell htmlTableCell2 = new HtmlTableCell();
			htmlTableCell2.InnerText = source.SourceTypeDisplayName;
			htmlTableRow.Cells.Add(htmlTableCell2);
		}
		if (IncludePreservationStatus)
		{
			HtmlTableCell htmlTableCell3 = new HtmlTableCell();
			htmlTableCell3.InnerText = source.PreservationStatus;
			htmlTableRow.Cells.Add(htmlTableCell3);
		}
		if (ShowItems)
		{
			HtmlTableCell htmlTableCell4 = new HtmlTableCell();
			htmlTableCell4.InnerText = string.Empty;
			htmlTableCell4.Attributes["class"] = "discovery-count-col";
			htmlTableCell4.Attributes["CellType"] = "Items";
			htmlTableRow.Cells.Add(htmlTableCell4);
		}
		if (ShowSize)
		{
			HtmlTableCell htmlTableCell5 = new HtmlTableCell();
			htmlTableCell5.InnerText = string.Empty;
			htmlTableCell5.Attributes["class"] = "discovery-count-col";
			htmlTableCell5.Attributes["CellType"] = "Size";
			htmlTableRow.Cells.Add(htmlTableCell5);
		}
		htmlTableRow.Attributes["sourceId"] = source.ItemId.ToString(CultureInfo.InvariantCulture);
		return htmlTableRow;
	}

	private void PopulateInitialSelection()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (int item in InitialSelection)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(item.ToString(CultureInfo.InvariantCulture));
		}
		m_newSources.Value = stringBuilder.ToString();
		m_selectionType.Value = ((int)InitialSourceManagement).ToString(CultureInfo.InvariantCulture);
	}

	private void PopulateAddSourcesPropertyBag()
	{
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in AddSourcesPropertyBag.Keys)
		{
			if ((!string.IsNullOrEmpty(key) && key.Contains('~'.ToString())) || (!string.IsNullOrEmpty(AddSourcesPropertyBag[key]) && AddSourcesPropertyBag[key].Contains('~'.ToString())))
			{
				ULS.SendTraceTag(4059930u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "AddSourcesPropertyBag contains invalid characters.  Key: {0} Value: {1} Invalid Chars: {2}", key, AddSourcesPropertyBag[key], '~');
				continue;
			}
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append('~');
			}
			stringBuilder.Append(HttpUtility.UrlEncode(key));
			stringBuilder.Append('~');
			stringBuilder.Append(HttpUtility.UrlEncode(AddSourcesPropertyBag[key]));
		}
		m_addSourcesPropertyBag.Value = stringBuilder.ToString();
	}

	private void InitSearchEverythingFields()
	{
		m_searchEverythingOnSP.Value = bool.FalseString;
		m_searchEverythingOnEX.Value = bool.FalseString;
		if (SourceManagement != SourceManagementType.SearchEverything)
		{
			return;
		}
		using IEnumerator<int> enumerator = SelectedSources.GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current)
			{
			case 1:
				m_searchEverythingOnEX.Value = bool.TrueString;
				break;
			case 2:
				m_searchEverythingOnSP.Value = bool.TrueString;
				break;
			}
		}
	}

	private void InitSearchConfigFields()
	{
		m_disableSearchOnInitialLoad = new HiddenField();
		Controls.Add(m_disableSearchOnInitialLoad);
		m_disableSearchOnSourcesChange = new HiddenField();
		Controls.Add(m_disableSearchOnSourcesChange);
		m_disableSearchOnRefinersChange = new HiddenField();
		Controls.Add(m_disableSearchOnRefinersChange);
		m_enableSearchEverything = new HiddenField();
		Controls.Add(m_enableSearchEverything);
		m_disableGroupMembershipExpansion = new HiddenField();
		Controls.Add(m_disableGroupMembershipExpansion);
		m_disableSearchOnInitialLoad.Value = DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.DisableSearchOnInitialLoad).ToString();
		m_disableSearchOnSourcesChange.Value = DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.DisableSearchOnSourcesChange).ToString();
		m_disableSearchOnRefinersChange.Value = DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.DisableSearchOnRefinersChange).ToString();
		m_enableSearchEverything.Value = DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.EnableSearchEverything).ToString();
		m_disableGroupMembershipExpansion.Value = (this is DiscoveryQueriesWebControl && DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.DisableGroupMembershipExpansion)).ToString();
	}

	private void UpdateTotalSizeCell(HtmlTableCell totalSize)
	{
		if (InitialTotalSizeCount == double.MinValue)
		{
			totalSize.InnerText = string.Empty;
			return;
		}
		totalSize.InnerText = DiscoveryHelper.FormatSize(InitialTotalSizeCount);
		m_sizeTotal.Value = (InitialTotalSizeCount * 1048576.0).ToString(CultureInfo.InvariantCulture);
	}

	private void UpdateTotalCountCell(HtmlTableCell totalCount)
	{
		if (InitialTotalItemCount == double.MinValue)
		{
			totalCount.InnerText = string.Empty;
			return;
		}
		totalCount.InnerText = InitialTotalItemCount.ToString(SPContext.Current.Web.UICulture);
		m_itemCount.Value = InitialTotalItemCount.ToString(CultureInfo.InvariantCulture);
	}

	private void SetupForExchangeStats(ScriptApplicationManager appManager)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		QueryGroup val = null;
		if (appManager.QueryGroups.ContainsKey("Discovery_Exchange_Stats"))
		{
			val = appManager.QueryGroups["Discovery_Exchange_Stats"];
			if (val != null)
			{
				((ScriptWebPart)val.DataProvider).BeforeSerializeToClient += new BeforeSerializeToClientEventHandler(ExchangeStatsDataProvider_BeforeSerializeToClient);
			}
		}
	}

	private void SetupForSharePointStats(ScriptApplicationManager appManager)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		QueryGroup val = null;
		if (appManager.QueryGroups.ContainsKey("Discovery_Sharepoint_Stats"))
		{
			val = appManager.QueryGroups["Discovery_Sharepoint_Stats"];
			if (val != null)
			{
				((ScriptWebPart)val.DataProvider).BeforeSerializeToClient += new BeforeSerializeToClientEventHandler(SharePointStatsDataProvider_BeforeSerializeToClient);
			}
		}
	}

	protected abstract bool IncludeSource(Source source);

	protected abstract string SourceQuery(Source source);

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Page.Request.Browser.Browser.ToUpper(CultureInfo.InvariantCulture).Contains("SAFARI"))
		{
			ScriptManager.GetCurrent(Page).EnablePartialRendering = false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		HiddenField sharePointQuery = m_sharePointQuery;
		string value = (m_originalSharePointQuery.Value = SharePointQuery);
		sharePointQuery.Value = value;
		m_sharePointSourcesXml.Value = SharePointSourcesXml;
		m_exchangeQuery.Value = ExchangeQuery;
		m_exchangeDisplayQuery.Value = ExchangeQueryForDisplay;
		m_sharePointSourceIdControl.Value = SharePointSourceId.ToString();
		m_exchangeSourceIdControl.Value = ExchangeSourceId.ToString();
		m_numberOfSPSources.Value = m_numberOfSPSourcesCount.ToString(CultureInfo.InvariantCulture);
		m_numberOfExSources.Value = m_numberOfExSourcesCount.ToString(CultureInfo.InvariantCulture);
		m_discoverySearchInfoControl.Value = SourcesAdvancedSearchInfo;
		m_discoveryType.Value = ((int)DiscoveryType).ToString(CultureInfo.InvariantCulture);
		m_discoverySourceOption.Value = ((int)SourceManagement).ToString(CultureInfo.InvariantCulture);
		m_discoverySiteId.Value = m_currentCase.ConsoleId.ToString();
		m_discoveryCaseId.Value = m_currentCase.Id.ToString();
		m_selectedExchangeLocationIds.Value = string.Join(",", selectedExchangeLocations);
		m_selectedSharepointLocationIds.Value = string.Join(",", selectedSharepointLocations);
		InitSearchEverythingFields();
		ScriptLink.RegisterOnDemand(Page, "SP.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "EDiscovery.DiscoverySearchControls.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "EDiscovery.SourcePickerControl.js", false);
		ScriptLink.RegisterOnDemand(Page, "Discovery.Resources.resx", false);
		string text = "EDiscoverySourcePickerControlIncludeOnce";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), text, GetJavascriptBlock());
		base.OnPreRender(e);
	}

	private string GetJavascriptBlock()
	{
		return "function getSharePointSourceId() {return '" + m_sharePointSourceIdControl.ClientID + "';}\r\n            function getExchangeSourceId() {return '" + m_exchangeSourceIdControl.ClientID + "';}\r\n            function getSharePointQueryId() {return '" + m_sharePointQuery.ClientID + "';}\r\n            function getSharePointSourcesXmlId() {return '" + m_sharePointSourcesXml.ClientID + "';}\r\n            function getOriginalSharePointQueryId() {return '" + m_originalSharePointQuery.ClientID + "';}\r\n            function getExchangeQueryId() {return '" + m_exchangeQuery.ClientID + "';}\r\n            function getExchangeDisplayQueryId() {return '" + m_exchangeDisplayQuery.ClientID + "';}\r\n            function getItemCountId() {return '" + m_itemCount.ClientID + "';}\r\n            function getSizeTotalId() {return '" + m_sizeTotal.ClientID + "';}\r\n            function getSourcesTable() {return '" + m_dataTable.ClientID + "';}\r\n            function getTotalsTable() {return '" + m_totalTable.ClientID + "';}\r\n            function getNumberOfSPSourcesId() {return '" + m_numberOfSPSources.ClientID + "';}\r\n            function getNumberOfExSourcesId() {return '" + m_numberOfExSources.ClientID + "';}\r\n            function getSearchEverythingOnSPId() {return '" + m_searchEverythingOnSP.ClientID + "';}\r\n            function getSearchEverythingOnEXId() {return '" + m_searchEverythingOnEX.ClientID + "';}\r\n            function getDiscoverySourceInfo() {return '" + m_discoverySearchInfoControl.ClientID + "';}\r\n            function getDisableSearchOnInitialLoadId() {return '" + m_disableSearchOnInitialLoad.ClientID + "';}\r\n            function getDisableSearchOnSourcesChangeId() {return '" + m_disableSearchOnSourcesChange.ClientID + "';}\r\n            function getDisableSearchOnRefinersChangeId() {return '" + m_disableSearchOnRefinersChange.ClientID + "';}\r\n            function getEnableSearchEverythingId() {return '" + m_enableSearchEverything.ClientID + "';}\r\n            function getDisableGroupMembershipExpansionId() {return '" + m_disableGroupMembershipExpansion.ClientID + "';}\r\n            function getTopItemsMessageContainerId() {return '" + m_topItemsMessageContainer.ClientID + "';}\r\n            function getDiscoveryType() {return '" + m_discoveryType.ClientID + "';}\r\n            function getDiscoverySourceOption() {return '" + m_discoverySourceOption.ClientID + "';}\r\n            function getDiscoverySiteId() {return '" + m_discoverySiteId.ClientID + "';}\r\n            function getDiscoveryCaseId() {return '" + m_discoveryCaseId.ClientID + "';}\r\n            function getSelectedExchangeLocationIds() {return '" + m_selectedExchangeLocationIds.ClientID + "';}\r\n            function getSelectedSharepointLocationIds() {return '" + m_selectedSharepointLocationIds.ClientID + "';}\r\n            function markEDiscoveryLoaded ()\r\n            {\r\n                Discovery.SourcePickerControl.registerOnSDP();\r\n            }\r\n            function loadEDiscovery()\r\n            {\r\n                EnsureScript('EDiscovery.SourcePickerControl.js', typeof(EDiscovery), null);\r\n                ExecuteOrDelayUntilScriptLoaded(markEDiscoveryLoaded, 'EDiscovery.SourcePickerControl.js');\r\n            }\r\n            var app = Sys.Application;\r\n            app.add_load(loadEDiscovery);\r\n                    ";
	}
}
