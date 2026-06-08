using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class GanttSettingsPage : PJWebPage
{
	private class NameValueImagePair
	{
		public string Name;

		public int Value;

		public string ImagePath;

		public NameValueImagePair(string _Name, int _Value, string _ImagePath)
		{
			Name = _Name;
			Value = _Value;
			ImagePath = _ImagePath;
		}
	}

	public struct GanttRowChange
	{
		public Guid WGANTT_SCHEME_UID;

		public int WGANTT_STYLE_ID;

		public int WGANTT_SHOW;

		public int WGANTT_BAR_TYPE;

		public int WGANTT_BAR_PATTERN;

		public int WGANTT_BAR_COLOR;

		public int WGANTT_START_SHAPE;

		public int WGANTT_START_COLOR;

		public int WGANTT_END_SHAPE;

		public int WGANTT_END_COLOR;
	}

	protected PWAButton idPrevBtn;

	protected PWAButton idCancelBtn;

	protected PWAButton idNextBtn;

	protected HtmlSelect idGanttChartList;

	protected PageProperty PageProp;

	protected Literal lblPageDescription;

	protected GanttSettingsDataSet dsGanttSettingsDataSet;

	protected HtmlInputHidden idGridChangesArray;

	protected JSGrid _GanttSettingsGrid;

	protected string _UniqueIdentifierColumnName = "UID";

	protected string _ganttColorMap;

	private string _itemColorPrefix = "_itemColorStyle_";

	private string _itemBarPatternPrefix = "_itemBarPatternStyle_";

	private string _itemMiddleBarShapePrefix = "_itemMiddleBarShapeStyle_";

	private string _itemStartOrEndShapePrefix = "_itemStartOrEndShapeStyle_";

	private int _extraDaysInGanttView = 1;

	private IDictionary<string, object> _initializationParams;

	private IList<LookupTypeItem> ColorLookupType;

	private IDictionary<string, string[]> ColorLookupStyles;

	private IList<LookupTypeItem> BarPatternLookupType;

	private IDictionary<string, string[]> BarPatternLookupStyles;

	private IList<LookupTypeItem> MiddleBarShapeLookupType;

	private IDictionary<string, string[]> MiddleBarShapeLookupStyles;

	private IList<LookupTypeItem> StartOrEndShapeLookupType;

	private IDictionary<string, string[]> StartOrEndShapeLookupStyles;

	private IDictionary<Type, ConversionType> _convTypeMap;

	protected DataTable dtGanttSettings;

	protected IDictionary<Type, ConversionType> ConvTypeMap
	{
		get
		{
			if (_convTypeMap == null)
			{
				_convTypeMap = new Dictionary<Type, ConversionType>();
				_convTypeMap[typeof(string)] = ConversionType.String;
				_convTypeMap[typeof(double)] = ConversionType.Double;
				_convTypeMap[typeof(Guid)] = ConversionType.String;
				_convTypeMap[typeof(int)] = ConversionType.Number;
				_convTypeMap[typeof(DateTime)] = ConversionType.Date;
				_convTypeMap[typeof(byte)] = ConversionType.Number;
			}
			return _convTypeMap;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.GanttSettings;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.GanttSettings;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_GANTTSETTINGS");
			_ganttColorMap = GetGanttBarColors();
			InitializeGanttChartListControl();
			FillDataset();
			base.PJWebPage_OnLoad(e);
			InitJSGrid(dtGanttSettings);
			AddClientIDReference(idGridChangesArray);
		}
		else
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			SaveGridChanges(javaScriptSerializer.Deserialize<IEnumerable<GanttRowChange>>(idGridChangesArray.Value));
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
		}
		LogUserEngagement("GanttSettings");
	}

	private void SaveGridChanges(IEnumerable<GanttRowChange> changes)
	{
		GanttSettingsDataSet ganttSettingsDataSet = new GanttSettingsDataSet();
		foreach (GanttRowChange change in changes)
		{
			GanttSettingsDataSet.GanttSettingsRow ganttSettingsRow = ganttSettingsDataSet.GanttSettings.NewGanttSettingsRow();
			ganttSettingsRow.WGANTT_SCHEME_UID = change.WGANTT_SCHEME_UID;
			ganttSettingsRow.WGANTT_STYLE_ID = change.WGANTT_STYLE_ID;
			ganttSettingsRow.WGANTT_SHOW = change.WGANTT_SHOW;
			ganttSettingsRow.WGANTT_BAR_TYPE = change.WGANTT_BAR_TYPE;
			ganttSettingsRow.WGANTT_BAR_PATTERN = change.WGANTT_BAR_PATTERN;
			ganttSettingsRow.WGANTT_BAR_COLOR = change.WGANTT_BAR_COLOR;
			ganttSettingsRow.WGANTT_START_SHAPE = change.WGANTT_START_SHAPE;
			ganttSettingsRow.WGANTT_START_COLOR = change.WGANTT_START_COLOR;
			ganttSettingsRow.WGANTT_END_SHAPE = change.WGANTT_END_SHAPE;
			ganttSettingsRow.WGANTT_END_COLOR = change.WGANTT_END_COLOR;
			ganttSettingsDataSet.GanttSettings.AddGanttSettingsRow(ganttSettingsRow);
			ganttSettingsRow.AcceptChanges();
			ganttSettingsRow.SetModified();
		}
		base.PjContext.PSI.PWAWebService.AdminUpdateGanttSettings(ganttSettingsDataSet);
	}

	private void InitializeGanttChartListControl()
	{
		idGanttChartList.Attributes.Add("title", PJUtility.GetLocalizedString("ADMIN_GANTT_CHART_ALT"));
		idGanttChartList.SetGB18030(base.PjContext);
		ListItem listItem = new ListItem(PJUtility.GetLocalizedString("ADMIN_GANTT_ALL_CHARTS_TEXT"), "");
		idGanttChartList.Items.Add(listItem);
		listItem.Selected = true;
		GanttSchemesDataSet ganttSchemesDataSet = base.PjContext.PSI.PWAWebService.AdminReadGanttSchemes();
		foreach (GanttSchemesDataSet.GanttSchemesRow row in ganttSchemesDataSet.GanttSchemes.Rows)
		{
			listItem = new ListItem(row.WGANTT_SCHEME_NAME, string.Concat(row.WGANTT_SCHEME_UID, ",", row.WGANTT_SCHEME_TYPE));
			idGanttChartList.Items.Add(listItem);
		}
	}

	private void FillDataset()
	{
		dsGanttSettingsDataSet = base.PjContext.PSI.PWAWebService.AdminGetGanttSettingsForGridTyped();
		if (dsGanttSettingsDataSet == null || dsGanttSettingsDataSet.GanttSettings.Rows.Count == 0)
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		PopulateDataTable();
	}

	private void PopulateDataTable()
	{
		dtGanttSettings = dsGanttSettingsDataSet.GanttSettings.Copy();
		dtGanttSettings.TableName = "GanttSettings";
		dtGanttSettings.Constraints.Clear();
		dtGanttSettings.Columns["WGANTT_STYLE_NAME"].Caption = PJUtility.GetLocalizedString("ADMIN_GANTT_BAR_NAME_COLUMN_LBL");
		dtGanttSettings.Columns["WGANTT_SHOW"].Caption = PJUtility.GetLocalizedString("ADMIN_GANTT_DISPLAY_COLUMN_LBL");
		dtGanttSettings.Columns["WGANTT_BAR_TYPE"].Caption = PJUtility.GetLocalizedString("ADMIN_GANTT_MIDDLE_BAR_SHAPE_COLUMN_LBL");
		dtGanttSettings.Columns["WGANTT_BAR_COLOR"].Caption = PJUtility.GetLocalizedString("ADMIN_GANTT_BAR_COLOR_COLUMN_LBL");
		dtGanttSettings.Columns["WGANTT_BAR_PATTERN"].Caption = PJUtility.GetLocalizedString("ADMIN_GANTT_BAR_PATTERN_COLUMN_LBL");
		dtGanttSettings.Columns["WGANTT_START_SHAPE"].Caption = PJUtility.GetLocalizedString("ADMIN_GANTT_START_SHAPE_COLUMN_LBL");
		dtGanttSettings.Columns["WGANTT_START_COLOR"].Caption = PJUtility.GetLocalizedString("ADMIN_GANTT_START_COLOR_COLUMN_LBL");
		dtGanttSettings.Columns["WGANTT_END_SHAPE"].Caption = PJUtility.GetLocalizedString("ADMIN_GANTT_END_SHAPE_COLUMN_LBL");
		dtGanttSettings.Columns["WGANTT_END_COLOR"].Caption = PJUtility.GetLocalizedString("ADMIN_GANTT_END_COLOR_COLUMN_LBL");
		DataColumn dataColumn = new DataColumn(_UniqueIdentifierColumnName, typeof(Guid));
		dataColumn.DefaultValue = Guid.Empty;
		dtGanttSettings.Columns.Add(dataColumn);
		foreach (DataRow row in dtGanttSettings.Rows)
		{
			row[_UniqueIdentifierColumnName] = PSUtility.NewSequentialUid();
		}
	}

	private void PopulateGroupingRows(IEnumerable<GroupingNode> nodes)
	{
		foreach (GroupingNode node in nodes)
		{
			((HierarchyNode)node).Row["WGANTT_STYLE_NAME"] = ((((HierarchyNode)node).Children.Count > 0) ? ((HierarchyNode)node).Children[0].Row["WGANTT_SCHEME_NAME"] : string.Empty);
			((HierarchyNode)node).Row["WGANTT_SCHEME_UID"] = ((((HierarchyNode)node).Children.Count > 0) ? ((HierarchyNode)node).Children[0].Row["WGANTT_SCHEME_UID"] : ((object)Guid.Empty));
		}
	}

	private GanttStyleInfo getGanttStyles(DataTable dtGanttSettings)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		GanttStyleInfo result = new GanttStyleInfo();
		dtGanttSettings.Columns.Add(new DataColumn(_GanttSettingsGrid.GridDataSerializer.GanttBarStyleIdsColumnName, typeof(GanttManager.BarStyle)));
		return result;
	}

	private void InitJSGrid(DataTable dtSource)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_017c: Expected O, but got Unknown
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.admin.js"), false, false);
		_GanttSettingsGrid.JSControllerClassName = "PJ.GanttSettingsSatelliteImpl";
		_GanttSettingsGrid.GridDataSerializer = new GridSerializer((SerializeMode)0, dtSource, _UniqueIdentifierColumnName, new FieldOrderCollection((IEnumerable<string>)new string[1] { "WGANTT_STYLE_ID" }), (IEnumerable<GridField>)GetGridFields(dtSource), (IEnumerable<GridColumn>)GetGridColumns(dtSource));
		_GanttSettingsGrid.IncludeGanttJavaScript = true;
		dtGanttSettings.Columns.Add(_GanttSettingsGrid.GridDataSerializer.GridRowStyleIdColumnName, typeof(object));
		RegisterLookupTypes();
		InitGridInitializationParams();
		DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
		_GanttSettingsGrid.GridDataSerializer.EnableGantt(currentLocalDateTime.AddDays(-_extraDaysInGanttView), currentLocalDateTime.AddDays(6 + 2 * _extraDaysInGanttView), getGanttStyles(dtGanttSettings), string.Empty);
		GroupingUtilities.RegisterGroupingGridRowStyles(base.PjContext.PSI.PWAWebService.AdminGetGroupSettingsForGridTyped(), Admin.GenericGroupSchemeUid, _GanttSettingsGrid.GridDataSerializer);
		_GanttSettingsGrid.GridDataSerializer.EnableGrouping(new FieldOrderCollection((IEnumerable<string>)new string[1] { "WGANTT_SCHEME_ORDER" }), GroupingUtilities.GetGroupingGridRowStyleIds(Admin.GenericGroupSchemeUid), (IEnumerable<object>)null, new PopulateGroupingRows(PopulateGroupingRows), "WGANTT_STYLE_NAME", true);
		_GanttSettingsGrid.JsInitObject = _initializationParams;
	}

	private void RegisterColorLookupType()
	{
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected O, but got Unknown
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Expected O, but got Unknown
		List<NameValueImagePair> list = new List<NameValueImagePair>();
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_AQUA", 0, PJUtility.PWAImagePath("ColorIcon_Aqua.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_BLACK", 1, PJUtility.PWAImagePath("ColorIcon_Black.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_BLUE", 2, PJUtility.PWAImagePath("ColorIcon_Blue.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_CYAN", 3, PJUtility.PWAImagePath("ColorIcon_Cyan.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_DARKBLUE", 4, PJUtility.PWAImagePath("ColorIcon_DarkBlue.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_DARKGRAY", 5, PJUtility.PWAImagePath("ColorIcon_DarkGray.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_GRAY", 6, PJUtility.PWAImagePath("ColorIcon_Gray.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_GREEN", 7, PJUtility.PWAImagePath("ColorIcon_Green.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_LIGHTBLUE", 8, PJUtility.PWAImagePath("ColorIcon_LightBlue.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_LIGHTBROWN", 9, PJUtility.PWAImagePath("ColorIcon_LightBrown.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_LIGHTGRAY", 10, PJUtility.PWAImagePath("ColorIcon_LightGray.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_MAROON", 11, PJUtility.PWAImagePath("ColorIcon_Maroon.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_PURPLE", 12, PJUtility.PWAImagePath("ColorIcon_Purple.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_RED", 13, PJUtility.PWAImagePath("ColorIcon_Red.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_SALMON", 14, PJUtility.PWAImagePath("ColorIcon_Salmon.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_SEABLUE", 15, PJUtility.PWAImagePath("ColorIcon_SeaBlue.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_TEAL", 16, PJUtility.PWAImagePath("ColorIcon_Teal.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_YELLOW", 17, PJUtility.PWAImagePath("ColorIcon_Yellow.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_COLOR_WHITE", 18, PJUtility.PWAImagePath("ColorIcon_White.gif")));
		ColorLookupStyles = new Dictionary<string, string[]>(list.Count);
		ColorLookupType = new List<LookupTypeItem>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			string text = _itemColorPrefix + list[i].Value.ToString(CultureInfo.InvariantCulture);
			ColorLookupStyles.Add(text, new string[2] { "#FFFFFF", "#000000" });
			IList<LookupTypeItem> colorLookupType = ColorLookupType;
			LookupTypeItem val = new LookupTypeItem((object)list[i].Value, PJUtility.GetLocalizedString(list[i].Name));
			val.StyleId = text;
			val.ImageUrl = list[i].ImagePath;
			colorLookupType.Add(val);
		}
		GridSerializer gridDataSerializer = _GanttSettingsGrid.GridDataSerializer;
		LookupTypeInfo val2 = new LookupTypeInfo("ColorLookupType", (IEnumerable<LookupTypeItem>)ColorLookupType);
		val2.ShowImage = true;
		gridDataSerializer.RegisterPropLookupType(val2);
	}

	private void RegisterBarPatternLookupType()
	{
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected O, but got Unknown
		List<NameValueImagePair> list = new List<NameValueImagePair>();
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_0", 0, PJUtility.PWAImagePath("EmptyFill.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_1", 1, PJUtility.PWAImagePath("Bar.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_2", 2, PJUtility.PWAImagePath("LightFill.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_3", 3, PJUtility.PWAImagePath("MediumFill.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_4", 4, PJUtility.PWAImagePath("DarkFill.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_5", 5, PJUtility.PWAImagePath("Leftdiagonal.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_6", 6, PJUtility.PWAImagePath("RightDiagonal.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_7", 7, PJUtility.PWAImagePath("DiagonalHatch.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_8", 8, PJUtility.PWAImagePath("VerticalLines.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_9", 9, PJUtility.PWAImagePath("HorizontalLines.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_10", 10, PJUtility.PWAImagePath("GridLines.png")));
		BarPatternLookupStyles = new Dictionary<string, string[]>(list.Count);
		BarPatternLookupType = new List<LookupTypeItem>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			string text = _itemBarPatternPrefix + list[i].Value.ToString(CultureInfo.InvariantCulture);
			BarPatternLookupStyles.Add(text, new string[2] { "#FFFFFF", "#000000" });
			IList<LookupTypeItem> barPatternLookupType = BarPatternLookupType;
			LookupTypeItem val = new LookupTypeItem((object)list[i].Value, PJUtility.GetLocalizedString(list[i].Name));
			val.StyleId = text;
			val.ImageUrl = list[i].ImagePath;
			barPatternLookupType.Add(val);
		}
		GridSerializer gridDataSerializer = _GanttSettingsGrid.GridDataSerializer;
		LookupTypeInfo val2 = new LookupTypeInfo("BarPatternLookupType", (IEnumerable<LookupTypeItem>)BarPatternLookupType);
		val2.ShowText = false;
		val2.ShowImage = true;
		gridDataSerializer.RegisterPropLookupType(val2);
	}

	private void RegisterMiddleBarShapeLookupType()
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		List<NameValueImagePair> list = new List<NameValueImagePair>();
		list.Add(new NameValueImagePair("ADMIN_GANTT_MIDDLESHAPE_NONE", 0, PJUtility.PWAImagePath("MiddleBarShape0.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_MIDDLESHAPE_RECTANGLEBAR", 1, PJUtility.PWAImagePath("Bar.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_MIDDLESHAPE_RECTANGLETOP", 2, PJUtility.PWAImagePath("TopBar.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_MIDDLESHAPE_RECTANGLEMIDDLE", 3, PJUtility.PWAImagePath("MiddleBar.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_MIDDLESHAPE_RECTANGLEBOTTOM", 4, PJUtility.PWAImagePath("BottomBar.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_MIDDLESHAPE_LINETOP", 5, PJUtility.PWAImagePath("TopLine.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_MIDDLESHAPE_LINEMIDDLE", 6, PJUtility.PWAImagePath("MiddleLine.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_MIDDLESHAPE_LINEBOTTOM", 7, PJUtility.PWAImagePath("BottomLine.png")));
		MiddleBarShapeLookupStyles = new Dictionary<string, string[]>(list.Count);
		MiddleBarShapeLookupType = new List<LookupTypeItem>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			string text = _itemMiddleBarShapePrefix + list[i].Value.ToString(CultureInfo.InvariantCulture);
			MiddleBarShapeLookupStyles.Add(text, new string[2] { "#FFFFFF", "#000000" });
			IList<LookupTypeItem> middleBarShapeLookupType = MiddleBarShapeLookupType;
			LookupTypeItem val = new LookupTypeItem((object)list[i].Value, PJUtility.GetLocalizedString(list[i].Name));
			val.StyleId = text;
			val.ImageUrl = list[i].ImagePath;
			middleBarShapeLookupType.Add(val);
		}
		GridSerializer gridDataSerializer = _GanttSettingsGrid.GridDataSerializer;
		LookupTypeInfo val2 = new LookupTypeInfo("MiddleBarShapeLookupType", (IEnumerable<LookupTypeItem>)MiddleBarShapeLookupType);
		val2.ShowText = false;
		val2.ShowImage = true;
		gridDataSerializer.RegisterPropLookupType(val2);
	}

	private void RegisterStartOrEndShapeLookupType()
	{
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Expected O, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected O, but got Unknown
		List<NameValueImagePair> list = new List<NameValueImagePair>();
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_NOBARENDSHAPE", 0, PJUtility.PWAImagePath("StartShape0.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_HOUSEUP", 1, PJUtility.PWAImagePath("StartShape1.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_HOUSEDOWN", 2, PJUtility.PWAImagePath("StartShape2.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_DIAMOND", 3, PJUtility.PWAImagePath("StartShape3.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_CIRCLEDIAMOND", 13, PJUtility.PWAImagePath("StartShape4.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_TRIANGLEUP", 4, PJUtility.PWAImagePath("StartShape5.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_TRIANGLEDOWN", 5, PJUtility.PWAImagePath("StartShape6.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_TRIANGLERIGHT", 6, PJUtility.PWAImagePath("StartShape7.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_TRIANGLELEFT", 7, PJUtility.PWAImagePath("StartShape8.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_CIRCLETRIANGLEUP", 15, PJUtility.PWAImagePath("StartShape9.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_CIRCLETRIANGLEDOWN", 16, PJUtility.PWAImagePath("StartShape10.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_ARROWUP", 8, PJUtility.PWAImagePath("StartShape11.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_ARROWDOWN", 14, PJUtility.PWAImagePath("StartShape12.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_CIRCLEARROWUP", 17, PJUtility.PWAImagePath("StartShape13.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_CIRCLEARROWDOWN", 18, PJUtility.PWAImagePath("StartShape14.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_CARETDOWNTOP", 9, PJUtility.PWAImagePath("StartShape15.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_CARETUPBOTTOM", 10, PJUtility.PWAImagePath("StartShape16.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_LINESHAPE", 11, PJUtility.PWAImagePath("StartShape17.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_SQUARE", 12, PJUtility.PWAImagePath("StartShape18.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_CIRCLE", 19, PJUtility.PWAImagePath("StartShape19.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_STAR", 20, PJUtility.PWAImagePath("StartShape20.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_BRACKETOPEN", 21, PJUtility.PWAImagePath("StartShape21.png")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_STARTENDSHAPE_BRACKETCLOSE", 22, PJUtility.PWAImagePath("StartShape22.png")));
		StartOrEndShapeLookupStyles = new Dictionary<string, string[]>(list.Count);
		StartOrEndShapeLookupType = new List<LookupTypeItem>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			string text = _itemStartOrEndShapePrefix + list[i].Value.ToString(CultureInfo.InvariantCulture);
			StartOrEndShapeLookupStyles.Add(text, new string[2] { "#FFFFFF", "#000000" });
			IList<LookupTypeItem> startOrEndShapeLookupType = StartOrEndShapeLookupType;
			LookupTypeItem val = new LookupTypeItem((object)list[i].Value, PJUtility.GetLocalizedString(list[i].Name));
			val.StyleId = text;
			val.ImageUrl = list[i].ImagePath;
			startOrEndShapeLookupType.Add(val);
		}
		GridSerializer gridDataSerializer = _GanttSettingsGrid.GridDataSerializer;
		LookupTypeInfo val2 = new LookupTypeInfo("StartOrEndShapeLookupType", (IEnumerable<LookupTypeItem>)StartOrEndShapeLookupType);
		val2.ShowText = false;
		val2.ShowImage = true;
		gridDataSerializer.RegisterPropLookupType(val2);
	}

	private void RegisterLookupTypes()
	{
		RegisterColorLookupType();
		RegisterBarPatternLookupType();
		RegisterMiddleBarShapeLookupType();
		RegisterStartOrEndShapeLookupType();
	}

	protected void InitGridInitializationParams()
	{
		_initializationParams = new Dictionary<string, object>(3);
		_initializationParams.Add("PWASitePath", "");
		_initializationParams.Add("WebServiceName", "PWA.ASMX");
		_initializationParams.Add("ColorLookupStyles", ColorLookupStyles);
		_initializationParams.Add("BarPatternLookupStyles", BarPatternLookupStyles);
		_initializationParams.Add("MiddleBarShapeLookupStyles", MiddleBarShapeLookupStyles);
		_initializationParams.Add("StartOrEndShapeLookupStyles", StartOrEndShapeLookupStyles);
		_initializationParams.Add("ServerInReadOnlyMode", base.PjContext != null && base.PjContext.IsReadOnly);
	}

	private static string GetGanttBarColors()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < GanttManager.GanttColorMap.Length; i++)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "'{0}'", new object[1] { GetHtmlColorCode(GanttManager.GanttColorMap[i]) });
			if (i < GanttManager.GanttColorMap.Length - 1)
			{
				stringBuilder.Append(", ");
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetHtmlColorCode(Color color)
	{
		return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", new object[3] { color.R, color.G, color.B });
	}

	protected virtual IList<GridColumn> GetGridColumns(DataTable table)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		string[] array = new string[9] { "WGANTT_STYLE_NAME", "WGANTT_SHOW", "WGANTT_BAR_TYPE", "WGANTT_BAR_COLOR", "WGANTT_BAR_PATTERN", "WGANTT_START_SHAPE", "WGANTT_START_COLOR", "WGANTT_END_SHAPE", "WGANTT_END_COLOR" };
		int[] array2 = new int[9] { 185, 56, 135, 105, 135, 80, 105, 80, 105 };
		for (int i = 0; i < array.Length; i++)
		{
			GridColumn val = new GridColumn();
			val.FieldKey = array[i];
			((BaseGridColumn)val).Name = table.Columns[array[i]].Caption;
			val.IsHidable = false;
			((BaseGridColumn)val).Width = array2[i];
			list.Add(val);
		}
		return list;
	}

	protected virtual IList<GridField> GetGridFields(DataTable table)
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected O, but got Unknown
		List<GridField> list = new List<GridField>();
		TextConverter tc = new TextConverter(base.PjContext);
		IEnumerator enumerator = table.Columns.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ValueLocalizer val = null;
				DataColumn dc = (DataColumn)enumerator.Current;
				bool flag = dc.ColumnName.Equals("WGANTT_STYLE_NAME", StringComparison.OrdinalIgnoreCase);
				bool flag2 = dc.ColumnName.Equals("WGANTT_SHOW", StringComparison.OrdinalIgnoreCase);
				bool flag3 = dc.ColumnName.Equals("WGANTT_BAR_COLOR", StringComparison.OrdinalIgnoreCase) || dc.ColumnName.Equals("WGANTT_START_COLOR", StringComparison.OrdinalIgnoreCase) || dc.ColumnName.Equals("WGANTT_END_COLOR", StringComparison.OrdinalIgnoreCase);
				bool flag4 = dc.ColumnName.Equals("WGANTT_BAR_TYPE", StringComparison.OrdinalIgnoreCase);
				bool flag5 = dc.ColumnName.Equals("WGANTT_BAR_PATTERN", StringComparison.OrdinalIgnoreCase);
				bool flag6 = dc.ColumnName.Equals("WGANTT_START_SHAPE", StringComparison.OrdinalIgnoreCase) || dc.ColumnName.Equals("WGANTT_END_SHAPE", StringComparison.OrdinalIgnoreCase);
				GridField val2 = new GridField();
				val2.FieldKey = dc.ColumnName;
				val2.SerializeDataValue = true;
				val2.EditMode = (EditMode)(!flag);
				if (flag2)
				{
					val2.PropertyTypeId = "CheckBoxBoolean";
				}
				else if (flag3)
				{
					val2.PropertyTypeId = "ColorLookupType";
				}
				else if (flag4)
				{
					val2.PropertyTypeId = "MiddleBarShapeLookupType";
				}
				else if (flag5)
				{
					val2.PropertyTypeId = "BarPatternLookupType";
				}
				else if (flag6)
				{
					val2.PropertyTypeId = "StartOrEndShapeLookupType";
				}
				else
				{
					val2.PropertyTypeId = ConvTypeMap[dc.DataType].ToString();
					val2.SerializeLocalizedValue = true;
					if (val == null)
					{
						val = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConvTypeMap[dc.DataType], toConvert));
					}
					val2.Localizer = val;
				}
				list.Add(val2);
			}
			return list;
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}
}
