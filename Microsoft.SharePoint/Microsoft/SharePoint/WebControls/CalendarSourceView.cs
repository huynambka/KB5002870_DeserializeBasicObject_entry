using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023BB RID: 9147
	internal class CalendarSourceView : DataSourceView
	{
		// Token: 0x06016752 RID: 91986 RVA: 0x008960DB File Offset: 0x008942DB
		public CalendarSourceView(IDataSource ds, string viewName)
			: base(ds, viewName)
		{
			this.m_dataSource = ds;
			this.m_bNewView = this.m_viewGuid == null || this.m_viewGuid != viewName;
			this.m_viewGuid = viewName;
		}

		// Token: 0x06016753 RID: 91987 RVA: 0x00896117 File Offset: 0x00894317
		private void EnsureEntries()
		{
			if (this.m_entries != null)
			{
				return;
			}
			if (this.m_entries == null)
			{
				this.m_entries = new SPCalendarItemCollection();
			}
			else
			{
				this.m_entries.Clear();
			}
			this.initCollection();
		}

		// Token: 0x06016754 RID: 91988 RVA: 0x00896148 File Offset: 0x00894348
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
			SPQuery spquery = new SPQuery();
			spquery.Query = customview.Query;
			spquery.ViewFields = customview.ViewFields.SchemaXml;
			if (customview.RecurrenceRowset)
			{
				spquery.ViewAttributes = " Type=\"CALENDAR\" RecurrenceRowset=\"TRUE\" ";
				spquery.MeetingInstanceId = -2;
				spquery.ExpandRecurrence = true;
			}
			else
			{
				spquery.ViewAttributes = " Type=\"CALENDAR\" RecurrenceRowset=\"FALSE\" ";
				spquery.ExpandRecurrence = false;
			}
			return list.GetItems(spquery);
		}

		// Token: 0x06016755 RID: 91989 RVA: 0x008961E0 File Offset: 0x008943E0
		private void initCollection()
		{
			SPCalendarDataSource spcalendarDataSource = null;
			if (this.m_dataSource == null)
			{
				return;
			}
			if (this.m_dataSource is SPCalendarDataSource)
			{
				spcalendarDataSource = this.m_dataSource as SPCalendarDataSource;
			}
			if (spcalendarDataSource == null || spcalendarDataSource.List == null)
			{
				return;
			}
			try
			{
				if (!string.IsNullOrEmpty(this.m_viewGuid))
				{
					this.m_spView = spcalendarDataSource.List.GetView(new Guid(this.m_viewGuid));
				}
				else
				{
					this.m_spView = spcalendarDataSource.View;
				}
			}
			catch (ArgumentException)
			{
			}
			if (this.m_spView == null)
			{
				return;
			}
			string selectedDate = spcalendarDataSource.SelectedDate;
			string viewType = spcalendarDataSource.ViewType;
			SPWeb parentWeb = spcalendarDataSource.List.ParentWeb;
			SPContext context = SPContext.GetContext(parentWeb);
			TimeSpan timeSpanFromTimeZone = SPUtility.GetTimeSpanFromTimeZone(context.RegionalSettings.TimeZone);
			DateOptions dateOptions = new DateOptions(context.RegionalSettings.LocaleId.ToString(), (SPCalendarType)context.RegionalSettings.CalendarType, SPUtility.BitsToString(context.RegionalSettings.WorkDays, 7), context.RegionalSettings.FirstDayOfWeek.ToString(), context.RegionalSettings.AdjustHijriDays.ToString(), timeSpanFromTimeZone.ToString(), selectedDate);
			if (!string.IsNullOrEmpty(selectedDate))
			{
				SimpleDate selectedDate2 = dateOptions.SelectedDate;
				if (1 != context.RegionalSettings.CalendarType)
				{
					int num = SPIntlCal.LocalToJulianDay(dateOptions.CalendarType, ref selectedDate2, dateOptions.HijriAdjustment);
					if (viewType == "week")
					{
						int num2 = (num + 1) % 7;
						if (num2 != dateOptions.FirstDayOfWeek)
						{
							num -= (num2 - dateOptions.FirstDayOfWeek + 7) % 7;
						}
					}
					SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref selectedDate2);
				}
				DateTime dateTime = new DateTime(selectedDate2.Year, selectedDate2.Month, selectedDate2.Day, 0, 0, 0, new GregorianCalendar());
				parentWeb.Request.SetVar(spcalendarDataSource.Url, "CalendarDate", string.Format("{0}-{1}-{2}", dateTime.Year, dateTime.Month, dateTime.Day));
			}
			this.m_spView.RowLimit = 2147483647U;
			SPQuery spquery = new SPQuery(this.m_spView);
			string[] array = CalendarSourceView.RetrieveDateFieldNames(spquery.Query);
			SPViewFieldCollection viewFields = this.m_spView.ViewFields;
			spquery.ExpandRecurrence = true;
			SPListItemCollection splistItemCollection = null;
			try
			{
				splistItemCollection = spcalendarDataSource.List.GetItems(spquery, this.m_spView.InternalName);
				if (splistItemCollection.Count < 1)
				{
					return;
				}
			}
			catch (SPException ex)
			{
				int errorCode = ex.ErrorCode;
				if (errorCode == -2147024860)
				{
					return;
				}
				splistItemCollection = this.GetItems(spcalendarDataSource.List, this.m_spView);
			}
			catch
			{
				splistItemCollection = this.GetItems(spcalendarDataSource.List, this.m_spView);
			}
			if (splistItemCollection != null && splistItemCollection.Count >= 1)
			{
				string text = null;
				text = spcalendarDataSource.List.Forms[0].ServerRelativeUrl;
				string text2 = spcalendarDataSource.List.Direction;
				text2 = ((text2 == "none") ? null : text2);
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				SPFieldCollection fields = spcalendarDataSource.List.Fields;
				string text3 = "Title";
				string text4 = "Title";
				string text5 = "Location";
				string text6 = "Title";
				string text7 = "Location";
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<ViewData>" + this.m_spView.ViewData + "</ViewData>"));
				while (xmlTextReader.Read())
				{
					if (string.Compare(xmlTextReader.LocalName, "FieldRef", true, CultureInfo.InvariantCulture) == 0)
					{
						string attribute = xmlTextReader.GetAttribute("Type");
						if (!string.IsNullOrEmpty(attribute))
						{
							if (string.Compare(attribute, "CalendarMonthTitle", true, CultureInfo.InvariantCulture) == 0)
							{
								text3 = xmlTextReader.GetAttribute("Name");
							}
							if (string.Compare(attribute, "CalendarWeekTitle", true, CultureInfo.InvariantCulture) == 0)
							{
								text4 = xmlTextReader.GetAttribute("Name");
							}
							if (string.Compare(attribute, "CalendarWeekLocation", true, CultureInfo.InvariantCulture) == 0)
							{
								text5 = xmlTextReader.GetAttribute("Name");
							}
							if (string.Compare(attribute, "CalendarDayTitle", true, CultureInfo.InvariantCulture) == 0)
							{
								text6 = xmlTextReader.GetAttribute("Name");
							}
							if (string.Compare(attribute, "CalendarDayLocation", true, CultureInfo.InvariantCulture) == 0)
							{
								text7 = xmlTextReader.GetAttribute("Name");
							}
						}
					}
				}
				foreach (object obj in splistItemCollection)
				{
					SPListItem splistItem = (SPListItem)obj;
					string text8 = SPResource.GetString("NoTitle", new object[0]);
					string text9 = string.Empty;
					string text10 = string.Empty;
					string text11 = string.Empty;
					object obj2 = null;
					object obj3 = null;
					flag = false;
					flag2 = false;
					flag3 = false;
					string text12 = null;
					try
					{
						text12 = "Title";
						if (viewType == "month" && !string.IsNullOrEmpty(text3))
						{
							text12 = text3;
						}
						else if (viewType == "week" && !string.IsNullOrEmpty(text4))
						{
							text12 = text4;
						}
						else if (viewType == "day" && !string.IsNullOrEmpty(text6))
						{
							text12 = text6;
						}
						else
						{
							try
							{
								if (!string.IsNullOrEmpty(fields[SPBuiltInFieldId.Title].InternalName))
								{
									text12 = fields[SPBuiltInFieldId.Title].InternalName;
								}
							}
							catch (ArgumentException)
							{
							}
						}
						object obj4 = splistItem[text12];
						if (obj4 != null)
						{
							SPField spfield = fields.GetField(text12, false);
							if (spfield == null)
							{
								text8 = obj4.ToString();
							}
							else
							{
								text8 = spfield.GetFieldValueAsText(obj4);
							}
						}
					}
					catch (ArgumentException)
					{
						object obj5 = splistItem[viewFields[viewFields.Count - 1]];
						if (obj5 != null)
						{
							text8 = obj5.ToString();
						}
						if (spcalendarDataSource.List.BaseTemplate == SPListTemplateType.Links)
						{
							string text13 = text8;
							int num3 = text13.IndexOf(", ");
							string text14;
							if (num3 > 0)
							{
								text14 = text13.Substring(0, num3);
							}
							else
							{
								text14 = text13;
							}
							text8 = text14.Replace(",,", ",");
						}
					}
					try
					{
						if (splistItem[fields[SPBuiltInFieldId.Comments].InternalName] != null)
						{
							text9 = (string)splistItem[fields[SPBuiltInFieldId.Comments].InternalName];
						}
					}
					catch (ArgumentException)
					{
					}
					try
					{
						text12 = "Location";
						if (viewType == "week" && !string.IsNullOrEmpty(text5))
						{
							text12 = text5;
						}
						else if (viewType == "day" && !string.IsNullOrEmpty(text7))
						{
							text12 = text7;
						}
						else
						{
							try
							{
								if (!string.IsNullOrEmpty(fields[SPBuiltInFieldId.Location].InternalName))
								{
									text12 = fields[SPBuiltInFieldId.Location].InternalName;
								}
							}
							catch (ArgumentException)
							{
							}
						}
						object obj4 = splistItem[text12];
						if (obj4 != null)
						{
							SPField spfield = fields.GetField(text12, false);
							if (spfield == null)
							{
								text10 = obj4.ToString();
							}
							else
							{
								text10 = spfield.GetFieldValueAsText(obj4);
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
							if (splistItem[fields[SPBuiltInFieldId.fRecurrence].InternalName] != null)
							{
								flag = (bool)splistItem[fields[SPBuiltInFieldId.fRecurrence].InternalName];
							}
						}
						catch (ArgumentException)
						{
							if (splistItem["fRecurrence"] != null)
							{
								flag = (bool)splistItem["fRecurrence"];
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
							if (splistItem[fields[SPBuiltInFieldId.fAllDayEvent].InternalName] != null)
							{
								flag3 = (bool)splistItem[fields[SPBuiltInFieldId.fAllDayEvent].InternalName];
							}
						}
						catch (ArgumentException)
						{
							if (splistItem["fAllDayEvent"] != null)
							{
								flag3 = (bool)splistItem["fAllDayEvent"];
							}
						}
					}
					catch (ArgumentException)
					{
					}
					try
					{
						SPRecurrenceEventType sprecurrenceEventType = SPRecurrenceEventType.Event_None;
						try
						{
							if (splistItem[fields[SPBuiltInFieldId.EventType].InternalName] != null)
							{
								sprecurrenceEventType = (SPRecurrenceEventType)splistItem[fields[SPBuiltInFieldId.EventType].InternalName];
							}
						}
						catch (ArgumentException)
						{
							if (splistItem["EventType"] != null)
							{
								sprecurrenceEventType = (SPRecurrenceEventType)splistItem["EventType"];
							}
						}
						flag2 = sprecurrenceEventType == SPRecurrenceEventType.Event_STSExcp_Modify;
					}
					catch (ArgumentException)
					{
					}
					try
					{
						try
						{
							if (splistItem[fields[SPBuiltInFieldId.WorkspaceLink].InternalName] != null)
							{
								text11 = (((bool)splistItem[fields[SPBuiltInFieldId.WorkspaceLink].InternalName]) ? null : ((string)splistItem[fields[SPBuiltInFieldId.Workspace].InternalName]));
							}
						}
						catch (ArgumentException)
						{
							if (splistItem["WorkspaceLink"] != null)
							{
								text11 = (((bool)splistItem["WorkspaceLink"]) ? null : ((string)splistItem["Workspace"]));
							}
						}
						if (!string.IsNullOrEmpty(text11))
						{
							text11 = text11.Substring(0, text11.IndexOf(','));
						}
					}
					catch
					{
					}
					try
					{
						if (splistItem[fields[SPBuiltInFieldId.StartDate].InternalName] != null)
						{
							obj2 = (DateTime)splistItem[fields[SPBuiltInFieldId.StartDate].InternalName];
						}
					}
					catch (ArgumentException)
					{
						obj2 = null;
						try
						{
							if (splistItem["EventDate"] != null)
							{
								obj2 = (DateTime)splistItem["EventDate"];
							}
						}
						catch (ArgumentException)
						{
						}
						if (obj2 == null)
						{
							if (string.IsNullOrEmpty(array[0]))
							{
								if (spcalendarDataSource.List.BaseTemplate == SPListTemplateType.DocumentLibrary || spcalendarDataSource.List.BaseTemplate == SPListTemplateType.PictureLibrary)
								{
									obj2 = splistItem["Created_x0020_Date"];
								}
								else
								{
									obj2 = splistItem["Created"];
								}
							}
							else
							{
								obj2 = splistItem[array[0]];
								if (obj2 is string)
								{
									try
									{
										string text15 = (string)obj2;
										int num4 = SPUtility.StsBinaryCompareIndexOf(text15, ";#");
										if (-1 < num4)
										{
											text15 = text15.Substring(num4 + 2);
										}
										obj2 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text15);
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
						if (splistItem[fields[SPBuiltInFieldId.EndDate].InternalName] != null)
						{
							obj3 = (DateTime)splistItem[fields[SPBuiltInFieldId.EndDate].InternalName];
						}
					}
					catch (ArgumentException)
					{
						obj3 = null;
						try
						{
							if (splistItem["EndDate"] != null)
							{
								obj3 = (DateTime)splistItem["EndDate"];
							}
						}
						catch (ArgumentException)
						{
						}
						if (obj3 == null)
						{
							if (array[1] == null)
							{
								obj3 = splistItem["Created"];
							}
							else
							{
								obj3 = splistItem[array[1]];
								if (obj3 is string)
								{
									try
									{
										string text16 = (string)obj3;
										int num5 = SPUtility.StsBinaryCompareIndexOf(text16, ";#");
										if (-1 < num5)
										{
											text16 = text16.Substring(num5 + 2);
										}
										obj3 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text16);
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
						SPCalendarItem spcalendarItem = new SPCalendarItem(1, (DateTime)obj2, (obj3 == null) ? ((DateTime)obj2) : ((DateTime)obj3), obj3 != null, flag3, text8, (flag && !string.IsNullOrEmpty(splistItem.RecurrenceID)) ? splistItem.RecurrenceID : splistItem.ID.ToString(), text9, text10, flag, flag2, text11, text, text2);
						this.m_entries.Add(spcalendarItem);
					}
				}
				return;
			}
		}

		// Token: 0x06016756 RID: 91990 RVA: 0x00896FC0 File Offset: 0x008951C0
		internal static string[] RetrieveDateFieldNames(string strQuery)
		{
			string[] array = new string[2];
			int num = 0;
			try
			{
				for (int i = 0; i < 2; i++)
				{
					int num2 = strQuery.IndexOf("<FieldRef", num, StringComparison.Ordinal);
					num2 = strQuery.IndexOf('"', num2);
					num = strQuery.IndexOf('"', num2 + 1);
					array[i] = strQuery.Substring(num2 + 1, num - num2 - 1);
				}
			}
			catch (ArgumentOutOfRangeException)
			{
				array[0] = null;
				array[1] = null;
			}
			return array;
		}

		// Token: 0x06016757 RID: 91991 RVA: 0x00897038 File Offset: 0x00895238
		protected override IEnumerable ExecuteSelect(DataSourceSelectArguments args)
		{
			this.EnsureEntries();
			return this.m_entries;
		}

		// Token: 0x06016758 RID: 91992 RVA: 0x00897046 File Offset: 0x00895246
		public IEnumerable Select(DataSourceSelectArguments args)
		{
			return this.ExecuteSelect(args);
		}

		// Token: 0x0400E5BA RID: 58810
		private SPCalendarItemCollection m_entries;

		// Token: 0x0400E5BB RID: 58811
		private IDataSource m_dataSource;

		// Token: 0x0400E5BC RID: 58812
		private string m_viewGuid;

		// Token: 0x0400E5BD RID: 58813
		private bool m_bNewView = true;

		// Token: 0x0400E5BE RID: 58814
		private SPView m_spView;
	}
}
