using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001293 RID: 4755
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAuditEntryCollection : SPBaseCollection
	{
		// Token: 0x0600BC4A RID: 48202 RVA: 0x004C5DBC File Offset: 0x004C3FBC
		internal SPAuditEntryCollection(SPAuditQuery query)
		{
			this.m_fNeedToFetch = true;
			this.m_query = query;
			this.alEntries = new List<SPAuditEntry>((int)Math.Min(query.RowLimit, 256U));
			this.m_UseUnifiedAuditStoreForReporting = false;
			if (SPGlobal.IsSPO && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseUnifiedAuditStoreForReporting))
			{
				this.m_UseUnifiedAuditStoreForReporting = true;
			}
		}

		// Token: 0x17003845 RID: 14405
		public SPAuditEntry this[int index]
		{
			get
			{
				this.EnsureAuditData();
				if (index < 0 || index >= this.alEntries.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.alEntries[index];
			}
		}

		// Token: 0x17003846 RID: 14406
		// (get) Token: 0x0600BC4C RID: 48204 RVA: 0x004C5E4A File Offset: 0x004C404A
		internal override bool IsDirty
		{
			get
			{
				return this.m_fNeedToFetch;
			}
		}

		// Token: 0x17003847 RID: 14407
		// (get) Token: 0x0600BC4D RID: 48205 RVA: 0x004C5E52 File Offset: 0x004C4052
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureAuditData();
				return this.alEntries.Count;
			}
		}

		// Token: 0x0600BC4E RID: 48206 RVA: 0x004C5E65 File Offset: 0x004C4065
		internal override object ItemAtIndex(int index)
		{
			return this[index];
		}

		// Token: 0x0600BC4F RID: 48207 RVA: 0x004C5E70 File Offset: 0x004C4070
		public void CopyTo(SPAuditEntry[] array, int index)
		{
			if (array.Rank != 1 || this.Count + index > array.Length)
			{
				throw new ArgumentException(SPResource.GetString("AuditingArgumentException", new object[] { "array", "CopyTo" }));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array[index + i] = this.ItemAtIndex(i) as SPAuditEntry;
			}
		}

		// Token: 0x0600BC50 RID: 48208 RVA: 0x004C5EDD File Offset: 0x004C40DD
		internal override void Undirty()
		{
			this.EnsureAuditData();
		}

		// Token: 0x0600BC51 RID: 48209 RVA: 0x004C5EE8 File Offset: 0x004C40E8
		private void EnsureAuditData()
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			if (this.m_UseUnifiedAuditStoreForReporting)
			{
				this.EnsureAuditDataFromUnifiedAuditing();
			}
			else
			{
				this.EnsureAuditDataFromContentDB();
			}
			stopwatch.Stop();
			ULS.SendTraceTag(36233502U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully Auditing Generated report[{0}]. isUnifiedEvent:{1}, timeElapsed(ms):{2}, recordEntry{3}", new object[]
			{
				this.m_query.Site.SiteId.ToString(),
				this.m_UseUnifiedAuditStoreForReporting,
				stopwatch.ElapsedMilliseconds,
				this.alEntries.Count
			});
		}

		// Token: 0x0600BC52 RID: 48210 RVA: 0x004C5F8C File Offset: 0x004C418C
		private void EnsureAuditDataFromContentDB()
		{
			if (!this.m_fNeedToFetch)
			{
				return;
			}
			if (this.m_query.RowLimit == 0U || this.m_query.RowLimit > 2147483647U)
			{
				throw new ArgumentException(SPResource.GetString("AuditingQueryRowLimitOutOfRange", new object[0]));
			}
			if (this.m_query.HasMoreItems == false)
			{
				throw new InvalidOperationException();
			}
			if (!this.m_query.Site.RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			bool flag = this.m_query.RowLimit < 2147483647U;
			int num;
			int num2;
			if (flag)
			{
				num = (int)this.m_query.RowLimit;
				num2 = num + 1;
			}
			else
			{
				num2 = (int)this.m_query.RowLimit;
				num = num2;
			}
			StringBuilder stringBuilder = null;
			if (this.m_query.IsSetEvents)
			{
				List<SPAuditEventType> events = this.m_query.Events;
				stringBuilder = new StringBuilder(events.Count * 11);
				for (int i = 0; i < events.Count; i++)
				{
					stringBuilder.Append(((int)events[i]).ToString(CultureInfo.InvariantCulture));
					if (i < events.Count - 1)
					{
						stringBuilder.Append(",");
					}
				}
			}
			int? num3 = new int?(num2);
			Guid? guid = new Guid?(this.m_query.Site.ID);
			DateTime? dateTime = (this.m_query.IsSetStartTime ? new DateTime?(this.m_query.StartTime) : null);
			DateTime? dateTime2 = (this.m_query.IsSetEndTime ? new DateTime?(this.m_query.EndTime) : null);
			string text = (this.m_query.IsSetEvents ? stringBuilder.ToString() : null);
			int? num4 = (this.m_query.IsSetUser ? new int?(this.m_query.User) : null);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAuditEntries(num3, guid, this.m_query.IsSetListItemId ? new Guid?(this.m_query.ListItemId) : null, dateTime, dateTime2, text, num4, (!this.m_query.IsSetListItemId && this.m_query.IsSetListId) ? this.m_query.DirName : null))
			{
				using (SqlDataReader sqlDataReader = this.m_query.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					DateTime dateTime3 = DateTime.MaxValue;
					while (sqlDataReader.Read())
					{
						SPAuditEntry spauditEntry = SPAuditEntryCollection.ParseDataReaderRow(sqlDataReader);
						if (this.alEntries.Count < num)
						{
							this.alEntries.Add(spauditEntry);
						}
						else
						{
							if (!flag)
							{
								break;
							}
							if (this.alEntries[0].Occurred == spauditEntry.Occurred)
							{
								throw new ArgumentException("RowLimit");
							}
							int num5 = this.alEntries.Count - 1;
							while (this.alEntries[num5].Occurred == spauditEntry.Occurred)
							{
								this.alEntries.RemoveAt(num5);
								num5--;
							}
							dateTime3 = this.alEntries[num5].Occurred;
							break;
						}
					}
					if (flag)
					{
						this.m_query.SetHasMoreItemsForNextStart(dateTime3 < DateTime.MaxValue, dateTime3);
					}
				}
			}
			this.m_fNeedToFetch = false;
		}

		// Token: 0x0600BC53 RID: 48211 RVA: 0x004C6340 File Offset: 0x004C4540
		private static SPAuditEntry ParseDataReaderRow(SqlDataReader dr)
		{
			return new SPAuditEntry(dr.GetGuid(0), dr.GetGuid(1), (SPAuditItemType)dr.GetInt16(2), dr.IsDBNull(3) ? (-1) : dr.GetInt32(3), dr.IsDBNull(4) ? null : dr.GetString(4), dr.IsDBNull(5) ? null : dr.GetString(5), dr.IsDBNull(6) ? null : dr.GetString(6), dr.IsDBNull(7) ? SPAuditLocationType.Invalid : ((SPAuditLocationType)dr.GetByte(7)), dr.GetDateTime(8), (SPAuditEventType)dr.GetInt32(9), dr.IsDBNull(10) ? null : dr.GetString(10), (SPAuditEventSource)dr.GetByte(11), dr.IsDBNull(12) ? null : dr.GetString(12), dr.IsDBNull(13) ? null : dr.GetString(13), dr.IsDBNull(14) ? null : new int?(dr.GetInt32(14)));
		}

		// Token: 0x0600BC54 RID: 48212 RVA: 0x004C6440 File Offset: 0x004C4640
		private void EnsureAuditDataFromUnifiedAuditing()
		{
			if (!this.m_fNeedToFetch)
			{
				return;
			}
			if (this.m_query.RowLimit == 0U || this.m_query.RowLimit > 2147483647U)
			{
				throw new ArgumentException(SPResource.GetString("AuditingQueryRowLimitOutOfRange", new object[0]));
			}
			if (this.m_query.HasMoreItems == false)
			{
				throw new InvalidOperationException();
			}
			if (!this.m_query.Site.RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			StringBuilder stringBuilder = null;
			if (this.m_query.IsSetEvents)
			{
				List<SPAuditEventType> events = this.m_query.Events;
				stringBuilder = new StringBuilder(events.Count * 32);
				for (int i = 0; i < events.Count; i++)
				{
					for (int j = 0; j < SPLegacyToUnifiedAuditEventConvertor.Instance.GetSharePointAuditOperation(events[i]).Length; j++)
					{
						stringBuilder.Append(SPLegacyToUnifiedAuditEventConvertor.Instance.GetSharePointAuditOperation(events[i])[j].ToString(CultureInfo.InvariantCulture));
						stringBuilder.Append(",");
					}
				}
			}
			else
			{
				stringBuilder = new StringBuilder(512);
				foreach (KeyValuePair<SPAuditEventType, SharePointAuditOperation[]> keyValuePair in SPLegacyToUnifiedAuditEventConvertor.AuditEventToAuditOperationMap)
				{
					foreach (SharePointAuditOperation sharePointAuditOperation in keyValuePair.Value)
					{
						stringBuilder.Append(sharePointAuditOperation.ToString(CultureInfo.InvariantCulture));
						stringBuilder.Append(",");
					}
				}
			}
			string text = stringBuilder.ToString().TrimEnd(new char[] { ',' });
			uint num = 0U;
			if (text.Length > 0)
			{
				num = this.FetchUnifiedAuditRecords(text);
			}
			ULS.SendTraceTag(36233503U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "EnsureAuditDataFromUnifiedAuditing[{0}] Ready to fetch auditREcords from UnifiedAuditing. Events:{1}; QueryEventCount:{2}; RecordsFetched:{3}", new object[]
			{
				this.m_query.Site.SiteId.ToString(),
				text,
				this.m_query.Events.Count,
				num
			});
			this.m_fNeedToFetch = false;
		}

		// Token: 0x0600BC55 RID: 48213 RVA: 0x004C66A8 File Offset: 0x004C48A8
		private uint FetchUnifiedAuditRecords(string eventsStr)
		{
			if ((DateTime.UtcNow - this.m_query.StartTime).Days > 90)
			{
				this.m_query.SetRangeStart(DateTime.UtcNow - TimeSpan.FromDays(90.0));
			}
			Guid siteId = this.m_query.Site.SiteId;
			if (Guid.Empty.Equals(this.m_query.Site.SiteId) || this.m_query.StartTime >= this.m_query.EndTime)
			{
				throw new ArgumentException("FetchUnifiedAuditRecords: Invalid argument");
			}
			uint num = this.m_query.RowLimit;
			UnifiedQueryRecordDataSetCommand unifiedQueryRecordDataSetCommand = new UnifiedQueryRecordDataSetCommand(false);
			SPUserIdentityHelper spuserIdentityHelper = new SPUserIdentityHelper(this.m_query.Site.RootWeb.Users);
			string text = (this.m_query.IsSetUser ? this.m_query.Site.RootWeb.Users.GetByID(this.m_query.User).Email : "");
			HashSet<string> hashSet = new HashSet<string>();
			uint num2 = 0U;
			DateTime dateTime = this.m_query.EndTime;
			DateTime dateTime2 = this.m_query.EndTime;
			SPServiceContext spserviceContext = SPServiceContext.Current;
			string text2;
			if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(spserviceContext, out text2))
			{
				text2 = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(spserviceContext);
			}
			ICredentials credentials = SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, null, text2);
			bool flag;
			uint num3;
			do
			{
				flag = false;
				num3 = 0U;
				string text3 = Guid.NewGuid().ToString();
				dateTime = dateTime2;
				uint num4 = 0U;
				uint num6;
				do
				{
					uint num5 = 0U;
					DateTime minValue = DateTime.MinValue;
					string unifiedAuditQueryString = UnifiedAuditingUtility.GetUnifiedAuditQueryString(this.m_query.Site.SiteId.ToString(), eventsStr, this.m_query.IsSetListItemId ? this.m_query.ListItemId.ToString() : (this.m_query.IsSetListId ? this.m_query.DirName : null), text3, unifiedQueryRecordDataSetCommand.SessionCommand, this.m_query.StartTime, dateTime, text, (num > unifiedQueryRecordDataSetCommand.OptimalQueryPageSize) ? unifiedQueryRecordDataSetCommand.OptimalQueryPageSize : num);
					num6 = this.FetchUnifiedAuditRecordsInternal(unifiedAuditQueryString, credentials, spuserIdentityHelper, hashSet, out minValue, out num5);
					num -= num6;
					if (num3 == 0U)
					{
						num4 = num5;
					}
					if (num6 > 0U)
					{
						dateTime2 = minValue;
					}
					num3 += num6;
				}
				while (num6 != 0U);
				if (num4 > num3)
				{
					flag = true;
				}
				num2 += num3;
				ULS.SendTraceTag(36233504U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully parsed UnifiedXML[session] Site{0}: ResultCountFromXML{1}, TotalSessionResult:{2}, hasMoreData:{3}, lastSessionEndTime:{4}", new object[]
				{
					this.m_query.Site.SiteId.ToString(),
					num4,
					num3,
					flag,
					dateTime2.ToString()
				});
			}
			while (num3 > 0U && num > 0U && flag && dateTime2 != DateTime.MinValue);
			this.m_query.SetHasMoreItemsForNextEndLimit(flag && dateTime2 > this.m_query.StartTime, dateTime2);
			return num2;
		}

		// Token: 0x0600BC56 RID: 48214 RVA: 0x004C6A04 File Offset: 0x004C4C04
		private uint FetchUnifiedAuditRecordsInternal(string queryString, ICredentials appCredentials, SPUserIdentityHelper idHelper, HashSet<string> recordSet, out DateTime lastSessionEndTime, out uint resultCount)
		{
			uint num = 0U;
			lastSessionEndTime = DateTime.MinValue;
			resultCount = 0U;
			Stopwatch stopwatch = new Stopwatch();
			long num2 = 0L;
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://outlook.office365.com/psws/service.svc/UnifiedAuditLog?" + queryString);
			HttpWebResponse response = null;
			request.PreAuthenticate = true;
			request.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			request.Credentials = appCredentials;
			stopwatch.Start();
			UnifiedAuditingUtility.WebRequestWithRetry(delegate
			{
				response = (HttpWebResponse)request.GetResponse();
			});
			num2 = stopwatch.ElapsedMilliseconds;
			stopwatch.Restart();
			if (response.ContentLength <= 0L)
			{
				return 0U;
			}
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				xmlDocument.Load(response.GetResponseStream());
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("content");
				int count = elementsByTagName.Count;
				foreach (object obj in elementsByTagName)
				{
					XmlElement xmlElement = (XmlElement)obj;
					if (xmlElement.HasChildNodes)
					{
						foreach (object obj2 in xmlElement.ChildNodes)
						{
							XmlElement xmlElement2 = (XmlElement)obj2;
							if (!xmlElement2.HasChildNodes)
							{
								break;
							}
							num += 1U;
							string text = null;
							string text2 = null;
							string text3 = null;
							foreach (object obj3 in xmlElement2)
							{
								XmlElement xmlElement3 = (XmlElement)obj3;
								string name;
								if ((name = xmlElement3.Name) != null)
								{
									if (!(name == "d:Identity"))
									{
										if (!(name == "d:RecordType"))
										{
											if (!(name == "d:AuditData"))
											{
												if (!(name == "d:CreationDate"))
												{
													if (name == "d:ResultCount")
													{
														if ((ulong)num == (ulong)((long)count))
														{
															uint.TryParse(xmlElement3.InnerText, out resultCount);
														}
													}
												}
												else if ((ulong)num == (ulong)((long)count))
												{
													DateTime.TryParse(xmlElement3.InnerText, out lastSessionEndTime);
												}
											}
											else
											{
												text = xmlElement3.InnerText;
											}
										}
										else
										{
											text2 = xmlElement3.InnerText;
										}
									}
									else
									{
										text3 = xmlElement3.InnerText;
									}
								}
							}
							if (!recordSet.Contains(text3))
							{
								recordSet.Add(text3);
								SPAuditEntry spauditEntryFromUnifiedAuditJSON = UnifiedAuditingUtility.GetSPAuditEntryFromUnifiedAuditJSON(text, text2, idHelper);
								if (spauditEntryFromUnifiedAuditJSON != null)
								{
									this.alEntries.Add(spauditEntryFromUnifiedAuditJSON);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36233505U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "FetchUnifiedAuditRecordsInternal Exception while parsingUnifiedLogs: Site{0}: resultInPage{1}, ContentLength:{2}, ElapsedTime(ms):{3} Exception:{4}", new object[]
				{
					this.m_query.Site.SiteId.ToString(),
					num,
					response.ContentLength,
					stopwatch.ElapsedMilliseconds,
					ex.ToString()
				});
				throw;
			}
			ULS.SendTraceTag(36233506U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully parsed UnifiedXML[Page] Site{0}: resultInPage{1}, httpRequestTime(ms):{2}, ParseTime(ms):{3}", new object[]
			{
				this.m_query.Site.SiteId.ToString(),
				num,
				num2,
				stopwatch.ElapsedMilliseconds
			});
			return num;
		}

		// Token: 0x0600BC57 RID: 48215 RVA: 0x004C6E00 File Offset: 0x004C5000
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("<AuditData>");
			for (int i = 0; i < this.alEntries.Count; i++)
			{
				stringBuilder.Append(this.alEntries[i].ToString());
			}
			stringBuilder.Append("</AuditData>");
			return stringBuilder.ToString();
		}

		// Token: 0x04006F1B RID: 28443
		private const string O365UnifiedAuditingURL = "https://outlook.office365.com/psws/service.svc/UnifiedAuditLog";

		// Token: 0x04006F1C RID: 28444
		private const int MaxDaysForUnifiedAuditLogQuery = 90;

		// Token: 0x04006F1D RID: 28445
		private bool m_fNeedToFetch;

		// Token: 0x04006F1E RID: 28446
		private SPAuditQuery m_query;

		// Token: 0x04006F1F RID: 28447
		private bool m_UseUnifiedAuditStoreForReporting;

		// Token: 0x04006F20 RID: 28448
		private List<SPAuditEntry> alEntries;
	}
}
