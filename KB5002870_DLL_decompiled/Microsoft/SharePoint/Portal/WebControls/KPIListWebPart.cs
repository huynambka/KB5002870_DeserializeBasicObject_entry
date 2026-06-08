using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPControlDesigner))]
[Guid("3ED45987-F565-46e9-8CB4-69F77F5B104A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:KPIListWebPart")]
public class KPIListWebPart : WebPart, IDesignerEventAccessor
{
	private Table KpiTable;

	private Table toolBarTable;

	private UpdatePanel upPanel;

	private HtmlInputHidden toggleShowProblems;

	private MenuTemplate ecbMenuTemplate;

	private MenuTemplate toolBarNewKpiTemplate;

	private MenuTemplate toolBarActionsTemplate;

	private KpiPostBackEventHandlers kpiPostBackEventHandler;

	private MenuItemTemplate viewKpi;

	private MenuItemTemplate editKpi;

	private MenuItemTemplate deleteKpi;

	private MenuSeparatorTemplate separaterTemplate;

	private MenuItemTemplate updateKpi;

	private MenuItemTemplate moveUpKpi;

	private MenuItemTemplate moveDownKpi;

	private MenuItemTemplate addNewSimpleKpiTemplate;

	private MenuItemTemplate addNewSharepointKpiTemplate;

	private MenuItemTemplate addNewExcelKpiTemplate;

	private MenuItemTemplate addNewAsKpiTemplate;

	private ToolBar toolBar;

	private KpiFilterProvider filterProvider = new KpiFilterProvider();

	private FilterValuesProviderCollectionProxy filtersProxy = new FilterValuesProviderCollectionProxy();

	private ScorecardFilterValuesProviderCollectionProxy scorecardFiltersProxy = new ScorecardFilterValuesProviderCollectionProxy();

	private SortedDictionary<string, Hashtable> listOfParameters = new SortedDictionary<string, Hashtable>();

	private SPContentTypeId SharePointKpiCTID = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088402");

	private SPContentTypeId ExcelKpiCTID = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088403");

	private SPContentTypeId ASKpiCTID = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088404");

	private string listUrl;

	private string iconPrefix = "KpiIconDefault";

	private ArrayList kpiOrder;

	private bool showOnlyProblems;

	private bool alwaysShowFullToolbar;

	private bool hideToolBar;

	private bool showOnlyStatusIcon;

	private bool displayMultipleColumns;

	private string multipleColumnsKpiId = "";

	private SPListItem multiColumnKpi;

	private string multipleColumnsColumnName = "";

	private string multipleColumnsHierarchyName = "";

	private FilterValuePairCollection multicolumnSelectedMembers;

	private string[] multiColumnMembers;

	private SPWeb listWeb;

	private SPSite listSite;

	private SPList spList;

	private Dictionary<int, SPListItem> kpiListItemsDictionary;

	private bool disposed;

	private bool? canSaveproperties = null;

	private bool isInDesigner;

	[DefaultValue("")]
	[ManagedLink]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ListURL
	{
		get
		{
			if (listUrl != null)
			{
				return listUrl;
			}
			return string.Empty;
		}
		set
		{
			if (listUrl != null)
			{
				bool flag = string.IsNullOrEmpty(((WebPart)(object)this).TitleUrl);
				Uri result = null;
				Uri result2 = null;
				if (!flag && Uri.TryCreate(KPIHelper.GetAsAbsoluteUrl(((WebPart)(object)this).TitleUrl), UriKind.Absolute, out result) && Uri.TryCreate(KPIHelper.GetAsAbsoluteUrl(listUrl), UriKind.Absolute, out result2))
				{
					SPAlternateUrl val = SPAlternateUrl.Lookup(result);
					SPAlternateUrl val2 = SPAlternateUrl.Lookup(result2);
					if (val != null && val2 != null && ((object)val).Equals((object)val2))
					{
						flag = true;
					}
				}
				if (flag)
				{
					((WebPart)(object)this).TitleUrl = value;
				}
			}
			listUrl = value;
			spList = null;
		}
	}

