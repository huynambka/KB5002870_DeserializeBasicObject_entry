using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class CapacityPlanningPage : PJWebPage
{
	protected class CapacityPlanningPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.Never)]
		public string ResourceUidsStr { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool IncludeProposedBookings { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int WorkUnits { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int TimeScale { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int SelectedViewType { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string DateEarliestSerialized { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string DateLatestSerialized { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string JsGridFields { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasViewResourceAvailabilityPermission { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int UpperThreshold { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int LowerThreshold { get; set; }

		public CapacityPlanningPropertyGroup(PJContext pjContext)
		{
			JsGridFields = string.Empty;
			WorkUnits = 0;
			TimeScale = 0;
			SelectedViewType = 0;
			IncludeProposedBookings = false;
			DateEarliestSerialized = string.Empty;
			DateLatestSerialized = string.Empty;
		}
	}

	private const string _persistenceKey = "CapacityPlanningJSGridControl";

	private PropertyManager _propertyManager;

	private CapacityPlanningPropertyGroup _properties;

	protected PJViewJSGrid capacityPlanningGrid;

	protected bool _rightToLeftLanguage;

	protected string _resGuidsStr;

	protected Guid[] _resGuids;

	protected int _selectedChartType;

	protected int _timeScale;

	protected int _workUnit;

	protected bool _includeProposedBooking;

	protected string _startDate;

	protected string _endDate;

	protected int _upperThreshold;

	protected int _lowerThreshold;

	protected string _highChartsSeriesJson;

	protected string _legendTitle;

	protected string _download;

	protected string _downloadJPEG;

	protected string _downloadPosition;

	protected string _exportingPosition;

	protected string _printChart;

	protected string _downloadPDF;

	protected string _downloadPNG;

	protected string _downloadSVG;

	protected string _loading;

	protected string _resetZoom;

	protected string _resetZoomTitle;

	protected string _legendPosition;

	protected string _xAxisRotation;

	protected string _yAxisOpposite;

	protected string _xAxisCategoryReverse;

	protected string _legendRtl;

	protected string SatelliteClassName => "PJ.CapacityPlanningSatelliteImpl";

	protected string ControlId => "CapacityPlanningJSGridControl";

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CapacityPlanning;
		}
	}

	protected virtual RibbonItem[] RibbonTrimmedItems
	{
		get
		{
			List<RibbonItem> list = new List<RibbonItem>();
			if (!base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
			{
				list.Add(RibbonItem.Ribbon_Tabs_CapacityPlanning_Home_View_ViewsDropdown_Menu_Views_HeatmapCapacityEngagement);
				list.Add(RibbonItem.Ribbon_Tabs_CapacityPlanning_Home_GoTo_Requests);
			}
			if (base.PjContext.PSI.PWAWebService.IsReportingRollupFeatureEnabled())
			{
				switch ((Admin.ReportingTimephasedMode)base.PjContext.PSI.PWAWebService.GetReportingTimephasedMode())
				{
				case Admin.ReportingTimephasedMode.FiscalYear:
					list.Add(RibbonItem.Ribbon_Tabs_CapacityPlanning_Home_Filters_TimeScaleDropdown_Menu_TimeScale_Months);
					list.Add(RibbonItem.Ribbon_Tabs_CapacityPlanning_Home_Filters_TimeScaleDropdown_Menu_TimeScale_Weeks);
					list.Add(RibbonItem.Ribbon_Tabs_CapacityPlanning_Home_Filters_TimeScaleDropdown_Menu_TimeScale_Days);
					break;
				case Admin.ReportingTimephasedMode.Monthly:
					list.Add(RibbonItem.Ribbon_Tabs_CapacityPlanning_Home_Filters_TimeScaleDropdown_Menu_TimeScale_Weeks);
					list.Add(RibbonItem.Ribbon_Tabs_CapacityPlanning_Home_Filters_TimeScaleDropdown_Menu_TimeScale_Days);
					break;
				case Admin.ReportingTimephasedMode.Weekly:
					list.Add(RibbonItem.Ribbon_Tabs_CapacityPlanning_Home_Filters_TimeScaleDropdown_Menu_TimeScale_Days);
					break;
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list.ToArray();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool CheckPagePermission()
	{
		return base.CheckPagePermission();
	}

	protected override void OnInit(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("jquery_1_4_3_min.js"), false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("highcharts.js"), false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("exporting.js"), false);
		InitPropertyManager();
		_rightToLeftLanguage = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
		GetResourcesAndProcessResourceListFromForm();
		_selectedChartType = InitSelectedViewType(_properties.SelectedViewType);
		_timeScale = InitTimeScale(_properties.TimeScale);
		_workUnit = InitWorkUnits(_properties.WorkUnits);
		_includeProposedBooking = _properties.IncludeProposedBookings;
		_upperThreshold = ((_properties.UpperThreshold == 0) ? 10 : _properties.UpperThreshold);
		_lowerThreshold = ((_properties.LowerThreshold == 0) ? (-10) : _properties.LowerThreshold);
		DateTime todaysLocalDate = PJUtility.GetTodaysLocalDate();
		_startDate = (string.IsNullOrEmpty(_properties.DateEarliestSerialized) ? JsonUtility.SerializeDateTime(todaysLocalDate) : _properties.DateEarliestSerialized);
		_endDate = (string.IsNullOrEmpty(_properties.DateLatestSerialized) ? JsonUtility.SerializeDateTime(todaysLocalDate.AddDays(15.0)) : _properties.DateLatestSerialized);
		_printChart = PJUtility.GetLocalizedString("CAPACITY_PLANNING_DOWNLOAD_PRINT");
		_legendTitle = PJUtility.GetLocalizedString("CAPACITY_PLANNING_LEGEND_TITLE");
		_download = PJUtility.GetLocalizedString("CAPACITY_PLANNING_DOWNLOAD");
		_downloadJPEG = PJUtility.GetLocalizedString("CAPACITY_PLANNING_DOWNLOAD_JPEG");
		_downloadPDF = PJUtility.GetLocalizedString("CAPACITY_PLANNING_DOWNLOAD_PDF");
		_downloadPNG = PJUtility.GetLocalizedString("CAPACITY_PLANNING_DOWNLOAD_PNG");
		_downloadSVG = PJUtility.GetLocalizedString("CAPACITY_PLANNING_DOWNLOAD_SVG");
		_loading = PJUtility.GetLocalizedString("CAPACITY_PLANNING_LOADING");
		_resetZoom = PJUtility.GetLocalizedString("CAPACITY_PLANNING_RESETZOOM");
		_resetZoomTitle = PJUtility.GetLocalizedString("CAPACITY_PLANNING_RESETZOOMTITLE");
		_exportingPosition = (_rightToLeftLanguage ? "left" : "right");
		_downloadPosition = (_rightToLeftLanguage ? "left" : "right");
		_legendPosition = (_rightToLeftLanguage ? "left" : "right");
		_xAxisRotation = (_rightToLeftLanguage ? "45" : "-45");
		_yAxisOpposite = (_rightToLeftLanguage ? "true" : "false");
		_xAxisCategoryReverse = (_rightToLeftLanguage ? "true" : "false");
		_legendRtl = (_rightToLeftLanguage ? "true" : "false");
		InitializeHighCharts();
		CapacityPlanningPropertyGroup capacityPlanningPropertyGroup = new CapacityPlanningPropertyGroup(base.PjContext);
		capacityPlanningPropertyGroup.ResourceUidsStr = _resGuidsStr;
		capacityPlanningPropertyGroup.SelectedViewType = _selectedChartType;
		capacityPlanningPropertyGroup.TimeScale = _timeScale;
		capacityPlanningPropertyGroup.WorkUnits = _workUnit;
		capacityPlanningPropertyGroup.IncludeProposedBookings = _includeProposedBooking;
		capacityPlanningPropertyGroup.DateEarliestSerialized = _startDate;
		capacityPlanningPropertyGroup.DateLatestSerialized = _endDate;
		capacityPlanningPropertyGroup.UpperThreshold = _upperThreshold;
		capacityPlanningPropertyGroup.LowerThreshold = _lowerThreshold;
		capacityPlanningPropertyGroup.HasViewResourceAvailabilityPermission = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ViewResourceAvailability];
		capacityPlanningGrid.PropertyGroup = capacityPlanningPropertyGroup;
		((JSGrid)capacityPlanningGrid).JSControllerClassName = SatelliteClassName;
		((JSGrid)capacityPlanningGrid).IncludeGanttJavaScript = false;
		capacityPlanningGrid.DefaultViewId = new Guid("965241B9-6393-401F-AF6A-B066CE70F1D0");
		capacityPlanningGrid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.CapacityPlanningComponent";
		capacityPlanningGrid.RibbonComponentInstanceName = "capacityPlanningComponent";
		capacityPlanningGrid.RibbonComponentCustomConstructorArgs = "PJ.ClientApi.CapacityPlanning";
		capacityPlanningGrid.ControlId = ControlId;
		capacityPlanningGrid.InitializationParams["GridOwnerId"] = "idGridDiv";
		capacityPlanningGrid.ServerInReadOnlyMode = base.PjContext != null && base.PjContext.IsReadOnly;
		capacityPlanningGrid.ShouldRegisterSPRibbonScript = true;
		capacityPlanningGrid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.resourcemanagers.js");
		capacityPlanningGrid.SatelliteDependencies.Add("SP.DateTimeUtil.js");
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RESAVAILABILITY");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_CapacityPlanning_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_CapacityPlanning_Home }, null, RibbonTrimmedItems);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "CapacityPlanningPage" }), false);
		LogUserEngagement("CapacityPlanning");
		base.PJWebPage_OnLoad(e);
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		CssRegistration.Register("Themable/corev15.css");
		base.OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
	}

	protected void InitializeHighCharts()
	{
		string text = PJContext.Current.PSI.PWAWebService.CapacityPlanningDataGetCapacityPlanningHighChartsSeriesJson(_resGuids, _selectedChartType, _startDate, _endDate, _timeScale, _workUnit, _includeProposedBooking, _rightToLeftLanguage);
		_highChartsSeriesJson = (string.IsNullOrEmpty(text) ? "undefined" : text);
	}

	private void GetResourcesAndProcessResourceListFromForm()
	{
		_resGuidsStr = base.PjContext.Request["RESOURCE_UIDS"];
		if (!string.IsNullOrEmpty(_resGuidsStr))
		{
			string[] array = _resGuidsStr.Split(',');
			_resGuids = new Guid[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				ref Guid reference = ref _resGuids[i];
				reference = new Guid(array[i]);
			}
		}
		else
		{
			_resGuids = new Guid[1];
			ref Guid reference2 = ref _resGuids[0];
			reference2 = base.PjContext.UserGuid;
		}
	}

	private void InitPropertyManager()
	{
		DataSet persistedValues = PJContext.Current.PSI.PWAWebService.AdminGetUserWebpartProperties("CapacityPlanningJSGridControl");
		_properties = new CapacityPlanningPropertyGroup(base.PjContext);
		_propertyManager = new PropertyManager();
		_propertyManager.Init(null, _properties, persistedValues, "CapacityPlanningJSGridControl");
	}

	private int InitSelectedViewType(int viewType)
	{
		if (viewType >= 0 && viewType <= 4)
		{
			return viewType;
		}
		return 0;
	}

	private int InitTimeScale(int timeScale)
	{
		if (timeScale >= 0 && timeScale <= 4)
		{
			if (base.PjContext.PSI.PWAWebService.IsReportingRollupFeatureEnabled())
			{
				Admin.ReportingTimephasedMode reportingTimephasedMode = (Admin.ReportingTimephasedMode)base.PjContext.PSI.PWAWebService.GetReportingTimephasedMode();
				bool flag = false;
				switch (reportingTimephasedMode)
				{
				case Admin.ReportingTimephasedMode.FiscalYear:
					if (timeScale < 3)
					{
						timeScale = 3;
						flag = true;
					}
					break;
				case Admin.ReportingTimephasedMode.Monthly:
					if (timeScale < 2)
					{
						timeScale = 2;
						flag = true;
					}
					break;
				case Admin.ReportingTimephasedMode.Weekly:
					if (timeScale < 1)
					{
						timeScale = 1;
						flag = true;
					}
					break;
				}
				if (flag)
				{
					string[] propnames = new string[1] { "TimeScale" };
					string[] propstrings = new string[1] { timeScale.ToString() };
					base.PjContext.PSI.PWAWebService.AdminPersistUserWebpartProperties("CapacityPlanningJSGridControl", propnames, propstrings, null);
				}
			}
			return timeScale;
		}
		return 0;
	}

	private int InitWorkUnits(int workUnit)
	{
		if (workUnit >= 0 && workUnit <= 2)
		{
			return workUnit;
		}
		return 0;
	}
}
