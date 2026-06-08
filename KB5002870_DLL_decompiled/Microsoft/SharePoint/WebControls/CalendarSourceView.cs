using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class CalendarSourceView : DataSourceView
{
	private SPCalendarItemCollection m_entries;

	private IDataSource m_dataSource;

	private string m_viewGuid;

	private bool m_bNewView = true;

	private SPView m_spView;

	public CalendarSourceView(IDataSource ds, string viewName)
		: base(ds, viewName)
	{
		m_dataSource = ds;
		m_bNewView = m_viewGuid == null || m_viewGuid != viewName;
		m_viewGuid = viewName;
	}

	private void EnsureEntries()
	{
		if (m_entries == null)
		{
			if (m_entries == null)
			{
				m_entries = new SPCalendarItemCollection();
			}
			else
			{
				m_entries.Clear();
			}
			initCollection();
		}
	}

	private SPListItemCollection GetItems(SPList list, SPView customview)
	{
		if (customview == null)
		{
			return null;
		}
		if (customview.Type != "CALENDAR")
		{
			return null;
		}
		if (string.IsNullOrEmpty(customview.Query))
		{
			return null;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = customview.Query;
		sPQuery.ViewFields = customview.ViewFields.SchemaXml;
		if (customview.RecurrenceRowset)
		{
			sPQuery.ViewAttributes = " Type=\"CALENDAR\" RecurrenceRowset=\"TRUE\" ";
			sPQuery.MeetingInstanceId = -2;
			sPQuery.ExpandRecurrence = true;
		}
		else
		{
			sPQuery.ViewAttributes = " Type=\"CALENDAR\" RecurrenceRowset=\"FALSE\" ";
			sPQuery.ExpandRecurrence = false;
		}
		return list.GetItems(sPQuery);
	}

	private void initCollection()
	{
		SPCalendarDataSource sPCalendarDataSource = null;
		if (m_dataSource == null)
		{
			return;
		}
		if (m_dataSource is SPCalendarDataSource)
		{
			sPCalendarDataSource = m_dataSource as SPCalendarDataSource;
		}
		if (sPCalendarDataSource == null || sPCalendarDataSource.List == null)
		{
			return;
		}
		try
		{
			if (!string.IsNullOrEmpty(m_viewGuid))
			{
				m_spView = sPCalendarDataSource.List.GetView(new Guid(m_viewGuid));
			}
			else
			{
				m_spView = sPCalendarDataSource.View;
			}
		}
		catch (ArgumentException)
		{
		}
		if (m_spView == null)
		{
			return;
		}
		string selectedDate = sPCalendarDataSource.SelectedDate;
		string viewType = sPCalendarDataSource.ViewType;
		SPWeb parentWeb = sPCalendarDataSource.List.ParentWeb;
		SPContext context = SPContext.GetContext(parentWeb);
		TimeSpan timeSpanFromTimeZone = SPUtility.GetTimeSpanFromTimeZone(context.RegionalSettings.TimeZone);
		DateOptions dateOptions = new DateOptions(context.RegionalSettings.LocaleId.ToString(), (SPCalendarType)context.RegionalSettings.CalendarType, SPUtility.BitsToString(context.RegionalSettings.WorkDays, 7), context.RegionalSettings.FirstDayOfWeek.ToString(), context.RegionalSettings.AdjustHijriDays.ToString(), timeSpanFromTimeZone.ToString(), selectedDate);
		if (!string.IsNullOrEmpty(selectedDate))
		{
			SimpleDate di = dateOptions.SelectedDate;
			if (1 != context.RegionalSettings.CalendarType)
			{
				int num = SPIntlCal.LocalToJulianDay(dateOptions.CalendarType, ref di, dateOptions.HijriAdjustment);
				if (viewType == "week")
				{
					int num2 = (num + 1) % 7;
					if (num2 != dateOptions.FirstDayOfWeek)
					{
						num -= (num2 - dateOptions.FirstDayOfWeek + 7) % 7;
					}
				}
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref di);
			}
			DateTime dateTime = new DateTime(di.Year, di.Month, di.Day, 0, 0, 0, new GregorianCalendar());
			parentWeb.Request.SetVar(sPCalendarDataSource.Url, "CalendarDate", $"{dateTime.Year}-{dateTime.Month}-{dateTime.Day}");
		}
		m_spView.RowLimit = 2147483647u;
		SPQuery sPQuery = new SPQuery(m_spView);
		string[] array = RetrieveDateFieldNames(sPQuery.Query);
		SPViewFieldCollection viewFields = m_spView.ViewFields;
		sPQuery.ExpandRecurrence = true;
		SPListItemCollection sPListItemCollection = null;
		try
		{
			sPListItemCollection = sPCalendarDataSource.List.GetItems(sPQuery, m_spView.InternalName);
			if (sPListItemCollection.Count < 1)
			{
				return;
			}
		}
		catch (SPException ex2)
		{
			int errorCode = ex2.ErrorCode;
			if (errorCode == -2147024860)
			{
				return;
			}
			sPListItemCollection = GetItems(sPCalendarDataSource.List, m_spView);
		}
		catch
		{
			sPListItemCollection = GetItems(sPCalendarDataSource.List, m_spView);
		}
		if (sPListItemCollection == null || sPListItemCollection.Count < 1)
		{
			return;
		}
		string text = null;
		text = sPCalendarDataSource.List.Forms[0].ServerRelativeUrl;
		string direction = sPCalendarDataSource.List.Direction;
		direction = ((direction == "none") ? null : direction);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		SPFieldCollection fields = sPCalendarDataSource.List.Fields;
		SPField sPField = null;
		string text2 = "Title";
		string text3 = "Title";
		string text4 = "Location";
		string text5 = "Title";
		string text6 = "Location";
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<ViewData>" + m_spView.ViewData + "</ViewData>"));
		while (xmlTextReader.Read())
		{
			if (string.Compare(xmlTextReader.LocalName, "FieldRef", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				continue;
			}
			string attribute = xmlTextReader.GetAttribute("Type");
			if (!string.IsNullOrEmpty(attribute))
			{
				if (string.Compare(attribute, "CalendarMonthTitle", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					text2 = xmlTextReader.GetAttribute("Name");
				}
				if (string.Compare(attribute, "CalendarWeekTitle", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					text3 = xmlTextReader.GetAttribute("Name");
				}
				if (string.Compare(attribute, "CalendarWeekLocation", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					text4 = xmlTextReader.GetAttribute("Name");
				}
				if (string.Compare(attribute, "CalendarDayTitle", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					text5 = xmlTextReader.GetAttribute("Name");
				}
				if (string.Compare(attribute, "CalendarDayLocation", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					text6 = xmlTextReader.GetAttribute("Name");
				}
			}
		}
		foreach (SPListItem item in sPListItemCollection)
		{
			string text7 = SPResource.GetString("NoTitle");
			string desc = string.Empty;
			string location = string.Empty;
			string text8 = string.Empty;
			object obj2 = null;
			object obj3 = null;
			flag = false;
			flag2 = false;
			flag3 = false;
			object obj4 = null;
			string text9 = null;
			sPField = null;
			try
			{
				obj4 = null;
				text9 = "Title";
				if (viewType == "month" && !string.IsNullOrEmpty(text2))
				{
					text9 = text2;
				}
				else if (viewType == "week" && !string.IsNullOrEmpty(text3))
				{
					text9 = text3;
				}
				else if (viewType == "day" && !string.IsNullOrEmpty(text5))
				{
					text9 = text5;
				}
				else
				{
					try
					{
						if (!string.IsNullOrEmpty(fields[SPBuiltInFieldId.Title].InternalName))
						{
							text9 = fields[SPBuiltInFieldId.Title].InternalName;
						}
					}
					catch (ArgumentException)
					{
					}
				}
				obj4 = item[text9];
				if (obj4 != null)
				{
					sPField = fields.GetField(text9, bThrowException: false);
					text7 = ((sPField != null) ? sPField.GetFieldValueAsText(obj4) : obj4.ToString());
				}
			}
			catch (ArgumentException)
			{
				object obj5 = item[viewFields[viewFields.Count - 1]];
				if (obj5 != null)
				{
					text7 = obj5.ToString();
				}
				if (sPCalendarDataSource.List.BaseTemplate == SPListTemplateType.Links)
				{
					string text10 = text7;
					int num3 = text10.IndexOf(", ");
					string text11 = ((num3 <= 0) ? text10 : text10.Substring(0, num3));
					text7 = text11.Replace(",,", ",");
				}
			}
			try
			{
				if (item[fields[SPBuiltInFieldId.Comments].InternalName] != null)
				{
					desc = (string)item[fields[SPBuiltInFieldId.Comments].InternalName];
				}
			}
			catch (ArgumentException)
			{
			}
			try
			{
				obj4 = null;
				text9 = "Location";
				if (viewType == "week" && !string.IsNullOrEmpty(text4))
				{
					text9 = text4;
				}
				else if (viewType == "day" && !string.IsNullOrEmpty(text6))
				{
					text9 = text6;
				}
				else
				{
					try
					{
						if (!string.IsNullOrEmpty(fields[SPBuiltInFieldId.Location].InternalName))
						{
							text9 = fields[SPBuiltInFieldId.Location].InternalName;
						}
					}
					catch (ArgumentException)
					{
					}
				}
				obj4 = item[text9];
				if (obj4 != null)
				{
					sPField = fields.GetField(text9, bThrowException: false);
					location = ((sPField != null) ? sPField.GetFieldValueAsText(obj4) : obj4.ToString());
				}
			}
			catch (ArgumentException)
			{
			}
			try
			{
				try
				{
					if (item[fields[SPBuiltInFieldId.fRecurrence].InternalName] != null)
					{
						flag = (bool)item[fields[SPBuiltInFieldId.fRecurrence].InternalName];
					}
				}
				catch (ArgumentException)
				{
					if (item["fRecurrence"] != null)
					{
						flag = (bool)item["fRecurrence"];
					}
				}
			}
			catch (ArgumentException)
			{
			}
			try
			{
				try
				{
					if (item[fields[SPBuiltInFieldId.fAllDayEvent].InternalName] != null)
					{
						flag3 = (bool)item[fields[SPBuiltInFieldId.fAllDayEvent].InternalName];
					}
				}
				catch (ArgumentException)
				{
					if (item["fAllDayEvent"] != null)
					{
						flag3 = (bool)item["fAllDayEvent"];
					}
				}
			}
			catch (ArgumentException)
			{
			}
			try
			{
				SPRecurrenceEventType sPRecurrenceEventType = SPRecurrenceEventType.Event_None;
				try
				{
					if (item[fields[SPBuiltInFieldId.EventType].InternalName] != null)
					{
						sPRecurrenceEventType = (SPRecurrenceEventType)item[fields[SPBuiltInFieldId.EventType].InternalName];
					}
				}
				catch (ArgumentException)
				{
					if (item["EventType"] != null)
					{
						sPRecurrenceEventType = (SPRecurrenceEventType)item["EventType"];
					}
				}
				flag2 = sPRecurrenceEventType == SPRecurrenceEventType.Event_STSExcp_Modify;
			}
			catch (ArgumentException)
			{
			}
			try
			{
				try
				{
					if (item[fields[SPBuiltInFieldId.WorkspaceLink].InternalName] != null)
					{
						text8 = (((bool)item[fields[SPBuiltInFieldId.WorkspaceLink].InternalName]) ? null : ((string)item[fields[SPBuiltInFieldId.Workspace].InternalName]));
					}
				}
				catch (ArgumentException)
				{
					if (item["WorkspaceLink"] != null)
					{
						text8 = (((bool)item["WorkspaceLink"]) ? null : ((string)item["Workspace"]));
					}
				}
				if (!string.IsNullOrEmpty(text8))
				{
					text8 = text8.Substring(0, text8.IndexOf(','));
				}
			}
			catch
			{
			}
			try
			{
				if (item[fields[SPBuiltInFieldId.StartDate].InternalName] != null)
				{
					obj2 = (DateTime)item[fields[SPBuiltInFieldId.StartDate].InternalName];
				}
			}
			catch (ArgumentException)
			{
				obj2 = null;
				try
				{
					if (item["EventDate"] != null)
					{
						obj2 = (DateTime)item["EventDate"];
					}
				}
				catch (ArgumentException)
				{
				}
				if (obj2 == null)
				{
					if (string.IsNullOrEmpty(array[0]))
					{
						obj2 = ((sPCalendarDataSource.List.BaseTemplate != SPListTemplateType.DocumentLibrary && sPCalendarDataSource.List.BaseTemplate != SPListTemplateType.PictureLibrary) ? item["Created"] : item["Created_x0020_Date"]);
					}
					else
					{
						obj2 = item[array[0]];
						if (obj2 is string)
						{
							try
							{
								string text12 = (string)obj2;
								int num4 = SPUtility.StsBinaryCompareIndexOf(text12, ";#");
								if (-1 < num4)
								{
									text12 = text12.Substring(num4 + 2);
								}
								obj2 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text12);
								obj2 = (DateTime)obj2;
							}
							catch (ArgumentOutOfRangeException)
							{
								obj2 = null;
							}
							catch (ArgumentException)
							{
								obj2 = null;
							}
						}
					}
				}
			}
			try
			{
				if (item[fields[SPBuiltInFieldId.EndDate].InternalName] != null)
				{
					obj3 = (DateTime)item[fields[SPBuiltInFieldId.EndDate].InternalName];
				}
			}
			catch (ArgumentException)
			{
				obj3 = null;
				try
				{
					if (item["EndDate"] != null)
					{
						obj3 = (DateTime)item["EndDate"];
					}
				}
				catch (ArgumentException)
				{
				}
				if (obj3 == null)
				{
					if (array[1] == null)
					{
						obj3 = item["Created"];
					}
					else
					{
						obj3 = item[array[1]];
						if (obj3 is string)
						{
							try
							{
								string text13 = (string)obj3;
								int num5 = SPUtility.StsBinaryCompareIndexOf(text13, ";#");
								if (-1 < num5)
								{
									text13 = text13.Substring(num5 + 2);
								}
								obj3 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text13);
								obj3 = (DateTime)obj3;
							}
							catch (ArgumentOutOfRangeException)
							{
								obj3 = null;
							}
							catch (ArgumentException)
							{
								obj3 = null;
							}
						}
					}
				}
			}
			if (obj2 != null)
			{
				SPCalendarItem value = new SPCalendarItem(1, (DateTime)obj2, (obj3 == null) ? ((DateTime)obj2) : ((DateTime)obj3), obj3 != null, flag3, text7, (flag && !string.IsNullOrEmpty(item.RecurrenceID)) ? item.RecurrenceID : item.ID.ToString(), desc, location, flag, flag2, text8, text, direction);
				m_entries.Add(value);
			}
		}
	}

	internal static string[] RetrieveDateFieldNames(string strQuery)
	{
		string[] array = new string[2];
		int num = 0;
		int num2 = 0;
		try
		{
			for (int i = 0; i < 2; i++)
			{
				num = strQuery.IndexOf("<FieldRef", num2, StringComparison.Ordinal);
				num = strQuery.IndexOf('"', num);
				num2 = strQuery.IndexOf('"', num + 1);
				array[i] = strQuery.Substring(num + 1, num2 - num - 1);
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			array[0] = null;
			array[1] = null;
		}
		return array;
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments args)
	{
		EnsureEntries();
		return m_entries;
	}

	public IEnumerable Select(DataSourceSelectArguments args)
	{
		return ExecuteSelect(args);
	}
}