	[DefaultValue("KpiIconDefault")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string IconPrefix
	{
		get
		{
			string text = ((Control)(object)this).ViewState["IconPrefix"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return iconPrefix;
		}
		set
		{
			((Control)(object)this).ViewState.Add("IconPrefix", value);
			iconPrefix = value;
		}
	}

	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public ArrayList KpiOrder
	{
		get
		{
			if (kpiOrder == null)
			{
				kpiOrder = new ArrayList();
			}
			return kpiOrder;
		}
		set
		{
			kpiOrder = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowOnlyProblems
	{
		get
		{
			return showOnlyProblems;
		}
		set
		{
			showOnlyProblems = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool AlwaysShowFullToolbar
	{
		get
		{
			return alwaysShowFullToolbar;
		}
		set
		{
			alwaysShowFullToolbar = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ToolbarHidden
	{
		get
		{
			return hideToolBar;
		}
		set
		{
			hideToolBar = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowOnlyStatusIcon
	{
		get
		{
			return showOnlyStatusIcon;
		}
		set
		{
			showOnlyStatusIcon = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisplayMultipleColumns
	{
		get
		{
			bool flag = displayMultipleColumns && KpiList != null;
			if (flag)
			{
				int result = 0;
				if (!int.TryParse(MultipleColumnsKpiId, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
				{
					flag = false;
				}
				else
				{
					try
					{
						KpiList.GetItemById(result);
					}
					catch (ArgumentException)
					{
						flag = false;
					}
				}
			}
			return flag;
		}
		set
		{
			displayMultipleColumns = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string MultipleColumnsKpiId
	{
		get
		{
			return multipleColumnsKpiId;
		}
		set
		{
			multipleColumnsKpiId = value;
		}
	}

	private SPListItem MultiColumnKpi
	{
		get
		{
			if (multiColumnKpi == null && !string.IsNullOrEmpty(MultipleColumnsKpiId))
			{
				multiColumnKpi = KpiList.GetItemById(Convert.ToInt32(MultipleColumnsKpiId, CultureInfo.InvariantCulture));
			}
			return multiColumnKpi;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string MultipleColumnsColumnName
	{
		get
		{
			return multipleColumnsColumnName;
		}
		set
		{
			multipleColumnsColumnName = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string MultipleColumnsHierarchyName
	{
		get
		{
			return multipleColumnsHierarchyName;
		}
		set
		{
			multipleColumnsHierarchyName = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[TypeConverter(typeof(FilterValuePairCollectionTypeConverter))]
	[WebBrowsable(false)]
	public FilterValuePairCollection MultipleColumnsMembers
	{
		get
		{
			if (multicolumnSelectedMembers == null)
			{
				multicolumnSelectedMembers = new FilterValuePairCollection();
			}
			return multicolumnSelectedMembers;
		}
		set
		{
			multicolumnSelectedMembers = value;
		}
	}

	private string[] MultiColumnMembers
	{
		get
		{
			if (multiColumnMembers == null)
			{
				multiColumnMembers = new string[MultipleColumnsMembers.Count];
				int num = 0;
				foreach (FilterValuePair multipleColumnsMember in MultipleColumnsMembers)
				{
					multiColumnMembers[checked(num++)] = multipleColumnsMember.Value;
				}
			}
			return multiColumnMembers;
		}
	}

	public SPList KpiList
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			if (spList == null && SPContext.Current != null && !string.IsNullOrEmpty(ListURL))
			{
				try
				{
					listSite = new SPSite(KPIHelper.GetAsAbsoluteUrl(ListURL));
					listWeb = listSite.OpenWeb();
					spList = KPIHelper.GetListByCachedUrl(listWeb, ListURL);
					KPIHelper.RegisterWebForClosingOnSessionEnd(listWeb);
				}
				catch (SPException)
				{
					spList = null;
				}
				catch (FileNotFoundException)
				{
					spList = null;
				}
			}
			return spList;
		}
	}

	private List<int> KpiListItems => new List<int>(KpiListItemsDictionary.Keys);

	private Dictionary<int, SPListItem> KpiListItemsDictionary
	{
		get
		{
			if (kpiListItemsDictionary == null)
			{
				kpiListItemsDictionary = KPIHelper.GetKpiListItems(KpiList);
			}
			return kpiListItemsDictionary;
		}
	}

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool OverrideShowOnlyProblems
	{
		get
		{
			if (((Control)(object)this).ViewState != null && ((Control)(object)this).ViewState["ShowOnlyProblems"] != null)
			{
				return (bool)((Control)(object)this).ViewState["ShowOnlyProblems"];
			}
			return false;
		}
		set
		{
			if (((Control)(object)this).ViewState != null)
			{
				((Control)(object)this).ViewState["ShowOnlyProblems"] = value;
			}
		}
	}

	public bool CanConnectFilter
	{
		get
		{
			bool result = false;
			try
			{
				if (KpiList != null)
				{
					foreach (SPListItem value in KpiListItemsDictionary.Values)
					{
						Kpi kpi = KpiFactory.GetKpi(value);
						if (kpi != null && kpi.SupportsFiltering)
						{
							result = true;
							break;
						}
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
				logError(StringResourceManager.GetString((LocStringId)2465));
			}
			return result;
		}
	}

	private bool CanSaveProperties
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Invalid comparison between Unknown and I4
			if (!canSaveproperties.HasValue)
			{
				SPFile file = SPContext.Current.File;
				bool flag = file != null && (!file.Item.ParentList.ForceCheckout || (int)file.CheckOutType != 2);
				WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
				SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
				canSaveproperties = flag && val != null && (int)val.GetPermissions((WebPart)(object)this) == 0;
			}
			return canSaveproperties.Value;
		}
	}

	private bool IsConfigured
	{
		get
		{
			if (!string.IsNullOrEmpty(ListURL))
			{
				return KpiList != null;
			}
			return false;
		}
	}

	private bool IsInDesigner => isInDesigner;

	private bool IsV4
	{
		get
		{
			if (listWeb != null && listWeb.UIVersion > 3)
			{
				return true;
			}
			return false;
		}
	}

	private IList<ConsumerParameter> GetAllKpiFilterParameters()
	{
		SortedList<string, ConsumerParameter> sortedList = new SortedList<string, ConsumerParameter>();
		List<string> list = new List<string>();
		if (KpiList != null)
		{
			foreach (Kpi kpi in KpiFactory.GetKpis(KpiList))
			{
				if (!kpi.SupportsFiltering)
				{
					continue;
				}
				string dataSource = kpi.DataSource;
				if (list.Contains(dataSource))
				{
					continue;
				}
				list.Add(dataSource);
				foreach (ConsumerParameter consumerParameter in kpi.ConsumerParameters)
				{
					if (!sortedList.ContainsKey(consumerParameter.Name))
					{
						sortedList.Add(consumerParameter.Name, consumerParameter);
					}
				}
			}
		}
		return sortedList.Values;
	}

	public KPIListWebPart()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		((WebPart)this).UseDefaultStyles = false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	~KPIListWebPart()
	{
		try
		{
			Dispose(disposing: false);
		}
		finally
		{
			((object)this).Finalize();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed override void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		try
		{
			if (disposing)
			{
				DisposeMember((IDisposable)addNewAsKpiTemplate);
				DisposeMember((IDisposable)addNewExcelKpiTemplate);
				DisposeMember((IDisposable)addNewSharepointKpiTemplate);
				DisposeMember((IDisposable)addNewSimpleKpiTemplate);
				DisposeMember((IDisposable)deleteKpi);
				DisposeMember((IDisposable)ecbMenuTemplate);
				DisposeMember((IDisposable)editKpi);
				DisposeMember(kpiPostBackEventHandler);
				DisposeMember(KpiTable);
				DisposeMember((IDisposable)moveDownKpi);
				DisposeMember((IDisposable)moveUpKpi);
				DisposeMember((IDisposable)separaterTemplate);
				DisposeMember(toggleShowProblems);
				DisposeMember((IDisposable)toolBarActionsTemplate);
				DisposeMember((IDisposable)toolBarNewKpiTemplate);
				DisposeMember(toolBarTable);
				DisposeMember((IDisposable)updateKpi);
				DisposeMember(upPanel);
				DisposeMember((IDisposable)viewKpi);
				spList = null;
				if (listSite != null)
				{
					listSite.Close();
					listSite = null;
				}
				if (listWeb != null)
				{
					KPIHelper.UnRegisterWebForClosingOnSessionEnd(listWeb);
					listWeb.Close();
					listWeb = null;
				}
				disposed = true;
			}
		}
		finally
		{
			((WebPart)this).Dispose();
		}
	}

	private static void DisposeMember(IDisposable disposable)
	{
		disposable?.Dispose();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override EditorPartCollection CreateEditorParts()
	{
		KPIListEditorPart kPIListEditorPart = new KPIListEditorPart();
		kPIListEditorPart.ID = ((Control)(object)this).ID + "_Editor";
		return new EditorPartCollection(new EditorPart[1] { kPIListEditorPart });
	}

	[LocalizableConnectionConsumer("ScorecardConnectionLabel", "IScorecardFilterValues", AllowsMultipleConnections = true)]
	public void SetASFilterProvider(IScorecardFilterValues filterValue)
	{
		filterProvider.AddScorecardFilterProvider(filterValue);
		scorecardFiltersProxy.SetFilterValuesProvider(filterValue);
	}

	[LocalizableConnectionConsumer("KpiListWebPart_FilterConnection_Label", "IFilterValues", typeof(KpiListFilterConsumerConnectionPoint), AllowsMultipleConnections = true)]
	public void SetGenericFilterProvider(IFilterValues provider)
	{
		filterProvider.AddFilterProvider(provider);
		if (provider != null)
		{
			provider.SetConsumerParameters(new ReadOnlyCollection<ConsumerParameter>(new DeferredList<ConsumerParameter>(GetAllKpiFilterParameters)));
		}
		filtersProxy.SetFilterValuesProvider(provider);
	}

	public ReadOnlyCollection<string> GetAllKpiOdcFiles()
	{
		//IL_0013: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (KpiList == null)
			{
				return null;
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(930115897u, ULSCat.msoulscat_SPS_BusinessData, (Exception)(object)ex2, "There is an error trying to get the kpi list.");
			return null;
		}
		List<string> list = new List<string>();
		foreach (SPListItem value in KpiListItemsDictionary.Values)
		{
			SPContentTypeId val = (SPContentTypeId)((SPItem)value)["ContentTypeId"];
			if (((SPContentTypeId)(ref val)).IsChildOf(ASKpiCTID))
			{
				string urlFromProperty = KPIHelper.GetUrlFromProperty(value, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F"));
				if (!list.Contains(urlFromProperty))
				{
					list.Add(urlFromProperty);
				}
			}
		}
		return list.AsReadOnly();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			if (!IsConfigured)
			{
				TableRow tableRow = new TableRow();
				TableCell tableCell = new TableCell();
				MessagePanel messagePanel = new MessagePanel();
				messagePanel.SuppressNonErrorMessagesInViewMode = false;
				messagePanel.AddMessage(MessageKind.Informative, htmlEncode: false, GetModifyWebPartMessageHtml((WebPart)(object)this));
				tableCell.Controls.Add(messagePanel);
				tableRow.Cells.Add(tableCell);
				KpiTable.Rows.Add(tableRow);
				((WebPart)this).OnPreRender(e);
				return;
			}
		}
		catch (SPException)
		{
			ULS.SendTraceTag(930115937u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The specified indicator list: {0}  is not valid (or missing).", ListURL);
			logError(StringResourceManager.GetString((LocStringId)6001));
			((WebPart)this).OnPreRender(e);
			return;
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1634154098u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "No permission on List Url: {0}.", ListURL);
			logError(StringResourceManager.GetString((LocStringId)2465));
			((WebPart)this).OnPreRender(e);
			return;
		}
		try
		{
			if (!ToolbarHidden)
			{
				if (((WebPart)this).WebPartManager != null && ((WebPart)this).WebPartManager.DisplayMode.AllowPageDesign && IsConfigured)
				{
					createActionBar(editMode: true);
				}
				else
				{
					createActionBar(editMode: false);
				}
			}
			createMenuTemplate();
			((Control)(object)this).Controls.Add((Control)(object)ecbMenuTemplate);
			fillOutData();
		}
		catch (ThreadAbortException ex3)
		{
			ULS.SendTraceTag(947206253u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Thread aborting during KPI List WebPart rendering. {0}", ex3.ToString());
			throw;
		}
		catch (Exception ex4)
		{
			logError(ex4);
		}
		((WebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		try
		{
			kpiPostBackEventHandler = new KpiPostBackEventHandlers(this);
			kpiPostBackEventHandler.ID = "KpiPostBackEventHandler";
			((Control)(object)this).Controls.Add(kpiPostBackEventHandler);
			FilterConsumerInfoBar val = new FilterConsumerInfoBar();
			((Control)(object)val).ID = "KpiFilterConsumerInfoBar_" + ((Control)(object)this).ID;
			val.ConsumerFilterTypes.Add(typeof(IScorecardFilterValues));
			((Control)(object)this).Controls.Add((Control)(object)val);
			toolBarTable = new Table();
			((Control)(object)this).Controls.Add(toolBarTable);
			createTableStructure();
		}
		catch (Exception ex)
		{
			logError(ex);
		}
		((WebPart)this).OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		Table table = new Table();
		table.ID = "KpiListWebPart_";
		((Control)(object)this).Controls.Add(table);
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "spkpiWebPartEcbConfirmDelete", GetMenuConfirmDeleteBlock());
		ScriptLink.Register(((Control)(object)this).Page, "kpilro.js", false);
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "StartCalculateKPI", " var spKpiAllCommands='';");
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "pageReady", "Sys.Application.add_load(pageReadyKpi);");
		}
		CssRegistration.Register("Themable/portal.css");
		HtcMenuClientFiles.RegisterScript(((Control)(object)this).Page, ((Control)(object)this).Context);
		((Control)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		if (spList != null)
		{
			spList.ParentWeb.Dispose();
		}
		((WebPart)this).OnUnload(e);
	}

	private void createTableStructure()
	{
		upPanel = new UpdatePanel();
		upPanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		upPanel.ID = "_upPanel";
		((Control)(object)this).Controls.Add(upPanel);
		toggleShowProblems = new HtmlInputHidden();
		toggleShowProblems.Attributes.Add("ID", "showProblems_" + ((Control)(object)this).ClientID);
		upPanel.ContentTemplateContainer.Controls.Add(toggleShowProblems);
		KpiTable = new Table();
		KpiTable.Width = new Unit(100.0, UnitType.Percentage);
		KpiTable.Attributes.Add("ID", "kpitable_" + ((Control)(object)this).ClientID);
		KpiTable.CssClass = "ms-listviewtable";
		KpiTable.CellPadding = 1;
		KpiTable.CellSpacing = 0;
		KpiTable.BorderWidth = 0;
		upPanel.ContentTemplateContainer.Controls.Add(KpiTable);
	}

	private void createDataTableHeader()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		checked
		{
			TableHeaderRow tableHeaderRow;
			TableHeaderCell tableHeaderCell;
			if (!IsInDesigner && DisplayMultipleColumns)
			{
				bool flag = true;
				SPListItem itemById = KpiList.GetItemById(Convert.ToInt32(MultipleColumnsKpiId, CultureInfo.InvariantCulture));
				string title = MultipleColumnsColumnName;
				bool flag2 = false;
				SPContentTypeId val = (SPContentTypeId)((SPItem)itemById)["ContentTypeId"];
				if (((SPContentTypeId)(ref val)).IsChildOf(SharePointKpiCTID))
				{
					string urlFromProperty = KPIHelper.GetUrlFromProperty(itemById, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F"));
					SPSite val2 = new SPSite(KPIHelper.GetAsAbsoluteUrl(urlFromProperty));
					try
					{
						SPWeb val3 = val2.OpenWeb();
						try
						{
							SPList listByCachedUrl = KPIHelper.GetListByCachedUrl(val3, urlFromProperty);
							try
							{
								title = listByCachedUrl.Fields[new Guid(MultipleColumnsColumnName)].Title;
							}
							catch (ArgumentException)
							{
								flag = false;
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
				else if (((SPContentTypeId)(ref val)).IsChildOf(ASKpiCTID))
				{
					flag2 = true;
				}
				if (!flag)
				{
					DisplayMultipleColumns = false;
				}
				else
				{
					int num = (ShowOnlyStatusIcon ? 1 : 3);
					tableHeaderRow = new TableHeaderRow();
					tableHeaderRow.Width = new Unit(100.0, UnitType.Percentage);
					tableHeaderRow.CssClass = "ms-viewheadertr";
					tableHeaderCell = new TableHeaderCell();
					tableHeaderCell.CssClass = "ms-kpifiltercolumn";
					tableHeaderCell.Width = new Unit(0.0, UnitType.Percentage);
					tableHeaderCell.Style.Add(HtmlTextWriterStyle.Display, "none");
					tableHeaderCell.Text = " ";
					tableHeaderRow.Cells.Add(tableHeaderCell);
					tableHeaderCell = new TableHeaderCell();
					tableHeaderCell.Text = " ";
					tableHeaderRow.Cells.Add(tableHeaderCell);
					tableHeaderCell = new TableHeaderCell();
					int columnSpan = (MultipleColumnsMembers.Count + 1) * num;
					tableHeaderCell.ColumnSpan = columnSpan;
					tableHeaderCell.CssClass = "ms-vh2";
					tableHeaderCell.Style.Add(HtmlTextWriterStyle.TextAlign, "center");
					tableHeaderCell.Text = SPHttpUtility.HtmlEncode(title);
					tableHeaderRow.Cells.Add(tableHeaderCell);
					KpiTable.Rows.Add(tableHeaderRow);
					tableHeaderRow = new TableHeaderRow();
					tableHeaderRow.CssClass = "ms-viewheadertr";
					tableHeaderCell = new TableHeaderCell();
					tableHeaderCell.CssClass = "ms-kpifiltercolumn";
					tableHeaderCell.Width = new Unit(0.0, UnitType.Percentage);
					tableHeaderCell.Style.Add(HtmlTextWriterStyle.Display, "none");
					tableHeaderRow.Cells.Add(tableHeaderCell);
					tableHeaderCell = new TableHeaderCell();
					tableHeaderRow.Cells.Add(tableHeaderCell);
					tableHeaderCell = new TableHeaderCell();
					tableHeaderCell.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6019));
					tableHeaderCell.CssClass = "ms-vh2";
					tableHeaderCell.Style.Add(HtmlTextWriterStyle.TextAlign, "center");
					tableHeaderCell.ColumnSpan = num;
					tableHeaderRow.Cells.Add(tableHeaderCell);
					for (int i = 0; i < MultipleColumnsMembers.Count; i++)
					{
						tableHeaderCell = new TableHeaderCell();
						string text = MultipleColumnsMembers[i].Description;
						if (flag2)
						{
							text = extractMemberDisplayName(text);
						}
						tableHeaderCell.Text = SPHttpUtility.HtmlEncode(text);
						tableHeaderCell.CssClass = "ms-vh2";
						tableHeaderCell.Style.Add(HtmlTextWriterStyle.TextAlign, "center");
						tableHeaderCell.ColumnSpan = num;
						tableHeaderRow.Cells.Add(tableHeaderCell);
					}
					KpiTable.Rows.Add(tableHeaderRow);
				}
			}
			tableHeaderRow = new TableHeaderRow();
			tableHeaderRow.Width = new Unit(100.0, UnitType.Percentage);
			tableHeaderRow.CssClass = "ms-viewheadertr";
			tableHeaderCell = new TableHeaderCell();
			tableHeaderCell.CssClass = "ms-vh2 ms-kpifiltercolumn";
			tableHeaderCell.Width = new Unit(0.0, UnitType.Percentage);
			tableHeaderCell.Style.Add(HtmlTextWriterStyle.Display, "none");
			tableHeaderRow.Cells.Add(tableHeaderCell);
			tableHeaderCell = new TableHeaderCell();
			tableHeaderCell.CssClass = "ms-vh2";
			tableHeaderCell.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)5980));
			tableHeaderRow.Cells.Add(tableHeaderCell);
			int num2 = 0;
			if (!IsInDesigner)
			{
				num2 = ((!DisplayMultipleColumns) ? 1 : (MultipleColumnsMembers.Count + 1));
			}
			for (int j = 0; j < num2; j++)
			{
				if (!ShowOnlyStatusIcon)
				{
					tableHeaderCell = new TableHeaderCell();
					tableHeaderCell.CssClass = "ms-vh2";
					tableHeaderCell.Width = new Unit(0.0, UnitType.Percentage);
					tableHeaderCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)5982)));
					tableHeaderRow.Cells.Add(tableHeaderCell);
					tableHeaderCell = new TableHeaderCell();
					tableHeaderCell.CssClass = "ms-vh2";
					tableHeaderCell.Width = new Unit(0.0, UnitType.Percentage);
					tableHeaderCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)5981)));
					tableHeaderRow.Cells.Add(tableHeaderCell);
				}
				tableHeaderCell = new TableHeaderCell();
				tableHeaderCell.CssClass = "ms-vh2";
				tableHeaderCell.Width = new Unit(0.0, UnitType.Percentage);
				tableHeaderCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)5978)));
				tableHeaderRow.Cells.Add(tableHeaderCell);
			}
			KpiTable.Rows.Add(tableHeaderRow);
		}
	}

	private void fillOutData()
	{
		if (KpiListItems.Count == 0)
		{
			KpiTable.Rows.Clear();
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			Table table = new Table();
			table.CellPadding = 8;
			TableRow tableRow2 = new TableRow();
			TableCell tableCell2 = new TableCell();
			MessagePanel messagePanel = new MessagePanel();
			messagePanel.SuppressNonErrorMessagesInViewMode = false;
			messagePanel.AddMessage(MessageKind.Informative, (LocStringId)5971);
			tableCell2.Controls.Add(messagePanel);
			tableRow2.Cells.Add(tableCell2);
			table.Rows.Add(tableRow2);
			tableCell.Controls.Add(table);
			tableRow.Cells.Add(tableCell);
			KpiTable.Rows.Add(tableRow);
			return;
		}
		SyncKpiOrder();
		createDataTableHeader();
		string multiColumnInfoString = GetMultiColumnInfoString();
		string strA = (string)((Control)(object)this).ViewState["mcInfo" + ((Control)(object)this).ClientID];
		bool flag = string.Compare(strA, multiColumnInfoString, StringComparison.OrdinalIgnoreCase) != 0;
		if (flag)
		{
			((Control)(object)this).ViewState["mcInfo" + ((Control)(object)this).ClientID] = multiColumnInfoString;
		}
		bool showFilterColumn = false;
		checked
		{
			for (int i = 0; i < KpiOrder.Count; i++)
			{
				SPListItem kpiByID;
				try
				{
					kpiByID = KPIHelper.GetKpiByID(KpiListItemsDictionary, (int)KpiOrder[i]);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(930115938u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "kpi list got out of sync.  Item Id: ", (string)KpiOrder[i]);
					KpiOrder.RemoveAt(i);
					continue;
				}
				Kpi kpi = KpiFactory.GetKpi(kpiByID);
				if (kpi == null)
				{
					ULS.SendTraceTag(930115939u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Content type is not a kpi, skipping: {0}", kpiByID.Name);
					continue;
				}
				TableRow tableRow3 = CreateKPIRow(kpi, i, ((SPSecurableObject)kpiByID).DoesUserHavePermissions((SPBasePermissions)4), ((SPSecurableObject)kpiByID).DoesUserHavePermissions((SPBasePermissions)8));
				TableCell tableCell3 = tableRow3.Cells[0];
				int num = 0;
				if (!IsInDesigner)
				{
					num = ((!DisplayMultipleColumns) ? 1 : (MultipleColumnsMembers.Count + 1));
				}
				KPIConsts.KPIData[] kpiData = GetKpiData(kpi, flag);
				if (kpiData != null)
				{
					if (!string.IsNullOrEmpty(kpiData[0].Error))
					{
						TableCell tableCell4 = new TableCell();
						tableCell4.CssClass = "ms-vb2 ms-error";
						tableCell4.Attributes.Add("id", "kpiErrorCell_" + ((SPItem)kpi.ListItem).ID);
						int columnSpan = num * 3;
						if (ShowOnlyStatusIcon)
						{
							columnSpan = num;
						}
						tableCell4.ColumnSpan = columnSpan;
						tableCell4.ForeColor = Color.Red;
						tableCell4.Text = kpiData[0].Error;
						tableRow3.Cells.Add(tableCell4);
						KpiTable.Rows.Add(tableRow3);
						continue;
					}
					if (kpiData[0].Problem)
					{
						tableRow3.Attributes.Add("problem", "Yes");
					}
					else if (isShowOnlyProblems())
					{
						tableRow3.Style[HtmlTextWriterStyle.Display] = "none";
					}
					if (kpiData[0].Filtered)
					{
						showFilterColumn = true;
						tableCell3.Controls.Add(new LiteralControl("<img id=FilteredImagekpiExpandCollaspe_" + ((Control)(object)this).ClientID + "_" + ((SPItem)kpi.ListItem).ID + " alt=\"\" src=\"/_layouts/images/filter.gif\" width=\"12px\" height=\"10px\">"));
					}
				}
				TableCell[] array = new TableCell[num];
				TableCell[] array2 = new TableCell[num];
				TableCell[] array3 = new TableCell[num];
				for (int j = 0; j < num; j++)
				{
					array[j] = new TableCell();
					array2[j] = new TableCell();
					array3[j] = new TableCell();
					array[j].CssClass = "ms-vb2";
					array[j].Style.Add(HtmlTextWriterStyle.WhiteSpace, "nowrap");
					array2[j].CssClass = "ms-vb2";
					array2[j].Style.Add(HtmlTextWriterStyle.WhiteSpace, "nowrap");
					array3[j].CssClass = "ms-vb2";
					if (!ShowOnlyStatusIcon)
					{
						tableRow3.Cells.Add(array[j]);
						tableRow3.Cells.Add(array2[j]);
					}
					tableRow3.Cells.Add(array3[j]);
					string text = j.ToString(CultureInfo.InvariantCulture) + "_" + ((Control)(object)this).ClientID + "_" + ((SPItem)kpi.ListItem).ID;
					string text2 = "kpigoaldiv" + text;
					LiteralControl child = new LiteralControl("<div id=\"" + text2 + "\"></div>");
					string text3 = "kpivaluediv" + text;
					LiteralControl child2 = new LiteralControl("<div id=\"" + text3 + "\"></div>");
					string text4 = "kpiimagediv" + text;
					LiteralControl child3 = new LiteralControl("<div id=\"" + text3 + "\"></div>");
					if (((Control)(object)this).Page.IsPostBack)
					{
						child = new LiteralControl("<div id=\"" + text2 + "\">" + SPHttpUtility.HtmlEncode(kpiData[j].FormattedGoal) + "</div>");
						child2 = new LiteralControl("<div id=\"" + text3 + "\">" + SPHttpUtility.HtmlEncode(kpiData[j].FormattedValue) + "</div>");
						if (kpiData[j].StatusIcon != double.MinValue && kpiData[j].TrendIcon != double.MinValue)
						{
							child3 = new LiteralControl("<div id=\"" + text4 + "\">" + KPIHelper.GetStatusIconImgTag(kpiData[j].StatusIcon, getIconPrefix(IconPrefix)) + KPIHelper.GetTrendIconImgTag(kpiData[j].TrendIcon, "KPITrend") + "</div>");
						}
						else if (kpiData[j].StatusIcon != double.MinValue)
						{
							child3 = new LiteralControl("<div id=\"" + text4 + "\">" + KPIHelper.GetStatusIconImgTag(kpiData[j].StatusIcon, getIconPrefix(IconPrefix)) + "</div>");
						}
						else if (kpiData[j].TrendIcon != double.MinValue)
						{
							child3 = new LiteralControl("<div id=\"" + text4 + "\">" + KPIHelper.GetTrendIconImgTag(kpiData[j].TrendIcon, "KPITrend") + "</div>");
						}
					}
					else if (j == num - 1)
					{
						child3 = new LiteralControl("<div id=\"" + text4 + "\"><img src='" + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "kpiprogressbar.GIF") + "' alt='" + StringResourceManager.GetString((LocStringId)6000) + "' style='border-width:0px;' width='63px' height='12px' /></div>");
					}
					array[j].Controls.Add(child);
					array2[j].Controls.Add(child2);
					array3[j].Controls.Add(child3);
				}
				int num2 = KpiTable.Rows.Add(tableRow3);
				if (((Control)(object)this).Page.IsPostBack && kpiData[0].ChildKpis != null)
				{
					showFilterColumn = true;
					tableCell3.Controls.Add(new LiteralControl("<img id=ExpandImagekpiExpandCollaspe_\"" + ((Control)(object)this).ClientID + "_" + ((SPItem)kpi.ListItem).ID + "\" expandmode=\"collapsed\" onclick=\"toggleKpiExpandCollaspe(event)\" alt=\"\" src=\"/_layouts/images/collapseplus.gif\" width=\"16px\" height=\"16px\">"));
					processChildKpis(kpiData[0].ChildKpis, KpiTable, tableRow3, num2 + 1, 0);
				}
			}
			if (!((Control)(object)this).Page.IsPostBack)
			{
				string clientID = upPanel.ClientID;
				string text5 = "spKpiAllCommands = '" + clientID + "';";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "StartCalculateKPI", text5);
			}
			else
			{
				showFilterColumns(KpiTable, showFilterColumn);
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "SetShowProblems", "showproblemssetting=" + (isShowOnlyProblems() ? "true;" : "false;"));
			}
		}
	}

	private TableRow CreateKPIRow(Kpi kpi, int loopCount, bool allowEdit, bool allowDelete)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		string text = ((SPItem)kpi.ListItem).ID.ToString(CultureInfo.InvariantCulture);
		TableRow tableRow = new TableRow();
		tableRow.CssClass = "ms-kpirow";
		tableRow.Attributes.Add("ID", "kpirow_" + ((Control)(object)this).ClientID + "_" + text);
		if (loopCount % 2 == 0)
		{
			tableRow.CssClass = "ms-alternating ms-kpirow";
		}
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-vb2 ms-kpifiltercolumn";
		tableCell.Style.Add(HtmlTextWriterStyle.Display, "none");
		tableCell.Attributes.Add("id", "kpiExpandCollaspeCell_" + ((Control)(object)this).ClientID + "_" + text);
		tableRow.Cells.Add(tableCell);
		string navigateUrl = getNavigateUrl(kpi);
		TableCell tableCell2 = new TableCell();
		tableCell2.CssClass = "ms-vb-title";
		tableRow.Cells.Add(tableCell2);
		Menu val = new Menu(kpi.LinkTitle, navigateUrl);
		val.UseMaximumWidth = true;
		((Control)(object)val).ID = "KpiMenuItem_" + loopCount.ToString(CultureInfo.InvariantCulture);
		val.Template = ecbMenuTemplate;
		val.TokenNamesAndValues.Add("ViewKpiPage", getNavigateUrl(kpi, "ViewKpiPage"));
		if (allowEdit)
		{
			val.TokenNamesAndValues.Add("EditKpiPage", getNavigateUrl(kpi, "EditKpiPage"));
		}
		else
		{
			val.HiddenMenuItems.Add(editKpi);
		}
		if (allowDelete)
		{
			val.TokenNamesAndValues.Add("DeleteId", text);
		}
		else
		{
			val.HiddenMenuItems.Add(deleteKpi);
		}
		if (allowEdit)
		{
			if (kpi.CachingEnabled)
			{
				val.TokenNamesAndValues.Add("UpdateId", text);
			}
			else
			{
				val.DisabledMenuItems.Add(updateKpi);
			}
		}
		else
		{
			val.HiddenMenuItems.Add(updateKpi);
		}
		if (!CanSaveProperties)
		{
			val.HiddenMenuItems.Add(moveUpKpi);
		}
		else if (loopCount == 0)
		{
			val.DisabledMenuItems.Add(moveUpKpi);
		}
		else
		{
			val.TokenNamesAndValues.Add("MoveUpId", text);
		}
		if (!CanSaveProperties)
		{
			val.HiddenMenuItems.Add(moveDownKpi);
		}
		else if (loopCount == checked(KpiOrder.Count - 1))
		{
			val.DisabledMenuItems.Add(moveDownKpi);
		}
		else
		{
			val.TokenNamesAndValues.Add("MoveDownId", text);
		}
		tableCell2.Controls.Add((Control)(object)val);
		return tableRow;
	}

	private KPIConsts.KPIData[] GetKpiData(Kpi kpi, bool mcStateChanged)
	{
		KPIConsts.KPIData[] result = null;
		if (((Control)(object)this).Page.IsPostBack)
		{
			string text = (string)((Control)(object)this).ViewState[GetKPIViewStateId(((SPItem)kpi.ListItem).ID)];
			if (string.IsNullOrEmpty(text) || (filterProvider != null && filterProvider.Filters.Count > 0) || mcStateChanged)
			{
				KpiRenderer kpiRenderer = new KpiRenderer(kpi, filterProvider, MultiColumnKpi, MultipleColumnsColumnName, MultiColumnMembers);
				StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
				XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
				kpiRenderer.extractKpiInfo(xmlTextWriter);
				xmlTextWriter.Flush();
				text = stringWriter.ToString();
				((Control)(object)this).ViewState.Add(GetKPIViewStateId(((SPItem)kpi.ListItem).ID), text);
			}
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			result = ReadKpiData(xmlTextReader);
		}
		return result;
	}

	private KPIConsts.KPIData[] ReadKpiData(XmlTextReader xReader)
	{
		string strA = string.Empty;
		List<KPIConsts.KPIData> list = new List<KPIConsts.KPIData>();
		KPIConsts.KPIData kPIData = new KPIConsts.KPIData();
		while (xReader.Read())
		{
			if (xReader.NodeType == XmlNodeType.Element)
			{
				if (xReader.Name == "Error")
				{
					kPIData.Error = xReader.ReadString();
					list.Add(kPIData);
				}
				else if (xReader.Name == "Problem")
				{
					if (xReader.ReadString() == "Yes")
					{
						kPIData.Problem = true;
					}
				}
				else if (xReader.Name == "Filtered")
				{
					if (xReader.ReadString() == "Yes")
					{
						kPIData.Filtered = true;
					}
				}
				else if (xReader.Name == "Title")
				{
					kPIData.Name = xReader.ReadString();
				}
				else if (xReader.Name == "KpiData")
				{
					if (string.CompareOrdinal(strA, "KpiData") == 0)
					{
						kPIData = new KPIConsts.KPIData();
					}
				}
				else if (xReader.Name == "Kpi")
				{
					kPIData = new KPIConsts.KPIData();
				}
				else if (xReader.Name == "Goal")
				{
					kPIData.FormattedGoal = xReader.ReadString();
				}
				else if (xReader.Name == "Value")
				{
					kPIData.FormattedValue = xReader.ReadString();
				}
				else if (xReader.Name == "Image")
				{
					if (double.TryParse(xReader.ReadString(), out var result))
					{
						kPIData.StatusIcon = result;
					}
				}
				else if (xReader.Name == "TrendImage")
				{
					if (double.TryParse(xReader.ReadString(), out var result2))
					{
						kPIData.TrendIcon = result2;
					}
				}
				else if (xReader.Name == "ChildKpis")
				{
					list[0].ChildKpis = ReadKpiData(xReader);
				}
			}
			else if (xReader.NodeType == XmlNodeType.EndElement)
			{
				if (xReader.Name == "KpiData")
				{
					list.Add(kPIData);
				}
				else if (xReader.Name == "ChildKpis")
				{
					break;
				}
			}
			strA = xReader.Name;
		}
		return list.ToArray();
	}

	private void processChildKpis(KPIConsts.KPIData[] kpiData, Table table, TableRow parentRow, int currentIndex, int depth)
	{
		List<KPIConsts.KPIData> list = new List<KPIConsts.KPIData>();
		checked
		{
			foreach (KPIConsts.KPIData kPIData in kpiData)
			{
				if (list.Count == 0 || string.IsNullOrEmpty(kPIData.Name))
				{
					list.Add(kPIData);
					continue;
				}
				renderChildKpis(list.ToArray(), table, parentRow, currentIndex, depth + 1);
				list.Clear();
				list.Add(kPIData);
			}
			renderChildKpis(list.ToArray(), table, parentRow, currentIndex, depth + 1);
		}
	}

	private void renderChildKpis(KPIConsts.KPIData[] kpiData, Table table, TableRow parentRow, int currentIndex, int depth)
	{
		TableRow tableRow = new TableRow();
		string text = parentRow.Attributes["ID"];
		tableRow.Attributes.Add("parentRowId", text);
		System.Web.UI.AttributeCollection attributes = tableRow.Attributes;
		checked
		{
			int num = ++currentIndex;
			attributes.Add("ID", text + "_" + num.ToString(CultureInfo.InvariantCulture));
			tableRow.Style.Add(HtmlTextWriterStyle.Display, "none");
			tableRow.CssClass = parentRow.CssClass;
			tableRow.Height = 25;
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-vb2";
			tableRow.Cells.Add(tableCell);
			TableCell tableCell2 = new TableCell();
			tableCell2.CssClass = "ms-vb2";
			string text2 = "0";
			if (depth > 0)
			{
				text2 = (depth * 10 + 16).ToString(CultureInfo.InvariantCulture);
			}
			tableCell2.Controls.Add(new LiteralControl("<div style=\"padding-left:" + text2 + "px\">" + SPHttpUtility.HtmlEncode(kpiData[0].Name) + "</div>"));
			tableRow.Cells.Add(tableCell2);
			if (kpiData[0].Problem)
			{
				tableRow.Attributes.Add("problem", "Yes");
			}
			else if (isShowOnlyProblems())
			{
				tableRow.Style[HtmlTextWriterStyle.Display] = "none";
			}
			for (int i = 0; i < kpiData.Length; i++)
			{
				if (!ShowOnlyStatusIcon)
				{
					TableCell tableCell3 = new TableCell();
					tableCell3.CssClass = "ms-vb2";
					tableCell3.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(kpiData[i].FormattedGoal)));
					tableRow.Cells.Add(tableCell3);
					TableCell tableCell4 = new TableCell();
					tableCell4.CssClass = "ms-vb2";
					tableCell4.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(kpiData[i].FormattedValue)));
					tableRow.Cells.Add(tableCell4);
				}
				string text3 = string.Empty;
				TableCell tableCell5 = new TableCell();
				tableCell5.CssClass = "ms-vb2";
				if (kpiData[i].StatusIcon != double.MinValue)
				{
					text3 = KPIHelper.GetStatusIconImgTag(kpiData[i].StatusIcon, getIconPrefix(IconPrefix));
				}
				if (kpiData[i].TrendIcon != double.MinValue)
				{
					text3 += KPIHelper.GetTrendIconImgTag(kpiData[i].TrendIcon, "KPITrend");
				}
				tableCell5.Controls.Add(new LiteralControl(text3));
				tableRow.Cells.Add(tableCell5);
			}
			table.Rows.Add(tableRow);
			if (kpiData[0].ChildKpis != null)
			{
				tableCell2.Controls.Clear();
				tableCell2.Controls.Add(new LiteralControl("<img id=kpiExpandCollaspe_" + parentRow.ID + " expandmode=\"collapsed\" onclick=\"toggleKpiExpandCollaspe(event)\" src=\"/_layouts/images/collapseplus.gif\" width=\"16px\" height=\"16px\" style=\"padding-left:" + text2 + "px;padding-right:5px\" />" + kpiData[0].Name));
				processChildKpis(kpiData[0].ChildKpis, table, tableRow, currentIndex, depth + 1);
			}
		}
	}

	private static void showFilterColumns(Table table, bool showFilterColumn)
	{
		string value = (showFilterColumn ? string.Empty : "none");
		foreach (TableRow row in table.Rows)
		{
			row.Cells[0].Style[HtmlTextWriterStyle.Display] = value;
		}
	}

	public void ChangeIconSet(string iconSet)
	{
		IconPrefix = iconSet;
		SetSavePropertiesIfAllowed();
	}

	public void UpdateAll()
	{
		if (KpiList != null)
		{
			foreach (int key in KpiListItemsDictionary.Keys)
			{
				SPListItem kpiByID = KPIHelper.GetKpiByID(KpiListItemsDictionary, key);
				if (kpiByID != null && ((SPSecurableObject)kpiByID).DoesUserHavePermissions((SPBasePermissions)4))
				{
					Kpi kpi = KpiFactory.GetKpi(kpiByID);
					if (kpi != null && kpi.CachingEnabled)
					{
						UpdateItem(kpi);
					}
				}
			}
		}
		upPanel.Update();
	}

	private void UpdateItem(Kpi kpi)
	{
		try
		{
			updateItem(kpi.ListItem);
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(930115940u, ULSCat.msoulscat_SPS_BusinessData, ex, "KPI WebPart has an exception when trying to update KPI {0}.", ((SPItem)kpi.ListItem).ID.ToString(CultureInfo.InvariantCulture));
		}
	}

	public void UpdateItem(int itemID)
	{
		if (KpiList != null)
		{
			SPListItem val = null;
			try
			{
				val = KpiList.GetItemById(itemID);
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1647405113u, ULSCat.msoulscat_SPS_BusinessData, ex, "KPI WebPart has an exception when trying to update KPI {0}.", itemID.ToString(CultureInfo.InvariantCulture));
			}
			if (val != null)
			{
				UpdateItem(KpiFactory.GetKpi(val));
			}
		}
	}

	private void updateItem(SPListItem currentKPI)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPContentTypeId val = (SPContentTypeId)((SPItem)currentKPI)["ContentTypeId"];
			if (((SPContentTypeId)(ref val)).IsChildOf(ASKpiCTID))
			{
				try
				{
					AnalysisServicesKpi analysisServicesKpi = (AnalysisServicesKpi)KpiFactory.GetKpi(currentKPI);
					KPIConsts.KPIData kPIData = analysisServicesKpi.CalculateKpiData(filterProvider, null, null);
					currentKPI[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = ((kPIData.Value == double.MinValue) ? null : ((object)kPIData.Value));
					currentKPI[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = kPIData.FormattedValue;
					currentKPI[new Guid("F53D350D-854E-4962-9318-89D56D30773A")] = kPIData.FormattedWarning;
					currentKPI[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")] = kPIData.FormattedGoal;
					currentKPI[new Guid("3C497036-038F-41db-AEC7-C9849649B135")] = ((kPIData.StatusIcon == double.MinValue) ? null : ((object)kPIData.StatusIcon));
					currentKPI[new Guid("11A86235-9D18-4134-B58C-FA7243F4CBBA")] = ((kPIData.TrendIcon == double.MinValue) ? null : ((object)kPIData.TrendIcon));
				}
				catch (ArgumentException ex)
				{
					ULS.SendExceptionTag(962948148u, ULSCat.msoulscat_SPS_BusinessData, ex, "KPI WebPart has an exception when trying to update.  Item: {0}.", currentKPI.Name);
					currentKPI[new Guid("E247CBB0-ABB3-4759-B9F4-0128E37DD34A")] = ex.Message;
					currentKPI[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = null;
					currentKPI[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = null;
					currentKPI[new Guid("F53D350D-854E-4962-9318-89D56D30773A")] = null;
					currentKPI[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")] = null;
					currentKPI[new Guid("3C497036-038F-41db-AEC7-C9849649B135")] = null;
					currentKPI[new Guid("11A86235-9D18-4134-B58C-FA7243F4CBBA")] = null;
					throw;
				}
			}
			else if (((SPContentTypeId)(ref val)).IsChildOf(SharePointKpiCTID))
			{
				try
				{
					using SharePointKpi sharePointKpi = (SharePointKpi)KpiFactory.GetKpi(currentKPI);
					KPIConsts.KPIData kPIData2 = sharePointKpi.CalculateKpiData(null, null, null);
					currentKPI[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = (double.IsNaN(kPIData2.Value) ? null : ((object)kPIData2.Value));
					currentKPI[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = kPIData2.FormattedValue;
					currentKPI[new Guid("F53D350D-854E-4962-9318-89D56D30773A")] = kPIData2.FormattedWarning;
					currentKPI[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")] = kPIData2.FormattedGoal;
				}
				catch (ArgumentException ex2)
				{
					ULS.SendExceptionTag(930115941u, ULSCat.msoulscat_SPS_BusinessData, ex2, "KPI WebPart has an exception when trying to update.  Item: {0}.", currentKPI.Name);
					currentKPI[new Guid("E247CBB0-ABB3-4759-B9F4-0128E37DD34A")] = ex2.Message;
					currentKPI[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = null;
					currentKPI[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = null;
					throw;
				}
			}
			else if (((SPContentTypeId)(ref val)).IsChildOf(ExcelKpiCTID))
			{
				string sessionID = string.Empty;
				try
				{
					sessionID = KPIHelper.GetSessionIDFromWorkbook(KPIHelper.GetUrlFromProperty(currentKPI, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")));
					try
					{
						KPIHelper.GetValueFromWorkbook(sessionID, (string)currentKPI[new Guid("3B32F47B-F1A1-45ff-B5AD-7B28B84C720A")], out var value, out var formattedValue);
						currentKPI[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = value;
						currentKPI[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = formattedValue;
					}
					catch
					{
						currentKPI[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = null;
						currentKPI[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = null;
						throw;
					}
					try
					{
						if ((bool)currentKPI[new Guid("20906227-D1C8-430c-989A-30A62E3E40B2")])
						{
							KPIHelper.GetValueFromWorkbook(sessionID, (string)currentKPI[new Guid("4181B96A-3125-4f75-B823-3A4D675C6B19")], out var value2, out var formattedValue2);
							currentKPI[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")] = value2;
							currentKPI[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")] = formattedValue2;
						}
					}
					catch
					{
						currentKPI[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")] = null;
						currentKPI[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")] = null;
						throw;
					}
					try
					{
						if ((bool)currentKPI[new Guid("3C6188A0-2761-4e0a-9FC0-EE32D47E4D49")])
						{
							KPIHelper.GetValueFromWorkbook(sessionID, (string)currentKPI[new Guid("EEAABF1D-F6AE-4dc6-873F-7397A17C36F0")], out var value3, out var formattedValue3);
							currentKPI[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")] = value3;
							currentKPI[new Guid("F53D350D-854E-4962-9318-89D56D30773A")] = formattedValue3;
						}
					}
					catch
					{
						currentKPI[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")] = null;
						currentKPI[new Guid("F53D350D-854E-4962-9318-89D56D30773A")] = null;
						throw;
					}
				}
				catch (Exception ex3)
				{
					currentKPI[new Guid("E247CBB0-ABB3-4759-B9F4-0128E37DD34A")] = ex3.Message;
					throw;
				}
				finally
				{
					KPIHelper.CloseExcelSession(sessionID);
				}
			}
			currentKPI[new Guid("E247CBB0-ABB3-4759-B9F4-0128E37DD34A")] = string.Empty;
		}
		finally
		{
			((SPItem)currentKPI).Update();
			((Control)(object)this).ViewState.Remove(GetKPIViewStateId(((SPItem)currentKPI).ID));
		}
	}

	public void DeleteItem(int itemID)
	{
		if (KpiList == null)
		{
			return;
		}
		try
		{
			SPListItem itemById = KpiList.GetItemById(itemID);
			if (KpiList.ParentWeb.Site.WebApplication.RecycleBinEnabled)
			{
				itemById.Recycle();
			}
			else
			{
				((SPItem)itemById).Delete();
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(930115942u, ULSCat.msoulscat_SPS_BusinessData, ex, "KPI WebPart has an exception when trying to delete.  Item: {0} cannot be found.", itemID.ToString(CultureInfo.InvariantCulture));
		}
		KpiOrder.Remove(itemID);
		SetSavePropertiesIfAllowed();
	}

	public void ResetOrder()
	{
		if (KpiList != null)
		{
			KpiOrder.Clear();
			SetSavePropertiesIfAllowed();
		}
	}

	public void MoveUpItem(int itemID)
	{
		PopulateOrderList();
		int num = KpiOrder.IndexOf(itemID);
		if (num > 0)
		{
			KpiOrder.RemoveAt(num);
			KpiOrder.Insert(checked(num - 1), itemID);
			SetSavePropertiesIfAllowed();
		}
	}

	public void MoveDownItem(int itemID)
	{
		PopulateOrderList();
		int num = KpiOrder.IndexOf(itemID);
		checked
		{
			if (num < KpiOrder.Count - 1)
			{
				KpiOrder.RemoveAt(num);
				KpiOrder.Insert(num + 1, itemID);
				SetSavePropertiesIfAllowed();
			}
		}
	}

	private void SetSavePropertiesIfAllowed()
	{
		if (CanSaveProperties)
		{
			((WebPart)this).SetPersonalizationDirty();
		}
	}

	private string getIconPrefix(string iconPrefix)
	{
		return iconPrefix switch
		{
			"KpiIconDefault" => "KPIDefault", 
			"KpiIconNormal" => "KPINormal", 
			"KpiIconPeppers" => "KPIPeppers", 
			"KpiIconPepperAlarm" => "KPIPepperAlarm", 
			_ => "KPIDefault", 
		};
	}

	private string GetKPIViewStateId(int listItemId)
	{
		return "KpiInfo" + ((Control)(object)this).ClientID + "_" + listItemId.ToString(CultureInfo.InvariantCulture);
	}

	private string getNavigateUrl(Kpi kpi)
	{
		string text = kpi.DisplayFormLink;
		if (!kpi.IsCustomDisplayForm)
		{
			StringBuilder stringBuilder = new StringBuilder(text);
			if (!text.Contains("?"))
			{
				stringBuilder.Append("?");
			}
			else
			{
				stringBuilder.Append("&");
			}
			if (kpi is SharePointKpi sharePointKpi)
			{
				stringBuilder.Append("&");
				stringBuilder.Append("View");
				stringBuilder.Append("=");
				stringBuilder.Append(sharePointKpi.ListViewGuid.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			}
			if (kpi.SupportsFiltering)
			{
				if (!filtersProxy.IsEmpty)
				{
					stringBuilder.Append("&");
					stringBuilder.Append(filtersProxy.ToQueryStringParameter());
				}
				if (kpi is AnalysisServicesKpi && !scorecardFiltersProxy.IsEmpty)
				{
					stringBuilder.Append("&");
					stringBuilder.Append(scorecardFiltersProxy.ToQueryStringParameter());
				}
			}
			text = stringBuilder.ToString();
		}
		return text;
	}

	private string getNavigateUrl(Kpi kpi, string menuToken)
	{
		string text = string.Empty;
		if (string.Equals(menuToken, "ViewKpiPage"))
		{
			text = getNavigateUrl(kpi);
			if (IsV4)
			{
				string text2 = "javascript:window.OpenPopUpPage('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');";
				text = text2;
			}
		}
		else if (string.Equals(menuToken, "EditKpiPage"))
		{
			text = kpi.EditLink;
			if (IsV4)
			{
				string text3 = "javascript:window.OpenPopUpPage('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');";
				text = text3;
			}
		}
		return text;
	}

	internal static string GetModifyWebPartMessageHtml(WebPart kpiWebPart)
	{
		string empty = string.Empty;
		if (((WebPart)(object)kpiWebPart).Zone != null)
		{
			return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5972), new object[2]
			{
				"KpiListWebPart_" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)kpiWebPart).ID),
				ToolPane.GetShowToolPaneEvent(kpiWebPart, WebPartManager.EditDisplayMode)
			});
		}
		return StringResourceManager.GetString((LocStringId)5973);
	}

	private string GetMultiColumnInfoString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (DisplayMultipleColumns)
		{
			stringBuilder.Append(MultipleColumnsKpiId).Append(';').Append(SPHttpUtility.UrlKeyValueEncode(MultipleColumnsColumnName));
			foreach (FilterValuePair multipleColumnsMember in MultipleColumnsMembers)
			{
				stringBuilder.Append(';').Append(SPHttpUtility.UrlKeyValueEncode(multipleColumnsMember.Value));
			}
		}
		string text = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			text = SPHttpUtility.UrlKeyValueEncode(text);
		}
		return text;
	}

	private void ensureToolBarMenuTemplate()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected O, but got Unknown
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Expected O, but got Unknown
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Expected O, but got Unknown
		if (toolBarNewKpiTemplate == null)
		{
			toolBarNewKpiTemplate = new MenuTemplate();
			addNewSharepointKpiTemplate = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5961));
			((Control)(object)addNewSharepointKpiTemplate).ID = "AddSharePointKPI";
			addNewSharepointKpiTemplate.ClientOnClickNavigateUrl = "%AddNewSharePointKpiPage%";
			((Control)(object)toolBarNewKpiTemplate).Controls.Add((Control)(object)addNewSharepointKpiTemplate);
			addNewExcelKpiTemplate = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5962));
			((Control)(object)addNewExcelKpiTemplate).ID = "AddExcelKPI";
			addNewExcelKpiTemplate.ClientOnClickNavigateUrl = "%AddNewExcelKpiPage%";
			((Control)(object)toolBarNewKpiTemplate).Controls.Add((Control)(object)addNewExcelKpiTemplate);
			addNewAsKpiTemplate = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5963));
			((Control)(object)addNewAsKpiTemplate).ID = "AddASKPI";
			addNewAsKpiTemplate.ClientOnClickNavigateUrl = "%AddNewAsKpiPage%";
			((Control)(object)toolBarNewKpiTemplate).Controls.Add((Control)(object)addNewAsKpiTemplate);
			addNewSimpleKpiTemplate = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5960));
			((Control)(object)addNewSimpleKpiTemplate).ID = "AddStaticKPI";
			addNewSimpleKpiTemplate.ClientOnClickNavigateUrl = "%AddNewSimpleKpiPage%";
			((Control)(object)toolBarNewKpiTemplate).Controls.Add((Control)(object)addNewSimpleKpiTemplate);
			((Control)(object)this).Controls.Add((Control)(object)toolBarNewKpiTemplate);
			toolBarActionsTemplate = new MenuTemplate();
			SubMenuTemplate val = new SubMenuTemplate();
			((Control)(object)toolBarActionsTemplate).Controls.Add((Control)(object)val);
			val.Text = StringResourceManager.GetString((LocStringId)5986);
			MenuItemTemplate val2 = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5966));
			((Control)(object)val2).ID = "KpiIconDefault";
			val2.ClientOnClickUsingPostBackEventFromControl((Control)kpiPostBackEventHandler, "Icon=KpiIconDefault");
			val2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, getIconPrefix("KpiIconDefault") + "-0.GIF");
			((Control)(object)val).Controls.Add((Control)(object)val2);
			val2 = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5967));
			((Control)(object)val2).ID = "KpiIconNormal";
			val2.ClientOnClickUsingPostBackEventFromControl((Control)kpiPostBackEventHandler, "Icon=KpiIconNormal");
			val2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, getIconPrefix("KpiIconNormal") + "-0.GIF");
			((Control)(object)val).Controls.Add((Control)(object)val2);
			val2 = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5968));
			((Control)(object)val2).ID = "KpiIconPeppers";
			val2.ClientOnClickUsingPostBackEventFromControl((Control)kpiPostBackEventHandler, "Icon=KpiIconPeppers");
			val2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, getIconPrefix("KpiIconPeppers") + "-0.GIF");
			((Control)(object)val).Controls.Add((Control)(object)val2);
			val2 = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5969));
			((Control)(object)val2).ID = "KpiIconPepperAlarm";
			val2.ClientOnClickUsingPostBackEventFromControl((Control)kpiPostBackEventHandler, "Icon=KpiIconPepperAlarm");
			val2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, getIconPrefix("KpiIconPepperAlarm") + "-0.GIF");
			((Control)(object)val).Controls.Add((Control)(object)val2);
			MenuItemTemplate val3 = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5988));
			((Control)(object)val3).ID = "ResetOrderButton";
			val3.ClientOnClickScript = "ToolBarConfirmResetThenPostBack('" + kpiPostBackEventHandler.UniqueID + "','ResetOrder%ResetId%')";
			val3.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "Kpi_ResetOrder.gif");
			((Control)(object)toolBarActionsTemplate).Controls.Add((Control)(object)val3);
			if (((SPSecurableObject)KpiList).DoesUserHavePermissions((SPBasePermissions)4))
			{
				MenuItemTemplate val4 = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)5989));
				((Control)(object)val4).ID = "UpdateValuesButton";
				val4.ClientOnClickScript = ((Control)(object)this).Page.ClientScript.GetPostBackEventReference(kpiPostBackEventHandler, "UpdateAll");
				val4.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "Kpi_UpdateValues.gif");
				((Control)(object)toolBarActionsTemplate).Controls.Add((Control)(object)val4);
			}
			((Control)(object)this).Controls.Add((Control)(object)toolBarActionsTemplate);
		}
	}

	private void createMenuTemplate()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		ecbMenuTemplate = new MenuTemplate();
		viewKpi = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)6077));
		((Control)(object)viewKpi).ID = "KpiECB_ViewProperties";
		if (IsV4)
		{
			viewKpi.ClientOnClickScript = "%ViewKpiPage%";
		}
		else
		{
			viewKpi.ClientOnClickNavigateUrl = "%ViewKpiPage%";
		}
		((Control)(object)ecbMenuTemplate).Controls.Add((Control)(object)viewKpi);
		editKpi = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)6078));
		((Control)(object)editKpi).ID = "KpiECB_EditProperties";
		if (IsV4)
		{
			editKpi.ClientOnClickScript = "%EditKpiPage%";
		}
		else
		{
			editKpi.ClientOnClickNavigateUrl = "%EditKpiPage%";
		}
		((Control)(object)ecbMenuTemplate).Controls.Add((Control)(object)editKpi);
		deleteKpi = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)6079));
		((Control)(object)deleteKpi).ID = "KpiECB_Delete";
		deleteKpi.ClientOnClickScript = "ECBConfirmDeleteThenPostBack('" + kpiPostBackEventHandler.UniqueID + "','DeleteId=%DeleteId%')";
		((Control)(object)ecbMenuTemplate).Controls.Add((Control)(object)deleteKpi);
		separaterTemplate = new MenuSeparatorTemplate();
		((Control)(object)ecbMenuTemplate).Controls.Add((Control)(object)separaterTemplate);
		updateKpi = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)6080));
		((Control)(object)updateKpi).ID = "KpiECB_Update";
		updateKpi.ClientOnClickUsingPostBackEventFromControl((Control)kpiPostBackEventHandler, "UpdateId=%UpdateId%");
		((Control)(object)ecbMenuTemplate).Controls.Add((Control)(object)updateKpi);
		moveUpKpi = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)6081));
		((Control)(object)moveUpKpi).ID = "KpiECB_MoveUp";
		moveUpKpi.ClientOnClickUsingPostBackEventFromControl((Control)kpiPostBackEventHandler, "MoveUp=%MoveUpId%");
		((Control)(object)ecbMenuTemplate).Controls.Add((Control)(object)moveUpKpi);
		moveDownKpi = new MenuItemTemplate(StringResourceManager.GetString((LocStringId)6082));
		((Control)(object)moveDownKpi).ID = "KpiECB_MoveDown";
		moveDownKpi.ClientOnClickUsingPostBackEventFromControl((Control)kpiPostBackEventHandler, "MoveDown=%MoveDownId%");
		((Control)(object)ecbMenuTemplate).Controls.Add((Control)(object)moveDownKpi);
	}

	private void createActionBar(bool editMode)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		toolBar = (ToolBar)((Control)(object)this).Page.LoadControl("/_controltemplates/ToolBar.ascx");
		toolBar.CssClass = "ms-menutoolbar";
		toolBar.ButtonSeparator = "<img src=\"/_layouts/images/blank.gif\" alt=\"\">";
		bool flag = isShowOnlyProblems();
		if (editMode || AlwaysShowFullToolbar)
		{
			ensureToolBarMenuTemplate();
			if (((SPSecurableObject)KpiList).DoesUserHavePermissions((SPBasePermissions)2))
			{
				toolBar.Template_Buttons = new KPIActionBarTemplate(this, toolBarNewKpiTemplate, toolBarActionsTemplate, flag, fullToolbar: true);
			}
			else
			{
				toolBar.Template_Buttons = new KPIActionBarTemplate(this, null, toolBarActionsTemplate, flag, fullToolbar: true);
			}
		}
		else
		{
			toolBar.Template_Buttons = new KPIActionBarTemplate(this, null, null, flag, fullToolbar: false);
		}
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add((Control)(object)toolBar);
		tableRow.Cells.Add(tableCell);
		toolBarTable.Width = new Unit(100.0, UnitType.Percentage);
		toolBarTable.CellPadding = 0;
		toolBarTable.CellSpacing = 0;
		tableCell.Width = new Unit(100.0, UnitType.Percentage);
		tableRow.Width = new Unit(100.0, UnitType.Percentage);
		toolBarTable.Rows.Add(tableRow);
	}

	private string extractMemberDisplayName(string memberUniqueName)
	{
		checked
		{
			if (memberUniqueName[memberUniqueName.Length - 1] != ']')
			{
				return memberUniqueName;
			}
			int num = memberUniqueName.LastIndexOf("[") + 1;
			if (num == -1 || num >= memberUniqueName.Length)
			{
				return memberUniqueName;
			}
			return memberUniqueName.Substring(num, memberUniqueName.Length - num - 1);
		}
	}

	private void logError(Exception ex)
	{
		ULS.SendExceptionTag(930115943u, ULSCat.msoulscat_SPS_BusinessData, ex, "KPI WebPart has an unexpected exception");
		logError(ex.Message);
	}

	private void logError(string errorMessage)
	{
		if (KpiTable != null)
		{
			KpiTable.Rows.Clear();
		}
		else
		{
			KpiTable = new Table();
			((Control)(object)this).Controls.Add(KpiTable);
		}
		Table table = new Table();
		table.CellPadding = 8;
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-vb2";
		tableCell.Controls.Add(new LiteralControl("<span class=\"required\">" + SPHttpUtility.HtmlEncode(errorMessage) + "</span>"));
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		tableCell2.Controls.Add(table);
		tableRow2.Cells.Add(tableCell2);
		KpiTable.Rows.Add(tableRow2);
	}

	private void SyncKpiOrder()
	{
		if (KpiOrder.Count == 0)
		{
			PopulateOrderList();
			return;
		}
		ArrayList arrayList = (ArrayList)KpiOrder.Clone();
		Hashtable hashtable = new Hashtable(KpiListItems.Count);
		checked
		{
			for (int i = 0; i < KpiListItems.Count; i++)
			{
				if (!KpiOrder.Contains(KpiListItems[i]))
				{
					KpiOrder.Add(KpiListItems[i]);
				}
				hashtable.Add(KpiListItems[i], KpiListItems[i]);
			}
			for (int j = 0; j < kpiOrder.Count; j++)
			{
				if (!hashtable.ContainsKey(kpiOrder[j]))
				{
					KpiOrder.RemoveAt(j);
					j--;
				}
			}
			bool flag = false;
			if (arrayList.Count != KpiOrder.Count)
			{
				flag = true;
			}
			else
			{
				for (int k = 0; k < arrayList.Count; k++)
				{
					if (arrayList[k] != KpiOrder[k])
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				SetSavePropertiesIfAllowed();
			}
		}
	}

	private void PopulateOrderList()
	{
		if (KpiOrder.Count == 0)
		{
			for (int i = 0; i < KpiListItems.Count; i = checked(i + 1))
			{
				KpiOrder.Add(KpiListItems[i]);
			}
		}
	}

	private static string GetMenuConfirmDeleteBlock()
	{
		return "\r\n\r\n            function ECBConfirmDeleteThenPostBack(postTargetID, deleteID)\r\n            {\r\n                if(confirm('" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)5983)) + "'))\r\n                {\r\n                    __doPostBack(postTargetID, deleteID);\r\n                }        \r\n            }\r\n\r\n            function ToolBarConfirmResetThenPostBack(postTargetID, resetID )\r\n            {\r\n                if(confirm('" + SPEncode.ScriptEncode(StringResourceManager.GetString((LocStringId)5984)) + "'))\r\n                {\r\n                    __doPostBack(postTargetID, resetID);\r\n                }        \r\n            }\r\n            ";
	}

	private bool isShowOnlyProblems()
	{
		if (toggleShowProblems.Value == "Yes")
		{
			return !ShowOnlyProblems;
		}
		return ShowOnlyProblems;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected virtual void OnDesignerLoad(EventArgs e)
	{
		isInDesigner = true;
		((Control)(object)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected virtual void OnDesignerPreRender(EventArgs e)
	{
		((Control)(object)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		OnDesignerLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		OnDesignerPreRender(e);
	}
}
