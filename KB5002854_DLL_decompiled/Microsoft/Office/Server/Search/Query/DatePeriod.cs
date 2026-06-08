using System;
using System.Globalization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query;

internal class DatePeriod
{
	private const string s_TwoDots = "..";

	private const string s_Yesterday = "yesterday";

	private const string s_ThisWeek = "this week";

	private const string s_ThisMonth = "this month";

	private const string s_LastMonth = "last month";

	private const string s_ThisYear = "this year";

	private const string s_LastYear = "last year";

	private DateTime m_minDateTime;

	private DateTime m_maxDateTime;

	internal DateTime UtcMin => m_minDateTime;

	internal DateTime UtcMax => m_maxDateTime;

	internal DatePeriod(object value, CultureInfo parsingCulture, KeywordQueryProperties queryProperties)
	{
		string text = value as string;
		SPTimeZone val = TimeZoneManager.LookupTimeZone(queryProperties.TimeZoneID);
		if (text != null)
		{
			DateTime utcNow = DateTime.UtcNow;
			utcNow = ((val == null) ? utcNow.Date : val.UTCToLocalTime(utcNow).Date);
			switch (text.ToLowerInvariant())
			{
			case "yesterday":
				m_maxDateTime = utcNow.AddDays(-1.0);
				m_minDateTime = m_maxDateTime;
				break;
			case "this week":
			{
				m_maxDateTime = utcNow;
				int num2 = (int)m_maxDateTime.DayOfWeek;
				if (parsingCulture != null && parsingCulture.DateTimeFormat != null)
				{
					num2 = (int)(num2 - parsingCulture.DateTimeFormat.FirstDayOfWeek);
					if (num2 < 0)
					{
						num2 += 7;
					}
				}
				m_minDateTime = m_maxDateTime.AddDays(-num2);
				break;
			}
			case "this month":
				m_maxDateTime = utcNow;
				m_minDateTime = new DateTime(m_maxDateTime.Year, m_maxDateTime.Month, 1);
				break;
			case "last month":
				m_maxDateTime = new DateTime(utcNow.Year, utcNow.Month, 1).AddDays(-1.0);
				m_minDateTime = new DateTime(m_maxDateTime.Year, m_maxDateTime.Month, 1);
				break;
			case "this year":
				m_maxDateTime = utcNow;
				m_minDateTime = new DateTime(m_maxDateTime.Year, 1, 1);
				break;
			case "last year":
				m_maxDateTime = new DateTime(utcNow.Year, 1, 1).AddDays(-1.0);
				m_minDateTime = new DateTime(m_maxDateTime.Year, 1, 1);
				break;
			default:
			{
				int num = text.IndexOf("..");
				if (num >= 0)
				{
					m_minDateTime = Convert.ToDateTime(text.Substring(0, num), parsingCulture).Date;
					m_maxDateTime = Convert.ToDateTime(text.Substring(num + "..".Length), parsingCulture).Date;
				}
				else
				{
					m_minDateTime = Convert.ToDateTime(text, parsingCulture).Date;
					m_maxDateTime = m_minDateTime;
				}
				break;
			}
			}
		}
		else
		{
			m_minDateTime = Convert.ToDateTime(value, parsingCulture).Date;
			m_maxDateTime = m_minDateTime;
		}
		if (val != null)
		{
			m_minDateTime = val.LocalTimeToUTC(m_minDateTime);
			m_maxDateTime = val.LocalTimeToUTC(m_maxDateTime);
		}
		m_maxDateTime = m_maxDateTime.AddDays(1.0);
	}
}
