using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using Microsoft.Exchange.Data.ContentTypes.iCalendar;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x020012B4 RID: 4788
	internal class SPCalendarEmailHandler : SPEmailHandler
	{
		// Token: 0x0600BD81 RID: 48513 RVA: 0x004CC14D File Offset: 0x004CA34D
		public SPCalendarEmailHandler(SPList list)
		{
			this.m_List = list;
		}

		// Token: 0x0600BD82 RID: 48514 RVA: 0x004CC15C File Offset: 0x004CA35C
		private void ParseVCalendarProperties(CalendarPropertyReader pr, out bool isCancellation)
		{
			isCancellation = false;
			while (pr.ReadNextProperty())
			{
				PropertyId propertyId = pr.PropertyId;
				if (propertyId == PropertyId.Method)
				{
					isCancellation = pr.ReadValueAsString().Equals("CANCEL", StringComparison.OrdinalIgnoreCase);
				}
			}
		}

		// Token: 0x0600BD83 RID: 48515 RVA: 0x004CC198 File Offset: 0x004CA398
		private void ParseVTimeZoneProperties(CalendarReader cr, out ushort sptzid)
		{
			SPSystemTime spsystemTime = new SPSystemTime(0, 0, 0, 0, 0, 0, 0, 0);
			SPSystemTime spsystemTime2 = new SPSystemTime(0, 0, 0, 0, 0, 0, 0, 0);
			int num = 0;
			int num2 = 0;
			cr.ReadFirstChildComponent();
			do
			{
				ComponentId componentId = cr.ComponentId;
				if (componentId != ComponentId.Standard)
				{
					if (componentId == ComponentId.Daylight)
					{
						this.ParseTimeZoneComponent(cr.PropertyReader, out spsystemTime, out num2);
					}
				}
				else
				{
					this.ParseTimeZoneComponent(cr.PropertyReader, out spsystemTime2, out num);
				}
			}
			while (cr.ReadNextSiblingComponent());
			sptzid = this.m_List.ParentWeb.RegionalSettings.GetTimeZoneID(new SPTimeZoneInformation(num, spsystemTime2, 0, spsystemTime, num2 - num));
		}

		// Token: 0x0600BD84 RID: 48516 RVA: 0x004CC244 File Offset: 0x004CA444
		private void ParseTimeZoneComponent(CalendarPropertyReader pr, out SPSystemTime beginDate, out int bias)
		{
			bias = 0;
			ushort num = 0;
			ushort num2 = 0;
			ushort num3 = 0;
			ushort num4 = 0;
			ushort num5 = 0;
			ushort num6 = 0;
			while (pr.ReadNextProperty())
			{
				PropertyId propertyId = pr.PropertyId;
				if (propertyId != PropertyId.DateTimeStart)
				{
					if (propertyId != PropertyId.TimeZoneOffsetTo)
					{
						if (propertyId == PropertyId.RecurrenceRule)
						{
							Recurrence recurrence = pr.ReadValueAsRecurrence();
							num = Convert.ToUInt16(recurrence.ByMonth[0]);
							num2 = SPCalendarEmailHandler.WeekdayNumber(recurrence.ByDayList[0].Day);
							int num7 = (int)Convert.ToInt16(recurrence.ByDayList[0].OccurrenceNumber);
							num3 = (ushort)((num7 == -1) ? 5 : num7);
						}
					}
					else
					{
						bias = -1 * Convert.ToInt32(pr.ReadValueAsTimeSpan().TotalMinutes);
					}
				}
				else
				{
					DateTime dateTime = pr.ReadValueAsDateTime();
					num4 = Convert.ToUInt16(dateTime.Hour);
					num5 = Convert.ToUInt16(dateTime.Minute);
					num6 = Convert.ToUInt16(dateTime.Second);
				}
			}
			beginDate = new SPSystemTime(0, num, num2, num3, num4, num5, num6, 0);
		}

		// Token: 0x0600BD85 RID: 48517 RVA: 0x004CC350 File Offset: 0x004CA550
		private void ParseVEventProperties(CalendarPropertyReader pr, out SPCalendarEmailHandler.FieldValues fields, out StringCollection fieldsToAdjustUtc, out bool isException, out bool isRecurring, out int sequence, out DateTime datestamp, out bool isAllDayEvent)
		{
			fields = new SPCalendarEmailHandler.FieldValues();
			fieldsToAdjustUtc = new StringCollection();
			isException = false;
			isRecurring = false;
			sequence = 0;
			datestamp = DateTime.MaxValue;
			isAllDayEvent = false;
			while (pr.ReadNextProperty())
			{
				string name;
				switch (name = pr.Name)
				{
				case "RRULE":
				{
					string text = SPCalendarEmailHandler.CalendarRecurrenceToSharePointXml(pr.ReadValueAsRecurrence());
					fields["RecurrenceData"] = text;
					fields["fRecurrence"] = -1;
					fields["UID"] = Guid.NewGuid();
					fields["EventType"] = 1;
					isRecurring = true;
					break;
				}
				case "SUMMARY":
					fields["Title"] = pr.ReadValueAsString();
					break;
				case "DTSTART":
				{
					bool flag;
					fields["EventDate"] = this.ReadDateTimeAndCheckTimeZone(pr, out flag, ref isAllDayEvent);
					if (flag)
					{
						fieldsToAdjustUtc.Add("EventDate");
					}
					break;
				}
				case "DTEND":
				{
					bool flag2;
					fields["EndDate"] = this.ReadDateTimeAndCheckTimeZone(pr, out flag2, ref isAllDayEvent);
					if (flag2)
					{
						fieldsToAdjustUtc.Add("EndDate");
					}
					break;
				}
				case "X-MICROSOFT-CDO-ALLDAYEVENT":
				{
					string text2 = pr.ReadValueAsString();
					if (text2.ToUpperInvariant() == "TRUE")
					{
						fields["fAllDayEvent"] = true;
						fields["TimeZone"] = 0;
						isAllDayEvent = true;
					}
					break;
				}
				case "RECURRENCE-ID":
				{
					bool flag3 = false;
					bool flag4;
					fields["RecurrenceID"] = this.ReadDateTimeAndCheckTimeZone(pr, out flag4, ref flag3);
					if (flag4)
					{
						fieldsToAdjustUtc.Add("RecurrenceID");
					}
					isException = true;
					break;
				}
				case "DESCRIPTION":
					fields["Description"] = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(pr.ReadValueAsString(), false);
					break;
				case "LOCATION":
					fields["Location"] = pr.ReadValueAsString();
					break;
				case "UID":
					fields[SPBuiltInFieldId.EmailCalendarUid] = pr.ReadValueAsString();
					break;
				case "SEQUENCE":
					sequence = pr.ReadValueAsInt32();
					break;
				case "DTSTAMP":
				{
					bool flag5 = false;
					bool flag6;
					datestamp = SPCalendarEmailHandler.CalendarDateTimeToDateTime(this.ReadDateTimeAndCheckTimeZone(pr, out flag6, ref flag5));
					break;
				}
				}
			}
		}

		// Token: 0x0600BD86 RID: 48518 RVA: 0x004CC668 File Offset: 0x004CA868
		public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			SPUser spuser = SPEmailHandler.EnsureUserAndCheckPermissions(this.m_List, null, this.m_List.ParentWeb, message.Sender, SPBasePermissions.AddListItems, out spbasePermissions);
			bool flag = false;
			ushort num = 0;
			List<SPCalendarEmailHandler.VEventData> list = new List<SPCalendarEmailHandler.VEventData>();
			CalendarReader calendarReader = new CalendarReader(message.GetBodyWithContentType("text/calendar"), "utf-8", CalendarComplianceMode.Loose);
			try
			{
				while (calendarReader.ReadNextComponent())
				{
					ComponentId componentId = calendarReader.ComponentId;
					switch (componentId)
					{
					case ComponentId.VCalendar:
						this.ParseVCalendarProperties(calendarReader.PropertyReader, out flag);
						break;
					case ComponentId.Unknown | ComponentId.VCalendar:
						break;
					case ComponentId.VEvent:
					{
						SPCalendarEmailHandler.FieldValues fieldValues = null;
						StringCollection stringCollection = null;
						bool flag2 = false;
						bool flag3 = false;
						bool flag4 = false;
						int num2 = 0;
						DateTime maxValue = DateTime.MaxValue;
						this.ParseVEventProperties(calendarReader.PropertyReader, out fieldValues, out stringCollection, out flag3, out flag2, out num2, out maxValue, out flag4);
						list.Add(new SPCalendarEmailHandler.VEventData
						{
							fields = fieldValues,
							fieldsToAdjustUtc = stringCollection,
							isRecurring = flag2,
							isException = flag3,
							isAllDayEvent = flag4,
							sequence = num2,
							datestamp = maxValue
						});
						break;
					}
					default:
						if (componentId == ComponentId.VTimeZone)
						{
							this.ParseVTimeZoneProperties(calendarReader, out num);
						}
						break;
					}
				}
			}
			catch (InvalidCalendarDataException)
			{
			}
			for (int i = 0; i < list.Count; i++)
			{
				this.ProcessVEvent(list[i], flag, num, message, spuser, spbasePermissions);
			}
			return SPEmailHandlerResult.DeleteMessageNow;
		}

		// Token: 0x0600BD87 RID: 48519 RVA: 0x004CC7E0 File Offset: 0x004CA9E0
		public override void EnsureFields()
		{
			SPFieldCollection fields = this.m_List.Fields;
			foreach (Guid guid in SPEmailHandler.EmailFields)
			{
				SPEmailHandler.EnsureField(fields, guid);
			}
			foreach (Guid guid2 in SPCalendarEmailHandler.EmailCalendarFields)
			{
				SPEmailHandler.EnsureField(fields, guid2);
			}
		}

		// Token: 0x0600BD88 RID: 48520 RVA: 0x004CC856 File Offset: 0x004CAA56
		public override void FinishBatch()
		{
		}

		// Token: 0x0600BD89 RID: 48521 RVA: 0x004CC858 File Offset: 0x004CAA58
		public override void LogSuccess()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLECALENDAR);
		}

		// Token: 0x0600BD8A RID: 48522 RVA: 0x004CC864 File Offset: 0x004CAA64
		public override void LogFailure()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNCALENDAR);
		}

		// Token: 0x0600BD8B RID: 48523 RVA: 0x004CC870 File Offset: 0x004CAA70
		private DateTime ReadDateTimeAndCheckTimeZone(CalendarPropertyReader pr, out bool hasTimeZone, ref bool isAllDayEvent)
		{
			bool flag = false;
			hasTimeZone = false;
			CalendarParameterReader parameterReader = pr.ParameterReader;
			while (parameterReader.ReadNextParameter())
			{
				if (parameterReader.Name == "VALUE" && parameterReader.ReadValue() == "DATE")
				{
					flag = true;
				}
				if (parameterReader.Name == "TZID")
				{
					hasTimeZone = true;
				}
			}
			if (flag && !hasTimeZone)
			{
				isAllDayEvent = true;
			}
			if (flag)
			{
				return pr.ReadValueAsDateTime(CalendarValueType.Date);
			}
			return pr.ReadValueAsDateTime(CalendarValueType.DateTime);
		}

		// Token: 0x0600BD8C RID: 48524 RVA: 0x004CC8F3 File Offset: 0x004CAAF3
		private void SetSequenceFields(SPListItem item, int sequence, DateTime datestamp)
		{
			if (sequence > 0)
			{
				item[SPBuiltInFieldId.EmailCalendarSequence] = sequence;
			}
			if (datestamp < DateTime.MaxValue)
			{
				item[SPBuiltInFieldId.EmailCalendarDateStamp] = datestamp;
			}
		}

		// Token: 0x0600BD8D RID: 48525 RVA: 0x004CC928 File Offset: 0x004CAB28
		private SPListItem FindItemToUpdate(SPCalendarEmailHandler.FieldValues fields, SPListItemCollection existingItems, out bool isUpdate)
		{
			foreach (object obj in existingItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (this.ridsMatch(splistItem, fields))
				{
					isUpdate = true;
					return splistItem;
				}
			}
			isUpdate = false;
			SPQuery trivialQuery = SPQuery.TrivialQuery;
			trivialQuery.DatesInUtc = true;
			return this.m_List.GetItems(trivialQuery).Add();
		}

		// Token: 0x0600BD8E RID: 48526 RVA: 0x004CC9AC File Offset: 0x004CABAC
		private bool ridsMatch(SPListItem item, SPCalendarEmailHandler.FieldValues fields)
		{
			if (!fields.ContainsKey("RecurrenceID"))
			{
				return item["RecurrenceID"] == null;
			}
			return item["RecurrenceID"] != null && (DateTime)item["RecurrenceID"] == (DateTime)fields["RecurrenceID"];
		}

		// Token: 0x0600BD8F RID: 48527 RVA: 0x004CCA0C File Offset: 0x004CAC0C
		private SPListItemCollection GetExistingItems(string uid)
		{
			SPField spfield = this.m_List.Fields[SPBuiltInFieldId.EmailCalendarUid];
			string internalName = spfield.InternalName;
			string text = string.Concat(new string[]
			{
				"<Where><Eq><FieldRef Name=\"",
				internalName,
				"\"/><Value Type=\"Text\">",
				SPEncode.HtmlEncode(uid),
				"</Value></Eq></Where>"
			});
			SPQuery spquery = new SPQuery();
			spquery.Query = text;
			spquery.DatesInUtc = true;
			return this.m_List.GetItems(spquery);
		}

		// Token: 0x0600BD90 RID: 48528 RVA: 0x004CCA90 File Offset: 0x004CAC90
		private void SetExceptionFields(SPCalendarEmailHandler.FieldValues fields, bool isUpdate, bool isCancellation, bool isAllDayEvent, SPListItem master, SPListItem exception)
		{
			if (isUpdate)
			{
				fields.Remove("RecurrenceData");
			}
			else
			{
				fields["RecurrenceData"] = master["RecurrenceData"];
				fields["UID"] = master["UID"];
				fields["MasterSeriesItemID"] = master.ID;
				fields["fRecurrence"] = -1;
				fields["TimeZone"] = (isAllDayEvent ? 0 : master["TimeZone"]);
			}
			fields["EventType"] = (isCancellation ? 3 : 4);
			this.SetMeetingFields(fields, exception);
			exception.SetExtraInfo("NewForms", "1", "NewForms#");
			string text;
			SPRecurrenceEventType sprecurrenceEventType;
			if (isUpdate)
			{
				text = "Modify:fRecurrence";
				sprecurrenceEventType = SPRecurrenceEventType.Event_STSExcp_Modify;
			}
			else if (isCancellation)
			{
				text = "DeletedException:fRecurrence";
				sprecurrenceEventType = SPRecurrenceEventType.Event_STS_Occurrence;
			}
			else
			{
				text = "NewModify:fRecurrence";
				sprecurrenceEventType = SPRecurrenceEventType.Event_STS_Occurrence;
			}
			exception.SetExtraInfo(text, "TRUE", "RecurrencePattern#");
			string text2 = "Type:fRecurrence";
			int num = (int)sprecurrenceEventType;
			exception.SetExtraInfo(text2, num.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
		}

		// Token: 0x0600BD91 RID: 48529 RVA: 0x004CCBB0 File Offset: 0x004CADB0
		private void SetMeetingFields(SPCalendarEmailHandler.FieldValues fields, SPListItem item)
		{
			foreach (KeyValuePair<object, object> keyValuePair in fields)
			{
				if (keyValuePair.Key is Guid)
				{
					item[(Guid)keyValuePair.Key] = keyValuePair.Value;
				}
				else
				{
					item[(string)keyValuePair.Key] = keyValuePair.Value;
				}
			}
		}

		// Token: 0x0600BD92 RID: 48530 RVA: 0x004CCC3C File Offset: 0x004CAE3C
		private void SetMasterFields(SPListItem item, bool isMasterUpdate)
		{
			item.SetExtraInfo("NewForms", "1", "NewForms#");
			item.SetExtraInfo("Type:fRecurrence", 1.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
			item.SetExtraInfo("EndDateRangeType:fRecurrence", 0.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
			if (isMasterUpdate && item["RecurrenceData"] != null)
			{
				this.SetOldMasterFields(item);
			}
		}

		// Token: 0x0600BD93 RID: 48531 RVA: 0x004CCCB4 File Offset: 0x004CAEB4
		private void SetOldMasterFields(SPListItem item)
		{
			item.SetExtraInfo("Old_RecurrenceData:fRecurrence", (string)item["RecurrenceData"], "RecurrencePattern#");
			item.SetExtraInfo("oldStartDate:fRecurrence", SPUtility.CreateISO8601DateTimeFromSystemDateTime((DateTime)item["EventDate"]), "RecurrencePattern#");
		}

		// Token: 0x0600BD94 RID: 48532 RVA: 0x004CCD08 File Offset: 0x004CAF08
		private void ProcessVEvent(SPCalendarEmailHandler.VEventData data, bool isCancellation, ushort tzid, SPEmailMessage message, SPUser user, SPBasePermissions actualPerm)
		{
			SPCalendarEmailHandler.FieldValues fields = data.fields;
			StringCollection fieldsToAdjustUtc = data.fieldsToAdjustUtc;
			bool isRecurring = data.isRecurring;
			bool isException = data.isException;
			bool isAllDayEvent = data.isAllDayEvent;
			int sequence = data.sequence;
			DateTime dateTime = data.datestamp;
			if (isAllDayEvent)
			{
				fields["fAllDayEvent"] = true;
				fields["TimeZone"] = 0;
				fields["EndDate"] = ((DateTime)fields["EndDate"]).AddMinutes(-1.0);
			}
			else
			{
				foreach (string text in fieldsToAdjustUtc)
				{
					fields[text] = SPTimeZone.ConvertToUTC((DateTime)fields[text], tzid);
				}
			}
			if (dateTime == DateTime.MaxValue)
			{
				DateTime? date = message.Date;
				if (date != null)
				{
					dateTime = date.Value;
				}
			}
			else
			{
				dateTime = SPTimeZone.ConvertToUTC(dateTime, tzid);
			}
			SPListItemCollection existingItems = this.GetExistingItems((string)fields[SPBuiltInFieldId.EmailCalendarUid]);
			SPListItem splistItem = null;
			foreach (object obj in existingItems)
			{
				SPListItem splistItem2 = (SPListItem)obj;
				if (splistItem2["RecurrenceID"] == null)
				{
					splistItem = splistItem2;
					if (sequence > 0 && splistItem[SPBuiltInFieldId.EmailCalendarSequence] != null && sequence < (int)splistItem[SPBuiltInFieldId.EmailCalendarSequence])
					{
						return;
					}
					if (sequence == 0 && splistItem[SPBuiltInFieldId.EmailCalendarDateStamp] != null && dateTime < (DateTime)splistItem[SPBuiltInFieldId.EmailCalendarDateStamp])
					{
						return;
					}
					if (isException)
					{
						this.SetSequenceFields(splistItem, sequence, dateTime);
						splistItem.SystemUpdate();
						break;
					}
					break;
				}
			}
			bool flag;
			SPListItem splistItem3 = this.FindItemToUpdate(fields, existingItems, out flag);
			if (flag)
			{
				if (user != null)
				{
					splistItem3["Editor"] = user.ID;
				}
				StringCollection stringCollection = new StringCollection();
				foreach (object obj2 in splistItem3.Attachments)
				{
					string text2 = (string)obj2;
					stringCollection.Add(text2);
				}
				using (StringEnumerator enumerator4 = stringCollection.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						string text3 = enumerator4.Current;
						splistItem3.Attachments.Delete(text3);
					}
					goto IL_02DE;
				}
			}
			SPEmailHandler.SetStandardHeaderFields(message, splistItem3);
			SPEmailHandler.SetUserIdFields(message.Sender, user, splistItem3);
			IL_02DE:
			SPEmailHandler.ProcessAttachmentsAndUpdateItem(message, splistItem3, null, SPBasePermissions.EmptyMask == (actualPerm & SPBasePermissions.AddAndCustomizePages));
			if (isException && splistItem != null)
			{
				this.SetExceptionFields(fields, flag, isCancellation, isAllDayEvent, splistItem, splistItem3);
			}
			else
			{
				if (isCancellation)
				{
					splistItem3["EventCanceled"] = true;
				}
				if (isRecurring)
				{
					this.SetMasterFields(splistItem3, flag);
					fields["EmailHeaders"] = splistItem3[SPBuiltInFieldId.EmailHeaders];
				}
				else if (flag && splistItem3["RecurrenceData"] != null)
				{
					fields["RecurrenceData"] = null;
					fields["fRecurrence"] = null;
					fields["UID"] = null;
					fields["EventType"] = null;
					this.SetOldMasterFields(splistItem3);
				}
				this.SetMeetingFields(fields, splistItem3);
				this.SetSequenceFields(splistItem3, sequence, dateTime);
			}
			splistItem3.Update();
		}

		// Token: 0x0600BD95 RID: 48533 RVA: 0x004CD0FC File Offset: 0x004CB2FC
		private static void AppendMonths(StringBuilder sb, int[] months)
		{
			SPCalendarEmailHandler.AppendNumbers(sb, months, "month");
		}

		// Token: 0x0600BD96 RID: 48534 RVA: 0x004CD10A File Offset: 0x004CB30A
		private static void AppendDays(StringBuilder sb, int[] days)
		{
			SPCalendarEmailHandler.AppendNumbers(sb, days, "day");
		}

		// Token: 0x0600BD97 RID: 48535 RVA: 0x004CD118 File Offset: 0x004CB318
		private static void AppendNumbers(StringBuilder sb, int[] nums, string label)
		{
			foreach (int num in nums)
			{
				sb.Append(label);
				sb.Append("='");
				sb.Append(num.ToString(CultureInfo.InvariantCulture));
				sb.Append("' ");
			}
		}

		// Token: 0x0600BD98 RID: 48536 RVA: 0x004CD16C File Offset: 0x004CB36C
		private static void AppendByDayList(StringBuilder sb, Recurrence.ByDay[] bdl)
		{
			string text = SPCalendarEmailHandler.RecognizeSpecialDayList(bdl);
			if (text != null)
			{
				sb.Append(text);
				sb.Append("='TRUE' ");
				return;
			}
			foreach (Recurrence.ByDay byDay in bdl)
			{
				sb.Append(SPCalendarEmailHandler.WeekdayName(byDay.Day));
				sb.Append("='TRUE' ");
			}
		}

		// Token: 0x0600BD99 RID: 48537 RVA: 0x004CD1D4 File Offset: 0x004CB3D4
		private static string WeekdayName(DayOfWeek dow)
		{
			switch (dow)
			{
			case DayOfWeek.Sunday:
				return "su";
			case DayOfWeek.Monday:
				return "mo";
			case DayOfWeek.Tuesday:
				return "tu";
			case DayOfWeek.Wednesday:
				return "we";
			case DayOfWeek.Thursday:
				return "th";
			case DayOfWeek.Friday:
				return "fr";
			case DayOfWeek.Saturday:
				return "sa";
			default:
				return string.Empty;
			}
		}

		// Token: 0x0600BD9A RID: 48538 RVA: 0x004CD238 File Offset: 0x004CB438
		private static ushort WeekdayNumber(DayOfWeek dow)
		{
			switch (dow)
			{
			case DayOfWeek.Sunday:
				return 0;
			case DayOfWeek.Monday:
				return 1;
			case DayOfWeek.Tuesday:
				return 2;
			case DayOfWeek.Wednesday:
				return 3;
			case DayOfWeek.Thursday:
				return 4;
			case DayOfWeek.Friday:
				return 5;
			case DayOfWeek.Saturday:
				return 6;
			default:
				return 0;
			}
		}

		// Token: 0x0600BD9B RID: 48539 RVA: 0x004CD27C File Offset: 0x004CB47C
		private static string RecognizeSpecialDayList(Recurrence.ByDay[] bdl)
		{
			if (bdl == null)
			{
				return null;
			}
			Dictionary<DayOfWeek, bool> dictionary = new Dictionary<DayOfWeek, bool>();
			foreach (Recurrence.ByDay byDay in bdl)
			{
				dictionary[byDay.Day] = true;
			}
			if (dictionary.Count == 5 && dictionary.ContainsKey(DayOfWeek.Monday) && dictionary.ContainsKey(DayOfWeek.Tuesday) && dictionary.ContainsKey(DayOfWeek.Wednesday) && dictionary.ContainsKey(DayOfWeek.Thursday) && dictionary.ContainsKey(DayOfWeek.Friday))
			{
				return "weekday";
			}
			if (dictionary.Count == 2 && dictionary.ContainsKey(DayOfWeek.Saturday) && dictionary.ContainsKey(DayOfWeek.Sunday))
			{
				return "weekend_day";
			}
			return null;
		}

		// Token: 0x0600BD9C RID: 48540 RVA: 0x004CD320 File Offset: 0x004CB520
		private static void AppendWeekdayOfMonth(StringBuilder sb, int[] weekdays)
		{
			foreach (int num in weekdays)
			{
				sb.Append("weekdayOfMonth='");
				switch (num)
				{
				case -1:
					sb.Append("last");
					break;
				case 1:
					sb.Append("first");
					break;
				case 2:
					sb.Append("second");
					break;
				case 3:
					sb.Append("third");
					break;
				case 4:
					sb.Append("fourth");
					break;
				}
				sb.Append("' ");
			}
		}

		// Token: 0x0600BD9D RID: 48541 RVA: 0x004CD3C7 File Offset: 0x004CB5C7
		private static DateTime CalendarDateTimeToDateTime(object dt)
		{
			if (dt is DateTime)
			{
				return (DateTime)dt;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600BD9E RID: 48542 RVA: 0x004CD3E0 File Offset: 0x004CB5E0
		internal static string CalendarRecurrenceToSharePointXml(Recurrence calrec)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<recurrence><rule><firstDayOfWeek>su</firstDayOfWeek><repeat>");
			bool flag = false;
			switch (calrec.Frequency)
			{
			case Frequency.Daily:
			{
				stringBuilder.Append("<daily ");
				string text = SPCalendarEmailHandler.RecognizeSpecialDayList(calrec.ByDayList);
				if (text != null)
				{
					stringBuilder.Append(text);
					stringBuilder.Append("='TRUE' ");
					flag = true;
				}
				else
				{
					stringBuilder.Append("dayFrequency='");
				}
				break;
			}
			case Frequency.Weekly:
			{
				bool flag2 = SPCalendarEmailHandler.RecognizeSpecialDayList(calrec.ByDayList) != null;
				if (flag2)
				{
					stringBuilder.Append("<daily ");
					SPCalendarEmailHandler.AppendByDayList(stringBuilder, calrec.ByDayList);
					flag = true;
				}
				else
				{
					stringBuilder.Append("<weekly ");
					SPCalendarEmailHandler.AppendByDayList(stringBuilder, calrec.ByDayList);
					stringBuilder.Append("weekFrequency='");
				}
				break;
			}
			case Frequency.Monthly:
				if ((calrec.AvailableProperties & RecurrenceProperties.ByDay) == RecurrenceProperties.None)
				{
					stringBuilder.Append("<monthly ");
					SPCalendarEmailHandler.AppendDays(stringBuilder, calrec.ByMonthDay);
				}
				else
				{
					stringBuilder.Append("<monthlyByDay ");
					SPCalendarEmailHandler.AppendByDayList(stringBuilder, calrec.ByDayList);
					int[] array = calrec.BySetPosition;
					if (array == null)
					{
						array = new int[] { calrec.ByDayList[0].OccurrenceNumber };
					}
					SPCalendarEmailHandler.AppendWeekdayOfMonth(stringBuilder, array);
				}
				stringBuilder.Append("monthFrequency='");
				break;
			case Frequency.Yearly:
				if ((calrec.AvailableProperties & RecurrenceProperties.ByDay) == RecurrenceProperties.None)
				{
					stringBuilder.Append("<yearly ");
					SPCalendarEmailHandler.AppendMonths(stringBuilder, calrec.ByMonth);
					SPCalendarEmailHandler.AppendDays(stringBuilder, calrec.ByMonthDay);
				}
				else
				{
					stringBuilder.Append("<yearlyByDay ");
					SPCalendarEmailHandler.AppendByDayList(stringBuilder, calrec.ByDayList);
					int[] array2;
					if (calrec.BySetPosition.Length > 0)
					{
						array2 = calrec.BySetPosition;
					}
					else
					{
						array2 = new int[] { calrec.ByDayList[0].OccurrenceNumber };
					}
					SPCalendarEmailHandler.AppendWeekdayOfMonth(stringBuilder, array2);
					SPCalendarEmailHandler.AppendMonths(stringBuilder, calrec.ByMonth);
				}
				stringBuilder.Append("yearFrequency='");
				break;
			}
			if (!flag)
			{
				stringBuilder.Append(calrec.Interval);
				stringBuilder.Append("' ");
			}
			stringBuilder.Append("/></repeat>");
			if ((calrec.AvailableProperties & RecurrenceProperties.Count) != RecurrenceProperties.None)
			{
				stringBuilder.Append("<repeatInstances>");
				stringBuilder.Append(calrec.Count.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("</repeatInstances>");
			}
			else if ((calrec.AvailableProperties & RecurrenceProperties.UntilDate) != RecurrenceProperties.None)
			{
				stringBuilder.Append("<windowEnd>");
				stringBuilder.Append(SPUtility.CreateISO8601DateTimeFromSystemDateTime(calrec.UntilDate));
				stringBuilder.Append("</windowEnd><repeatForever>FALSE</repeatForever>");
			}
			else if ((calrec.AvailableProperties & RecurrenceProperties.UntilDateTime) != RecurrenceProperties.None)
			{
				stringBuilder.Append("<windowEnd>");
				stringBuilder.Append(SPUtility.CreateISO8601DateTimeFromSystemDateTime(calrec.UntilDateTime));
				stringBuilder.Append("</windowEnd><repeatForever>FALSE</repeatForever>");
			}
			else
			{
				stringBuilder.Append("<repeatForever>FALSE</repeatForever>");
			}
			stringBuilder.Append("</rule></recurrence>");
			return stringBuilder.ToString();
		}

		// Token: 0x04006F82 RID: 28546
		private static readonly Guid[] EmailCalendarFields = new Guid[]
		{
			SPBuiltInFieldId.EmailCalendarUid,
			SPBuiltInFieldId.EmailCalendarSequence,
			SPBuiltInFieldId.EmailCalendarDateStamp
		};

		// Token: 0x04006F83 RID: 28547
		private SPList m_List;

		// Token: 0x020012B5 RID: 4789
		private class FieldValues : Dictionary<object, object>
		{
		}

		// Token: 0x020012B6 RID: 4790
		private struct VEventData
		{
			// Token: 0x04006F84 RID: 28548
			public SPCalendarEmailHandler.FieldValues fields;

			// Token: 0x04006F85 RID: 28549
			public StringCollection fieldsToAdjustUtc;

			// Token: 0x04006F86 RID: 28550
			public bool isRecurring;

			// Token: 0x04006F87 RID: 28551
			public bool isException;

			// Token: 0x04006F88 RID: 28552
			public bool isAllDayEvent;

			// Token: 0x04006F89 RID: 28553
			public int sequence;

			// Token: 0x04006F8A RID: 28554
			public DateTime datestamp;
		}
	}
}
