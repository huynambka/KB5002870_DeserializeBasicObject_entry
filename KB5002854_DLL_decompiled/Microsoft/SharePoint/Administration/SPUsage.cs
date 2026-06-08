using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUsage
{
	internal class HitVector
	{
		internal int rowIndex;

		private object[,] rawData;

		public string this[int i] => rawData[i, rowIndex].ToString();

		public HitVector(object[,] data, int index)
		{
			rawData = data;
			rowIndex = index;
		}
	}

	internal class UsageDetailsInfo
	{
		private enum PageType
		{
			fileUrl,
			listOpUrl,
			fpOrOfficeClientOpUrl
		}

		internal SPUsageReportType m_itemType;

		internal SPUsagePeriodType m_periodType;

		private DateTime m_lastHitDate;

		private int m_numColsToDisplay;

		private int m_numRows;

		private object[,] m_rawData;

		private SPWeb m_web;

		private bool m_UsageDataAvailable;

		private HitVector[] m_hitVectors;

		public bool UsageDataAvailable => m_UsageDataAvailable;

		internal HitVector this[int index]
		{
			get
			{
				if (index < m_numRows)
				{
					return m_hitVectors[index];
				}
				return null;
			}
		}

		internal DataTable Dt
		{
			get
			{
				if (m_hitVectors == null)
				{
					return null;
				}
				int num = ((m_itemType != SPUsageReportType.url) ? 1 : 4);
				int num2 = ((m_itemType != SPUsageReportType.url) ? 1 : 4);
				string[] array = new string[m_numColsToDisplay + num];
				SPContext context = SPContext.GetContext(m_web);
				array[0] = ReportNames[Convert.ToUInt32(m_itemType)];
				TimeSpan value = new TimeSpan(1, 0, 0, 0);
				DateTime date = m_lastHitDate;
				for (int i = 0; i < m_numColsToDisplay; i++)
				{
					DateTime date2 = context.RegionalSettings.TimeZone.LocalTimeToUTC(date);
					string stDateTime = SPUtility.FormatDate(m_web, date2, SPDateFormat.DateOnly, toWebLocalTime: true);
					array[num2 + i] = SPUtility.ParseDate(m_web, stDateTime, SPDateFormat.DateOnly, bToUTC: false).ToString(SPResource.GetString("ColumnHeaderFormatStringMonthDay"), m_web.Locale);
					date = date.Subtract(value);
				}
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add(new DataColumn(array[0], typeof(string)));
				if (m_itemType == SPUsageReportType.url)
				{
					dataTable.Columns.Add(new DataColumn(SPResource.GetString("Folder"), typeof(string)));
				}
				string columnName;
				string columnName2;
				if (m_itemType == SPUsageReportType.os || m_itemType == SPUsageReportType.browser)
				{
					columnName = SPResource.GetString("TotalVisits");
					columnName2 = SPResource.GetString("MostRecentDayVisits");
				}
				else
				{
					columnName = SPResource.GetString("TotalHits");
					columnName2 = SPResource.GetString("MostRecentDayHits");
				}
				if (m_periodType == SPUsagePeriodType.lastMonth)
				{
					dataTable.Columns.Add(new DataColumn(columnName, typeof(uint)));
					dataTable.Columns.Add(new DataColumn(SPResource.GetString("RecentMonth"), typeof(uint)));
					dataTable.Columns.Add(new DataColumn(SPResource.GetString("MostRecentDay"), typeof(string)));
					dataTable.Columns.Add(new DataColumn(columnName2, typeof(uint)));
				}
				else
				{
					for (int j = 0; j < m_numColsToDisplay; j++)
					{
						dataTable.Columns.Add(new DataColumn(array[num2 + j], typeof(uint)));
					}
				}
				SPResource.GetString("NotApplicable");
				HitVector[] hitVectors = m_hitVectors;
				foreach (HitVector hitVector in hitVectors)
				{
					DataRow dataRow = dataTable.NewRow();
					string text = hitVector[0];
					if (text == "[other]")
					{
						text = SPResource.GetString("UsageOther");
					}
					if (m_itemType != SPUsageReportType.url)
					{
						dataRow[array[0]] = text;
					}
					if (m_itemType == SPUsageReportType.url)
					{
						PageType pageType = PageType.fileUrl;
						if (text == null || text == "")
						{
							pageType = PageType.fpOrOfficeClientOpUrl;
						}
						else if (text.EndsWith("[list op]"))
						{
							pageType = PageType.listOpUrl;
						}
						string text2 = null;
						string text3 = null;
						switch (pageType)
						{
						case PageType.fileUrl:
						{
							int num3 = text.LastIndexOf('/');
							if (num3 == -1)
							{
								text3 = text;
								text2 = "";
							}
							else
							{
								text3 = ((num3 != text.Length - 1) ? text.Substring(num3 + 1) : (text3 = ""));
								text2 = text.Substring(0, num3);
							}
							dataRow[array[0]] = text3;
							break;
						}
						case PageType.listOpUrl:
							dataRow[array[0]] = SPResource.GetString("UsageListOp");
							text2 = text.Substring(0, text.Length - "[list op]".Length);
							break;
						case PageType.fpOrOfficeClientOpUrl:
							dataRow[array[0]] = SPResource.GetString("UsageEmptyPageUrlName");
							text2 = "";
							break;
						}
						dataRow[SPResource.GetString("Folder")] = text2.Trim('/');
					}
					if (m_periodType == SPUsagePeriodType.lastMonth)
					{
						DateTime date3 = DateTime.Parse(hitVector[3]);
						date3 = context.RegionalSettings.TimeZone.LocalTimeToUTC(date3);
						string value2 = SPUtility.FormatDate(m_web, date3, SPDateFormat.DateOnly, toWebLocalTime: true);
						dataRow[columnName] = hitVector[1];
						dataRow[SPResource.GetString("RecentMonth")] = hitVector[2];
						dataRow[SPResource.GetString("MostRecentDay")] = value2;
						dataRow[columnName2] = hitVector[4];
					}
					else
					{
						for (int l = 0; l < m_numColsToDisplay; l++)
						{
							dataRow[array[num2 + l]] = hitVector[l + 1];
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				dataTable.Locale = m_web.Locale;
				return dataTable;
			}
		}

		internal UsageDetailsInfo(SPWeb sWeb, SPUsageReportType reportType, SPUsagePeriodType perType, int numColsToDisp, DateTime lastDayToDisp)
		{
			m_web = sWeb;
			m_itemType = reportType;
			m_periodType = perType;
			m_lastHitDate = lastDayToDisp;
			if (m_periodType == SPUsagePeriodType.lastMonth)
			{
				m_numColsToDisplay = 4;
			}
			else
			{
				m_numColsToDisplay = numColsToDisp;
			}
			string serverRelativeUrl = m_web.ServerRelativeUrl;
			string serverRelativeUrl2 = m_web.Site.ServerRelativeUrl;
			string bstrWebUrl = serverRelativeUrl.Substring(serverRelativeUrl2.Length, serverRelativeUrl.Length - serverRelativeUrl2.Length);
			m_rawData = (object[,])m_web.Request.GetWebUsageData(m_web.Site.Url, bstrWebUrl, m_web.Url, m_web.Site.SiteId, Convert.ToInt32(m_itemType), Convert.ToInt32(m_periodType), m_numColsToDisplay, m_lastHitDate);
			m_UsageDataAvailable = m_rawData != null && m_rawData.GetLength(1) > 0;
			if (!m_UsageDataAvailable)
			{
				return;
			}
			m_numRows = m_rawData.GetLength(1);
			if (m_numRows > 0)
			{
				m_hitVectors = new HitVector[m_numRows];
				for (int i = 0; i < m_numRows; i++)
				{
					m_hitVectors[i] = new HitVector(m_rawData, i);
				}
				m_numColsToDisplay = m_rawData.GetLength(0) - 1;
			}
		}
	}

	public static string[] ReportNames => new string[5]
	{
		SPResource.GetString("UsageItem_url"),
		SPResource.GetString("UsageItem_user"),
		SPResource.GetString("UsageItem_os"),
		SPResource.GetString("UsageItem_browser"),
		SPResource.GetString("UsageItem_refUrl")
	};

	private SPUsage()
	{
	}
}
