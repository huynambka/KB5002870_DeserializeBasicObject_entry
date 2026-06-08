using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SharePointTimeZone
{
	private int m_nID;

	private int m_cminStandardBias;

	private int m_monDaylightStops;

	private int m_dayofweekDaylightStops;

	private int m_weekDaylightStops;

	private int m_hourDaylightStops;

	private int m_cminDaylightBias;

	private int m_monDaylightStarts;

	private int m_dayofweekDaylightStarts;

	private int m_weekDaylightStarts;

	private int m_hourDaylightStarts;

	private string m_strName = string.Empty;

	private static string m_strLockable = string.Empty;

	private static XmlDocument m_docSTSTimeZone = null;

	private Hashtable htStartDate = new Hashtable();

	private Hashtable htStopDate = new Hashtable();

	public int ID => m_nID;

	public int CurrentBias
	{
		get
		{
			if (!IsWithinDaylightSavings(DateTime.Now))
			{
				return m_cminStandardBias;
			}
			return m_cminDaylightBias;
		}
	}

	public int StandardBias => m_cminStandardBias;

	protected int DaylightStopsMonth => m_monDaylightStops;

	protected int DaylightStopsDayOfWeek => m_dayofweekDaylightStops;

	protected int DaylightStopsWeek => m_weekDaylightStops;

	protected int DaylightStopsHour => m_hourDaylightStops;

	public int DaylightBias => m_cminDaylightBias;

	protected int DaylightStartsMonth => m_monDaylightStarts;

	protected int DaylightStartsDayOfWeek => m_dayofweekDaylightStarts;

	protected int DaylightStartsWeek => m_weekDaylightStarts;

	protected int DaylightStartsHour => m_hourDaylightStarts;

	public string Name => m_strName;

	public SharePointTimeZone(int nID)
	{
		InitializeFromSharePointTimeZoneID(nID);
	}

	private void InitializeFromSharePointTimeZoneID(int nID)
	{
		XmlDocument xmlDocument = null;
		try
		{
			xmlDocument = GetSharePointTimeZoneConfigXml();
		}
		catch (Exception)
		{
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/RegionalSettings/TimeZones/TimeZone[@ID='" + nID.ToString(NumberFormatInfo.InvariantInfo) + "']");
		if (xmlNode == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("Exception_SharePointTimeZone_cs0"));
		}
		int num = 0;
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("Bias");
		if (xmlNode2 == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("Exception_SharePointTimeZone_cs1"));
		}
		checked
		{
			num = -Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			int num2 = 0;
			xmlNode2 = xmlNode.SelectSingleNode("StandardTime/Bias");
			if (xmlNode2 != null)
			{
				num2 = -Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			int monDaylightStops = 0;
			int dayofweekDaylightStops = 0;
			int weekDaylightStops = 0;
			int hourDaylightStops = 0;
			xmlNode2 = xmlNode.SelectSingleNode("StandardTime/Date/Month");
			if (xmlNode2 != null)
			{
				monDaylightStops = Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			xmlNode2 = xmlNode.SelectSingleNode("StandardTime/Date/DayOfWeek");
			if (xmlNode2 != null)
			{
				dayofweekDaylightStops = Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			xmlNode2 = xmlNode.SelectSingleNode("StandardTime/Date/Day");
			if (xmlNode2 != null)
			{
				weekDaylightStops = Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			xmlNode2 = xmlNode.SelectSingleNode("StandardTime/Date/Hour");
			if (xmlNode2 != null)
			{
				hourDaylightStops = Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			int num3 = 0;
			xmlNode2 = xmlNode.SelectSingleNode("DaylightTime/Bias");
			if (xmlNode2 != null)
			{
				num3 = -Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			int monDaylightStarts = 0;
			int dayofweekDaylightStarts = 0;
			int weekDaylightStarts = 0;
			int hourDaylightStarts = 0;
			xmlNode2 = xmlNode.SelectSingleNode("DaylightTime/Date/Month");
			if (xmlNode2 != null)
			{
				monDaylightStarts = Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			xmlNode2 = xmlNode.SelectSingleNode("DaylightTime/Date/DayOfWeek");
			if (xmlNode2 != null)
			{
				dayofweekDaylightStarts = Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			xmlNode2 = xmlNode.SelectSingleNode("DaylightTime/Date/Day");
			if (xmlNode2 != null)
			{
				weekDaylightStarts = Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			xmlNode2 = xmlNode.SelectSingleNode("DaylightTime/Date/Hour");
			if (xmlNode2 != null)
			{
				hourDaylightStarts = Convert.ToInt32(xmlNode2.InnerText, NumberFormatInfo.InvariantInfo);
			}
			string strName = string.Empty;
			XmlAttribute xmlAttribute = xmlNode.Attributes["Name"];
			if (xmlAttribute != null)
			{
				strName = xmlAttribute.Value;
			}
			m_nID = nID;
			m_cminStandardBias = num + num2;
			m_monDaylightStops = monDaylightStops;
			m_dayofweekDaylightStops = dayofweekDaylightStops;
			m_weekDaylightStops = weekDaylightStops;
			m_hourDaylightStops = hourDaylightStops;
			m_cminDaylightBias = num + num3;
			m_monDaylightStarts = monDaylightStarts;
			m_dayofweekDaylightStarts = dayofweekDaylightStarts;
			m_weekDaylightStarts = weekDaylightStarts;
			m_hourDaylightStarts = hourDaylightStarts;
			m_strName = strName;
		}
	}

	public static XmlDocument GetSharePointTimeZoneConfigXml()
	{
		if (m_docSTSTimeZone != null)
		{
			return m_docSTSTimeZone;
		}
		lock (m_strLockable)
		{
			try
			{
				if (m_docSTSTimeZone != null)
				{
					return m_docSTSTimeZone;
				}
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles);
				string text = "Microsoft Shared";
				string filename = folderPath + "\\" + text + "\\Web Server Extensions\\16\\config\\timezone.xml";
				m_docSTSTimeZone = new XmlDocument();
				m_docSTSTimeZone.Load(filename);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(913339235u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Exception thrown while loading SharePoint timezone XML file: {0}.", ex);
				m_docSTSTimeZone = null;
				throw;
			}
		}
		return m_docSTSTimeZone;
	}

	public DateTime ConvertSiteTimeToUTC(DateTime dtSiteTime)
	{
		if (IsWithinDaylightSavings(dtSiteTime))
		{
			return dtSiteTime.AddMinutes(-1.0 * (double)m_cminDaylightBias);
		}
		return dtSiteTime.AddMinutes(-1.0 * (double)m_cminStandardBias);
	}

	public DateTime ConvertUTCToSiteTime(DateTime dtUTC)
	{
		DateTime dateTime = dtUTC.AddMinutes(m_cminStandardBias);
		DateTime dateTime2 = dtUTC.AddMinutes(m_cminDaylightBias);
		bool flag = IsWithinDaylightSavings(dateTime);
		bool flag2 = IsWithinDaylightSavings(dateTime2);
		if (!flag && !flag2)
		{
			return dateTime;
		}
		return dateTime2;
	}

	private bool IsWithinDaylightSavings(DateTime dtSiteTime)
	{
		if (m_monDaylightStops == 0 || m_monDaylightStarts == 0)
		{
			return false;
		}
		if (dtSiteTime.Month == m_monDaylightStops)
		{
			DateTime dateTime = FetchDateForDaylightSavings(dtSiteTime.Year, bStart: false);
			return dtSiteTime < dateTime;
		}
		if (dtSiteTime.Month == m_monDaylightStarts)
		{
			DateTime dateTime2 = FetchDateForDaylightSavings(dtSiteTime.Year, bStart: true);
			return dtSiteTime >= dateTime2;
		}
		if (m_monDaylightStops > m_monDaylightStarts)
		{
			if (dtSiteTime.Month > m_monDaylightStarts)
			{
				return dtSiteTime.Month < m_monDaylightStops;
			}
			return false;
		}
		if (dtSiteTime.Month <= m_monDaylightStarts)
		{
			return dtSiteTime.Month < m_monDaylightStops;
		}
		return true;
	}

	private int ConvertDayOfWeekToInt(DayOfWeek objDay)
	{
		return objDay switch
		{
			DayOfWeek.Sunday => 0, 
			DayOfWeek.Monday => 1, 
			DayOfWeek.Tuesday => 2, 
			DayOfWeek.Wednesday => 3, 
			DayOfWeek.Thursday => 4, 
			DayOfWeek.Friday => 5, 
			DayOfWeek.Saturday => 6, 
			_ => 0, 
		};
	}

	private DateTime FetchDateForDaylightSavings(int year, bool bStart)
	{
		if (bStart && htStartDate[year] != null)
		{
			return (DateTime)htStartDate[year];
		}
		if (!bStart && htStopDate[year] != null)
		{
			return (DateTime)htStopDate[year];
		}
		int month;
		int hour;
		int num;
		int num2;
		if (bStart)
		{
			month = m_monDaylightStarts;
			hour = m_hourDaylightStarts;
			num = m_dayofweekDaylightStarts;
			num2 = m_weekDaylightStarts;
		}
		else
		{
			month = m_monDaylightStops;
			hour = m_hourDaylightStops;
			num = m_dayofweekDaylightStops;
			num2 = m_weekDaylightStops;
		}
		DateTime dateTime = new DateTime(year, month, 1, hour, 0, 0);
		int num3 = ConvertDayOfWeekToInt(dateTime.DayOfWeek);
		checked
		{
			int num4 = num - num3;
			if (num4 < 0)
			{
				num4 = 7 + num4;
			}
			dateTime = dateTime.AddDays(num4);
			for (int i = 0; i < num2 - 1; i++)
			{
				DateTime dateTime2 = dateTime.AddDays(7.0);
				if (dateTime2.Month != dateTime.Month)
				{
					break;
				}
				dateTime = dateTime2;
			}
			dateTime = ((!bStart) ? dateTime.AddMinutes(m_cminStandardBias - m_cminDaylightBias) : dateTime.AddMinutes(m_cminDaylightBias - m_cminStandardBias));
			if (bStart)
			{
				htStartDate[year] = dateTime;
			}
			else
			{
				htStopDate[year] = dateTime;
			}
			return dateTime;
		}
	}
}
