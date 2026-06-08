using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C01 RID: 3073
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPUsage
	{
		// Token: 0x06008460 RID: 33888 RVA: 0x003B15A8 File Offset: 0x003AF7A8
		private SPUsage()
		{
		}

		// Token: 0x1700275B RID: 10075
		// (get) Token: 0x06008461 RID: 33889 RVA: 0x003B15B0 File Offset: 0x003AF7B0
		public static string[] ReportNames
		{
			get
			{
				return new string[]
				{
					SPResource.GetString("UsageItem_url", new object[0]),
					SPResource.GetString("UsageItem_user", new object[0]),
					SPResource.GetString("UsageItem_os", new object[0]),
					SPResource.GetString("UsageItem_browser", new object[0]),
					SPResource.GetString("UsageItem_refUrl", new object[0])
				};
			}
		}

		// Token: 0x02000C02 RID: 3074
		internal class HitVector
		{
			// Token: 0x06008462 RID: 33890 RVA: 0x003B1626 File Offset: 0x003AF826
			public HitVector(object[,] data, int index)
			{
				this.rawData = data;
				this.rowIndex = index;
			}

			// Token: 0x1700275C RID: 10076
			public string this[int i]
			{
				get
				{
					return this.rawData[i, this.rowIndex].ToString();
				}
			}

			// Token: 0x04004A5C RID: 19036
			internal int rowIndex;

			// Token: 0x04004A5D RID: 19037
			private object[,] rawData;
		}

		// Token: 0x02000C03 RID: 3075
		internal class UsageDetailsInfo
		{
			// Token: 0x1700275D RID: 10077
			// (get) Token: 0x06008464 RID: 33892 RVA: 0x003B1655 File Offset: 0x003AF855
			public bool UsageDataAvailable
			{
				get
				{
					return this.m_UsageDataAvailable;
				}
			}

			// Token: 0x1700275E RID: 10078
			internal SPUsage.HitVector this[int index]
			{
				get
				{
					if (index < this.m_numRows)
					{
						return this.m_hitVectors[index];
					}
					return null;
				}
			}

			// Token: 0x06008466 RID: 33894 RVA: 0x003B1674 File Offset: 0x003AF874
			internal UsageDetailsInfo(SPWeb sWeb, SPUsageReportType reportType, SPUsagePeriodType perType, int numColsToDisp, DateTime lastDayToDisp)
			{
				this.m_web = sWeb;
				this.m_itemType = reportType;
				this.m_periodType = perType;
				this.m_lastHitDate = lastDayToDisp;
				if (this.m_periodType == SPUsagePeriodType.lastMonth)
				{
					this.m_numColsToDisplay = 4;
				}
				else
				{
					this.m_numColsToDisplay = numColsToDisp;
				}
				string serverRelativeUrl = this.m_web.ServerRelativeUrl;
				string serverRelativeUrl2 = this.m_web.Site.ServerRelativeUrl;
				string text = serverRelativeUrl.Substring(serverRelativeUrl2.Length, serverRelativeUrl.Length - serverRelativeUrl2.Length);
				this.m_rawData = (object[,])this.m_web.Request.GetWebUsageData(this.m_web.Site.Url, text, this.m_web.Url, this.m_web.Site.SiteId, Convert.ToInt32(this.m_itemType), Convert.ToInt32(this.m_periodType), this.m_numColsToDisplay, this.m_lastHitDate);
				this.m_UsageDataAvailable = this.m_rawData != null && this.m_rawData.GetLength(1) > 0;
				if (this.m_UsageDataAvailable)
				{
					this.m_numRows = this.m_rawData.GetLength(1);
					if (this.m_numRows > 0)
					{
						this.m_hitVectors = new SPUsage.HitVector[this.m_numRows];
						for (int i = 0; i < this.m_numRows; i++)
						{
							this.m_hitVectors[i] = new SPUsage.HitVector(this.m_rawData, i);
						}
						this.m_numColsToDisplay = this.m_rawData.GetLength(0) - 1;
					}
				}
			}

			// Token: 0x1700275F RID: 10079
			// (get) Token: 0x06008467 RID: 33895 RVA: 0x003B17F8 File Offset: 0x003AF9F8
			internal DataTable Dt
			{
				get
				{
					if (this.m_hitVectors == null)
					{
						return null;
					}
					int num = ((this.m_itemType == SPUsageReportType.url) ? 4 : 1);
					int num2 = ((this.m_itemType == SPUsageReportType.url) ? 4 : 1);
					string[] array = new string[this.m_numColsToDisplay + num];
					SPContext context = SPContext.GetContext(this.m_web);
					array[0] = SPUsage.ReportNames[(int)((UIntPtr)Convert.ToUInt32(this.m_itemType))];
					TimeSpan timeSpan = new TimeSpan(1, 0, 0, 0);
					DateTime dateTime = this.m_lastHitDate;
					for (int i = 0; i < this.m_numColsToDisplay; i++)
					{
						DateTime dateTime2 = context.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
						string text = SPUtility.FormatDate(this.m_web, dateTime2, SPDateFormat.DateOnly, true);
						DateTime dateTime3 = SPUtility.ParseDate(this.m_web, text, SPDateFormat.DateOnly, false);
						array[num2 + i] = dateTime3.ToString(SPResource.GetString("ColumnHeaderFormatStringMonthDay", new object[0]), this.m_web.Locale);
						dateTime = dateTime.Subtract(timeSpan);
					}
					DataTable dataTable = new DataTable();
					dataTable.Columns.Add(new DataColumn(array[0], typeof(string)));
					if (this.m_itemType == SPUsageReportType.url)
					{
						dataTable.Columns.Add(new DataColumn(SPResource.GetString("Folder", new object[0]), typeof(string)));
					}
					string text2;
					string text3;
					if (this.m_itemType == SPUsageReportType.os || this.m_itemType == SPUsageReportType.browser)
					{
						text2 = SPResource.GetString("TotalVisits", new object[0]);
						text3 = SPResource.GetString("MostRecentDayVisits", new object[0]);
					}
					else
					{
						text2 = SPResource.GetString("TotalHits", new object[0]);
						text3 = SPResource.GetString("MostRecentDayHits", new object[0]);
					}
					if (this.m_periodType == SPUsagePeriodType.lastMonth)
					{
						dataTable.Columns.Add(new DataColumn(text2, typeof(uint)));
						dataTable.Columns.Add(new DataColumn(SPResource.GetString("RecentMonth", new object[0]), typeof(uint)));
						dataTable.Columns.Add(new DataColumn(SPResource.GetString("MostRecentDay", new object[0]), typeof(string)));
						dataTable.Columns.Add(new DataColumn(text3, typeof(uint)));
					}
					else
					{
						for (int j = 0; j < this.m_numColsToDisplay; j++)
						{
							dataTable.Columns.Add(new DataColumn(array[num2 + j], typeof(uint)));
						}
					}
					SPResource.GetString("NotApplicable", new object[0]);
					foreach (SPUsage.HitVector hitVector in this.m_hitVectors)
					{
						DataRow dataRow = dataTable.NewRow();
						string text4 = hitVector[0];
						if (text4 == "[other]")
						{
							text4 = SPResource.GetString("UsageOther", new object[0]);
						}
						if (this.m_itemType != SPUsageReportType.url)
						{
							dataRow[array[0]] = text4;
						}
						if (this.m_itemType == SPUsageReportType.url)
						{
							SPUsage.UsageDetailsInfo.PageType pageType = SPUsage.UsageDetailsInfo.PageType.fileUrl;
							if (text4 == null || text4 == "")
							{
								pageType = SPUsage.UsageDetailsInfo.PageType.fpOrOfficeClientOpUrl;
							}
							else if (text4.EndsWith("[list op]"))
							{
								pageType = SPUsage.UsageDetailsInfo.PageType.listOpUrl;
							}
							string text5 = null;
							switch (pageType)
							{
							case SPUsage.UsageDetailsInfo.PageType.fileUrl:
							{
								int num3 = text4.LastIndexOf('/');
								string text6;
								if (num3 == -1)
								{
									text6 = text4;
									text5 = "";
								}
								else
								{
									text6 = ((num3 == text4.Length - 1) ? "" : text4.Substring(num3 + 1));
									text5 = text4.Substring(0, num3);
								}
								dataRow[array[0]] = text6;
								break;
							}
							case SPUsage.UsageDetailsInfo.PageType.listOpUrl:
								dataRow[array[0]] = SPResource.GetString("UsageListOp", new object[0]);
								text5 = text4.Substring(0, text4.Length - "[list op]".Length);
								break;
							case SPUsage.UsageDetailsInfo.PageType.fpOrOfficeClientOpUrl:
								dataRow[array[0]] = SPResource.GetString("UsageEmptyPageUrlName", new object[0]);
								text5 = "";
								break;
							}
							dataRow[SPResource.GetString("Folder", new object[0])] = text5.Trim(new char[] { '/' });
						}
						if (this.m_periodType == SPUsagePeriodType.lastMonth)
						{
							DateTime dateTime4 = DateTime.Parse(hitVector[3]);
							dateTime4 = context.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime4);
							string text7 = SPUtility.FormatDate(this.m_web, dateTime4, SPDateFormat.DateOnly, true);
							dataRow[text2] = hitVector[1];
							dataRow[SPResource.GetString("RecentMonth", new object[0])] = hitVector[2];
							dataRow[SPResource.GetString("MostRecentDay", new object[0])] = text7;
							dataRow[text3] = hitVector[4];
						}
						else
						{
							for (int l = 0; l < this.m_numColsToDisplay; l++)
							{
								dataRow[array[num2 + l]] = hitVector[l + 1];
							}
						}
						dataTable.Rows.Add(dataRow);
					}
					dataTable.Locale = this.m_web.Locale;
					return dataTable;
				}
			}

			// Token: 0x04004A5E RID: 19038
			internal SPUsageReportType m_itemType;

			// Token: 0x04004A5F RID: 19039
			internal SPUsagePeriodType m_periodType;

			// Token: 0x04004A60 RID: 19040
			private DateTime m_lastHitDate;

			// Token: 0x04004A61 RID: 19041
			private int m_numColsToDisplay;

			// Token: 0x04004A62 RID: 19042
			private int m_numRows;

			// Token: 0x04004A63 RID: 19043
			private object[,] m_rawData;

			// Token: 0x04004A64 RID: 19044
			private SPWeb m_web;

			// Token: 0x04004A65 RID: 19045
			private bool m_UsageDataAvailable;

			// Token: 0x04004A66 RID: 19046
			private SPUsage.HitVector[] m_hitVectors;

			// Token: 0x02000C04 RID: 3076
			private enum PageType
			{
				// Token: 0x04004A68 RID: 19048
				fileUrl,
				// Token: 0x04004A69 RID: 19049
				listOpUrl,
				// Token: 0x04004A6A RID: 19050
				fpOrOfficeClientOpUrl
			}
		}
	}
}
