using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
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
public class GroupSettingsPage : PJWebPage
{
	private class NameValuePair
	{
		public string Name;

		public int Value;

		public NameValuePair(string _Name, int _Value)
		{
			Name = _Name;
			Value = _Value;
		}
	}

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

	public struct GridRowChange
	{
		public Guid WGROUP_SCHEME_UID;

		public int WGROUP_STYLE_ID;

		public int WGROUP_ROW_COLOR;

		public int WGROUP_ROW_PATTERN;

		public int WGROUP_TEXT_COLOR;

		public int WGROUP_FONT_STYLE;
	}

	protected PWAButton idPrevBtn;

	protected PWAButton idCancelBtn;

	protected PWAButton idNextBtn;

	protected HtmlSelect idGroupSchemeList;

	protected PageProperty PageProp;

	protected Literal lblPageDescription;

	protected GroupSettingsDataSet dsGroupSettingsDataSet;

	protected HtmlInputHidden idGridChangesArray;

	protected JSGrid _GroupSettingsGrid;

	protected string _UniqueIdentifierColumnName = "UID";

	private string _itemFontStylePrefix = "_itemFontStyle_";

	private string _itemFontAndCellColorPrefix = "_itemFontAndCellColorStyle_";

	private string _itemCellPatternPrefix = "_itemCellPatternStyle_";

	private IDictionary<string, object> _initializationParams;

	private IList<LookupTypeItem> FontStyleLookupType;

	private IDictionary<string, string[]> FontStyleLookupStyles;

	private IList<LookupTypeItem> FontAndCellColorLookupType;

	private IDictionary<string, string[]> FontAndCellColorLookupStyles;

	private IList<LookupTypeItem> CellPatternLookupType;

	private IDictionary<string, string[]> CellPatternLookupStyles;

	private IDictionary<Type, ConversionType> _convTypeMap;

