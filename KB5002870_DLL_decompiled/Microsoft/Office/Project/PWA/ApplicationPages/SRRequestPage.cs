using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SRRequestPage : PJWebPage
{
	public struct DayOfWeek
	{
		public string name;

		public string title;

		public string accessKey;

		public string text;

		public int value;
	}

	protected DateTime g_NowDate;

	protected Guid g_srUid;

	protected string g_operation;

	protected string g_srName;

	protected int g_srNameSize;

	protected bool g_bIsEdit;

	protected bool g_bRequestHasResponses;

	protected int g_freq;

	protected int g_freq_WeeklyEvery;

	protected int g_freq_WeeklySelDays;

	protected int g_freq_MonthlyDue;

	protected int g_freq_MonthlyDayNum;

	protected int g_freq_MonthlyDayEvery;

	protected int g_freq_MonthlyDayPos;

	protected int g_freq_MonthlyWeekDay;

	protected int g_freq_MonthlyMonthEvery;

	protected int g_freq_YearlyDue;

	protected int g_freq_YearlyDayPos;

	protected int g_freq_YearlyWeekDay;

	protected int g_freq_YearlyMonth;

	protected DateTime g_freq_YearlyDate;

	protected DateTime g_startDate;

	protected StatusReportsDataSet g_dsReport;

	protected SortedList g_aEveryDayPos;

	protected SortedList g_aEveryWeekday;

	protected XmlGrid SRSectionsGrid;

	protected HtmlInputText idStartDate;

	protected ItemSwapper idSrRespondents;

	protected HtmlGenericControl idLblWeeklyEvery;

	protected HtmlGenericControl idLblMonthlyDueRBtn1;

	protected HtmlGenericControl idLblMonthlyDueRBtn2;

	protected HtmlGenericControl idLblYearlyDue;

	protected HtmlInputText idYearlyDate;

	protected Toolbar idToolbar;

	protected ToolbarButton idDelete;

	protected HtmlContainerControl idWeeklyEvery_Container;

	protected IList<Control> _tableCells;

	protected TextConverter _tc;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SRRequest;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_SRREQUEST");
		ScriptLink.EnableScriptGlobalization = true;
		InitGlobals();
		InitWeeklyEvery();
		InitWeekly();
		InitMonthly();
		InitYearly();
		InitItemSwapperRespondents();
		InitToolbar();
		InitXmlGrid();
		AddClientIDReferences();
		LogUserEngagement("SRRequest");
	}

	protected void InitWeeklyEvery()
	{
		_tableCells = new List<Control>();
		List<DayOfWeek> list = new List<DayOfWeek>();
		list.Add(new DayOfWeek
		{
			accessKey = "$",
			name = "idWeekly_1",
			text = PJUtility.GetLocalizedString("SR_EVERY_MONDAY_LBL"),
			title = PJUtility.GetLocalizedString("SR_EVERY_MONDAY_ALT"),
			value = 1
		});
		list.Add(new DayOfWeek
		{
			accessKey = "U",
			name = "idWeekly_2",
			text = PJUtility.GetLocalizedString("SR_EVERY_TUESDAY_LBL"),
			title = PJUtility.GetLocalizedString("SR_EVERY_TUESDAY_ALT"),
			value = 2
		});
		list.Add(new DayOfWeek
		{
			accessKey = "W",
			name = "idWeekly_3",
			text = PJUtility.GetLocalizedString("SR_EVERY_WEDNESDAY_LBL"),
			title = PJUtility.GetLocalizedString("SR_EVERY_WEDNESDAY_ALT"),
			value = 3
		});
		list.Add(new DayOfWeek
		{
			accessKey = "$",
			name = "idWeekly_4",
			text = PJUtility.GetLocalizedString("SR_EVERY_THURSDAY_LBL"),
			title = PJUtility.GetLocalizedString("SR_EVERY_THURSDAY_ALT"),
			value = 4
		});
		list.Add(new DayOfWeek
		{
			accessKey = "I",
			name = "idWeekly_5",
			text = PJUtility.GetLocalizedString("SR_EVERY_FRIDAY_LBL"),
			title = PJUtility.GetLocalizedString("SR_EVERY_FRIDAY_ALT"),
			value = 5
		});
		list.Add(new DayOfWeek
		{
			accessKey = "R",
			name = "idWeekly_6",
			text = PJUtility.GetLocalizedString("SR_EVERY_SATURDAY_LBL"),
			title = PJUtility.GetLocalizedString("SR_EVERY_SATURDAY_ALT"),
			value = 6
		});
		DayOfWeek item = new DayOfWeek
		{
			accessKey = "$",
			name = "idWeekly_0",
			text = PJUtility.GetLocalizedString("SR_EVERY_SUNDAY_LBL"),
			title = PJUtility.GetLocalizedString("SR_EVERY_SUNDAY_ALT"),
			value = 0
		};
		switch ((int)base.PjContext.RegionalSettings.FirstDayOfWeek)
		{
		case 0:
			list.Insert(0, item);
			break;
		default:
			list.Add(item);
			break;
		}
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 1;
		TableRow tableRow = new TableRow();
		table.Rows.Add(tableRow);
		for (int i = 0; i < 4; i++)
		{
			CreateTableCell(list[i], tableRow);
		}
		TableRow tableRow2 = new TableRow();
		table.Rows.Add(tableRow2);
		for (int j = 4; j < 7; j++)
		{
			CreateTableCell(list[j], tableRow2);
		}
		idWeeklyEvery_Container.Controls.Add(table);
	}

	protected void CreateTableCell(DayOfWeek dayOfWeek, TableRow tr)
	{
		TableCell tableCell = new TableCell();
		tableCell.Width = new Unit("8em", CultureInfo.InvariantCulture);
		CheckBox checkBox = new CheckBox();
		checkBox.AccessKey = dayOfWeek.accessKey;
		checkBox.ID = dayOfWeek.name;
		checkBox.Text = dayOfWeek.text;
		checkBox.ToolTip = dayOfWeek.title;
		checkBox.InputAttributes.Add("value", dayOfWeek.value.ToString(Thread.CurrentThread.CurrentCulture));
		tableCell.Controls.Add(checkBox);
		tr.Cells.Add(tableCell);
		_tableCells.Add(checkBox);
	}

	protected void InitGlobals()
	{
		_tc = new TextConverter(base.PjContext);
		g_NowDate = PJUtility.GetCurrentLocalDateTime();
		g_operation = base.PjContext.Request.Form["Operation"];
		g_srNameSize = 255;
		g_freq = 1;
		g_freq_WeeklyEvery = 1;
		g_freq_WeeklySelDays = 0;
		g_freq_MonthlyDue = 1;
		g_freq_MonthlyDayNum = g_NowDate.Day;
		g_freq_MonthlyDayEvery = 1;
		g_freq_MonthlyDayPos = 1;
		g_freq_MonthlyWeekDay = (int)g_NowDate.DayOfWeek;
		g_freq_MonthlyMonthEvery = 1;
		g_freq_YearlyDue = 1;
		g_freq_YearlyDayPos = 1;
		g_freq_YearlyWeekDay = (int)g_NowDate.DayOfWeek;
		g_freq_YearlyMonth = g_NowDate.Month;
		g_freq_YearlyDate = g_NowDate;
		switch (g_operation)
		{
		case "Add":
			g_srName = PJUtility.GetLocalizedString("SR_WIZ_NEW_REPORT_TEXT");
			g_startDate = g_NowDate;
			break;
		case "Edit":
			g_srUid = new Guid(base.PjContext.Request.Form["SrUid"]);
			g_dsReport = base.PjContext.PSI.PWAWebService.StatusReportsReadRequests(new Guid[1] { g_srUid }, SRConstants.ReadMode.Sender, ReadInactive: false);
			g_srName = g_dsReport.Reports[0].SR_NAME;
			GetFrequencyData();
			break;
		}
		g_bIsEdit = string.Compare(g_operation, "edit", StringComparison.OrdinalIgnoreCase) == 0;
		if (g_bIsEdit)
		{
			DataSet dataSet = base.PjContext.PSI.PWAWebService.StatusReportsReadMatchingResponses(g_srUid);
			bool flag = ((dataSet != null && dataSet.Tables.Count == 4) ? true : false);
			DataSet dataSet2 = base.PjContext.PSI.PWAWebService.StatusReportsReadUnmatchedResponses(g_srUid);
			bool flag2 = dataSet2.Tables[0].Rows.Count > 0;
			if (flag || flag2)
			{
				g_bRequestHasResponses = true;
			}
		}
		idStartDate.Value = _tc.Date.ToString(g_startDate, DateFormatType.ShortDate);
		g_aEveryDayPos = new SortedList();
		g_aEveryWeekday = new SortedList();
		g_aEveryDayPos.Add(1, PJUtility.GetLocalizedString("SR_EVERY_FIRST"));
		g_aEveryDayPos.Add(2, PJUtility.GetLocalizedString("SR_EVERY_SECOND"));
		g_aEveryDayPos.Add(3, PJUtility.GetLocalizedString("SR_EVERY_THIRD"));
		g_aEveryDayPos.Add(4, PJUtility.GetLocalizedString("SR_EVERY_FOURTH"));
		g_aEveryDayPos.Add(5, PJUtility.GetLocalizedString("SR_EVERY_FIFTH"));
		g_aEveryWeekday.Add(0, PJUtility.GetLocalizedString("SR_EVERY_SUNDAY"));
		g_aEveryWeekday.Add(1, PJUtility.GetLocalizedString("SR_EVERY_MONDAY"));
		g_aEveryWeekday.Add(2, PJUtility.GetLocalizedString("SR_EVERY_TUESDAY"));
		g_aEveryWeekday.Add(3, PJUtility.GetLocalizedString("SR_EVERY_WEDNESDAY"));
		g_aEveryWeekday.Add(4, PJUtility.GetLocalizedString("SR_EVERY_THURSDAY"));
		g_aEveryWeekday.Add(5, PJUtility.GetLocalizedString("SR_EVERY_FRIDAY"));
		g_aEveryWeekday.Add(6, PJUtility.GetLocalizedString("SR_EVERY_SATURDAY"));
	}

	protected void GetFrequencyData()
	{
		StatusReportsDataSet.FrequenciesRow frequenciesRow = g_dsReport.Frequencies[g_dsReport.Frequencies.Rows.Count - 1];
		g_freq = frequenciesRow.SR_FREQ;
		g_startDate = frequenciesRow.SR_START_DATE;
		switch (g_freq)
		{
		case 1:
			g_freq_WeeklyEvery = frequenciesRow.SR_FREQPAR1;
			g_freq_WeeklySelDays = frequenciesRow.SR_FREQPAR2;
			break;
		case 2:
			g_freq_MonthlyDue = frequenciesRow.SR_FREQPAR1;
			g_freq_MonthlyDayNum = frequenciesRow.SR_FREQPAR2;
			g_freq_MonthlyDayEvery = frequenciesRow.SR_FREQPAR3;
			g_freq_MonthlyDayPos = frequenciesRow.SR_FREQPAR4;
			g_freq_MonthlyWeekDay = frequenciesRow.SR_FREQPAR5;
			g_freq_MonthlyMonthEvery = frequenciesRow.SR_FREQPAR6;
			break;
		case 3:
			g_freq_YearlyDue = frequenciesRow.SR_FREQPAR1;
			g_freq_YearlyDayPos = frequenciesRow.SR_FREQPAR2;
			g_freq_YearlyWeekDay = frequenciesRow.SR_FREQPAR3;
			g_freq_YearlyMonth = frequenciesRow.SR_FREQPAR4;
			g_freq_YearlyDate = frequenciesRow.SR_FREQPAR_DATE;
			break;
		}
	}

	protected void InitXmlGrid()
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		if ("Add" == g_operation)
		{
			DataTable dataTable = base.PjContext.PSI.PWAWebService.StatusReportsReadDefaultSections().Tables[0];
			StringReader stringReader = new StringReader(PSDataTable.GetColumnAsString(dataTable.Rows[0], "SR_DEFAULT_SECTIONS"));
			dataSet.ReadXml(stringReader);
			stringReader.Dispose();
		}
		else
		{
			StringReader stringReader2 = new StringReader(g_dsReport.Reports[0].SR_FORMAT);
			dataSet.ReadXml(stringReader2);
			stringReader2.Dispose();
		}
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns[0] };
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SRSectionsGrid.GridStructure = GetGridStruct(base.PjContext);
			SRSectionsGrid.HeaderStyle.Height = new Unit(22);
			SRSectionsGrid.PagerStyle.Mode = PagerMode.NumericPages;
		}
		SRSectionsGrid.DataSource = dataSet;
		SRSectionsGrid.AllowSorting = false;
		SRSectionsGrid.AllowPaging = false;
		SRSectionsGrid.BackImageUrl = "";
		SRSectionsGrid.OnPostValidation += SRSectionsGrid_OnPostValidation;
		SRSectionsGrid.DataBind();
	}

	private static XmlGridStructure GetGridStruct(PJContext pjContext)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Text", PJUtility.GetLocalizedString("SR_REQUEST_COLUMN_HEAD_NAME_LBL"), "Name", editable: true, pjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("Description", PJUtility.GetLocalizedString("SR_REQUEST_COLUMN_HEAD_DESCRIPTION_LBL"), "Description", editable: true, pjContext);
		xmlGridTextColumn.DefaultValue = "";
		xmlGridTextColumn2.DefaultValue = "";
		xmlGridStructure.KeyColumn = "Key";
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.CellOnly;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.AllowRowInsert = true;
		xmlGridStructure.AllowRowDelete = true;
		return xmlGridStructure;
	}

	protected void SRSectionsGrid_OnPostValidation(XmlGrid sender, XmlGridEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
	}

	protected void InitItemSwapperRespondents()
	{
		idSrRespondents.TrackBetaListChanges = true;
		idSrRespondents.ShowRemoveAllButton = false;
		idSrRespondents.ShowRestoreAllButton = false;
		idSrRespondents.BetaItemsAreRequired = true;
		idSrRespondents.LblAlphaList.Text = PJUtility.GetLocalizedString("SR_WIZ_STEP3_AVAILABLE_RESOURCES_LBL");
		idSrRespondents.LblAlphaList.AccessKey = "U";
		idSrRespondents.LblAlphaList.ToolTip = PJUtility.GetLocalizedString("SR_WIZ_STEP3_AVAILABLE_RESOURCES_ALT");
		idSrRespondents.LblBetaList.Text = PJUtility.GetLocalizedString("SR_WIZ_STEP3_RESOURCES_LBL");
		idSrRespondents.LblBetaList.AccessKey = "R";
		idSrRespondents.LblBetaList.ToolTip = PJUtility.GetLocalizedString("SR_WIZ_STEP3_RESOURCES_ALT");
		idSrRespondents.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("SR_WIZ_STEP3_ADD_LBL");
		idSrRespondents.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SR_WIZ_STEP3_ADD_ALT"));
		idSrRespondents.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("SR_WIZ_STEP3_REMOVE_LBL");
		idSrRespondents.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SR_WIZ_STEP3_REMOVE_ALT"));
		DataBindItemSwapperSelectElements();
	}

	protected void DataBindItemSwapperSelectElements()
	{
		idSrRespondents.AlphaSelect.DataTextField = "RES_NAME";
		idSrRespondents.AlphaSelect.DataValueField = "RES_UID";
		DataSet dataSet = base.PjContext.PSI.PWAWebService.StatusReportsReadUsersForStatusReports();
		if ("Add" == g_operation)
		{
			idSrRespondents.AlphaSelect.DataSource = dataSet.Tables[0];
			return;
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (StatusReportsDataSet.RequestsRow request in g_dsReport.Requests)
		{
			hashSet.Add(request.SR_REQ_RECEIVER_RES_UID);
		}
		for (int num = dataSet.Tables[0].Rows.Count - 1; num >= 0; num--)
		{
			if (hashSet.Contains((Guid)dataSet.Tables[0].Rows[num]["RES_UID"]))
			{
				dataSet.Tables[0].Rows[num].Delete();
			}
		}
		dataSet.AcceptChanges();
		idSrRespondents.AlphaSelect.DataSource = dataSet.Tables[0];
		idSrRespondents.BetaSelect.DataTextField = "RES_NAME";
		idSrRespondents.BetaSelect.DataValueField = "SR_REQ_RECEIVER_RES_UID";
		idSrRespondents.BetaSelect.DataSource = g_dsReport.Requests;
	}

	protected void InitWeekly()
	{
		SortedList sortedList = new SortedList();
		sortedList.Add(1, PJUtility.GetLocalizedString("SR_EVERY_1ST"));
		sortedList.Add(2, PJUtility.GetLocalizedString("SR_EVERY_2ND"));
		sortedList.Add(3, PJUtility.GetLocalizedString("SR_EVERY_3RD"));
		sortedList.Add(4, PJUtility.GetLocalizedString("SR_EVERY_4TH"));
		sortedList.Add(5, PJUtility.GetLocalizedString("SR_EVERY_5TH"));
		sortedList.Add(6, PJUtility.GetLocalizedString("SR_EVERY_6TH"));
		sortedList.Add(7, PJUtility.GetLocalizedString("SR_EVERY_7TH"));
		sortedList.Add(8, PJUtility.GetLocalizedString("SR_EVERY_8TH"));
		sortedList.Add(9, PJUtility.GetLocalizedString("SR_EVERY_9TH"));
		sortedList.Add(10, PJUtility.GetLocalizedString("SR_EVERY_10TH"));
		sortedList.Add(11, PJUtility.GetLocalizedString("SR_EVERY_11TH"));
		sortedList.Add(12, PJUtility.GetLocalizedString("SR_EVERY_12TH"));
		HtmlSelect htmlSelect = new HtmlSelect();
		htmlSelect.ID = "idWeeklyEvery";
		htmlSelect.Size = 1;
		htmlSelect.SelectedIndex = g_freq_WeeklyEvery - 1;
		htmlSelect.DataSource = sortedList;
		htmlSelect.DataTextField = "Value";
		htmlSelect.DataValueField = "Key";
		htmlSelect.DataBind();
		idLblWeeklyEvery.Attributes.Add("for", htmlSelect.ClientID);
		idLblWeeklyEvery.Attributes.Add("title", PJUtility.GetLocalizedString("SR_WIZ_STEP2_WEEKLY_RECUR_ALT"));
		idLblWeeklyEvery.Attributes.Add("accesskey", "K");
		idLblWeeklyEvery.InnerHtml = PJUtility.FormatString(PJUtility.GetLocalizedString("SR_WIZ_STEP2_WEEKLY_RECUR_LBL", PJUtility.GetControlHtml(htmlSelect)));
	}

	protected void InitMonthly()
	{
		SortedList sortedList = new SortedList();
		sortedList.Add(1, PJUtility.GetLocalizedString("SR_EVERY_DAY_1"));
		sortedList.Add(2, PJUtility.GetLocalizedString("SR_EVERY_DAY_2"));
		sortedList.Add(3, PJUtility.GetLocalizedString("SR_EVERY_DAY_3"));
		sortedList.Add(4, PJUtility.GetLocalizedString("SR_EVERY_DAY_4"));
		sortedList.Add(5, PJUtility.GetLocalizedString("SR_EVERY_DAY_5"));
		sortedList.Add(6, PJUtility.GetLocalizedString("SR_EVERY_DAY_6"));
		sortedList.Add(7, PJUtility.GetLocalizedString("SR_EVERY_DAY_7"));
		sortedList.Add(8, PJUtility.GetLocalizedString("SR_EVERY_DAY_8"));
		sortedList.Add(9, PJUtility.GetLocalizedString("SR_EVERY_DAY_9"));
		sortedList.Add(10, PJUtility.GetLocalizedString("SR_EVERY_DAY_10"));
		sortedList.Add(11, PJUtility.GetLocalizedString("SR_EVERY_DAY_11"));
		sortedList.Add(12, PJUtility.GetLocalizedString("SR_EVERY_DAY_12"));
		sortedList.Add(13, PJUtility.GetLocalizedString("SR_EVERY_DAY_13"));
		sortedList.Add(14, PJUtility.GetLocalizedString("SR_EVERY_DAY_14"));
		sortedList.Add(15, PJUtility.GetLocalizedString("SR_EVERY_DAY_15"));
		sortedList.Add(16, PJUtility.GetLocalizedString("SR_EVERY_DAY_16"));
		sortedList.Add(17, PJUtility.GetLocalizedString("SR_EVERY_DAY_17"));
		sortedList.Add(18, PJUtility.GetLocalizedString("SR_EVERY_DAY_18"));
		sortedList.Add(19, PJUtility.GetLocalizedString("SR_EVERY_DAY_19"));
		sortedList.Add(20, PJUtility.GetLocalizedString("SR_EVERY_DAY_20"));
		sortedList.Add(21, PJUtility.GetLocalizedString("SR_EVERY_DAY_21"));
		sortedList.Add(22, PJUtility.GetLocalizedString("SR_EVERY_DAY_22"));
		sortedList.Add(23, PJUtility.GetLocalizedString("SR_EVERY_DAY_23"));
		sortedList.Add(24, PJUtility.GetLocalizedString("SR_EVERY_DAY_24"));
		sortedList.Add(25, PJUtility.GetLocalizedString("SR_EVERY_DAY_25"));
		sortedList.Add(26, PJUtility.GetLocalizedString("SR_EVERY_DAY_26"));
		sortedList.Add(27, PJUtility.GetLocalizedString("SR_EVERY_DAY_27"));
		sortedList.Add(28, PJUtility.GetLocalizedString("SR_EVERY_DAY_28"));
		sortedList.Add(29, PJUtility.GetLocalizedString("SR_EVERY_DAY_29"));
		sortedList.Add(30, PJUtility.GetLocalizedString("SR_EVERY_DAY_30"));
		sortedList.Add(31, PJUtility.GetLocalizedString("SR_EVERY_DAY_31"));
		SortedList sortedList2 = new SortedList();
		sortedList2.Add(1, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_1ST"));
		sortedList2.Add(2, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_2ND"));
		sortedList2.Add(3, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_3RD"));
		sortedList2.Add(4, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_4TH"));
		sortedList2.Add(5, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_5TH"));
		sortedList2.Add(6, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_6TH"));
		sortedList2.Add(7, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_7TH"));
		sortedList2.Add(8, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_8TH"));
		sortedList2.Add(9, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_9TH"));
		sortedList2.Add(10, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_10TH"));
		sortedList2.Add(11, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_11TH"));
		sortedList2.Add(12, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY1_12TH"));
		HtmlSelect htmlSelect = new HtmlSelect();
		htmlSelect.ID = "idMonthlyDayNum";
		htmlSelect.Size = 1;
		htmlSelect.SelectedIndex = g_freq_MonthlyDayNum - 1;
		htmlSelect.DataSource = sortedList;
		htmlSelect.DataTextField = "Value";
		htmlSelect.DataValueField = "Key";
		htmlSelect.DataBind();
		HtmlSelect htmlSelect2 = new HtmlSelect();
		htmlSelect2.ID = "idMonthlyDayEvery";
		htmlSelect2.Size = 1;
		htmlSelect2.SelectedIndex = g_freq_MonthlyDayEvery - 1;
		htmlSelect2.DataSource = sortedList2;
		htmlSelect2.DataTextField = "Value";
		htmlSelect2.DataValueField = "Key";
		htmlSelect2.DataBind();
		idLblMonthlyDueRBtn1.Attributes.Add("for", "idMonthlyDueRBtn0");
		idLblMonthlyDueRBtn1.Attributes.Add("title", PJUtility.GetLocalizedString("SR_WIZ_STEP2_DUE_ON1_ALT"));
		idLblMonthlyDueRBtn1.Attributes.Add("accesskey", "$");
		idLblMonthlyDueRBtn1.InnerHtml = PJUtility.FormatString(PJUtility.GetLocalizedString("SR_WIZ_STEP2_DUE_ON1_LBL", PJUtility.GetControlHtml(htmlSelect), PJUtility.GetControlHtml(htmlSelect2)));
		SortedList sortedList3 = new SortedList();
		sortedList3.Add(1, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_1ST"));
		sortedList3.Add(2, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_2ND"));
		sortedList3.Add(3, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_3RD"));
		sortedList3.Add(4, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_4TH"));
		sortedList3.Add(5, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_5TH"));
		sortedList3.Add(6, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_6TH"));
		sortedList3.Add(7, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_7TH"));
		sortedList3.Add(8, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_8TH"));
		sortedList3.Add(9, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_9TH"));
		sortedList3.Add(10, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_10TH"));
		sortedList3.Add(11, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_11TH"));
		sortedList3.Add(12, PJUtility.GetLocalizedString("SR_EVERY_MONTHLY2_12TH"));
		HtmlSelect htmlSelect3 = new HtmlSelect();
		htmlSelect3.ID = "idMonthlyDayPos";
		htmlSelect3.Size = 1;
		htmlSelect3.SelectedIndex = g_freq_MonthlyDayPos - 1;
		htmlSelect3.DataSource = g_aEveryDayPos;
		htmlSelect3.DataTextField = "Value";
		htmlSelect3.DataValueField = "Key";
		htmlSelect3.DataBind();
		HtmlSelect htmlSelect4 = new HtmlSelect();
		htmlSelect4.ID = "idMonthlyWeekDay";
		htmlSelect4.Size = 1;
		htmlSelect4.SelectedIndex = g_freq_MonthlyWeekDay;
		htmlSelect4.DataSource = g_aEveryWeekday;
		htmlSelect4.DataTextField = "Value";
		htmlSelect4.DataValueField = "Key";
		htmlSelect4.DataBind();
		HtmlSelect htmlSelect5 = new HtmlSelect();
		htmlSelect5.ID = "idMonthlyMonthEvery";
		htmlSelect5.Size = 1;
		htmlSelect5.SelectedIndex = g_freq_MonthlyMonthEvery - 1;
		htmlSelect5.DataSource = sortedList3;
		htmlSelect5.DataTextField = "Value";
		htmlSelect5.DataValueField = "Key";
		htmlSelect5.DataBind();
		idLblMonthlyDueRBtn2.Attributes.Add("for", "idMonthlyDueRBtn1");
		idLblMonthlyDueRBtn2.Attributes.Add("title", PJUtility.GetLocalizedString("SR_WIZ_STEP2_DUE_ON2_ALT"));
		idLblMonthlyDueRBtn2.Attributes.Add("accesskey", "U");
		idLblMonthlyDueRBtn2.InnerHtml = PJUtility.FormatString(PJUtility.GetLocalizedString("SR_WIZ_STEP2_DUE_ON2_LBL", PJUtility.GetControlHtml(htmlSelect3), PJUtility.GetControlHtml(htmlSelect4), PJUtility.GetControlHtml(htmlSelect5)));
	}

	protected void InitYearly()
	{
		idYearlyDate.Value = _tc.Date.ToString(g_freq_YearlyDate, DateFormatType.ShortDate);
		SortedList sortedList = new SortedList();
		sortedList.Add(1, PJUtility.GetLocalizedString("SR_EVERY_JANUARY"));
		sortedList.Add(2, PJUtility.GetLocalizedString("SR_EVERY_FEBRUARY"));
		sortedList.Add(3, PJUtility.GetLocalizedString("SR_EVERY_MARCH"));
		sortedList.Add(4, PJUtility.GetLocalizedString("SR_EVERY_APRIL"));
		sortedList.Add(5, PJUtility.GetLocalizedString("SR_EVERY_MAY"));
		sortedList.Add(6, PJUtility.GetLocalizedString("SR_EVERY_JUNE"));
		sortedList.Add(7, PJUtility.GetLocalizedString("SR_EVERY_JULY"));
		sortedList.Add(8, PJUtility.GetLocalizedString("SR_EVERY_AUGUST"));
		sortedList.Add(9, PJUtility.GetLocalizedString("SR_EVERY_SEPTEMBER"));
		sortedList.Add(10, PJUtility.GetLocalizedString("SR_EVERY_OCTOBER"));
		sortedList.Add(11, PJUtility.GetLocalizedString("SR_EVERY_NOVEMBER"));
		sortedList.Add(12, PJUtility.GetLocalizedString("SR_EVERY_DECEMBER"));
		HtmlSelect htmlSelect = new HtmlSelect();
		htmlSelect.ID = "idYearlyDayPos";
		htmlSelect.Size = 1;
		htmlSelect.SelectedIndex = g_freq_YearlyDayPos - 1;
		htmlSelect.DataSource = g_aEveryDayPos;
		htmlSelect.DataTextField = "Value";
		htmlSelect.DataValueField = "Key";
		htmlSelect.DataBind();
		HtmlSelect htmlSelect2 = new HtmlSelect();
		htmlSelect2.ID = "idYearlyWeekDay";
		htmlSelect2.Size = 1;
		htmlSelect2.SelectedIndex = g_freq_YearlyWeekDay;
		htmlSelect2.DataSource = g_aEveryWeekday;
		htmlSelect2.DataTextField = "Value";
		htmlSelect2.DataValueField = "Key";
		htmlSelect2.DataBind();
		HtmlSelect htmlSelect3 = new HtmlSelect();
		htmlSelect3.ID = "idYearlyMonth";
		htmlSelect3.Size = 1;
		htmlSelect3.SelectedIndex = g_freq_YearlyMonth - 1;
		htmlSelect3.DataSource = sortedList;
		htmlSelect3.DataTextField = "Value";
		htmlSelect3.DataValueField = "Key";
		htmlSelect3.DataBind();
		idLblYearlyDue.Attributes.Add("for", "idYearlyDueRBtn2");
		idLblYearlyDue.Attributes.Add("title", PJUtility.GetLocalizedString("SR_WIZ_STEP2_DUE_ON3_ALT"));
		idLblYearlyDue.Attributes.Add("accesskey", "$");
		idLblYearlyDue.InnerHtml = PJUtility.FormatString(PJUtility.GetLocalizedString("SR_WIZ_STEP2_DUE_ON3_LBL", PJUtility.GetControlHtml(htmlSelect), PJUtility.GetControlHtml(htmlSelect2), PJUtility.GetControlHtml(htmlSelect3)));
	}

	protected void AddClientIDReferences()
	{
		AddClientIDReference(idYearlyDate);
		AddClientIDReference(idStartDate);
		foreach (Control tableCell in _tableCells)
		{
			AddClientIDReference(tableCell);
		}
	}

	protected void InitToolbar()
	{
		ToolbarButton toolbarButton = new ToolbarButton("idAdd", PJUtility.GetLocalizedString("SR_WIZ_STEP4_INSERT_ROW_LBL"), PJUtility.GetLocalizedString("SR_WIZ_STEP4_INSERT_ROW_ALT"), "R", PJUtility.PWAImagePath("Sr_AddSection.gif"), PJUtility.GetLocalizedString("SR_WIZ_STEP4_INSERT_ROW_ALT"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		idDelete = new ToolbarButton("idDelete", PJUtility.GetLocalizedString("SR_WIZ_STEP4_DELETE_ROW_LBL"), PJUtility.GetLocalizedString("SR_WIZ_STEP4_DELETE_ROW_ALT"), "L", PJUtility.PWAImagePath("Sr_DeleteSection.gif"), PJUtility.GetLocalizedString("SR_WIZ_STEP4_DELETE_ROW_ALT"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		toolbarButton.OnClientClick = "InsertRow()";
		idDelete.OnClientClick = "DeleteRow()";
		idToolbar.PjContext = base.PjContext;
		idToolbar.Add(toolbarButton);
		idToolbar.Add(idDelete);
		idToolbar.Style.Add("border-bottom", "none");
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new SRAddEditDeleteCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
