using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class KPIConsts
{
	public enum ExcelKpiCellType
	{
		Invalid,
		A1,
		RangeCoordinate,
		NamedRange
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class InputFormLimits
	{
		public const int NameBox = 255;

		public const int Url = 2048;

		public const int NumberBox = 255;

		public const int DescriptionBox = 2048;

		public const int ControlWidth = 300;

		public const int StatusIconRowHeight = 25;
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPKPICreationPage
	{
		public const string FILTERITEMSRADIO = "FilterItemsRadio";

		public const string FILTERALLITEMSRADIO = "FilterAllListItemsRadio";

		public const string FILTERSELECTITEMSRADIO = "FilterSelectListItemsRadio";

		public const string FILTERCOLUMNDROPDOWN = "FilterColumnDropDown";

		public const string FILTEROPTIONSDROPDOWN = "FilterOptionDropDown";

		public const string FILTERVALUETEXTBOX = "FilterValueTextBox";

		public const string FILTERTABLESPAN = "FilterTableSpan";

		public const string FILTERBLOCK = "FilterBlock";

		public const string FILTERANDRADIO = "And";

		public const string FILTERORRADIO = "Or";

		public const string FILTERRADIOGROUP = "FilterAndOrGroup";

		public const string FILTEROPTIONSELECTCOLUMN = "SelectColumn";

		public const string FILTEROPTIONISEQUALTO = "IsEqualTo";

		public const string FILTEROPTIONISNOTEQUALTO = "IsNotEqualTo";

		public const string FILTEROPTIONGREATERTHAN = "GreaterThan";

		public const string FILTEROPTIONLESSTHAN = "LessThan";

		public const string FILTEROPTIONGREATERTHANOREQUALTO = "GreaterThanOrEqualTo";

		public const string FILTEROPTIONLESSTHANOREQUALTO = "LessThanOrEqualTo";

		public const string FILTEROPTIONBEGINSWITH = "BeginsWith";

		public const string FILTEROPTIONCONTAINS = "Contains";

		public const string FILTEROPTIONISNULL = "IsNull";

		public const string FILTERSHOWMORECOLUMN = "FilterShowMoreColumn";

		public const string FILTERHIDDENCOUNT = "FilterHiddenCount";

		public const string FILTERCOLUMNARRAY = "FilterColumnArray";

		public const string VALUECHOICERADIOS = "ValueRadios";

		public const string VALUENUMBEROFITEMSRADIO = "ValueRadios_NumberOfItems";

		public const string VALUEPERCENTRADIO = "ValueRadios_Percentage";

		public const string VALUEAGGREGATIONRADIO = "ValueRadios_Aggregation";

		public const string VALUEPERCENTAGECOLUMNDROPDOWN = "ValuePercentageColumnDropDown";

		public const string VALUEPERCENTAGEOPTIONDROPDOWN = "ValuePercentageOptionDropDown";

		public const string VALUEPERCENTAGEVALUETEXTBOX = "ValuePercentageValueTextBox";

		public const string PercentControlsArray = "ValuePercentageArray";

		public const string VALUEAGGREGATIONOPTIONDROPDOWN = "ValueAggregationOptionDropDown";

		public const string VALUEAGGREGATIONCOLUMNDROPDOWN = "ValueAggregationColumnDropDown";

		public const string ValueAggregationArray = "ValueAggregationArray";

		public const string ValueAggregationTotal = "Total";

		public const string ValueAggregationAverage = "Average";

		public const string ValueAggregationMin = "Minimun";

		public const string ValueAggregationMax = "Maximum";

		public const string GOALGOALTEXTBOX = "GoalGoalTextBox";

		public const string GOALWARNINGTEXTBOX = "GoalWarningTextBox";

		public const string GoalLowerValuesDropDownList = "GoalLowerValuesDropDownList";

		public const string GOALLOWERVALUESCHECKBOXCELL = "GoalLowerValuesCheckBoxCell";

		public const string URLTEXTBOX = "ListUrlTextBox";

		public const string ViewDropDownList = "ViewDropDownList";

		public const string ITEMID = "ID";

		public const string WEBID = "WebID";

		public const string Source = "Source";

		public const string KpiType = "Indicator using data in SharePoint";

		public const string UPDATERULESSTORE = "UpdateRulesStoreValue";

		public const string UPDATERULESRECALC = "UpdateRulesRecalcValue";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ExcelKPICreationPage
	{
		public const string ValueCellTextBox = "ValueCellTextBox";

		public const string GOALSPECIFYGOAL = "GoalSpecifyGoalRadio";

		public const string GOALFROMWORKBOOK = "GoalFromWorkbookRadio";

		public const string GOALRADIOGROUP = "GoalRadios";

		public const string GoalCellTextBox = "GoalCellTextBox";

		public const string WarningCellTextBox = "WarningCellTextBox";

		public const string GOALFROMWORKBOOKARRAY = "GoalFromWorkbookArray";

		public const string GOALFROMWORKBOOKLABELARRAY = "GoalFromWorkbookLabelArray";

		public const string GOALSPECIFYGOALARRAY = "GoalSpecifyGoalArray";

		public const string GOALSPECIFYGOALLABELARRAY = "GoalSpecifyGoalLabelArray";

		public const string KpiType = "Indicator using data in Excel";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SimpleKPICreationPage
	{
		public enum StatusIcon
		{
			Good,
			Warning,
			Alert
		}

		public const string KpiType = "Indicator using manually entered information";

		public const string VALUETEXTBOX = "ValueTextBox";

		public const string GOALTEXTBOX = "GoalTextBox";

		public const string GOALVALUEICONRADIOGROUP = "GoalValueIconRadioGroup";

		public const string GOALVALUEGOODRADIOBUTTON = "GoalValueGoodRadioButton";

		public const string GOALVALUEWARNINGRADIOBUTTON = "GoalValueWarningRadioButton";

		public const string GOALVALUEALERTRADIOBUTTON = "GoalValueAlertRadioButton";

		public const int GoalWarningTextBoxWidth = 100;
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ASKPICreationPage
	{
		public const string KpiType = "Indicator using data in SQL Server 2005 Analysis Services";

		public const string DisplayFolderDropDown = "DisplayFolderDropDown";

		public const string KpiListBox = "KpiListBox";

		public const string IncludeChildCheckBox = "IncludeChildCheckBox";

		public const string KpiValidator = "AsKpiValidator";

		public const string DisplayFolderAll = "AllKpis";

		public const string UseEncryptionForData = "use encryption for data=true";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class KPIWebPart
	{
		public const string DisplayForm = "DispForm.aspx";

		public const string NewForm = "NewForm.aspx";

		public const string RootFolder = "RootFolder";

		public const string ContentTypeId = "ContentTypeId";

		public const string IconDefault = "KpiIconDefault";

		public const string ICONNORMAL = "KpiIconNormal";

		public const string ICONPEPPERS = "KpiIconPeppers";

		public const string ICONPEPPERALARM = "KpiIconPepperAlarm";

		public const string ICONSTATUSLIGHT = "KpiIconStatusLight";

		public const string ADDNEWLABEL = "AddNewLabel";

		public const string AddNewStaticKpi = "AddStaticKPI";

		public const string AddNewSharePointKpi = "AddSharePointKPI";

		public const string AddNewExcelKpi = "AddExcelKPI";

		public const string AddNewAsKpi = "AddASKPI";

		public const string NAME = "KpiListWebPart_";

		public const int CacheTimeoutMinute = 2;

		public const string CacheKey = "KpiListWebPartOutputCache";

		public const int DecimalPlaces = 2;

		public const string PostBackEventHandler = "KpiPostBackEventHandler";

		public const string UpdatePostBackCommand = "UpdateId=";

		public const string DeletePostBackCommand = "DeleteId=";

		public const string MoveUpPostBackCommand = "MoveUp=";

		public const string MoveDownPostBackCommand = "MoveDown=";

		public const string ResetOrderPostBackCommand = "ResetOrder";

		public const string ShowOnlyProblemsPostBackCommand = "ShowOnlyProblems=";

		public const string UpdateAllPostBackCommand = "UpdateAll";

		public const string IconChangePostBackCommand = "Icon=";

		public const string LongRunningOpScriptName = "kpilro.js";

		public const string LongRunningOpScriptId = "kpiwebpartlongrunningop";

		public const string KpiLongRunningOpId = "kpi";

		public const string KpiListUrlId = "KpiListUrl";

		public const string KpiListItemId = "ID";

		public const string KpiIconPrefixId = "KpiIconPrefix";

		public const string KpiFilter = "KpiFilter";

		public const string KpiASFilter = "KpiASFilter";

		public const string KpiMultiColumn = "KpiMultiColumn";

		public const string TrendIconPrefix = "KPITrend";

		public const string DefaultStatusIconPrefix = "KPIDefault";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class KPIToolBar
	{
		public const string ShowOnlyProblems = "ShowOnlyProblemsButton";

		public const string AddNewKpi = "AddNewKpiECB";

		public const string KpiListActions = "KpiListActions";

		public const string ModifyWebPart = "ModifyWebPart";

		public const string ChangeIcons = "ChangeIconsECB";

		public const string ResetOrder = "ResetOrderButton";

		public const string UpdateValues = "UpdateValuesButton";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class KPIToolPane
	{
		public const string DISPLAYTEMPLATEDROPDOWNID = "KLTPDisplayTemplateDropDown";

		public const string SORTOPTIONDROPDOWNID = "KLTPSortOptionDropDown";

		public const string FILTEROPTIONDROPDOWNID = "KLTPFilterOptionDropDown";

		public const string TARGETEDAUDIENCEONLYCHECKBOXID = "KLTPTargetedAudienceOnlyCheckBox";

		public const string KPILISTTEXTBOXID = "KLTPKpiListTextBox";

		public const string ShowOnlyProblemsCheckBoxId = "KLTPShowOnlyProblemsCheckBox";

		public const string ListViewDropDownBoxId = "KLTPListViewDropDownBoxId";

		public const string AlwaysFullToolbarCheckBoxId = "KLTPAlwaysFullToolbarCheckBox";

		public const string SIMPLETEMPLATE = "SimpleTemplate";

		public const string DETAILTEMPLATE = "DetailTemplate";

		public const string SORTBYORDER = "SortByOrder";

		public const string SORTBYSTATUS = "SortByStatus";

		public const string SORTALPHABETICALLY = "SortAlphabetically";

		public const string FILTERALL = "ShowAll";

		public const string FILTERONLYPROBLEMS = "OnlyProblems";

		public const string FILTERONLYWARNINGS = "OnlyWarnings";

		public const string ShowOnlyStatusIcon = "ShowOnlyStatusIcon";

		public const string KpiDropDown = "KpisDropDown";

		public const string DisplayMultipleIndicatorsColumn = "DisplayMultipleColumn";

		public const string ColumnsDropDown = "ColumnsDropDown";

		public const string HierarchyDropDown = "HierarchyDropDown";

		public const string MembersToDisplay = "MembersToDisplay";

		public const string AsPicker = "AsPicker";

		public const string SpPicker = "SpPicker";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class IndicatorWebPart
	{
		public const string ListUrl = "ListUrl";

		public const string ItemID = "ID";

		public const string IconPrefix = "IconPrefix";

		public const string SlicerInfo = "Slicer";

		public const string Name = "IndicatorListWebPart_";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class IndicatorToolPane
	{
		public const string ITPListUrlTextBox = "ITPListUrlTextBox";

		public const string ITPItemIdTextBox = "ITPItemIdTextBox";

		public const string ITPIconDropdown = "ITPIconDropdown";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ECB
	{
		public const string ViewProperties = "KpiECB_ViewProperties";

		public const string EditProperties = "KpiECB_EditProperties";

		public const string Update = "KpiECB_Update";

		public const string Delete = "KpiECB_Delete";

		public const string MoveUp = "KpiECB_MoveUp";

		public const string MoveDown = "KpiECB_MoveDown";

		public const string KpiMenuItem = "KpiMenuItem_";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ExcelCellPicker
	{
		public const string ValueTextBox = "IndicatorValueTextBox";

		public const string GoalTextBox = "IndicatorGoalTextBox";

		public const string WarningTextBox = "IndicatorWarningTextBox";

		public const string ValueButton = "ValueButton";

		public const string GoalButton = "GoalButton";

		public const string WarningButton = "WarningButton";

		public const string OkButton = "OkButton";

		public const string CancelButton = "CancelButton";

		public const string ScriptId = "ExcelCellPickerScript";

		public const string ScriptName = "ExcelPicker.js";

		public const string ExcelPickerPageName = "ExcelCellPicker.aspx";

		public const string WorkboolUrlParem = "WorkbookUrl";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ProxyKpi
	{
		public const string RootTag = "KpiDatas";

		public const string KpiTag = "KpiData";

		public const string ProblemTag = "Problem";

		public const string ImageTag = "Image";

		public const string TrendImageTag = "TrendImage";

		public const string FilteredTag = "Filtered";

		public const string GoalTag = "Goal";

		public const string ValueTag = "Value";

		public const string ErrorTag = "Error";

		public const string ChildKpis = "ChildKpis";

		public const string KpiItem = "Kpi";

		public const string TitleTag = "Title";
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class Schema
	{
		public const string Description = "249A1C1A-5A3E-4173-ABAD-779B01892510";

		public const string Comments = "0121CB2B-4515-44f2-9D5A-0DCB3BF556AA";

		public const string Value = "F0816223-FD98-41f9-AA57-B7F7DB462FAA";

		public const string Goal = "6E4B3AAD-350D-42fa-BD61-D1DE715B45DB";

		public const string Warning = "E84A049E-230D-4751-8D5C-8F615E968DF2";

		public const string DetailLink = "9730102C-9470-4515-960E-6DFB2D89A68B";

		public const string LowerValuesAreBetter = "56747800-D36E-4625-ABE3-B1BC74A7D5F8";

		public const string AutoUpdate = "96226EED-EC6F-4f0e-ADD5-9CFE66A441A0";

		public const string UpdateError = "E247CBB0-ABB3-4759-B9F4-0128E37DD34A";

		public const string DataSource = "A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F";

		public const string ViewGuid = "2C7DB8AF-02B0-4177-B77F-15C942C08427";

		public const string ViewName = "FC315A3F-6979-4da9-B5D5-3DC325556603";

		public const string ValueExpression = "93DF9772-1E34-40c5-8C54-4BF3CDD56B34";

		public const string PercentExpression = "D43E8A19-F4F3-4e6a-B8C1-02E972C3ED6F";

		public const string ValueCell = "3B32F47B-F1A1-45ff-B5AD-7B28B84C720A";

		public const string GoalCell = "4181B96A-3125-4f75-B823-3A4D675C6B19";

		public const string WarningCell = "EEAABF1D-F6AE-4dc6-873F-7397A17C36F0";

		public const string GoalFromWorkBook = "20906227-D1C8-430c-989A-30A62E3E40B2";

		public const string WarningFromWorkBook = "3C6188A0-2761-4e0a-9FC0-EE32D47E4D49";

		public const string Trend = "11A86235-9D18-4134-B58C-FA7243F4CBBA";

		public const string KpiStatus = "3C497036-038F-41db-AEC7-C9849649B135";

		public const string DisplayFolder = "DD83A5ED-83C5-47b7-823A-415C6EA1B8A3";

		public const string KPI = "291AACDA-4CFB-4d59-968B-5E2EA0C9EAB7";

		public const string IncludeHierarchy = "F6DF49EC-807B-4d40-A7DA-A17684121F92";

		public const string FormattedValue = "3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4";

		public const string FormattedGoal = "E9DF93F4-7951-474b-8CC4-E240C2F5E600";

		public const string FormattedWarning = "F53D350D-854E-4962-9318-89D56D30773A";

		public const string LastUpdated = "FD3E3A59-BF10-4c99-B678-5DD7FCC6CB28";
	}

	[Serializable]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ODCData
	{
		public const string CredentialIntegrated = "Integrated";

		public const string CredentialNone = "None";

		public const string CredentialStored = "Stored";

		private string connectionString = string.Empty;

		private string cube = string.Empty;

		private string credentialsMethod = string.Empty;

		private string sSOID = string.Empty;

		public string ConnectionString
		{
			get
			{
				return connectionString;
			}
			set
			{
				connectionString = value;
			}
		}

		public string Cube
		{
			get
			{
				return cube;
			}
			set
			{
				cube = value;
			}
		}

		public string CredentialsMethod
		{
			get
			{
				return credentialsMethod;
			}
			set
			{
				credentialsMethod = value;
			}
		}

		public string SSOID
		{
			get
			{
				return sSOID;
			}
			set
			{
				sSOID = value;
			}
		}

		public static int Compare(ODCData data1, ODCData data2)
		{
			int num = 0;
			if (data1 == null && data2 == null)
			{
				return 0;
			}
			if (data1 == null && data2 != null)
			{
				return 1;
			}
			if (data1 != null && data2 == null)
			{
				return -1;
			}
			return string.Compare(data1.ConnectionString, data2.ConnectionString, StringComparison.OrdinalIgnoreCase);
		}
	}

	[Serializable]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ASKPIData
	{
		private string name = string.Empty;

		private string description = string.Empty;

		private string asKpiValue = string.Empty;

		private string goal = string.Empty;

		private string status = string.Empty;

		private string trend = string.Empty;

		private string parentIndicator = string.Empty;

		private int childIndicators;

		private string defaultTimeSlice = string.Empty;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public string Description
		{
			get
			{
				return description;
			}
			set
			{
				description = value;
			}
		}

		public string AsKpiValue
		{
			get
			{
				return asKpiValue;
			}
			set
			{
				asKpiValue = value;
			}
		}

		public string Goal
		{
			get
			{
				return goal;
			}
			set
			{
				goal = value;
			}
		}

		public string Status
		{
			get
			{
				return status;
			}
			set
			{
				status = value;
			}
		}

		public string Trend
		{
			get
			{
				return trend;
			}
			set
			{
				trend = value;
			}
		}

		public string ParentIndicator
		{
			get
			{
				return parentIndicator;
			}
			set
			{
				parentIndicator = value;
			}
		}

		public int ChildIndicators
		{
			get
			{
				return childIndicators;
			}
			set
			{
				childIndicators = value;
			}
		}

		public string DefaultTimeSlice
		{
			get
			{
				return defaultTimeSlice;
			}
			set
			{
				defaultTimeSlice = value;
			}
		}
	}

	[Serializable]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class KPIData
	{
		public delegate string ValueFormatter(double value);

		private string name = string.Empty;

		private string description = string.Empty;

		private string error = string.Empty;

		private bool problem;

		private double kpiValue = double.MinValue;

		private double goal = double.MinValue;

		private double warning = double.MinValue;

		private double statusIcon = double.MinValue;

		private double trendIcon = double.MinValue;

		private string detailLink = string.Empty;

		private KPIData[] childKpis;

		private bool filtered;

		private string formatString;

		private string formattedValue;

		private string formattedGoal;

		private string formattedWarning;

		private ValueFormatter formatProvider;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public string Description
		{
			get
			{
				return description;
			}
			set
			{
				description = value;
			}
		}

		public string Error
		{
			get
			{
				return error;
			}
			set
			{
				error = value;
			}
		}

		public bool Problem
		{
			get
			{
				return problem;
			}
			set
			{
				problem = value;
			}
		}

		public double Value
		{
			get
			{
				return kpiValue;
			}
			set
			{
				kpiValue = value;
			}
		}

		public double Goal
		{
			get
			{
				return goal;
			}
			set
			{
				goal = value;
			}
		}

		public double Warning
		{
			get
			{
				return warning;
			}
			set
			{
				warning = value;
			}
		}

		public double StatusIcon
		{
			get
			{
				return statusIcon;
			}
			set
			{
				statusIcon = value;
			}
		}

		public double TrendIcon
		{
			get
			{
				return trendIcon;
			}
			set
			{
				trendIcon = value;
			}
		}

		public string DetailLink
		{
			get
			{
				return detailLink;
			}
			set
			{
				detailLink = value;
			}
		}

		public KPIData[] ChildKpis
		{
			get
			{
				return childKpis;
			}
			set
			{
				childKpis = value;
			}
		}

		public bool Filtered
		{
			get
			{
				return filtered;
			}
			set
			{
				filtered = value;
			}
		}

		public string FormatString
		{
			get
			{
				return formatString;
			}
			set
			{
				formatString = value;
			}
		}

		public ValueFormatter FormatProvider
		{
			get
			{
				return formatProvider;
			}
			set
			{
				formatProvider = value;
			}
		}

		public string FormattedValue
		{
			get
			{
				return FormatValue(formattedValue, kpiValue);
			}
			set
			{
				formattedValue = value;
			}
		}

		public string FormattedGoal
		{
			get
			{
				return FormatValue(formattedGoal, goal);
			}
			set
			{
				formattedGoal = value;
			}
		}

		public string FormattedWarning
		{
			get
			{
				return FormatValue(formattedWarning, warning);
			}
			set
			{
				formattedWarning = value;
			}
		}

		private string FormatValue(string formatted, double value)
		{
			string text = null;
			if (!string.IsNullOrEmpty(formatted))
			{
				return formatted;
			}
			if (value == double.MinValue || double.IsNaN(value))
			{
				return string.Empty;
			}
			if (FormatProvider != null)
			{
				return FormatProvider(value);
			}
			string format = FormatString ?? "{0}";
			return string.Format(CultureInfo.CurrentCulture, format, new object[1] { value });
		}
	}
}