	protected DataTable dtGroupSettings;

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
			}
			return _convTypeMap;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.GroupSettings;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.GroupSettings;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_GROUPSETTINGS");
		if (!((Control)(object)this).Page.IsPostBack)
		{
			InitializeGroupSchemeListControl();
			FillDataset();
			InitJSGrid(dtGroupSettings);
			AddClientIDReference(idGridChangesArray);
		}
		else
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			SaveGridChanges(javaScriptSerializer.Deserialize<IEnumerable<GridRowChange>>(idGridChangesArray.Value));
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
		}
		LogUserEngagement("GroupSettings");
	}

	private void SaveGridChanges(IEnumerable<GridRowChange> gridChanges)
	{
		GroupSettingsDataSet groupSettingsDataSet = new GroupSettingsDataSet();
		groupSettingsDataSet.GroupSettings.Columns.Remove(groupSettingsDataSet.GroupSettings.WGROUP_SCHEME_NAMEColumn);
		groupSettingsDataSet.GroupSettings.Columns.Remove(groupSettingsDataSet.GroupSettings.WGROUP_SCHEME_ORDERColumn);
		groupSettingsDataSet.GroupSettings.Columns.Remove(groupSettingsDataSet.GroupSettings.WGROUP_STYLE_NAMEColumn);
		foreach (GridRowChange gridChange in gridChanges)
		{
			GroupSettingsDataSet.GroupSettingsRow groupSettingsRow = groupSettingsDataSet.GroupSettings.NewGroupSettingsRow();
			groupSettingsRow.WGROUP_SCHEME_UID = gridChange.WGROUP_SCHEME_UID;
			groupSettingsRow.WGROUP_STYLE_ID = gridChange.WGROUP_STYLE_ID;
			groupSettingsRow.WGROUP_ROW_COLOR = gridChange.WGROUP_ROW_COLOR;
			groupSettingsRow.WGROUP_ROW_PATTERN = gridChange.WGROUP_ROW_PATTERN;
			groupSettingsRow.WGROUP_TEXT_COLOR = gridChange.WGROUP_TEXT_COLOR;
			groupSettingsRow.WGROUP_FONT_STYLE = gridChange.WGROUP_FONT_STYLE;
			groupSettingsDataSet.GroupSettings.AddGroupSettingsRow(groupSettingsRow);
			groupSettingsRow.AcceptChanges();
			groupSettingsRow.SetModified();
		}
		base.PjContext.PSI.PWAWebService.AdminUpdateGroupSettings(groupSettingsDataSet);
	}

	private void InitializeGroupSchemeListControl()
	{
		idGroupSchemeList.Attributes.Add("title", PJUtility.GetLocalizedString("ADMIN_GROUP_SCHEME_ALT"));
		idGroupSchemeList.SetGB18030(base.PjContext);
		ListItem listItem = new ListItem(PJUtility.GetLocalizedString("ADMIN_GROUP_ALL_SCHEMES_TEXT"), "");
		idGroupSchemeList.Items.Add(listItem);
		listItem.Selected = true;
		GroupSchemesDataSet groupSchemesDataSet = base.PjContext.PSI.PWAWebService.AdminReadGroupSchemes();
		foreach (GroupSchemesDataSet.GroupSchemesRow row in groupSchemesDataSet.GroupSchemes.Rows)
		{
			listItem = new ListItem(row.WGROUP_SCHEME_NAME, row.WGROUP_SCHEME_UID.ToInvariantString());
			idGroupSchemeList.Items.Add(listItem);
		}
	}

	private void FillDataset()
	{
		dsGroupSettingsDataSet = base.PjContext.PSI.PWAWebService.AdminGetGroupSettingsForGridTyped();
		if (dsGroupSettingsDataSet == null || dsGroupSettingsDataSet.GroupSettings.Rows.Count == 0)
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		PopulateDataTable();
	}

	private void PopulateDataTable()
	{
		dtGroupSettings = dsGroupSettingsDataSet.GroupSettings.Copy();
		dtGroupSettings.TableName = "GroupSettings";
		dtGroupSettings.Constraints.Clear();
		dtGroupSettings.Columns["WGROUP_STYLE_NAME"].Caption = PJUtility.GetLocalizedString("ADMIN_GROUP_LEVEL_COLUMN_LBL");
		dtGroupSettings.Columns["WGROUP_ROW_COLOR"].Caption = PJUtility.GetLocalizedString("ADMIN_GROUP_ROW_COLOR_COLUMN_LBL");
		dtGroupSettings.Columns["WGROUP_ROW_PATTERN"].Caption = PJUtility.GetLocalizedString("ADMIN_GROUP_ROW_PATTERN_COLUMN_LBL");
		dtGroupSettings.Columns["WGROUP_TEXT_COLOR"].Caption = PJUtility.GetLocalizedString("ADMIN_GROUP_TEXT_COLOR_COLUMN_LBL");
		dtGroupSettings.Columns["WGROUP_FONT_STYLE"].Caption = PJUtility.GetLocalizedString("ADMIN_GROUP_FONT_STYLE_COLUMN_LBL");
		DataColumn dataColumn = new DataColumn(_UniqueIdentifierColumnName, typeof(Guid));
		dataColumn.DefaultValue = Guid.Empty;
		dtGroupSettings.Columns.Add(dataColumn);
		foreach (DataRow row in dtGroupSettings.Rows)
		{
			row[_UniqueIdentifierColumnName] = PSUtility.NewSequentialUid();
		}
	}

	private void PopulateGroupingRows(IEnumerable<GroupingNode> nodes)
	{
		foreach (GroupingNode node in nodes)
		{
			((HierarchyNode)node).Row["WGROUP_STYLE_NAME"] = ((HierarchyNode)node).Children[0].Row["WGROUP_SCHEME_NAME"];
			((HierarchyNode)node).Row["WGROUP_SCHEME_UID"] = ((((HierarchyNode)node).Children.Count > 0) ? ((HierarchyNode)node).Children[0].Row["WGROUP_SCHEME_UID"] : ((object)Guid.Empty));
			((HierarchyNode)node).Row["WGROUP_ROW_COLOR"] = DBNull.Value;
			((HierarchyNode)node).Row["WGROUP_ROW_PATTERN"] = DBNull.Value;
			((HierarchyNode)node).Row["WGROUP_TEXT_COLOR"] = DBNull.Value;
			((HierarchyNode)node).Row["WGROUP_FONT_STYLE"] = DBNull.Value;
		}
	}

	private void InitJSGrid(DataTable dtSource)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0115: Expected O, but got Unknown
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.admin.js"), false, false);
		_GroupSettingsGrid.JSControllerClassName = "PJ.GroupSettingsSatelliteImpl";
		_GroupSettingsGrid.GridDataSerializer = new GridSerializer((SerializeMode)0, dtSource, _UniqueIdentifierColumnName, new FieldOrderCollection((IEnumerable<string>)new string[2] { "WGROUP_SCHEME_ORDER", "WGROUP_STYLE_ID" }), (IEnumerable<GridField>)GetGridFields(dtSource), (IEnumerable<GridColumn>)GetGridColumns(dtSource));
		dtGroupSettings.Columns.Add(_GroupSettingsGrid.GridDataSerializer.GridRowStyleIdColumnName, typeof(object));
		RegisterLookupTypes();
		InitGridInitializationParams();
		GroupingUtilities.RegisterGroupingGridRowStyles(dsGroupSettingsDataSet, Admin.GenericGroupSchemeUid, _GroupSettingsGrid.GridDataSerializer);
		_GroupSettingsGrid.GridDataSerializer.EnableGrouping(new FieldOrderCollection((IEnumerable<string>)new string[1] { "WGROUP_SCHEME_ORDER" }), GroupingUtilities.GetGroupingGridRowStyleIds(Admin.GenericGroupSchemeUid), (IEnumerable<object>)null, new PopulateGroupingRows(PopulateGroupingRows), "WGROUP_STYLE_NAME", true);
		_GroupSettingsGrid.JsInitObject = _initializationParams;
	}

	private void RegisterFontStyleLookupType()
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		List<NameValuePair> list = new List<NameValuePair>();
		list.Add(new NameValuePair("ADMIN_GROUP_FONT_NORMAL", 0));
		list.Add(new NameValuePair("ADMIN_GROUP_FONT_ITALIC", 2));
		list.Add(new NameValuePair("ADMIN_GROUP_FONT_BOLD", 1));
		list.Add(new NameValuePair("ADMIN_GROUP_FONT_BOLDITALIC", 4));
		FontStyleLookupStyles = new Dictionary<string, string[]>(list.Count);
		FontStyleLookupType = new List<LookupTypeItem>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			string text = _itemFontStylePrefix + list[i].Value.ToString(CultureInfo.InvariantCulture);
			FontStyleLookupStyles.Add(text, new string[2] { "#FFFFFF", "#000000" });
			IList<LookupTypeItem> fontStyleLookupType = FontStyleLookupType;
			LookupTypeItem val = new LookupTypeItem((object)list[i].Value, PJUtility.GetLocalizedString(list[i].Name));
			val.StyleId = text;
			fontStyleLookupType.Add(val);
		}
		_GroupSettingsGrid.GridDataSerializer.RegisterPropLookupType(new LookupTypeInfo("FontStyleLookupType", (IEnumerable<LookupTypeItem>)FontStyleLookupType));
	}

	private void RegisterFontAndCellColorLookupType()
	{
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected O, but got Unknown
		List<NameValueImagePair> list = new List<NameValueImagePair>();
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_LIGHT_YELLOW", 0, PJUtility.PWAImagePath("ColorIcon_Group_LightYellow.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_SKY_BLUE", 1, PJUtility.PWAImagePath("ColorIcon_Group_SkyBlue.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_LIGHT_GREEN", 2, PJUtility.PWAImagePath("ColorIcon_Group_LightGreen.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_LAVENDER", 3, PJUtility.PWAImagePath("ColorIcon_Group_Lavender.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_PEACH", 4, PJUtility.PWAImagePath("ColorIcon_Group_Peach.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_TURQUOISE", 5, PJUtility.PWAImagePath("ColorIcon_Group_Turquoise.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_AQUA", 6, PJUtility.PWAImagePath("ColorIcon_Group_Aqua.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_VIOLET", 7, PJUtility.PWAImagePath("ColorIcon_Group_Violet.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_LIGHT_GREY", 8, PJUtility.PWAImagePath("ColorIcon_Group_LightGrey.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_YELLOW", 9, PJUtility.PWAImagePath("ColorIcon_Group_Yellow.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_ORANGE", 10, PJUtility.PWAImagePath("ColorIcon_Group_Orange.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_BLUE", 11, PJUtility.PWAImagePath("ColorIcon_Group_Blue.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_PURPLE", 12, PJUtility.PWAImagePath("ColorIcon_Group_Purple.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_GREEN", 13, PJUtility.PWAImagePath("ColorIcon_Group_Green.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_GREY", 14, PJUtility.PWAImagePath("ColorIcon_Group_Grey.gif")));
		list.Add(new NameValueImagePair("ADMIN_GROUP_COLOR_BLACK", 15, PJUtility.PWAImagePath("ColorIcon_Group_Black.gif")));
		FontAndCellColorLookupStyles = new Dictionary<string, string[]>(list.Count);
		FontAndCellColorLookupType = new List<LookupTypeItem>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			string text = _itemFontAndCellColorPrefix + list[i].Value.ToString(CultureInfo.InvariantCulture);
			FontAndCellColorLookupStyles.Add(text, new string[2] { "#FFFFFF", "#000000" });
			IList<LookupTypeItem> fontAndCellColorLookupType = FontAndCellColorLookupType;
			LookupTypeItem val = new LookupTypeItem((object)list[i].Value, PJUtility.GetLocalizedString(list[i].Name));
			val.StyleId = text;
			val.ImageUrl = list[i].ImagePath;
			fontAndCellColorLookupType.Add(val);
		}
		GridSerializer gridDataSerializer = _GroupSettingsGrid.GridDataSerializer;
		LookupTypeInfo val2 = new LookupTypeInfo("FontAndCellColorLookupType", (IEnumerable<LookupTypeItem>)FontAndCellColorLookupType);
		val2.ShowImage = true;
		gridDataSerializer.RegisterPropLookupType(val2);
	}

	private void RegisterCellPatternLookupType()
	{
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected O, but got Unknown
		List<NameValueImagePair> list = new List<NameValueImagePair>();
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_0", 0, PJUtility.PWAImagePath("FormatPattern0.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_1", 1, PJUtility.PWAImagePath("FormatPattern1.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_2", 2, PJUtility.PWAImagePath("FormatPattern2.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_3", 3, PJUtility.PWAImagePath("FormatPattern3.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_4", 4, PJUtility.PWAImagePath("FormatPattern4.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_5", 5, PJUtility.PWAImagePath("FormatPattern5.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_6", 6, PJUtility.PWAImagePath("FormatPattern6.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_7", 7, PJUtility.PWAImagePath("FormatPattern7.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_8", 8, PJUtility.PWAImagePath("FormatPattern8.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_9", 9, PJUtility.PWAImagePath("FormatPattern9.gif")));
		list.Add(new NameValueImagePair("ADMIN_GANTT_PATTERN_10", 10, PJUtility.PWAImagePath("FormatPattern10.gif")));
		CellPatternLookupStyles = new Dictionary<string, string[]>(list.Count);
		CellPatternLookupType = new List<LookupTypeItem>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			string text = _itemCellPatternPrefix + list[i].Value.ToString(CultureInfo.InvariantCulture);
			CellPatternLookupStyles.Add(text, new string[2] { "#FFFFFF", "#000000" });
			IList<LookupTypeItem> cellPatternLookupType = CellPatternLookupType;
			LookupTypeItem val = new LookupTypeItem((object)list[i].Value, PJUtility.GetLocalizedString(list[i].Name));
			val.StyleId = text;
			val.ImageUrl = list[i].ImagePath;
			cellPatternLookupType.Add(val);
		}
		GridSerializer gridDataSerializer = _GroupSettingsGrid.GridDataSerializer;
		LookupTypeInfo val2 = new LookupTypeInfo("CellPatternLookupType", (IEnumerable<LookupTypeItem>)CellPatternLookupType);
		val2.ShowText = false;
		val2.ShowImage = true;
		gridDataSerializer.RegisterPropLookupType(val2);
	}

	private void RegisterLookupTypes()
	{
		RegisterFontStyleLookupType();
		RegisterFontAndCellColorLookupType();
		RegisterCellPatternLookupType();
	}

	protected void InitGridInitializationParams()
	{
		_initializationParams = new Dictionary<string, object>(3);
		_initializationParams.Add("PWASitePath", "");
		_initializationParams.Add("WebServiceName", "PWA.ASMX");
		_initializationParams.Add("FontStyleLookupStyles", FontStyleLookupStyles);
		_initializationParams.Add("FontAndCellColorLookupStyles", FontAndCellColorLookupStyles);
		_initializationParams.Add("CellPatternLookupStyles", CellPatternLookupStyles);
		_initializationParams.Add("ServerInReadOnlyMode", base.PjContext != null && base.PjContext.IsReadOnly);
	}

	protected virtual IList<GridColumn> GetGridColumns(DataTable table)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		string[] array = new string[4] { "WGROUP_STYLE_NAME", "WGROUP_ROW_COLOR", "WGROUP_TEXT_COLOR", "WGROUP_FONT_STYLE" };
		for (int i = 0; i < array.Length; i++)
		{
			GridColumn val = new GridColumn();
			val.FieldKey = array[i];
			((BaseGridColumn)val).Name = table.Columns[array[i]].Caption;
			val.IsHidable = false;
			((BaseGridColumn)val).Width = ((i == 0) ? 150 : 120);
			list.Add(val);
		}
		return list;
	}

	protected virtual IList<GridField> GetGridFields(DataTable table)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		List<GridField> list = new List<GridField>();
		TextConverter tc = new TextConverter(base.PjContext);
		IEnumerator enumerator = table.Columns.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ValueLocalizer val = null;
				DataColumn dc = (DataColumn)enumerator.Current;
				bool flag = dc.ColumnName.Equals("WGROUP_STYLE_NAME", StringComparison.OrdinalIgnoreCase);
				bool flag2 = dc.ColumnName.Equals("WGROUP_FONT_STYLE", StringComparison.OrdinalIgnoreCase);
				bool flag3 = dc.ColumnName.Equals("WGROUP_TEXT_COLOR", StringComparison.OrdinalIgnoreCase) || dc.ColumnName.Equals("WGROUP_ROW_COLOR", StringComparison.OrdinalIgnoreCase);
				bool flag4 = dc.ColumnName.Equals("WGROUP_ROW_PATTERN", StringComparison.OrdinalIgnoreCase);
				GridField val2 = new GridField();
				val2.FieldKey = dc.ColumnName;
				val2.SerializeDataValue = true;
				val2.EditMode = (EditMode)(!flag);
				if (flag2)
				{
					val2.PropertyTypeId = "FontStyleLookupType";
				}
				else if (flag3)
				{
					val2.PropertyTypeId = "FontAndCellColorLookupType";
				}
				else if (flag4)
				{
					val2.PropertyTypeId = "CellPatternLookupType";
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
