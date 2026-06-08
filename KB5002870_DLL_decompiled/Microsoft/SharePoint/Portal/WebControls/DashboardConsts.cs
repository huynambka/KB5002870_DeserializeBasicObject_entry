namespace Microsoft.SharePoint.Portal.WebControls;

internal class DashboardConsts
{
	internal class InputLimits
	{
		internal const int NameBox = 255;

		internal const int Url = 2048;

		internal const int NumberBox = 255;

		internal const int DashboardNameBox = 123;

		internal const int DashboardDescriptionBox = 255;

		internal const int QueryStringParamName = 255;
	}

	internal class SlicerBaseWebPart
	{
		internal const string ConnectionInterfaceName = "SPSlicerProvider";

		internal const string OpenToolPaneLinkName = "SPSlicerWebPart_OpenToolPane_";

		internal const string SubmitButton = "SPSlicerSubmitButton";
	}

	internal class SlicerBaseToolPart
	{
		internal const string FILTERNAMETEXTBOX = "SPSlicerFilterNameTextBox_EDITOR";

		internal const string VALUEREQUIREDCHECKBOX = "SPSlicerValueRequiredCheckBox_EDITOR";

		internal const string TOOLPANETABLE = "SPSlicerToolPaneTable";

		internal const int TEXTBOXWIDTH = 176;
	}

	internal class SlicerTextWebPart
	{
		internal const int LABELWIDTH = 100;

		internal const string VALUETEXTCONTROL = "SPTextSlicerValueTextControl";

		internal const string NAME = "SPTextSlicerWebPartTable";
	}

	internal class SlicerChoicesWebPart
	{
		internal const int ControlWidth = 150;

		internal const int LabelWidth = 100;

		internal const string ChoiceDropDown = "SPSlicerChoicesDropDown";

		internal const string Name = "SPChoiceSlicerWebPartTable";

		internal const string ChoiceDropDownCache = "SPSlicerChoicesDropDownCache";

		internal const double ChoiceDropDownCacheTimeout = 5.0;

		internal const string FromCache = "FromCache";
	}

	internal class SlicerChoicesToolPart
	{
		internal const string TYPEOFVALUERADIOLIST = "SPSlicerChoicesTypeOfValueRadioList_EDITOR";

		internal const string CHOICEMENUTEXTBOX = "SPSlicerChoicesMenuTextBox_EDITOR";

		internal const string TYPEOFVALUEMANUAL = "SPSlicerChoicesTypeOfValueManual_EDITOR";

		internal const string TYPEOFVALUESPLIST = "SPSlicerChoicesTypeOfSPList_EDITOR";

		internal const string SPLISTURLTEXTBOX = "SPSlicerChoicesSPListUrl_EDITOR";

		internal const string SPLISTVIEWTEXTBOX = "SPSlicerChoicesSPListView_EDITOR";

		internal const string SPDROPDOWNWIDTHTEXTBOX = "SPSlicerChoicesDropDownWidth_EDITOR";

		internal const string SPLISTCOLUMNDISPLAYDROPDOWN = "SPSlicerChoicesSPListDisplayColumn_EDITOR";

		internal const string SPLISTCOLUMNVALUEDROPDOWN = "SPSlicerChoicesSPListValueColumn_EDITOR";

		internal const string SPLISTOPTIONSELECTCOLUMN = "SelectColumn";
	}

	internal class ContentTypes
	{
		internal const string DashboardContentTypeId = "0x010100A2E3C117A0C5482fAEE3D57C48CB042F";

		internal const string ReportContentTypeId = "0x01010058DDEB47312E4967BFC1576B96E8C3D4";

		internal const string ExcelReportContentTypeId = "0x01010058DDEB47312E4967BFC1576B96E8C3D401";

		internal const string OdcContentTypeId = "0x010100629D00608F814dd6AC8A86903AEE72AA";
	}

	public class Schema
	{
		public const string Description = "2A16B911-B094-46e6-A7CD-227EEA3EFFDB";

		public const string ParentId = "1BE428C8-2C2D-4e02-970B-6663EB1D7080";

		public const string Title = "FA564E0F-0C70-4AB9-B863-0177E6DDD247";
	}

	public class ListNames
	{
		public const string ReportsLibrary = "ReportsLibrary";
	}

	public class FeatureIds
	{
		public const string PremiumWeb = "0806D127-06E6-447a-980E-2E90B03101B8";

		public const string PremiumSiteStapling = "A573867A-37CA-49dc-86B0-7D033A7ED2C8";

		public const string ReportListTemplate = "2510D73F-7109-4ccc-8A1C-314894DEEB3A";
	}
}
