using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ResAvailabilityPage : PJWebPage
{
	[Flags]
	protected enum InvalidDateErrors
	{
		InvalidFromDate = 1,
		InvalidToDate = 2,
		DatesSwitched = 4,
		DateRangeTooLarge = 8
	}

	protected enum ChartType
	{
		AssignmentsByResource,
		AssignmentsByProject,
		Availability,
		Work
	}

	protected class LegendEntry
	{
		private readonly string id;

		private readonly string label;

		private readonly string color;

		private readonly bool isChecked;

		public string Id => id;

		public string Label => label;

		public string Color => color;

		public bool IsChecked => isChecked;

		public LegendEntry(string id, string label, string color, bool isChecked)
		{
			this.id = id;
			this.label = label;
			this.color = color;
			this.isChecked = isChecked;
		}
	}

	protected class ResourceAvailabilityOptions : IPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public DateTime FromDate { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public DateTime ToDate { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public short TimeScale { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool IncludeProposed { get; set; }

		public ResourceAvailabilityOptions()
		{
			SetDefaultDateRange();
		}

		public void SetDefaultDateRange()
		{
			FromDate = PJUtility.GetTodaysLocalDate();
			ToDate = FromDate.AddDays(42.0);
			TimeScale = 4;
		}
	}

	private const int ChartWidth = 700;

	private const int ChartHeight = 480;

	private const string UncheckedSeriesColor = "#FFFFFF";

	private const int startTimephasedIndex = 5;

	private const string ResourceListKey = "ResAvailabilityPage.ResourceList";

	protected string resGuidsStr;

	protected Guid[] resGuids;

	private int invalidDateErrors;

	private DataTable intervalTable;

	private TextConverter textConv;

	private bool canSeeAnyRes;

	private bool anyValidResources;

	private bool viewSelectionHasChanged;

	private bool legendEntriesChecked;

	private ProjectChart projectChart;

	private ResourceAvailabilityOptions pageProperties;

	protected Panel aggregateChartLabel;

	protected Panel idColorChangeWarning;

	protected TextBox idTxtDateRangeFrom;

	protected TextBox idTxtDateRangeTo;

	protected PWADropdown idDateUnits;

	protected CheckBox idIncludeProposedBooking;

	protected Literal projectChartContainer;

	protected Repeater legend;

	protected XmlGrid idAvailabilityGrid;

	protected HtmlInputHidden _Operation;

	protected HtmlInputHidden _selectedChartType;

	protected bool AnyValidResources
	{
		get
		{
			return anyValidResources;
		}
		set
		{
			anyValidResources = value;
		}
	}

	protected override string AccessDeniedErrorMessage
	{
		get
		{
			if (!canSeeAnyRes)
			{
				return PJUtility.GetLocalizedString("RM_AVAILABILITY_ERROR_NO_RESOURCES_AVAIL_TXT");
			}
			return base.AccessDeniedErrorMessage;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ResAvailability;
		}
	}

	private bool IsDataResourceBased => SelectedChartType != ChartType.AssignmentsByProject;

	protected ChartType SelectedChartType { get; private set; }

	protected bool IsModal => string.Compare(((Control)(object)this).Page.Request["IsModal"], "true", StringComparison.OrdinalIgnoreCase) == 0;

	protected bool ShowCapacityLegend
	{
		get
		{
			if (SelectedChartType != ChartType.AssignmentsByResource)
			{
				return SelectedChartType == ChartType.AssignmentsByProject;
			}
			return true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool CheckPagePermission()
	{
		if (!base.CheckPagePermission())
		{
			return false;
		}
		if (!((Page)(object)this).IsPostBack)
		{
			if (!GetResourcesListFromForm())
			{
				return false;
			}
			canSeeAnyRes = resGuids.Length != 0;
		}
		else
		{
			canSeeAnyRes = true;
		}
		return canSeeAnyRes;
	}

	private bool GetResourcesListFromForm()
	{
		resGuidsStr = base.PjContext.Request.Form["RESOURCE_UIDS"];
		if (string.IsNullOrEmpty(resGuidsStr))
		{
			resGuidsStr = GetQS("resourceUids");
		}
		return ProcessResourceGuidListString();
	}

	private bool ProcessResourceGuidListString()
	{
		if (!string.IsNullOrEmpty(resGuidsStr))
		{
			try
			{
				string[] array = resGuidsStr.Split(',');
				resGuids = new Guid[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					ref Guid reference = ref resGuids[i];
					reference = new Guid(array[i]);
				}
				return resGuids.Length >= 1;
			}
			catch (FormatException)
			{
				return false;
			}
			catch (ArgumentNullException)
			{
				return false;
			}
			catch (OverflowException)
			{
				return false;
			}
		}
		resGuids = new Guid[1];
		ref Guid reference2 = ref resGuids[0];
		reference2 = base.PjContext.UserGuid;
		return true;
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		base.PJWebPage_OnLoad(e);
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RESAVAILABILITY");
		if (base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
		{
			string text = (string.IsNullOrEmpty(resGuidsStr) ? string.Empty : ("?RESOURCE_UIDS=" + resGuidsStr));
			base.PjContext.RedirectPWAPage("RM/CapacityPlanning.aspx" + text);
			return;
		}
		textConv = new TextConverter(base.PjContext);
		pageProperties = new ResourceAvailabilityOptions();
		string text2 = PageUID.ToString();
		PropertyManager propertyManager = new PropertyManager();
		propertyManager.Init(null, pageProperties, PJContext.Current.PSI.PWAWebService.AdminGetUserWebpartProperties(text2), text2);
		if (!((Page)(object)this).IsPostBack)
		{
			SaveResourceListInViewState();
		}
		else
		{
			GetResourceListFromViewState();
			SetPropertiesBasedOnUI();
			PersistChangedProperties(propertyManager, text2);
			if (((Page)(object)this).Request.Params.Get("__EVENTTARGET") == "ResourceAvailabilityViews")
			{
				viewSelectionHasChanged = true;
			}
		}
		SelectedChartType = ((!string.IsNullOrEmpty(_selectedChartType.Value)) ? ((ChartType)Enum.Parse(typeof(ChartType), _selectedChartType.Value)) : ChartType.AssignmentsByResource);
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_ResourceAvailability_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_ResourceAvailability_Home }, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.resourcemanagers.js"), false);
		HandleExportExcelAndPrintGrid();
		LogUserEngagement("ResAvailability");
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		AddClientIDReference(_Operation);
		AddClientIDReference(_selectedChartType);
		((LayoutsPageBase)this).OnLoadComplete(e);
	}

	private void HandleExportExcelAndPrintGrid()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (_Operation.Value == "Print")
			{
				idAvailabilityGrid.GridRendering = new PrintGrid(((Page)(object)this).Title, base.PjContext);
			}
			else if (_Operation.Value == "ExportExcel")
			{
				idAvailabilityGrid.GridRendering = new ExportExcel(((Page)(object)this).Title);
			}
		}
	}

	private void SaveResourceListInViewState()
	{
		if (!string.IsNullOrEmpty(resGuidsStr))
		{
			((Control)(object)this).ViewState["ResAvailabilityPage.ResourceList"] = resGuidsStr;
		}
	}

	private void GetResourceListFromViewState()
	{
		resGuidsStr = ((Control)(object)this).ViewState["ResAvailabilityPage.ResourceList"] as string;
		ProcessResourceGuidListString();
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			SynchronizeUIControls();
		}
		InitializeGridAndChart();
		HandleInvalidDateErrors();
		base.OnPreRender(e);
	}

	private void HandleInvalidDateErrors()
	{
		if (invalidDateErrors != 0)
		{
			if ((invalidDateErrors & 1) != 0 || (invalidDateErrors & 2) != 0)
			{
				AddPageError(PJUtility.GetLocalizedString("RM_INVALID_DATE_RANGE_TXT"));
			}
			if ((invalidDateErrors & 4) != 0)
			{
				AddPageError(PJUtility.GetLocalizedString("RM_INVALID_DATE_RANGE_DATES_SWITCHED_TXT"));
			}
			if ((invalidDateErrors & 8) != 0)
			{
				AddPageError(PJUtility.GetLocalizedString("RM_AVAILABILITY_ERROR_INVALID_DATE_RANGE_DATE_RANGE_TOO_LARGE_TXT"));
			}
		}
	}

	private void SetPropertiesBasedOnUI()
	{
		invalidDateErrors = 0;
		if (textConv.Date.TryParse(idTxtDateRangeFrom.Text, MissingTimeAction.None, out var result))
		{
			if (result < PJUtility.ProjectMinDate || result > PJUtility.ProjectMaxDate)
			{
				invalidDateErrors |= 1;
			}
			else
			{
				pageProperties.FromDate = result;
			}
		}
		else
		{
			invalidDateErrors |= 1;
		}
		if (textConv.Date.TryParse(idTxtDateRangeTo.Text, MissingTimeAction.None, out result))
		{
			if (result < PJUtility.ProjectMinDate || result > PJUtility.ProjectMaxDate)
			{
				invalidDateErrors |= 2;
			}
			else
			{
				pageProperties.ToDate = result;
			}
		}
		else
		{
			invalidDateErrors |= 2;
		}
		pageProperties.TimeScale = short.Parse(idDateUnits.SelectedValue, Thread.CurrentThread.CurrentCulture);
		if (invalidDateErrors != 0)
		{
			pageProperties.SetDefaultDateRange();
		}
		FixFromAndToDates();
		pageProperties.IncludeProposed = idIncludeProposedBooking.Checked;
	}

	private void PersistChangedProperties(PropertyManager propertyManager, string persistenceKey)
	{
		IDictionary<string, string> propertiesToPersist = propertyManager.GetPropertiesToPersist();
		if (propertiesToPersist != null && propertiesToPersist.Count != 0)
		{
			if (propertiesToPersist.ContainsKey("FromDate") && !propertiesToPersist.ContainsKey("ToDate"))
			{
				propertiesToPersist.Add("ToDate", JsonUtility.SerializeDateTime(pageProperties.ToDate));
			}
			else if (propertiesToPersist.ContainsKey("ToDate") && !propertiesToPersist.ContainsKey("FromDate"))
			{
				propertiesToPersist.Add("FromDate", JsonUtility.SerializeDateTime(pageProperties.FromDate));
			}
			PJContext.Current.PSI.PWAWebService.AdminPersistUserWebpartProperties(persistenceKey, propertiesToPersist.Keys.ToArray(), propertiesToPersist.Values.ToArray(), null);
		}
	}

	private void FixFromAndToDates()
	{
		if (pageProperties.FromDate > pageProperties.ToDate)
		{
			DateTime fromDate = pageProperties.FromDate;
			pageProperties.FromDate = pageProperties.ToDate;
			pageProperties.ToDate = fromDate;
			if ((invalidDateErrors & 1) == 0 && (invalidDateErrors & 2) == 0)
			{
				invalidDateErrors |= 4;
			}
		}
		if (pageProperties.ToDate > pageProperties.FromDate.AddYears(5))
		{
			pageProperties.ToDate = pageProperties.FromDate.AddYears(5);
			if ((invalidDateErrors & 1) == 0 && (invalidDateErrors & 2) == 0)
			{
				invalidDateErrors |= 8;
			}
		}
		pageProperties.FromDate = pageProperties.FromDate.Date;
		pageProperties.ToDate = pageProperties.ToDate.Date;
	}

	private void SynchronizeUIControls()
	{
		string s;
		string s2;
		if ((s = ((Control)(object)this).Page.Request["FromDate"]) != null && textConv.Date.TryParse(s, MissingTimeAction.None, out var result) && (s2 = ((Control)(object)this).Page.Request["ToDate"]) != null && textConv.Date.TryParse(s2, MissingTimeAction.None, out var result2))
		{
			pageProperties.FromDate = result;
			pageProperties.ToDate = result2;
		}
		idTxtDateRangeFrom.Text = textConv.Date.ToString(pageProperties.FromDate, DateFormatType.ShortDate);
		idTxtDateRangeTo.Text = textConv.Date.ToString(pageProperties.ToDate, DateFormatType.ShortDate);
		idIncludeProposedBooking.Checked = pageProperties.IncludeProposed;
		string s3;
		if ((s3 = ((Control)(object)this).Page.Request["Units"]) != null && short.TryParse(s3, out var result3))
		{
			pageProperties.TimeScale = result3;
		}
		bool flag = false;
		for (int i = 0; i < idDateUnits.Items.Count; i++)
		{
			PWADropdownItem pWADropdownItem = idDateUnits.Items[i];
			if (pWADropdownItem.Value == pageProperties.TimeScale.ToString(Thread.CurrentThread.CurrentCulture))
			{
				pWADropdownItem.Selected = true;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			PWADropdownItem pWADropdownItem2 = idDateUnits.Items[0];
			pWADropdownItem2.Selected = true;
		}
	}

	protected void InitializeGridAndChart()
	{
		projectChartContainer.Text = string.Empty;
		DataSet dataSet = GetDataSet();
		InitializeData(dataSet, out var capacityValues, out var seriesDataByCaption, out var checkedSeries, out var availabilitySeriesCaption);
		InitializeGrid(dataSet);
		try
		{
			InitializeChartObject();
		}
		catch (FileNotFoundException)
		{
			AddPageError(PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"));
			return;
		}
		InitializeLegend(seriesDataByCaption, checkedSeries, availabilitySeriesCaption);
		InitializeChartContents(dataSet, capacityValues, seriesDataByCaption, checkedSeries, availabilitySeriesCaption);
	}

	private void InitializeGrid(DataSet ds)
	{
		idAvailabilityGrid.HeaderStyle.Height = new Unit(22);
		idAvailabilityGrid.PagerStyle.Mode = PagerMode.NumericPages;
		idAvailabilityGrid.AllowSorting = false;
		idAvailabilityGrid.AllowPaging = false;
		idAvailabilityGrid.BackImageUrl = "";
		idAvailabilityGrid.GridStructure = GetAvailabilityGridStruct(ds);
		XmlGridBinding xmlGridBinding = new XmlGridBinding(ds.Tables["TimephasedData"], idAvailabilityGrid.GridStructure);
		xmlGridBinding.OnAfterCreateGridRows += MyOnAfterCreateGridRows;
		idAvailabilityGrid.DataSource = xmlGridBinding;
		idAvailabilityGrid.DataBind();
	}

	private void InitializeData(DataSet ds, out float[] capacityValues, out IDictionary<string, float[]> seriesDataByCaption, out IDictionary<string, bool> checkedSeries, out string availabilitySeriesCaption)
	{
		int count = intervalTable.Rows.Count;
		capacityValues = new float[count];
		seriesDataByCaption = new SortedDictionary<string, float[]>();
		checkedSeries = GetCheckedSeries();
		availabilitySeriesCaption = null;
		foreach (DataRow row in ds.Tables["TimephasedData"].Rows)
		{
			Resource.TimePhasedRowType timePhasedRowType = (Resource.TimePhasedRowType)row["RowType"];
			string text = (IsDataResourceBased ? row["ResourceName"] : row["ProjectName"]) as string;
			if (!IsDataResourceBased && timePhasedRowType == Resource.TimePhasedRowType.Availability)
			{
				if (!checkedSeries.ContainsKey(text))
				{
					checkedSeries.Add(text, value: false);
				}
				availabilitySeriesCaption = text;
			}
			if (timePhasedRowType == Resource.TimePhasedRowType.Capacity)
			{
				if (!IsDataResourceBased || IsSeriesCheckedInLegend(checkedSeries, text))
				{
					IncrementValues(capacityValues, ds, row);
				}
				continue;
			}
			if (!seriesDataByCaption.ContainsKey(text))
			{
				seriesDataByCaption.Add(text, new float[count]);
			}
			float[] dataValues = seriesDataByCaption[text];
			if (IsSeriesCheckedInLegend(checkedSeries, text))
			{
				if (timePhasedRowType == Resource.TimePhasedRowType.Assignment && SelectedChartType != ChartType.Availability)
				{
					IncrementValues(dataValues, ds, row);
				}
				else if (timePhasedRowType == Resource.TimePhasedRowType.Availability && (SelectedChartType == ChartType.AssignmentsByProject || SelectedChartType == ChartType.Availability))
				{
					IncrementValues(dataValues, ds, row);
				}
			}
		}
	}

	private void InitializeChartObject()
	{
		projectChart = new ProjectChart();
		((WebControl)(object)projectChart).Width = new Unit(700);
		((WebControl)(object)projectChart).Height = new Unit(480);
		switch (SelectedChartType)
		{
		case ChartType.AssignmentsByResource:
			projectChart.Template = new AssignmentWorkChartTemplate
			{
				Title = PJUtility.GetLocalizedString("PROJECT_CHART_ASSIGNMENT_WORK_RESOURCE_CHART_TITLE")
			};
			break;
		case ChartType.AssignmentsByProject:
			projectChart.Template = new AssignmentWorkChartTemplate
			{
				Title = PJUtility.GetLocalizedString("PROJECT_CHART_ASSIGNMENT_WORK_PROJECT_CHART_TITLE")
			};
			break;
		case ChartType.Availability:
			projectChart.Template = new AvailabilityChartTemplate
			{
				Title = PJUtility.GetLocalizedString("PROJECT_CHART_REMAINING_AVAILABILITY_CHART_TITLE"),
				YAxisTitle = PJUtility.GetLocalizedString("PROJECT_CHART_REMAINING_AVAILABILITY_Y_AXIS_TITLE")
			};
			break;
		case ChartType.Work:
			projectChart.Template = new AvailabilityChartTemplate
			{
				Title = PJUtility.GetLocalizedString("PROJECT_CHART_WORK_CHART_TITLE"),
				YAxisTitle = PJUtility.GetLocalizedString("PROJECT_CHART_WORK_Y_AXIS_TITLE")
			};
			break;
		}
	}

	private void InitializeLegend(IDictionary<string, float[]> seriesDataByCaption, IDictionary<string, bool> checkedSeries, string availabilitySeriesCaption)
	{
		bool flag = ((SelectedChartType == ChartType.AssignmentsByResource || SelectedChartType == ChartType.AssignmentsByProject) ? (seriesDataByCaption.Count <= 36) : (seriesDataByCaption.Count <= 10));
		bool flag2 = false;
		if (!flag)
		{
			int num = seriesDataByCaption.Count - checkedSeries.Count((KeyValuePair<string, bool> series) => !series.Value);
			flag2 = ((SelectedChartType == ChartType.AssignmentsByResource || SelectedChartType == ChartType.AssignmentsByProject) ? (num > 36) : (num > 10));
		}
		idColorChangeWarning.Visible = !flag && !flag2;
		aggregateChartLabel.Visible = flag2;
		if (((Page)(object)this).IsPostBack && !viewSelectionHasChanged && !legendEntriesChecked)
		{
			return;
		}
		LegendEntry[] array = new LegendEntry[seriesDataByCaption.Count];
		uint num2 = 0u;
		uint num3 = 0u;
		uint num4 = 0u;
		if (!string.IsNullOrEmpty(availabilitySeriesCaption))
		{
			bool isChecked = IsSeriesCheckedInLegend(checkedSeries, availabilitySeriesCaption);
			array[num2] = new LegendEntry("LegendEntry-" + num2.ToString(Thread.CurrentThread.CurrentCulture), SPHttpUtility.HtmlEncode(availabilitySeriesCaption), GetSeriesColor(num3, num4, isChecked, flag), isChecked);
			num2++;
			num4++;
			num3++;
		}
		foreach (string key in seriesDataByCaption.Keys)
		{
			if (!string.IsNullOrEmpty(availabilitySeriesCaption) && !(key != availabilitySeriesCaption))
			{
				continue;
			}
			if (IsSeriesCheckedInLegend(checkedSeries, key))
			{
				array[num2] = new LegendEntry("LegendEntry-" + num2.ToString(Thread.CurrentThread.CurrentCulture), SPHttpUtility.HtmlEncode(key), GetSeriesColor(num3, num4, isChecked: true, flag), isChecked: true);
				num2++;
				if (!flag2)
				{
					num4++;
				}
			}
			num3++;
		}
		num3 = ((!string.IsNullOrEmpty(availabilitySeriesCaption)) ? 1u : 0u);
		foreach (string key2 in seriesDataByCaption.Keys)
		{
			if (!string.IsNullOrEmpty(availabilitySeriesCaption) && !(key2 != availabilitySeriesCaption))
			{
				continue;
			}
			if (!IsSeriesCheckedInLegend(checkedSeries, key2))
			{
				array[num2] = new LegendEntry("LegendEntry-" + num2.ToString(Thread.CurrentThread.CurrentCulture), SPHttpUtility.HtmlEncode(key2), GetSeriesColor(num3, num4, isChecked: false, flag), isChecked: false);
				num2++;
				if (!flag2)
				{
					num4++;
				}
			}
			num3++;
		}
		legend.DataSource = array;
		legend.DataBind();
	}

	private void InitializeChartContents(DataSet ds, float[] capacityValues, IDictionary<string, float[]> seriesDataByCaption, IDictionary<string, bool> checkedSeries, string availabilitySeriesCaption)
	{
		bool flag = !idColorChangeWarning.Visible;
		bool visible = aggregateChartLabel.Visible;
		if (projectChart == null || invalidDateErrors != 0)
		{
			return;
		}
		if (SelectedChartType == ChartType.AssignmentsByResource || SelectedChartType == ChartType.AssignmentsByProject)
		{
			string localizedString = GetLocalizedString("RM_AVAILABILITY_CAPACITY");
			AddSeriesToChart("Capacity", localizedString, capacityValues, isChecked: true, ds);
		}
		int num = 1;
		if (!string.IsNullOrEmpty(availabilitySeriesCaption))
		{
			bool flag2 = IsSeriesCheckedInLegend(checkedSeries, availabilitySeriesCaption);
			if (flag2 || flag)
			{
				string seriesName = GetSeriesPrefix() + num.ToString(Thread.CurrentThread.CurrentCulture);
				float[] seriesData = seriesDataByCaption[availabilitySeriesCaption];
				AddSeriesToChart(seriesName, availabilitySeriesCaption, seriesData, flag2, ds);
				num++;
			}
		}
		if (visible)
		{
			float[] array = null;
			foreach (KeyValuePair<string, float[]> item in seriesDataByCaption)
			{
				if (!IsSeriesCheckedInLegend(checkedSeries, item.Key) || (!string.IsNullOrEmpty(availabilitySeriesCaption) && !(item.Key != availabilitySeriesCaption)))
				{
					continue;
				}
				if (array == null)
				{
					array = item.Value;
					continue;
				}
				for (int i = 0; i < array.Length; i++)
				{
					array[i] += item.Value[i];
				}
			}
			string seriesName2 = GetSeriesPrefix() + num.ToString(Thread.CurrentThread.CurrentCulture);
			AddSeriesToChart(seriesName2, null, array, isChecked: true, ds);
		}
		else
		{
			foreach (KeyValuePair<string, float[]> item2 in seriesDataByCaption)
			{
				string key = item2.Key;
				if (string.IsNullOrEmpty(availabilitySeriesCaption) || key != availabilitySeriesCaption)
				{
					float[] value = item2.Value;
					string seriesName3 = GetSeriesPrefix() + num.ToString(Thread.CurrentThread.CurrentCulture);
					bool flag3 = IsSeriesCheckedInLegend(checkedSeries, key);
					if (flag3 || flag)
					{
						AddSeriesToChart(seriesName3, key, value, flag3, ds);
						num++;
					}
				}
			}
		}
		try
		{
			projectChart.UpdateImage();
			projectChartContainer.Text = projectChart.RenderContents();
		}
		catch (ProjectChartException ex)
		{
			AddPageError(ex.Message);
		}
		catch (Exception ex2)
		{
			PJUtility.SendTraceTag(1714971492u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Resource Availability: An exception occurred while preparing the ProjectChart: {0}", ex2);
			AddPageError(PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"));
		}
	}

	private string GetSeriesColor(uint seriesIndex, uint colorIndex, bool isChecked, bool uncheckedSeriesGetColors)
	{
		if (projectChart == null)
		{
			return "#FFFFFF";
		}
		uint seriesIndex2 = (uncheckedSeriesGetColors ? seriesIndex : colorIndex);
		if (projectChart.Template is AvailabilityChartTemplate)
		{
			if (!isChecked && !uncheckedSeriesGetColors)
			{
				return AvailabilityChartTemplate.UncheckedSeriesColor;
			}
			return AvailabilityChartTemplate.GetSeriesColor(seriesIndex2);
		}
		if (!isChecked && !uncheckedSeriesGetColors)
		{
			return AssignmentWorkChartTemplate.UncheckedSeriesColor;
		}
		return AssignmentWorkChartTemplate.GetSeriesColor(seriesIndex2);
	}

	private string GetSeriesPrefix()
	{
		if (projectChart == null)
		{
			return string.Empty;
		}
		if (projectChart.Template is AvailabilityChartTemplate)
		{
			return "Resource ";
		}
		return "Resource/Project ";
	}

	private DataSet GetDataSet()
	{
		DataSet dataSet = base.PjContext.PSI.ResourceWebService.ReadResourceAvailabilityForGrid(resGuids, pageProperties.FromDate.Date, pageProperties.ToDate.Date, pageProperties.TimeScale, pageProperties.IncludeProposed);
		DataTable dataTable = dataSet.Tables["TimephasedData"];
		for (int i = 5; i < dataTable.Columns.Count; i++)
		{
			foreach (DataRow row in dataTable.Rows)
			{
				row[i] = (float)row[i] * 100f;
			}
		}
		LocalizeBuiltInProjectNames(dataSet);
		intervalTable = dataSet.Tables["Dates"];
		return dataSet;
	}

	private static bool IsSeriesCheckedInLegend(IDictionary<string, bool> checkedSeries, string caption)
	{
		if (checkedSeries == null || !checkedSeries.ContainsKey(caption))
		{
			return true;
		}
		return checkedSeries[caption];
	}

	private bool IsTimePhasedColumn(DataColumn col)
	{
		return col.Ordinal >= 5;
	}

	private void IncrementValues(float[] dataValues, DataSet dataSet, DataRow timephasedRow)
	{
		int num = 0;
		int num2 = 0;
		foreach (DataColumn column in dataSet.Tables["TimephasedData"].Columns)
		{
			string text = column.ToString();
			if (IsTimePhasedColumn(column))
			{
				if ((string)intervalTable.Rows[num]["IntervalName"] != text)
				{
					num = FindIntervalRowIndex(text);
				}
				DateTime start = (DateTime)intervalTable.Rows[num]["StartDate"];
				DateTime end = (DateTime)intervalTable.Rows[num]["EndDate"];
				GetIntervalColumnName(start, end);
				float num3 = (float)timephasedRow[column];
				num3 /= (float)(WorkConverter.WorkUnitsPerMinute * 60);
				dataValues[num2] += num3;
				num++;
				num2++;
			}
		}
	}

	private void AddSeriesToChart(string seriesName, string seriesCaption, float[] seriesData, bool isChecked, DataSet dataSet)
	{
		if (isChecked)
		{
			ProjectChart.DataPoint[] array = new ProjectChart.DataPoint[seriesData.Length];
			int num = 0;
			int num2 = 0;
			foreach (DataColumn column in dataSet.Tables["TimephasedData"].Columns)
			{
				string text = column.ToString();
				if (IsTimePhasedColumn(column))
				{
					if ((string)intervalTable.Rows[num]["IntervalName"] != text)
					{
						num = FindIntervalRowIndex(text);
					}
					DateTime dateTime = (DateTime)intervalTable.Rows[num]["StartDate"];
					DateTime end = (DateTime)intervalTable.Rows[num]["EndDate"];
					string intervalColumnName = GetIntervalColumnName(dateTime, end);
					array[num2] = new ProjectChart.DataPoint(intervalColumnName, dateTime, seriesData[num2]);
					num++;
					num2++;
				}
			}
			projectChart.AddSeries(seriesName, seriesCaption, array);
		}
		else
		{
			projectChart.AddSeries(seriesName, null, null);
		}
	}

	private void LocalizeBuiltInProjectNames(DataSet ds)
	{
		foreach (DataRow row in ds.Tables["TimephasedData"].Rows)
		{
			switch ((Resource.TimePhasedRowType)row["RowType"])
			{
			case Resource.TimePhasedRowType.Capacity:
				row["ProjectName"] = GetLocalizedString("RM_AVAILABILITY_CAPACITY");
				break;
			case Resource.TimePhasedRowType.Availability:
				row["ProjectName"] = GetLocalizedString("RM_AVAILABILITY_AVAILABILITY");
				break;
			}
		}
	}

	protected XmlGridStructure GetAvailabilityGridStruct(DataSet ds)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.FixedLayout = false;
		int num = 0;
		foreach (DataColumn column in ds.Tables["TimephasedData"].Columns)
		{
			if (column.ColumnName.Equals("ProjectName") && IsDataResourceBased)
			{
				XmlGridTextColumn value = new XmlGridTextColumn(column.ToString(), GetLocalizedString("RM_AVAILABILITY_NAME_COL"), column.ToString(), editable: false, base.PjContext);
				xmlGridStructure.Columns.Add(value);
			}
			else if (column.ColumnName.Equals("ResourceName") && !IsDataResourceBased)
			{
				XmlGridTextColumn value2 = new XmlGridTextColumn(column.ToString(), GetLocalizedString("RM_AVAILABILITY_NAME_COL"), column.ToString(), editable: false, base.PjContext);
				xmlGridStructure.Columns.Add(value2);
			}
			else if (column.ColumnName.Equals("Utilization"))
			{
				XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn(column.ColumnName, GetLocalizedString("RM_AVAILABILITY_UTILIZATION_LABEL"), column.ColumnName, editable: false, base.PjContext);
				xmlGridTextColumn.AddTranslation((short)(-1), string.Empty);
				xmlGridTextColumn.AddTranslation((short)0, GetLocalizedString("RM_AVAILABILITY_UTILIZATION_ASSN"));
				xmlGridTextColumn.AddTranslation((short)1, GetLocalizedString("RM_AVAILABILITY_UTILIZATION_RES_PLAN"));
				xmlGridTextColumn.AddTranslation((short)2, GetLocalizedString("RM_AVAILABILITY_UTILIZATION_BOTH"));
				xmlGridTextColumn.AddTranslation((short)3, GetLocalizedString("RM_AVAILABILITY_UTILIZATION_ADMIN_TIME"));
				xmlGridStructure.Columns.Add(xmlGridTextColumn);
			}
			else if (IsTimePhasedColumn(column))
			{
				if (!((string)intervalTable.Rows[num]["IntervalName"]).Equals(column.ToString()))
				{
					num = FindIntervalRowIndex(column.ToString());
				}
				DateTime start = (DateTime)intervalTable.Rows[num]["StartDate"];
				DateTime end = (DateTime)intervalTable.Rows[num]["EndDate"];
				string intervalColumnName = GetIntervalColumnName(start, end);
				XmlGridNumericColumn xmlGridNumericColumn = new XmlGridNumericColumn(column.ToString(), intervalColumnName, column.ToString(), editable: false, ConversionType.Work, DurationFormatType.Invalid, WorkFormatType.Hours, base.PjContext);
				xmlGridNumericColumn.WrapText = true;
				xmlGridStructure.Columns.Add(xmlGridNumericColumn);
				num++;
			}
		}
		xmlGridStructure.ChangelistProps.Add("RowType", "RowType");
		if (IsDataResourceBased)
		{
			xmlGridStructure.GroupDisplayColumn = "ProjectName";
			xmlGridStructure.AddGroupColumn("ResourceName", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("ProjectName", ListSortDirection.Ascending);
		}
		else
		{
			xmlGridStructure.GroupDisplayColumn = "ResourceName";
			xmlGridStructure.AddGroupColumn("ProjectName", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("ResourceName", ListSortDirection.Ascending);
		}
		xmlGridStructure.KeyColumn = "AssignmentUID";
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.None;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	private void MyOnAfterCreateGridRows(XmlGridBinding sender, XmlGridBindingEventArgs args)
	{
		DataTable dt = args.dt;
		ArrayList arrayList = new ArrayList();
		foreach (DataColumn column in dt.Columns)
		{
			if (IsTimePhasedColumn(column))
			{
				arrayList.Add(column.ColumnName);
			}
		}
		AnyValidResources = args.Rows.Count != 0;
		if (!AnyValidResources)
		{
			return;
		}
		List<float> list = new List<float>(arrayList.Count);
		XmlGridRow xmlGridRow = args.Rows[0];
		for (int i = 0; i < args.Rows.Count; i++)
		{
			XmlGridRow xmlGridRow2 = args.Rows[i];
			if (xmlGridRow2.IsGroupHeader)
			{
				if (i == 0)
				{
					for (int j = 0; j < arrayList.Count; j++)
					{
						list.Add(0f);
					}
				}
				else
				{
					for (int k = 0; k < arrayList.Count; k++)
					{
						xmlGridRow[(string)arrayList[k]] = list[k];
					}
					for (int l = 0; l < arrayList.Count; l++)
					{
						list[l] = 0f;
					}
				}
				xmlGridRow = xmlGridRow2;
			}
			else if (Resource.TimePhasedRowType.Assignment == (Resource.TimePhasedRowType)xmlGridRow2["RowType"] || !IsDataResourceBased)
			{
				object[] colArray = xmlGridRow2.GetColArray();
				for (int m = 0; m < arrayList.Count; m++)
				{
					double num = (float)colArray[5 + m];
					list[m] = float.Parse(list[m].ToString(Thread.CurrentThread.CurrentCulture), Thread.CurrentThread.CurrentCulture) + (float)num;
				}
			}
		}
		for (int n = 0; n < arrayList.Count; n++)
		{
			xmlGridRow[(string)arrayList[n]] = list[n];
		}
	}

	protected int FindIntervalRowIndex(string intervalName)
	{
		for (int i = 0; i < intervalTable.Rows.Count; i++)
		{
			if (((string)intervalTable.Rows[i]["IntervalName"]).Equals(intervalName))
			{
				return i;
			}
		}
		base.PjContext.RedirectWebPartPage("Resources.aspx");
		return -1;
	}

	protected string GetIntervalColumnName(DateTime start, DateTime end)
	{
		return textConv.Date.ToString(start, DateFormatType.ShortDate);
	}

	private Dictionary<string, bool> GetCheckedSeries()
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		if (legend != null && !viewSelectionHasChanged)
		{
			foreach (RepeaterItem item in legend.Items)
			{
				string text = null;
				bool? flag = null;
				foreach (Control control in item.Controls)
				{
					if (control is Label && control.Controls != null && control.Controls.Count == 1 && control.Controls[0] is DataBoundLiteralControl)
					{
						string text2 = ((DataBoundLiteralControl)control.Controls[0]).Text;
						text = text2.Replace("&#39;", "'");
					}
					else if (control is CheckBox)
					{
						flag = ((CheckBox)control).Checked;
					}
					if (text != null && flag.HasValue)
					{
						dictionary.Add(text, flag.Value);
						break;
					}
				}
			}
		}
		return dictionary;
	}

	protected void OnLegendEntryChecked(object sender, EventArgs args)
	{
		legendEntriesChecked = true;
	}
}
