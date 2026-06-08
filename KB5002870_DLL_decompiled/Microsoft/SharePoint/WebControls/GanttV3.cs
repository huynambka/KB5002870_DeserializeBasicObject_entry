using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class GanttV3 : Control, IGantt
{
	private enum GanttBarType : byte
	{
		LeftBar,
		MiddleBar,
		RightBar,
		MileStone,
		Empty
	}

	private const int minimumNumberOfGanttDays = 91;

	private const int maximumNumberOfGanttYears = 2;

	private const int minimumNumberOfGanttRows = 10;

	private const int cellWidth = 16;

	private const int cellHeight = 20;

	private const int maximumWeeksInDesignMode = 6;

	private const int maximumItemsInDesignMode = 10;

	private SPList m_dataSourceList;

	private SPContext m_context;

	private string m_startDateColumnName;

	private string m_finishDateColumnName;

	private string m_taskTitleColumnName;

	private string m_percentCompleteColumnName;

	private DataTable m_dtListData;

	private short m_workDays;

	private DateOptions m_dateOptions;

	private SPWeb m_web;

	private HtmlInputHidden hiddenDataInputOffset;

	private HtmlInputHidden hiddenDataInputListItemId;

	private HtmlInputHidden hiddenDataInputOriginalTaskStartDate;

	private HtmlInputHidden hiddenDataInputOriginalTaskFinishDate;

	public DataTable DataSource
	{
		get
		{
			return m_dtListData;
		}
		set
		{
			m_dtListData = value;
		}
	}

	public SPListItemCollection DataSourceItemCollection { private get; set; }

	public bool RequiresData => true;

	public SPList DataSourceList => m_dataSourceList;

	private void ApplyGanttDragOperation()
	{
		int id = Convert.ToInt32(hiddenDataInputListItemId.Value, CultureInfo.InvariantCulture);
		int num = Convert.ToInt32(hiddenDataInputOffset.Value, CultureInfo.InvariantCulture);
		DateTime dateTime = DateTime.Parse(hiddenDataInputOriginalTaskStartDate.Value, m_web.Locale);
		DateTime dateTime2 = DateTime.Parse(hiddenDataInputOriginalTaskFinishDate.Value, m_web.Locale);
		SPListItem itemById = m_dataSourceList.GetItemById(id);
		if (itemById == null)
		{
			return;
		}
		bool flag = false;
		SPField fieldByInternalName = itemById.Fields.GetFieldByInternalName(m_startDateColumnName);
		SPField fieldByInternalName2 = itemById.Fields.GetFieldByInternalName(m_finishDateColumnName);
		if (fieldByInternalName != null && fieldByInternalName2 != null && itemById[m_startDateColumnName] is DateTime && itemById[m_finishDateColumnName] is DateTime && (DateTime)itemById[m_startDateColumnName] > (DateTime)itemById[m_finishDateColumnName])
		{
			flag = true;
		}
		if (fieldByInternalName != null && itemById[m_startDateColumnName] is DateTime)
		{
			DateTime dateTime3 = (DateTime)itemById[m_startDateColumnName];
			if (dateTime3.Date == dateTime.Date || (flag && dateTime3.Date == dateTime2.Date))
			{
				DateTime dateTime4 = dateTime3.AddDays(num);
				itemById[m_startDateColumnName] = dateTime4;
			}
		}
		if (fieldByInternalName2 != null && itemById[m_finishDateColumnName] is DateTime)
		{
			DateTime dateTime5 = (DateTime)itemById[m_finishDateColumnName];
			if (dateTime5.Date == dateTime2.Date || (flag && dateTime5.Date == dateTime.Date))
			{
				DateTime dateTime6 = dateTime5.AddDays(num);
				itemById[m_finishDateColumnName] = dateTime6;
			}
		}
		if ((m_dataSourceList.BaseTemplate == SPListTemplateType.Events || (itemById.ContentType != null && itemById.ContentType.Id.IsChildOf(SPBuiltInContentTypeId.Event))) && m_dataSourceList.Fields.ContainsField("fAllDayEvent"))
		{
			itemById["fAllDayEvent"] = itemById["fAllDayEvent"];
		}
		itemById.Update();
		SPUtility.Redirect(SPContext.GetContext(Context).ViewContext.RedirectUrl, SPRedirectFlags.Static | SPRedirectFlags.UseSource, Context);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "ganttDrag")
		{
			ApplyGanttDragOperation();
		}
	}

	public GanttV3(string ID, SPList dataSourceList, SPView dataSourceView, string taskTitleColumnName, string startDateColumnName, string finishDateColumnName, string percentCompleteColumnName)
	{
		base.ID = ID;
		if (dataSourceList != null)
		{
			m_web = dataSourceList.ParentWeb;
			m_context = SPContext.GetContext(Context);
			m_workDays = m_context.RegionalSettings.WorkDays;
			m_dateOptions = SPMobileUtility.GetDateOptions(m_context, (SPCalendarType)m_context.RegionalSettings.CalendarType);
			m_dataSourceList = dataSourceList;
			m_startDateColumnName = startDateColumnName;
			m_finishDateColumnName = finishDateColumnName;
			m_taskTitleColumnName = taskTitleColumnName;
			m_percentCompleteColumnName = percentCompleteColumnName;
			return;
		}
		throw new ArgumentException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		hiddenDataInputOffset = new HtmlInputHidden();
		hiddenDataInputOffset.Value = "0";
		Controls.Add(hiddenDataInputOffset);
		hiddenDataInputListItemId = new HtmlInputHidden();
		hiddenDataInputListItemId.Value = "0";
		Controls.Add(hiddenDataInputListItemId);
		hiddenDataInputOriginalTaskStartDate = new HtmlInputHidden();
		hiddenDataInputOriginalTaskStartDate.Value = "0";
		Controls.Add(hiddenDataInputOriginalTaskStartDate);
		hiddenDataInputOriginalTaskFinishDate = new HtmlInputHidden();
		hiddenDataInputOriginalTaskFinishDate.Value = "0";
		Controls.Add(hiddenDataInputOriginalTaskFinishDate);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.Register(this, Page, "GanttScript.js", localizable: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
	}

	public bool IsWorkingDay(DayOfWeek day)
	{
		if ((m_workDays & (short)Math.Pow(2.0, (double)(6 - day))) > 0)
		{
			return true;
		}
		return false;
	}

	private string GetGanttCellContent(string taskTitle, GanttBarType style, ref int numberOfWholeDaysToShade)
	{
		if (style == GanttBarType.Empty)
		{
			return "";
		}
		string text = "";
		if (numberOfWholeDaysToShade > 0)
		{
			numberOfWholeDaysToShade--;
			switch (style)
			{
			case GanttBarType.LeftBar:
				text = (m_context.RegionalSettings.IsRightToLeft ? "EndStatused.gif" : "StartStatused.gif");
				break;
			case GanttBarType.MiddleBar:
				text = "CenterStatused.gif";
				break;
			case GanttBarType.RightBar:
				text = (m_context.RegionalSettings.IsRightToLeft ? "StartStatused.gif" : "EndStatused.gif");
				break;
			case GanttBarType.MileStone:
				text = "MileStone.gif";
				break;
			}
		}
		else
		{
			switch (style)
			{
			case GanttBarType.LeftBar:
				text = (m_context.RegionalSettings.IsRightToLeft ? "EndNormal.gif" : "StartNormal.gif");
				break;
			case GanttBarType.MiddleBar:
				text = "CenterNormal.gif";
				break;
			case GanttBarType.RightBar:
				text = (m_context.RegionalSettings.IsRightToLeft ? "StartNormal.gif" : "EndNormal.gif");
				break;
			case GanttBarType.MileStone:
				text = "MileStone.gif";
				break;
			}
		}
		if (text.Length > 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "<img {2} src=\"/" + SPUtility.ContextLayoutsFolder + "/images/{0}\" width=\"100%\" height=\"{1}\" title=\"{3}\" alt=\"\"/>", text, 20.ToString(CultureInfo.InvariantCulture), GetGanttImageClass(), taskTitle);
		}
		return "ERR";
	}

	private bool ValidateMinimumGanttColumns(SPList list)
	{
		if (list.Fields.GetField(m_startDateColumnName, bThrowException: false) == null || !list.Fields.GetField(m_startDateColumnName).IsDateTimeField || list.Fields.GetField(m_finishDateColumnName, bThrowException: false) == null || !list.Fields.GetField(m_finishDateColumnName).IsDateTimeField || list.Fields.GetField(m_taskTitleColumnName, bThrowException: false) == null || list.Fields.GetField(m_taskTitleColumnName).Type != SPFieldType.Text)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(m_percentCompleteColumnName) && (list.Fields.GetField(m_percentCompleteColumnName, bThrowException: false) == null || list.Fields.GetField(m_percentCompleteColumnName).Type != SPFieldType.Number))
		{
			return false;
		}
		return true;
	}

	private string GetDragDropEventHookups()
	{
		SPField fieldByInternalName = m_dataSourceList.Fields.GetFieldByInternalName(m_startDateColumnName);
		SPField fieldByInternalName2 = m_dataSourceList.Fields.GetFieldByInternalName(m_finishDateColumnName);
		if (Page != null && Page.Request.Browser.Browser.IndexOf("IE", StringComparison.OrdinalIgnoreCase) > -1 && Page.Request.Browser.MajorVersion >= 6 && m_web.DoesUserHavePermissions(SPBasePermissions.EditListItems) && fieldByInternalName.Id != SPBuiltInFieldId.Created && fieldByInternalName.Id != SPBuiltInFieldId.Modified && fieldByInternalName2.Id != SPBuiltInFieldId.Created && fieldByInternalName2.Id != SPBuiltInFieldId.Modified && !m_context.IsDesignTime)
		{
			string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "ganttDrag");
			postBackEventReference = postBackEventReference.Replace("'", "\\'");
			return string.Format(CultureInfo.InvariantCulture, "ondragstart='ganttDragStart();' ondragenter='ganttDragEnter();' ondragover='event.returnValue=false;' ondragend='ganttDragEnd();' \r\n                ondrop=\"ganttDrop({0},{1},{2},{3},'{4}');\"", hiddenDataInputOffset.ClientID, hiddenDataInputListItemId.ClientID, hiddenDataInputOriginalTaskStartDate.ClientID, hiddenDataInputOriginalTaskFinishDate.ClientID, postBackEventReference);
		}
		return string.Empty;
	}

	private bool WriteGanttRow(DateTime ganttRegionStartDate, DateTime ganttRegionFinishDate, DataRow row, HtmlTextWriter writer, bool hasRecurrenceInfo)
	{
		int num = 0;
		int num2 = 0;
		double num3 = 0.0;
		int numberOfWholeDaysToShade = 0;
		string text = "";
		string text2 = "";
		DateTime dateTime = DateTime.MinValue;
		DateTime dateTime2 = DateTime.MinValue;
		double num4 = 0.0;
		if (row != null)
		{
			num = (int)row["ID"];
			if (row[m_startDateColumnName] is DBNull && row[m_finishDateColumnName] is DBNull)
			{
				return false;
			}
			if (row[m_startDateColumnName] is DateTime)
			{
				dateTime = ((DateTime)row[m_startDateColumnName]).Date;
			}
			if (row[m_finishDateColumnName] is DateTime)
			{
				dateTime2 = ((DateTime)row[m_finishDateColumnName]).Date;
			}
			if (dateTime > dateTime2 && dateTime != DateTime.MinValue && dateTime2 != DateTime.MinValue)
			{
				DateTime dateTime3 = dateTime2;
				dateTime2 = dateTime;
				dateTime = dateTime3;
			}
			object obj = row[m_taskTitleColumnName];
			text = SPHttpUtility.HtmlEncode((obj != DBNull.Value) ? ((string)obj) : string.Empty);
			text2 = text;
			if (!string.IsNullOrEmpty(m_percentCompleteColumnName) && row[m_percentCompleteColumnName] is double)
			{
				num4 = (double)row[m_percentCompleteColumnName];
			}
			num2 = ((dateTime2 == DateTime.MinValue || dateTime == DateTime.MinValue || dateTime2.Date == dateTime.Date) ? 1 : ((dateTime2 - dateTime).Days + 1));
			num3 = (double)num2 * num4;
			numberOfWholeDaysToShade = Convert.ToInt32(Math.Floor(num3));
		}
		text2 = ((row != null && text2.Length != 0) ? string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-ganttTitleCellText\"><a href=\"{0}?ID={1}\">{2}</a></div>", new object[3]
		{
			SPHttpUtility.UrlPathEncodeEx(m_dataSourceList.RootFolderUrl + "/DispForm.aspx", allowHashParameter: true),
			SPHttpUtility.UrlKeyValueEncode(num),
			text2
		}) : "&#160;");
		bool flag = false;
		if (row == null)
		{
			flag = true;
		}
		else if (hasRecurrenceInfo)
		{
			string text3 = row[m_dataSourceList.Fields[SPBuiltInFieldId.fRecurrence].InternalName] as string;
			int num5;
			switch (text3)
			{
			default:
				num5 = ((text3 == "true") ? 1 : 0);
				break;
			case "1":
			case "-1":
				num5 = 1;
				break;
			case null:
				num5 = 0;
				break;
			}
			flag = (byte)num5 != 0;
		}
		writer.WriteLine("            <tr tpId=\"{0}\" originalTaskStartDate=\"{1}\" originalTaskFinishDate=\"{2}\" class=\"ms-ganttTaskRow\" height=\"{3}\" dragDisabled=\"{4}\">", num, dateTime, dateTime2, 20, flag.ToString(CultureInfo.InvariantCulture).ToLower(CultureInfo.InvariantCulture));
		writer.WriteLine("               <th scope=\"row\" nowrap=\"nowrap\" title=\"{0}\" class=\"ms-ganttTitleCell\">{1}</th>", text, text2);
		string text4 = "";
		for (DateTime dateTime4 = ganttRegionStartDate; dateTime4 <= ganttRegionFinishDate; dateTime4 = dateTime4.AddDays(1.0))
		{
			text4 = ((!IsWorkingDay(dateTime4.DayOfWeek)) ? "ms-GNWD" : "ms-GWD");
			if (dateTime4.Date == m_web.ServerNow.Date)
			{
				text4 = "ms-GT";
			}
			if (dateTime != DateTime.MinValue || dateTime2 != DateTime.MinValue)
			{
				if ((dateTime4 == dateTime && dateTime4 == dateTime2) || (dateTime4 == dateTime && dateTime2 == DateTime.MinValue) || (dateTime4 == dateTime2 && dateTime == DateTime.MinValue))
				{
					writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, GetGanttCellContent(text, GanttBarType.MileStone, ref numberOfWholeDaysToShade));
					continue;
				}
				if (dateTime4 == dateTime && dateTime < dateTime2)
				{
					writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, GetGanttCellContent(text, GanttBarType.LeftBar, ref numberOfWholeDaysToShade));
					continue;
				}
				if (dateTime4 == dateTime2 && dateTime < dateTime2)
				{
					writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, GetGanttCellContent(text, GanttBarType.RightBar, ref numberOfWholeDaysToShade));
					continue;
				}
				if (dateTime4 > dateTime && dateTime4 < dateTime2 && dateTime != DateTime.MinValue && dateTime2 != DateTime.MinValue)
				{
					writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, GetGanttCellContent(text, GanttBarType.MiddleBar, ref numberOfWholeDaysToShade));
					continue;
				}
			}
			writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, GetGanttCellContent(text, GanttBarType.Empty, ref numberOfWholeDaysToShade));
		}
		writer.WriteLine("            </tr>");
		return true;
	}

	private string GetGanttDivClass()
	{
		if (!m_context.IsDesignTime && Page != null && Page.Request.Browser.Browser.IndexOf("IE", StringComparison.OrdinalIgnoreCase) > -1 && Page.Request.Browser.MajorVersion >= 6)
		{
			return "ms-ganttDiv";
		}
		return "ms-ganttDivNotIE";
	}

	private string GetGanttImageClass()
	{
		if (!m_context.IsDesignTime && Page != null && Page.Request.Browser.Browser.IndexOf("IE", StringComparison.OrdinalIgnoreCase) > -1 && Page.Request.Browser.MajorVersion >= 6)
		{
			return "class=\"ms-ganttNonTransparentImage\"";
		}
		return "";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (m_dataSourceList == null)
		{
			writer.Write("<div class=\"ms-descriptiontext\" style=\"padding: 5px;\">");
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("GanttNoList")));
			writer.Write("</div>");
			writer.WriteLine();
			return;
		}
		if (!ValidateMinimumGanttColumns(m_dataSourceList))
		{
			writer.Write("<div class=\"ms-descriptiontext\" style=\"padding: 5px;\">");
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("GanttMissingFields")));
			writer.Write("</div>");
			writer.WriteLine();
			return;
		}
		if (m_context.IsDesignTime || Page == null || !SPUtility.IsAccessibilityMode(Page.Request))
		{
			if (!m_context.IsDesignTime)
			{
				writer.Write("<div class=\"ms-hidden\">");
				writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("GanttMoreAccessibleRecommeded")));
				writer.WriteLine("</div>");
			}
			DateTime dateTime3;
			DateTime dateTime6;
			if (m_dtListData != null)
			{
				DateTime dateTime;
				try
				{
					dateTime = (DateTime)m_dtListData.Compute("Min(" + m_startDateColumnName + ")", "");
				}
				catch (InvalidCastException)
				{
					dateTime = m_web.ServerNow;
				}
				DateTime dateTime2;
				try
				{
					dateTime2 = (DateTime)m_dtListData.Compute("Min(" + m_finishDateColumnName + ")", "");
				}
				catch (InvalidCastException)
				{
					dateTime2 = m_web.ServerNow;
				}
				dateTime3 = ((dateTime <= dateTime2) ? dateTime : dateTime2);
				DateTime dateTime4;
				try
				{
					dateTime4 = (DateTime)m_dtListData.Compute("Max(" + m_startDateColumnName + ")", "");
				}
				catch (InvalidCastException)
				{
					dateTime4 = dateTime3;
				}
				DateTime dateTime5;
				try
				{
					dateTime5 = (DateTime)m_dtListData.Compute("Max(" + m_finishDateColumnName + ")", "");
				}
				catch (InvalidCastException)
				{
					dateTime5 = dateTime3;
				}
				dateTime6 = ((dateTime5 >= dateTime4) ? dateTime5 : dateTime4);
			}
			else
			{
				dateTime3 = m_web.ServerNow;
				dateTime6 = dateTime3;
			}
			dateTime3 = dateTime3.Date;
			dateTime6 = dateTime6.Date;
			int num = (int)m_context.RegionalSettings.FirstDayOfWeek - (int)dateTime3.DayOfWeek;
			if (num > 0)
			{
				num -= 7;
			}
			DateTime dateTime7 = dateTime3.AddDays(num);
			DateTime dateTime8 = dateTime7.AddDays(90.0);
			if (dateTime8 < dateTime6)
			{
				dateTime8 = dateTime6;
			}
			DateTime dateTime9 = (m_context.IsDesignTime ? dateTime7.AddDays(41.0) : dateTime7.AddYears(2).AddDays(-1.0));
			if (dateTime8 > dateTime9)
			{
				dateTime8 = dateTime9;
			}
			int num2 = (int)(m_context.RegionalSettings.FirstDayOfWeek - 1);
			if (num2 == -1)
			{
				num2 = 6;
			}
			int num3 = (int)(num2 - dateTime8.DayOfWeek);
			if (num3 < 0)
			{
				num3 += 7;
			}
			dateTime8 = dateTime8.AddDays(num3);
			writer.WriteLine("       <table class=\"ms-ganttOuterTable\" cellpadding=\"0\" cellspacing=\"0\" ><tr><td style=\"vertical-align:top;\" >");
			writer.WriteLine("        <div class=\"{0}\" >", GetGanttDivClass());
			writer.WriteLine("         <table cellpadding=\"0\" cellspacing=\"0\" id=\"GanttTable\" class=\"ms-ganttInnerTable\" {0}>", GetDragDropEventHookups());
			writer.WriteLine("            <tr>");
			string title = m_dataSourceList.Fields.GetFieldByInternalName(m_taskTitleColumnName).Title;
			title = SPHttpUtility.HtmlEncode(title);
			writer.WriteLine("               <th scope=\"col\" rowspan=\"2\" class=\"ms-ganttTitleHeaderCell\">{0}</th>", title);
			DateTime dateTime10 = dateTime7;
			while (dateTime10 <= dateTime8)
			{
				SimpleDate di = new SimpleDate(dateTime10.Year, dateTime10.Month, dateTime10.Day);
				int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
				SimpleDate di2 = new SimpleDate(dateTime10.Year, dateTime10.Month, dateTime10.Day);
				SPIntlCal.JulianDayToLocal((SPCalendarType)m_context.RegionalSettings.CalendarType, jDay, ref di2, m_dateOptions.HijriAdjustment);
				writer.WriteLine("               <th scope=\"col\" class=\"ms-ganttMajorTimeUnitHeaderCell\" colspan=\"7\">{0}</th>", m_dateOptions.GetShortDateString(di2));
				dateTime10 = dateTime10.AddDays(7.0);
			}
			writer.WriteLine("            </tr>");
			writer.WriteLine("            <tr class=\"ms-ganttDetailTimeUnitRow\">");
			DateTime dateTime11 = dateTime7;
			while (dateTime11 <= dateTime8)
			{
				writer.Write(GetTimeUnitGroupHeader(dateTime11));
				dateTime11 = dateTime11.AddDays(7.0);
			}
			writer.WriteLine("</tr>");
			bool hasRecurrenceInfo = m_dataSourceList.Fields.Contains(SPBuiltInFieldId.fRecurrence);
			int num4 = 10;
			if (m_dtListData != null)
			{
				int num5 = (m_context.IsDesignTime ? Math.Min(m_dtListData.Rows.Count, 10) : m_dtListData.Rows.Count);
				int num6 = 0;
				while (num5 > 0 && num6 < m_dtListData.Rows.Count)
				{
					DataRow row = m_dtListData.Rows[num6];
					if (WriteGanttRow(dateTime7, dateTime8, row, writer, hasRecurrenceInfo))
					{
						num5--;
						num4--;
					}
					num6++;
				}
			}
			while (num4 > 0)
			{
				WriteGanttRow(dateTime7, dateTime8, null, writer, hasRecurrenceInfo);
				num4--;
			}
			writer.WriteLine("            <tr height='1px'>");
			writer.WriteLine("              <td><img src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif' width='100px' height='1px' alt=''/></td>");
			DateTime dateTime12 = dateTime7;
			while (dateTime12 <= dateTime8)
			{
				writer.Write("<td height='1px'><img src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif' width='{0}px' height='1px' alt=''/></td>", 16.ToString(CultureInfo.InvariantCulture));
				dateTime12 = dateTime12.AddDays(1.0);
			}
			writer.WriteLine("            </tr></table></div></td></tr></table>");
		}
		else
		{
			writer.Write("<div class=\"ms-descriptiontext\" style=\"padding: 5px;\">");
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("GanttNotRendered")));
			writer.WriteLine("</div>");
		}
		base.Render(writer);
	}

	private string GetTimeUnitGroupHeader(DateTime periodStart)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 7; i++)
		{
			DateTime dateTime = periodStart.AddDays(i);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<th scope=\"col\"><abbr title=\"{0}\">{1}</abbr></th>", new object[2]
			{
				m_dateOptions.DayNames[(int)dateTime.DayOfWeek],
				m_dateOptions.GetDaysSuperShortAbbreviation()[(int)dateTime.DayOfWeek]
			});
		}
		return stringBuilder.ToString();
	}
}
