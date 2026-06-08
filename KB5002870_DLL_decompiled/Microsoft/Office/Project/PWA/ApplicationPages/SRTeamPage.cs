using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SRTeamPage : PJWebPage
{
	private enum IconType
	{
		ReportRead = 1,
		ReportUnread = 3,
		UpdatedRead = 5,
		UpdatedUnread = 7,
		Missing = 17
	}

	protected const int MAX_TITLE_LENGTH = 50;

	protected PSErrorID g_Error;

	protected Guid g_srUid;

	protected string g_srName;

	protected bool g_bFoundUnmatchedReports;

	protected List<SrPeriod> g_Periods;

	protected HtmlGenericControl idSrTitle;

	protected HtmlInputText idStart;

	protected HtmlInputText idEnd;

	protected HtmlInputRadioButton idByName;

	protected HtmlInputRadioButton idByDate;

	protected HtmlGenericControl idUnmatchedResponses_Container;

	protected HtmlTableCell idUnmatchedResponsesGrid_Container;

	protected Toolbar idToolbar;

	protected Toolbar idToolbarUnmatched;

	protected PageProperty idPageProperty;

	protected HyperLink idSRHomeLink;

	protected TextConverter _tc;

	protected ToolbarButton btnOpen;

	protected ToolbarButton idBtnMatch;

	protected JSGrid _matchedResponsesGrid;

	private DataTable dtMatchedResponses;

	private IDictionary<string, object> _initProperties;

	private IDictionary<Type, ConversionType> _convTypeMap;

	private IDictionary<string, object> InitProperties
	{
		get
		{
			if (_initProperties == null)
			{
				_initProperties = new Dictionary<string, object>();
				_initProperties["PWASitePath"] = "";
				_initProperties["WebServiceName"] = "PWA.ASMX";
				_initProperties["GridName"] = idPageProperty.Title;
				_initProperties["ServerInReadOnlyMode"] = base.PjContext != null && base.PjContext.IsReadOnly;
			}
			return _initProperties;
		}
	}

	private IDictionary<Type, ConversionType> ConvTypeMap
	{
		get
		{
			if (_convTypeMap == null)
			{
				_convTypeMap = new Dictionary<Type, ConversionType>();
				_convTypeMap[typeof(string)] = ConversionType.String;
				_convTypeMap[typeof(int)] = ConversionType.Number;
				_convTypeMap[typeof(Guid)] = ConversionType.String;
			}
			return _convTypeMap;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SRRequest;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs args)
	{
		InitGlobals();
		if (((Control)(object)this).Page.IsPostBack && !string.IsNullOrEmpty(base.PjContext.Request.Form["Matches"].ToString()))
		{
			MatchResponses();
		}
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_SRTEAM");
		InitToolbar();
		InitControls();
		idBtnMatch.Image = PJUtility.PWAImagePath("Sr_MatchResponse.gif");
		InitJSGrid(dtMatchedResponses);
		InitUnmatchedResponsesXmlGrid();
		AddClientIDReferences();
		LogUserEngagement("SRTeam");
	}

	private void MatchResponses()
	{
		string[] array = base.PjContext.Request.Form["Matches"].ToString().Split(';');
		StatusReportsDataSet ds = new StatusReportsDataSet();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].ToString().Split(',');
			StatusReportsDataSet.ResponsesRow responsesRow = ds.Responses.NewResponsesRow();
			responsesRow.SR_RESP_UID = new Guid(array2[0]);
			responsesRow.SR_UID = g_srUid;
			responsesRow.RES_UID = new Guid(array2[1]);
			responsesRow.SR_RESP_PERIOD_START_DATE = new DateTime(long.Parse(array2[2].ToString().Substring(0, 18), Thread.CurrentThread.CurrentCulture));
			responsesRow.SR_RESP_PERIOD_FINISH_DATE = new DateTime(long.Parse(array2[2].ToString().Substring(18), Thread.CurrentThread.CurrentCulture));
			ds.Responses.AddResponsesRow(responsesRow);
		}
		ds.Responses.AcceptChanges();
		foreach (StatusReportsDataSet.ResponsesRow row in ds.Responses.Rows)
		{
			row.SetModified();
		}
		base.PjContext.TryPSITag(914529u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.PWAWebService.StatusReportsMatchResponses(ds);
		}, delegate(PSI psi, PSClientError errors)
		{
			HandleErrors(errors);
		}, () => false);
	}

	private void InitGlobals()
	{
		if (base.PjContext.Request["SrUid"] == null)
		{
			base.PjContext.RedirectPWAPage("StatusReports/SRHome.aspx");
			return;
		}
		_tc = new TextConverter(base.PjContext);
		g_srUid = new Guid(base.PjContext.Request.Form["SrUid"]);
		g_srName = base.PjContext.Request.Form["SrName"];
	}

	private void InitToolbar()
	{
		btnOpen = new ToolbarButton("btnOpen", PJUtility.GetLocalizedString("SR_TEAM_OPEN_BTN_LBL"), PJUtility.GetLocalizedString("SR_TEAM_OPEN_BTN_ALT"), "P", PJUtility.PWAImagePath("OpenResponses.gif"), PJUtility.GetLocalizedString("SR_TEAM_OPEN_BTN_ALT"), null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None, isReadOnlySafe: true);
		btnOpen.OnClientClick = "OpenBtn_OnClick()";
		idToolbar.PjContext = base.PjContext;
		idToolbar.Add(btnOpen);
		idToolbarUnmatched.PjContext = base.PjContext;
		idBtnMatch.Toolbar = idToolbarUnmatched;
	}

	private void InitControls()
	{
		idPageProperty.Title = PJUtility.FormatString(PJUtility.GetLocalizedString("SR_TEAM_PAGE_TITLE"), g_srName);
		g_Periods = new List<SrPeriod>();
		dtMatchedResponses = new DataTable();
		DataSet dsMatchingResponses = new DataSet();
		base.PjContext.TryPSITag(914530u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			dsMatchingResponses = psi.PWAWebService.StatusReportsReadMatchingResponses(g_srUid);
		}, delegate(PSI psi, PSClientError errors)
		{
			HandleErrors(errors);
		}, () => false);
		if (dsMatchingResponses.Tables.Count == 4)
		{
			DateTime columnAsDateTime = PSDataTable.GetColumnAsDateTime(dsMatchingResponses.Tables[0].Rows[0], "SR_RESP_PERIOD_START_DATE");
			DateTime columnAsDateTime2 = PSDataTable.GetColumnAsDateTime(dsMatchingResponses.Tables[0].Rows[0], "SR_RESP_PERIOD_FINISH_DATE");
			string value = _tc.Date.ToString(columnAsDateTime, DateFormatType.ShortDate);
			string value2 = _tc.Date.ToString(columnAsDateTime2, DateFormatType.ShortDate);
			idStart.Value = value;
			idEnd.Value = value2;
			dtMatchedResponses = dsMatchingResponses.Tables[1].Copy();
			dtMatchedResponses.TableName = "MatchedResponses";
			dtMatchedResponses.Columns["RES_NAME"].Caption = PJUtility.GetLocalizedString("SR_TEAM_UNMATCHED_RESOURCE_COLUMN_LBL");
			dsMatchingResponses.Tables[2].PrimaryKey = new DataColumn[3]
			{
				dsMatchingResponses.Tables[2].Columns["RES_UID"],
				dsMatchingResponses.Tables[2].Columns["SR_RESP_PERIOD_START_DATE"],
				dsMatchingResponses.Tables[2].Columns["SR_RESP_PERIOD_FINISH_DATE"]
			};
			int num = 0;
			foreach (DataRow row in dsMatchingResponses.Tables[3].Rows)
			{
				columnAsDateTime = (DateTime)row[0];
				columnAsDateTime2 = (DateTime)row[1];
				value = _tc.Date.ToString(columnAsDateTime, DateFormatType.ShortDate);
				value2 = _tc.Date.ToString(columnAsDateTime2, DateFormatType.ShortDate);
				DataColumn dataColumn = new DataColumn("PERIOD_" + num + "_ICON", typeof(byte));
				dataColumn.Caption = value + " - " + value2;
				dtMatchedResponses.Columns.Add(dataColumn);
				DataColumn column = new DataColumn("PERIOD_" + num + "_SR_UID", typeof(Guid));
				dtMatchedResponses.Columns.Add(column);
				foreach (DataRow row2 in dtMatchedResponses.Rows)
				{
					row2[dataColumn] = IconType.Missing;
					row2[column] = Guid.Empty;
					DataRow dataRow3 = dsMatchingResponses.Tables[2].Rows.Find(new object[3]
					{
						row2["RES_UID"],
						columnAsDateTime,
						columnAsDateTime2
					});
					if (dataRow3 != null)
					{
						if ((bool)dataRow3["SR_RESP_IS_NEW_RESPONSE"])
						{
							row2[dataColumn] = (((int)dataRow3["SR_RESP_SUBMIT_STATUS"] == 3) ? IconType.ReportUnread : IconType.UpdatedUnread);
						}
						else
						{
							row2[dataColumn] = (((int)dataRow3["SR_RESP_SUBMIT_STATUS"] == 3) ? IconType.ReportRead : IconType.UpdatedRead);
						}
						row2[column] = (Guid)dataRow3["SR_RESP_UID"];
					}
				}
				SrPeriod item = new SrPeriod
				{
					Start = columnAsDateTime,
					End = columnAsDateTime2
				};
				g_Periods.Add(item);
				num++;
			}
		}
		idSRHomeLink.Text = SPHttpUtility.HtmlEncode(PJUtility.FormatString(PJUtility.GetLocalizedString("SR_TEAM_GO_BACK_LINK_TEXT"), PJUtility.GetLocalizedString("SHELL_SR")));
	}

	private void HandleErrors(PSClientError errors)
	{
		if (!errors.HasGeneralErrors)
		{
			return;
		}
		PSErrorInfo[] allGeneralErrors = errors.GetAllGeneralErrors();
		for (int i = 0; i < allGeneralErrors.Length; i++)
		{
			switch (allGeneralErrors[i].ErrId)
			{
			case PSErrorID.StatusReportsPeriodUnmatched:
				AddPageError(PJUtility.GetLocalizedString("SR_SUBMIT_ERROR_PERIOD_UNMATCHED"));
				break;
			case PSErrorID.StatusReportsPeriodUnavailable:
				AddPageError(PJUtility.GetLocalizedString("SR_SUBMIT_ERROR_PERIOD_UNAVAILABLE"));
				break;
			case PSErrorID.GeneralSecurityAccessDenied:
				AddPageError(PJUtility.GetLocalizedString("SHARED_ERRMSG_ACCESSDENIED"));
				break;
			default:
				AddPageError(HttpUtility.HtmlEncode("\n" + errors.ToString() + "\n"));
				break;
			}
		}
	}

	private void InitUnmatchedResponsesXmlGrid()
	{
		XmlGrid xmlGrid = new XmlGrid("SrUnmatchedResponsesGrid");
		idUnmatchedResponsesGrid_Container.Controls.Add(xmlGrid);
		DataSet ds = base.PjContext.PSI.PWAWebService.StatusReportsReadUnmatchedResponses(g_srUid);
		g_bFoundUnmatchedReports = ds.Tables[0].Rows.Count > 0;
		xmlGrid.GridStructure = GetUnmatchedResponsesGridStruct(ref ds);
		xmlGrid.HeaderStyle.Height = new Unit(22);
		xmlGrid.PagerStyle.Mode = PagerMode.NumericPages;
		xmlGrid.DataSource = ds;
		xmlGrid.AllowSorting = true;
		xmlGrid.AllowPaging = true;
		xmlGrid.BackImageUrl = "";
		xmlGrid.DataBind();
	}

	private XmlGridStructure GetUnmatchedResponsesGridStruct(ref DataSet ds)
	{
		XmlGridStructure gridStruct = new XmlGridStructure();
		gridStruct.KeyColumn = "SR_RESP_UID";
		gridStruct.ChangelistProps.Add("resUid", "RES_UID");
		XmlGridDropdownKey xmlGridDropdownKey = new XmlGridDropdownKey("defaultKey");
		xmlGridDropdownKey.Add("0", PJUtility.GetLocalizedString("SR_TEAM_DO_NOT_MATCH_TEXT"));
		gridStruct.AddDropdown(xmlGridDropdownKey);
		foreach (DataRow row in ds.Tables[0].Rows)
		{
			BuildDropdowns(ref gridStruct, g_srUid, PSDataTable.GetColumnAsGuid(row, "RES_UID"), PSDataTable.GetColumnAsGuid(row, "SR_RESP_UID"));
		}
		XmlGridTextColumn value = new XmlGridTextColumn("RES_NAME", PJUtility.GetLocalizedString("SR_TEAM_UNMATCHED_RESOURCE_COLUMN_LBL"), "RES_NAME", editable: false, base.PjContext);
		XmlGridDateColumn value2 = new XmlGridDateColumn("SR_RESP_PERIOD_START_DATE", PJUtility.GetLocalizedString("SR_TEAM_UNMATCHED_START_TIME_PERIOD_COLUMN_LBL"), "SR_RESP_PERIOD_START_DATE", editable: false, DateFormatType.ShortDateTime, base.PjContext);
		XmlGridDateColumn value3 = new XmlGridDateColumn("SR_RESP_PERIOD_FINISH_DATE", PJUtility.GetLocalizedString("SR_TEAM_UNMATCHED_END_TIME_PERIOD_COLUMN_LBL"), "SR_RESP_PERIOD_FINISH_DATE", editable: false, DateFormatType.ShortDateTime, base.PjContext);
		XmlGridDropdownColumn xmlGridDropdownColumn = new XmlGridDropdownColumn("Dropdown", PJUtility.GetLocalizedString("SR_TEAM_UNMATCHED_MATCH_TO_COLUMN_LBL"), null, editable: true, xmlGridDropdownKey, base.PjContext);
		xmlGridDropdownColumn.DefaultValue = "0";
		gridStruct.Columns.Add(value);
		gridStruct.Columns.Add(value2);
		gridStruct.Columns.Add(value3);
		gridStruct.Columns.Add(xmlGridDropdownColumn);
		gridStruct.AddSortColumn("RES_NAME", ListSortDirection.Ascending);
		gridStruct.AllowMultiSelect = false;
		gridStruct.AllowRowDelete = false;
		gridStruct.AllowRowInsert = false;
		gridStruct.ClientValidation = false;
		gridStruct.SelectionType = XmlGridSelection.CellOnly;
		return gridStruct;
	}

	private void BuildDropdowns(ref XmlGridStructure gridStruct, Guid srUid, Guid resUid, Guid srRespUid)
	{
		XmlGridDropdownKey xmlGridDropdownKey = new XmlGridDropdownKey("k" + srRespUid.ToString());
		StatusReportsDataSet statusReportsDataSet = base.PjContext.PSI.PWAWebService.StatusReportsReadAvailablePeriods(srUid, resUid);
		if (statusReportsDataSet.Periods.Rows.Count == 0)
		{
			return;
		}
		xmlGridDropdownKey.Add("0", PJUtility.GetLocalizedString("SR_TEAM_DO_NOT_MATCH_TEXT"));
		foreach (DataRow row in statusReportsDataSet.Periods.Rows)
		{
			DateTime dateTime = (DateTime)row["Start"];
			DateTime dateTime2 = (DateTime)row["End"];
			string text = _tc.Date.ToString(dateTime, DateFormatType.ShortDate);
			string text2 = _tc.Date.ToString(dateTime2, DateFormatType.ShortDate);
			xmlGridDropdownKey.Add(dateTime.Ticks.ToString(CultureInfo.InvariantCulture) + dateTime2.Ticks.ToString(CultureInfo.InvariantCulture), text + " - " + text2);
		}
		gridStruct.AddDropdown(xmlGridDropdownKey);
	}

	private void InitJSGrid(DataTable dtSource)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		_matchedResponsesGrid.JSControllerClassName = "PJ.MatchedResponsesGrid";
		JSGrid matchedResponsesGrid = _matchedResponsesGrid;
		string[] obj = new string[1] { "RES_NAME" };
		bool[] array = new bool[1];
		matchedResponsesGrid.GridDataSerializer = new GridSerializer((SerializeMode)0, dtSource, "RES_UID", new FieldOrderCollection((IEnumerable<string>)obj, (IEnumerable<bool>)array), (IEnumerable<GridField>)GetGridFields(dtSource), (IEnumerable<GridColumn>)GetGridColumns(dtSource));
		RegisterLookupTypes();
		_matchedResponsesGrid.JsInitObject = InitProperties;
	}

	protected virtual IList<GridColumn> GetGridColumns(DataTable table)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		foreach (DataColumn column in table.Columns)
		{
			if (column.ColumnName.Equals("RES_NAME", StringComparison.OrdinalIgnoreCase) || column.ColumnName.EndsWith("_ICON", StringComparison.OrdinalIgnoreCase))
			{
				GridColumn val = new GridColumn();
				val.FieldKey = column.ColumnName;
				((BaseGridColumn)val).Name = column.Caption;
				val.IsVisible = true;
				val.IsHidable = false;
				val.IsResizable = true;
				((BaseGridColumn)val).Width = 150;
				list.Add(val);
			}
		}
		return list;
	}

	protected virtual IList<GridField> GetGridFields(DataTable table)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		List<GridField> list = new List<GridField>();
		foreach (DataColumn column in table.Columns)
		{
			ValueLocalizer val = null;
			DataColumn dc = column;
			GridField val2 = new GridField();
			val2.FieldKey = dc.ColumnName;
			val2.SerializeDataValue = true;
			val2.PropertyTypeId = (dc.ColumnName.EndsWith("_ICON", StringComparison.OrdinalIgnoreCase) ? "IconLookupType" : ConvTypeMap[dc.DataType].ToString());
			val2.EditMode = (EditMode)0;
			if (dc.ColumnName.Equals("RES_NAME", StringComparison.OrdinalIgnoreCase))
			{
				val2.SerializeLocalizedValue = true;
				if (val == null)
				{
					val = (ValueLocalizer)((DataRow row, object toConvert) => _tc.ToString(ConvTypeMap[dc.DataType], toConvert));
				}
				val2.Localizer = val;
				val2.DefaultCellStyleId = "HeaderStyle";
			}
			list.Add(val2);
		}
		return list;
	}

	private void RegisterLookupTypes()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		IList<LookupTypeItem> list = new List<LookupTypeItem>(5);
		LookupTypeItem val = new LookupTypeItem((object)IconType.Missing, PJUtility.GetLocalizedString("SR_TEAM_MATCHED_NO_REPORTS_ICON_ALT"));
		val.ImageUrl = PJUtility.PWAImagePath("Sr_Resp_NoReports.gif");
		list.Add(val);
		LookupTypeItem val2 = new LookupTypeItem((object)IconType.ReportRead, PJUtility.GetLocalizedString("SR_TEAM_MATCHED_MERGED_REPORTS_ICON_ALT"));
		val2.ImageUrl = PJUtility.PWAImagePath("Sr_Resp_MergedReports_Read.gif");
		list.Add(val2);
		LookupTypeItem val3 = new LookupTypeItem((object)IconType.ReportUnread, PJUtility.GetLocalizedString("SR_TEAM_MATCHED_MERGED_REPORTS_ICON_ALT"));
		val3.ImageUrl = PJUtility.PWAImagePath("Sr_Resp_MergedReports_Unread.gif");
		list.Add(val3);
		LookupTypeItem val4 = new LookupTypeItem((object)IconType.UpdatedRead, PJUtility.GetLocalizedString("SR_TEAM_MATCHED_MERGED_REPORTS_ICON_ALT"));
		val4.ImageUrl = PJUtility.PWAImagePath("Sr_Resp_UpdatedReports_Read.gif");
		list.Add(val4);
		LookupTypeItem val5 = new LookupTypeItem((object)IconType.UpdatedUnread, PJUtility.GetLocalizedString("SR_TEAM_MATCHED_MERGED_REPORTS_ICON_ALT"));
		val5.ImageUrl = PJUtility.PWAImagePath("Sr_Resp_UpdatedReports_Unread.gif");
		list.Add(val5);
		GridSerializer gridDataSerializer = _matchedResponsesGrid.GridDataSerializer;
		LookupTypeInfo val6 = new LookupTypeInfo("IconLookupType", (IEnumerable<LookupTypeItem>)list);
		val6.ShowText = false;
		val6.ShowImage = true;
		gridDataSerializer.RegisterPropLookupType(val6);
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idStart);
		AddClientIDReference(idEnd);
		AddClientIDReference(idByName);
		AddClientIDReference(idByDate);
		AddClientIDReference(idUnmatchedResponses_Container);
	}
}
