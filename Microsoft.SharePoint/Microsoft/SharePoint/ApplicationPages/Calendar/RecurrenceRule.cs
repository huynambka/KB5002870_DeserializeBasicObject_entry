using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D9F RID: 3487
	internal class RecurrenceRule
	{
		// Token: 0x17002D09 RID: 11529
		// (get) Token: 0x06009638 RID: 38456 RVA: 0x00406D00 File Offset: 0x00404F00
		private XmlNode RepeatNode
		{
			get
			{
				if (this.m_repeatNode == null)
				{
					this.m_repeatNode = this.m_doc.DocumentElement.SelectSingleNode(this.m_repeatNodeXPath);
				}
				return this.m_repeatNode;
			}
		}

		// Token: 0x17002D0A RID: 11530
		// (get) Token: 0x06009639 RID: 38457 RVA: 0x00406D2C File Offset: 0x00404F2C
		private XmlNode RepeatInstancesNode
		{
			get
			{
				if (this.m_repeatInstancesNode == null)
				{
					this.m_repeatInstancesNode = this.m_doc.DocumentElement.SelectSingleNode(this.m_repeatInstancesNodeXPath);
				}
				return this.m_repeatInstancesNode;
			}
		}

		// Token: 0x17002D0B RID: 11531
		// (get) Token: 0x0600963A RID: 38458 RVA: 0x00406D58 File Offset: 0x00404F58
		private XmlNode FirstDayOfWeekNode
		{
			get
			{
				if (this.m_firstDayOfWeekNode == null)
				{
					this.m_firstDayOfWeekNode = this.m_doc.DocumentElement.SelectSingleNode(this.m_firstDayOfWeekNodeXPath);
				}
				return this.m_firstDayOfWeekNode;
			}
		}

		// Token: 0x17002D0C RID: 11532
		// (get) Token: 0x0600963B RID: 38459 RVA: 0x00406D84 File Offset: 0x00404F84
		private XmlNode WindowEndNode
		{
			get
			{
				if (this.m_windowEndNode == null)
				{
					this.m_windowEndNode = this.m_doc.DocumentElement.SelectSingleNode(this.m_windowEndNodeXPath);
				}
				return this.m_windowEndNode;
			}
		}

		// Token: 0x17002D0D RID: 11533
		// (get) Token: 0x0600963C RID: 38460 RVA: 0x00406DB0 File Offset: 0x00404FB0
		public bool HasWindowEnd
		{
			get
			{
				return this.WindowEndNode != null;
			}
		}

		// Token: 0x17002D0E RID: 11534
		// (get) Token: 0x0600963D RID: 38461 RVA: 0x00406DC0 File Offset: 0x00404FC0
		public DateTime WindowEnd
		{
			get
			{
				XmlNode windowEndNode = this.WindowEndNode;
				if (windowEndNode == null)
				{
					throw new ArgumentException();
				}
				return SPUtility.CreateDateTimeFromISO8601DateTimeString(windowEndNode.FirstChild.Value);
			}
		}

		// Token: 0x17002D0F RID: 11535
		// (get) Token: 0x0600963E RID: 38462 RVA: 0x00406DF0 File Offset: 0x00404FF0
		public RecurrenceRule.RecurrenceType Type
		{
			get
			{
				if (this.m_type == RecurrenceRule.RecurrenceType.None)
				{
					string name = this.RepeatNode.FirstChild.Name;
					string text;
					switch (text = name)
					{
					case "daily":
						this.m_type = RecurrenceRule.RecurrenceType.Daily;
						goto IL_00F0;
					case "weekly":
						this.m_type = RecurrenceRule.RecurrenceType.Weekly;
						goto IL_00F0;
					case "monthly":
						this.m_type = RecurrenceRule.RecurrenceType.Monthly;
						goto IL_00F0;
					case "monthlyByDay":
						this.m_type = RecurrenceRule.RecurrenceType.MonthlyByDay;
						goto IL_00F0;
					case "yearly":
						this.m_type = RecurrenceRule.RecurrenceType.Yearly;
						goto IL_00F0;
					case "yearlyByDay":
						this.m_type = RecurrenceRule.RecurrenceType.YearlyByDay;
						goto IL_00F0;
					}
					this.m_type = RecurrenceRule.RecurrenceType.None;
				}
				IL_00F0:
				return this.m_type;
			}
		}

		// Token: 0x17002D10 RID: 11536
		// (get) Token: 0x0600963F RID: 38463 RVA: 0x00406EF4 File Offset: 0x004050F4
		public int Frequency
		{
			get
			{
				if (this.m_frequency == null)
				{
					if (this.IsWeekday && this.Type == RecurrenceRule.RecurrenceType.Daily)
					{
						this.m_frequency = new int?(1);
					}
					else
					{
						string text = string.Empty;
						switch (this.Type)
						{
						case RecurrenceRule.RecurrenceType.Daily:
							text = "dayFrequency";
							goto IL_0089;
						case RecurrenceRule.RecurrenceType.Weekly:
							text = "weekFrequency";
							goto IL_0089;
						case RecurrenceRule.RecurrenceType.Monthly:
						case RecurrenceRule.RecurrenceType.MonthlyByDay:
							text = "monthFrequency";
							goto IL_0089;
						case RecurrenceRule.RecurrenceType.Yearly:
						case RecurrenceRule.RecurrenceType.YearlyByDay:
							text = "yearFrequency";
							goto IL_0089;
						}
						text = string.Empty;
						IL_0089:
						string value = this.RepeatNode.FirstChild.Attributes.GetNamedItem(text).Value;
						this.m_frequency = new int?(Convert.ToInt32(value, CultureInfo.InvariantCulture));
					}
				}
				return this.m_frequency.Value;
			}
		}

		// Token: 0x17002D11 RID: 11537
		// (get) Token: 0x06009640 RID: 38464 RVA: 0x00406FC8 File Offset: 0x004051C8
		public int RepeatInstances
		{
			get
			{
				if (this.m_repeatInstances == null)
				{
					this.m_repeatInstances = new int?(this.m_defaultRepeatInstances);
					if (this.RepeatInstancesNode != null)
					{
						this.m_repeatInstances = new int?(Convert.ToInt32(this.RepeatInstancesNode.InnerText, CultureInfo.InvariantCulture));
					}
				}
				return this.m_repeatInstances.Value;
			}
		}

		// Token: 0x17002D12 RID: 11538
		// (get) Token: 0x06009641 RID: 38465 RVA: 0x00407028 File Offset: 0x00405228
		public bool IsDay
		{
			get
			{
				if (this.m_isDay == null)
				{
					XmlNode namedItem = this.RepeatNode.FirstChild.Attributes.GetNamedItem("day");
					if (namedItem != null && namedItem.Value.ToUpperInvariant() == "TRUE")
					{
						this.m_isDay = new bool?(true);
					}
					else
					{
						this.m_isDay = new bool?(false);
					}
				}
				return this.m_isDay.Value;
			}
		}

		// Token: 0x17002D13 RID: 11539
		// (get) Token: 0x06009642 RID: 38466 RVA: 0x0040709C File Offset: 0x0040529C
		public bool IsWeekday
		{
			get
			{
				if (this.m_isWeekday == null)
				{
					XmlNode namedItem = this.RepeatNode.FirstChild.Attributes.GetNamedItem("weekday");
					if (namedItem != null && namedItem.Value.ToUpperInvariant() == "TRUE")
					{
						this.m_isWeekday = new bool?(true);
					}
					else
					{
						this.m_isWeekday = new bool?(false);
					}
				}
				return this.m_isWeekday.Value;
			}
		}

		// Token: 0x17002D14 RID: 11540
		// (get) Token: 0x06009643 RID: 38467 RVA: 0x00407110 File Offset: 0x00405310
		public bool IsWeekendDay
		{
			get
			{
				if (this.m_isWeekendDay == null)
				{
					XmlNode namedItem = this.RepeatNode.FirstChild.Attributes.GetNamedItem("weekend_day");
					if (namedItem != null && namedItem.Value.ToUpperInvariant() == "TRUE")
					{
						this.m_isWeekendDay = new bool?(true);
					}
					else
					{
						this.m_isWeekendDay = new bool?(false);
					}
				}
				return this.m_isWeekendDay.Value;
			}
		}

		// Token: 0x17002D15 RID: 11541
		// (get) Token: 0x06009644 RID: 38468 RVA: 0x00407184 File Offset: 0x00405384
		public int Day
		{
			get
			{
				if ((this.m_day == null && this.Type == RecurrenceRule.RecurrenceType.Monthly) || this.Type == RecurrenceRule.RecurrenceType.Yearly)
				{
					string value = this.RepeatNode.FirstChild.Attributes.GetNamedItem("day").Value;
					this.m_day = new int?(Convert.ToInt32(value, CultureInfo.InvariantCulture));
				}
				return this.m_day.Value;
			}
		}

		// Token: 0x17002D16 RID: 11542
		// (get) Token: 0x06009645 RID: 38469 RVA: 0x004071F4 File Offset: 0x004053F4
		public int Month
		{
			get
			{
				if ((this.m_month == null && this.Type == RecurrenceRule.RecurrenceType.Yearly) || this.Type == RecurrenceRule.RecurrenceType.YearlyByDay)
				{
					string value = this.RepeatNode.FirstChild.Attributes.GetNamedItem("month").Value;
					this.m_month = new int?(Convert.ToInt32(value, CultureInfo.InvariantCulture));
				}
				return this.m_month.Value;
			}
		}

		// Token: 0x17002D17 RID: 11543
		// (get) Token: 0x06009646 RID: 38470 RVA: 0x00407264 File Offset: 0x00405464
		public DayOfWeek FirstDayOfWeek
		{
			get
			{
				if (this.m_firstDayOfWeek == null)
				{
					this.m_firstDayOfWeek = new DayOfWeek?(this.m_defaultFirstDayOfWeek);
					if (this.FirstDayOfWeekNode != null)
					{
						string innerText = this.FirstDayOfWeekNode.InnerText;
						string text;
						switch (text = innerText)
						{
						case "su":
							this.m_firstDayOfWeek = new DayOfWeek?(DayOfWeek.Sunday);
							goto IL_0155;
						case "mo":
							this.m_firstDayOfWeek = new DayOfWeek?(DayOfWeek.Monday);
							goto IL_0155;
						case "tu":
							this.m_firstDayOfWeek = new DayOfWeek?(DayOfWeek.Tuesday);
							goto IL_0155;
						case "we":
							this.m_firstDayOfWeek = new DayOfWeek?(DayOfWeek.Wednesday);
							goto IL_0155;
						case "th":
							this.m_firstDayOfWeek = new DayOfWeek?(DayOfWeek.Thursday);
							goto IL_0155;
						case "fr":
							this.m_firstDayOfWeek = new DayOfWeek?(DayOfWeek.Friday);
							goto IL_0155;
						case "sa":
							this.m_firstDayOfWeek = new DayOfWeek?(DayOfWeek.Saturday);
							goto IL_0155;
						}
						this.m_firstDayOfWeek = new DayOfWeek?(this.m_defaultFirstDayOfWeek);
					}
				}
				IL_0155:
				return this.m_firstDayOfWeek.Value;
			}
		}

		// Token: 0x17002D18 RID: 11544
		// (get) Token: 0x06009647 RID: 38471 RVA: 0x004073D4 File Offset: 0x004055D4
		public IList<DayOfWeek> DaysOfWeek
		{
			get
			{
				if (this.m_daysOfWeek == null)
				{
					List<DayOfWeek> list = new List<DayOfWeek>();
					XmlAttributeCollection attributes = this.RepeatNode.FirstChild.Attributes;
					if (attributes.GetNamedItem("su") != null)
					{
						list.Add(DayOfWeek.Sunday);
					}
					if (attributes.GetNamedItem("mo") != null)
					{
						list.Add(DayOfWeek.Monday);
					}
					if (attributes.GetNamedItem("tu") != null)
					{
						list.Add(DayOfWeek.Tuesday);
					}
					if (attributes.GetNamedItem("we") != null)
					{
						list.Add(DayOfWeek.Wednesday);
					}
					if (attributes.GetNamedItem("th") != null)
					{
						list.Add(DayOfWeek.Thursday);
					}
					if (attributes.GetNamedItem("fr") != null)
					{
						list.Add(DayOfWeek.Friday);
					}
					if (attributes.GetNamedItem("sa") != null)
					{
						list.Add(DayOfWeek.Saturday);
					}
					this.m_daysOfWeek = list;
				}
				return this.m_daysOfWeek;
			}
		}

		// Token: 0x17002D19 RID: 11545
		// (get) Token: 0x06009648 RID: 38472 RVA: 0x0040749C File Offset: 0x0040569C
		public RecurrenceRule.OrdinalType Ordinal
		{
			get
			{
				if (this.m_ordinal == null)
				{
					this.m_ordinal = new RecurrenceRule.OrdinalType?(this.m_defaultWeekOrdinal);
					XmlNode namedItem = this.RepeatNode.FirstChild.Attributes.GetNamedItem("weekdayOfMonth");
					if ((namedItem != null && this.Type == RecurrenceRule.RecurrenceType.MonthlyByDay) || this.Type == RecurrenceRule.RecurrenceType.YearlyByDay)
					{
						string value;
						if ((value = namedItem.Value) != null)
						{
							if (value == "first")
							{
								this.m_ordinal = new RecurrenceRule.OrdinalType?(RecurrenceRule.OrdinalType.First);
								goto IL_00F6;
							}
							if (value == "second")
							{
								this.m_ordinal = new RecurrenceRule.OrdinalType?(RecurrenceRule.OrdinalType.Second);
								goto IL_00F6;
							}
							if (value == "third")
							{
								this.m_ordinal = new RecurrenceRule.OrdinalType?(RecurrenceRule.OrdinalType.Third);
								goto IL_00F6;
							}
							if (value == "fourth")
							{
								this.m_ordinal = new RecurrenceRule.OrdinalType?(RecurrenceRule.OrdinalType.Fourth);
								goto IL_00F6;
							}
							if (value == "last")
							{
								this.m_ordinal = new RecurrenceRule.OrdinalType?(RecurrenceRule.OrdinalType.Last);
								goto IL_00F6;
							}
						}
						this.m_ordinal = new RecurrenceRule.OrdinalType?(RecurrenceRule.OrdinalType.None);
					}
				}
				IL_00F6:
				return this.m_ordinal.Value;
			}
		}

		// Token: 0x06009649 RID: 38473 RVA: 0x004075AC File Offset: 0x004057AC
		public RecurrenceRule(string rule)
		{
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(rule)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				this.m_doc.Load(xmlTextReader);
			}
		}

		// Token: 0x04005393 RID: 21395
		private XmlDocument m_doc = new XmlDocument();

		// Token: 0x04005394 RID: 21396
		private XmlNode m_repeatNode;

		// Token: 0x04005395 RID: 21397
		private string m_repeatNodeXPath = "/recurrence/rule/repeat";

		// Token: 0x04005396 RID: 21398
		private XmlNode m_repeatInstancesNode;

		// Token: 0x04005397 RID: 21399
		private string m_repeatInstancesNodeXPath = "/recurrence/rule/repeatInstances";

		// Token: 0x04005398 RID: 21400
		private XmlNode m_firstDayOfWeekNode;

		// Token: 0x04005399 RID: 21401
		private string m_firstDayOfWeekNodeXPath = "/recurrence/rule/firstDayOfWeek";

		// Token: 0x0400539A RID: 21402
		private XmlNode m_windowEndNode;

		// Token: 0x0400539B RID: 21403
		private string m_windowEndNodeXPath = "/recurrence/rule/windowEnd";

		// Token: 0x0400539C RID: 21404
		private RecurrenceRule.RecurrenceType m_type;

		// Token: 0x0400539D RID: 21405
		private int? m_frequency = null;

		// Token: 0x0400539E RID: 21406
		private int? m_repeatInstances = null;

		// Token: 0x0400539F RID: 21407
		private int m_defaultRepeatInstances;

		// Token: 0x040053A0 RID: 21408
		private bool? m_isDay = null;

		// Token: 0x040053A1 RID: 21409
		private bool? m_isWeekday = null;

		// Token: 0x040053A2 RID: 21410
		private bool? m_isWeekendDay = null;

		// Token: 0x040053A3 RID: 21411
		private int? m_day = null;

		// Token: 0x040053A4 RID: 21412
		private int? m_month = null;

		// Token: 0x040053A5 RID: 21413
		private DayOfWeek? m_firstDayOfWeek = null;

		// Token: 0x040053A6 RID: 21414
		private DayOfWeek m_defaultFirstDayOfWeek;

		// Token: 0x040053A7 RID: 21415
		private IList<DayOfWeek> m_daysOfWeek;

		// Token: 0x040053A8 RID: 21416
		private RecurrenceRule.OrdinalType? m_ordinal = null;

		// Token: 0x040053A9 RID: 21417
		private RecurrenceRule.OrdinalType m_defaultWeekOrdinal;

		// Token: 0x02000DA0 RID: 3488
		internal enum RecurrenceType
		{
			// Token: 0x040053AB RID: 21419
			None,
			// Token: 0x040053AC RID: 21420
			Daily,
			// Token: 0x040053AD RID: 21421
			Weekly,
			// Token: 0x040053AE RID: 21422
			Monthly,
			// Token: 0x040053AF RID: 21423
			MonthlyByDay,
			// Token: 0x040053B0 RID: 21424
			Yearly,
			// Token: 0x040053B1 RID: 21425
			YearlyByDay
		}

		// Token: 0x02000DA1 RID: 3489
		internal enum OrdinalType
		{
			// Token: 0x040053B3 RID: 21427
			None,
			// Token: 0x040053B4 RID: 21428
			First,
			// Token: 0x040053B5 RID: 21429
			Second,
			// Token: 0x040053B6 RID: 21430
			Third,
			// Token: 0x040053B7 RID: 21431
			Fourth,
			// Token: 0x040053B8 RID: 21432
			Last
		}
	}
}
