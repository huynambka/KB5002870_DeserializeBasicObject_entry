using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class RecurrenceRule
{
	internal enum RecurrenceType
	{
		None,
		Daily,
		Weekly,
		Monthly,
		MonthlyByDay,
		Yearly,
		YearlyByDay
	}

	internal enum OrdinalType
	{
		None,
		First,
		Second,
		Third,
		Fourth,
		Last
	}

	private XmlDocument m_doc = new XmlDocument();

	private XmlNode m_repeatNode;

	private string m_repeatNodeXPath = "/recurrence/rule/repeat";

	private XmlNode m_repeatInstancesNode;

	private string m_repeatInstancesNodeXPath = "/recurrence/rule/repeatInstances";

	private XmlNode m_firstDayOfWeekNode;

	private string m_firstDayOfWeekNodeXPath = "/recurrence/rule/firstDayOfWeek";

	private XmlNode m_windowEndNode;

	private string m_windowEndNodeXPath = "/recurrence/rule/windowEnd";

	private RecurrenceType m_type;

	private int? m_frequency = null;

	private int? m_repeatInstances = null;

	private int m_defaultRepeatInstances;

	private bool? m_isDay = null;

	private bool? m_isWeekday = null;

	private bool? m_isWeekendDay = null;

	private int? m_day = null;

	private int? m_month = null;

	private DayOfWeek? m_firstDayOfWeek = null;

	private DayOfWeek m_defaultFirstDayOfWeek;

	private IList<DayOfWeek> m_daysOfWeek;

	private OrdinalType? m_ordinal = null;

	private OrdinalType m_defaultWeekOrdinal;

	private XmlNode RepeatNode
	{
		get
		{
			if (m_repeatNode == null)
			{
				m_repeatNode = m_doc.DocumentElement.SelectSingleNode(m_repeatNodeXPath);
			}
			return m_repeatNode;
		}
	}

	private XmlNode RepeatInstancesNode
	{
		get
		{
			if (m_repeatInstancesNode == null)
			{
				m_repeatInstancesNode = m_doc.DocumentElement.SelectSingleNode(m_repeatInstancesNodeXPath);
			}
			return m_repeatInstancesNode;
		}
	}

	private XmlNode FirstDayOfWeekNode
	{
		get
		{
			if (m_firstDayOfWeekNode == null)
			{
				m_firstDayOfWeekNode = m_doc.DocumentElement.SelectSingleNode(m_firstDayOfWeekNodeXPath);
			}
			return m_firstDayOfWeekNode;
		}
	}

	private XmlNode WindowEndNode
	{
		get
		{
			if (m_windowEndNode == null)
			{
				m_windowEndNode = m_doc.DocumentElement.SelectSingleNode(m_windowEndNodeXPath);
			}
			return m_windowEndNode;
		}
	}

	public bool HasWindowEnd => WindowEndNode != null;

	public DateTime WindowEnd
	{
		get
		{
			XmlNode windowEndNode = WindowEndNode;
			if (windowEndNode == null)
			{
				throw new ArgumentException();
			}
			return SPUtility.CreateDateTimeFromISO8601DateTimeString(windowEndNode.FirstChild.Value);
		}
	}

	public RecurrenceType Type
	{
		get
		{
			if (m_type == RecurrenceType.None)
			{
				switch (RepeatNode.FirstChild.Name)
				{
				case "daily":
					m_type = RecurrenceType.Daily;
					break;
				case "weekly":
					m_type = RecurrenceType.Weekly;
					break;
				case "monthly":
					m_type = RecurrenceType.Monthly;
					break;
				case "monthlyByDay":
					m_type = RecurrenceType.MonthlyByDay;
					break;
				case "yearly":
					m_type = RecurrenceType.Yearly;
					break;
				case "yearlyByDay":
					m_type = RecurrenceType.YearlyByDay;
					break;
				default:
					m_type = RecurrenceType.None;
					break;
				}
			}
			return m_type;
		}
	}

	public int Frequency
	{
		get
		{
			if (!m_frequency.HasValue)
			{
				if (IsWeekday && Type == RecurrenceType.Daily)
				{
					m_frequency = 1;
				}
				else
				{
					string empty = string.Empty;
					switch (Type)
					{
					case RecurrenceType.Daily:
						empty = "dayFrequency";
						break;
					case RecurrenceType.Weekly:
						empty = "weekFrequency";
						break;
					case RecurrenceType.Monthly:
					case RecurrenceType.MonthlyByDay:
						empty = "monthFrequency";
						break;
					case RecurrenceType.Yearly:
					case RecurrenceType.YearlyByDay:
						empty = "yearFrequency";
						break;
					default:
						empty = string.Empty;
						break;
					}
					string value = RepeatNode.FirstChild.Attributes.GetNamedItem(empty).Value;
					m_frequency = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				}
			}
			return m_frequency.Value;
		}
	}

	public int RepeatInstances
	{
		get
		{
			if (!m_repeatInstances.HasValue)
			{
				m_repeatInstances = m_defaultRepeatInstances;
				if (RepeatInstancesNode != null)
				{
					m_repeatInstances = Convert.ToInt32(RepeatInstancesNode.InnerText, CultureInfo.InvariantCulture);
				}
			}
			return m_repeatInstances.Value;
		}
	}

	public bool IsDay
	{
		get
		{
			if (!m_isDay.HasValue)
			{
				XmlNode namedItem = RepeatNode.FirstChild.Attributes.GetNamedItem("day");
				if (namedItem != null && namedItem.Value.ToUpperInvariant() == "TRUE")
				{
					m_isDay = true;
				}
				else
				{
					m_isDay = false;
				}
			}
			return m_isDay.Value;
		}
	}

	public bool IsWeekday
	{
		get
		{
			if (!m_isWeekday.HasValue)
			{
				XmlNode namedItem = RepeatNode.FirstChild.Attributes.GetNamedItem("weekday");
				if (namedItem != null && namedItem.Value.ToUpperInvariant() == "TRUE")
				{
					m_isWeekday = true;
				}
				else
				{
					m_isWeekday = false;
				}
			}
			return m_isWeekday.Value;
		}
	}

	public bool IsWeekendDay
	{
		get
		{
			if (!m_isWeekendDay.HasValue)
			{
				XmlNode namedItem = RepeatNode.FirstChild.Attributes.GetNamedItem("weekend_day");
				if (namedItem != null && namedItem.Value.ToUpperInvariant() == "TRUE")
				{
					m_isWeekendDay = true;
				}
				else
				{
					m_isWeekendDay = false;
				}
			}
			return m_isWeekendDay.Value;
		}
	}

	public int Day
	{
		get
		{
			if ((!m_day.HasValue && Type == RecurrenceType.Monthly) || Type == RecurrenceType.Yearly)
			{
				string value = RepeatNode.FirstChild.Attributes.GetNamedItem("day").Value;
				m_day = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			}
			return m_day.Value;
		}
	}

	public int Month
	{
		get
		{
			if ((!m_month.HasValue && Type == RecurrenceType.Yearly) || Type == RecurrenceType.YearlyByDay)
			{
				string value = RepeatNode.FirstChild.Attributes.GetNamedItem("month").Value;
				m_month = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			}
			return m_month.Value;
		}
	}

	public DayOfWeek FirstDayOfWeek
	{
		get
		{
			if (!m_firstDayOfWeek.HasValue)
			{
				m_firstDayOfWeek = m_defaultFirstDayOfWeek;
				if (FirstDayOfWeekNode != null)
				{
					switch (FirstDayOfWeekNode.InnerText)
					{
					case "su":
						m_firstDayOfWeek = DayOfWeek.Sunday;
						break;
					case "mo":
						m_firstDayOfWeek = DayOfWeek.Monday;
						break;
					case "tu":
						m_firstDayOfWeek = DayOfWeek.Tuesday;
						break;
					case "we":
						m_firstDayOfWeek = DayOfWeek.Wednesday;
						break;
					case "th":
						m_firstDayOfWeek = DayOfWeek.Thursday;
						break;
					case "fr":
						m_firstDayOfWeek = DayOfWeek.Friday;
						break;
					case "sa":
						m_firstDayOfWeek = DayOfWeek.Saturday;
						break;
					default:
						m_firstDayOfWeek = m_defaultFirstDayOfWeek;
						break;
					}
				}
			}
			return m_firstDayOfWeek.Value;
		}
	}

	public IList<DayOfWeek> DaysOfWeek
	{
		get
		{
			if (m_daysOfWeek == null)
			{
				List<DayOfWeek> list = new List<DayOfWeek>();
				XmlAttributeCollection attributes = RepeatNode.FirstChild.Attributes;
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
				m_daysOfWeek = list;
			}
			return m_daysOfWeek;
		}
	}

	public OrdinalType Ordinal
	{
		get
		{
			if (!m_ordinal.HasValue)
			{
				m_ordinal = m_defaultWeekOrdinal;
				XmlNode namedItem = RepeatNode.FirstChild.Attributes.GetNamedItem("weekdayOfMonth");
				if ((namedItem != null && Type == RecurrenceType.MonthlyByDay) || Type == RecurrenceType.YearlyByDay)
				{
					switch (namedItem.Value)
					{
					case "first":
						m_ordinal = OrdinalType.First;
						break;
					case "second":
						m_ordinal = OrdinalType.Second;
						break;
					case "third":
						m_ordinal = OrdinalType.Third;
						break;
					case "fourth":
						m_ordinal = OrdinalType.Fourth;
						break;
					case "last":
						m_ordinal = OrdinalType.Last;
						break;
					default:
						m_ordinal = OrdinalType.None;
						break;
					}
				}
			}
			return m_ordinal.Value;
		}
	}

	public RecurrenceRule(string rule)
	{
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(rule));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		m_doc.Load(xmlTextReader);
	}
}
