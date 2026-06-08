using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001486 RID: 5254
	internal class SPFileVersionEventDataAccessor
	{
		// Token: 0x0600D4C4 RID: 54468 RVA: 0x00544E94 File Offset: 0x00543094
		internal SPFileVersionEventDataAccessor(SPFile file)
		{
			this.m_file = file;
		}

		// Token: 0x170040F9 RID: 16633
		// (get) Token: 0x0600D4C5 RID: 54469 RVA: 0x00544EA3 File Offset: 0x005430A3
		private Guid SiteId
		{
			get
			{
				return this.m_file.Web.Site.ID;
			}
		}

		// Token: 0x170040FA RID: 16634
		// (get) Token: 0x0600D4C6 RID: 54470 RVA: 0x00544EBA File Offset: 0x005430BA
		private Guid DocId
		{
			get
			{
				return this.m_file.UniqueId;
			}
		}

		// Token: 0x170040FB RID: 16635
		// (get) Token: 0x0600D4C7 RID: 54471 RVA: 0x00544EC7 File Offset: 0x005430C7
		private SqlSession SqlSession
		{
			get
			{
				return this.m_file.Web.Site.SqlSession;
			}
		}

		// Token: 0x0600D4C8 RID: 54472 RVA: 0x005451AC File Offset: 0x005433AC
		internal List<SPFileVersionEvent> GetVersionEvents()
		{
			if (this.m_eventCache == null)
			{
				this.m_eventCache = new List<SPFileVersionEvent>();
				this.RunWithVersionCheck(delegate
				{
					try
					{
						using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPFileVersionEvent_GetVersionEvents", TaggingUtilities.ReserveTag(19686924U), TaggingUtilities.ReserveTag(19686925U), TaggingUtilities.ReserveTag(19686926U), SPLogType.Engagement, null))
						{
							int num = 0;
							int num2 = 0;
							int num3 = 0;
							do
							{
								num = 0;
								using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocVersionEvents(new Guid?(this.SiteId), new Guid?(this.DocId), new int?(num2), new int?(num3), new int?(1000)))
								{
									using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
									{
										while (sqlDataReader.Read())
										{
											num++;
											int @int = sqlDataReader.GetInt32(2);
											int int2 = sqlDataReader.GetInt32(3);
											short int3 = sqlDataReader.GetInt16(4);
											num2 = Math.Max(num2, @int);
											num3 = Math.Max(num3, int2);
											SPFileVersionEventType spfileVersionEventType = (SPFileVersionEventType)int3;
											SPFileVersionEventType spfileVersionEventType2 = spfileVersionEventType;
											switch (spfileVersionEventType2)
											{
											case SPFileVersionEventType.Share:
											case SPFileVersionEventType.Rename:
											case SPFileVersionEventType.Restore:
												break;
											default:
												if (spfileVersionEventType2 != SPFileVersionEventType.FromClient)
												{
													ULS.SendTraceTag(5904477U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unrecognized version event type value {0} for file {1}.", new object[] { int3, this.m_file });
													continue;
												}
												break;
											}
											DateTime dateTime = new DateTime(sqlDataReader.GetDateTime(5).Ticks, DateTimeKind.Utc);
											int int4 = sqlDataReader.GetInt32(6);
											this.m_eventCache.Add(new SPFileVersionEvent(int2, this.m_file, @int, spfileVersionEventType, int4, dateTime));
										}
									}
								}
							}
							while (num == 1000);
							spreliabilityMonitor.Success(new Dictionary<string, object> { 
							{
								"count",
								this.m_eventCache.Count
							} });
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(5904478U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to get version events of file {0} in {1}. Error: {2}", new object[]
						{
							this.DocId,
							this.m_file.Web,
							ex.ToString()
						});
					}
					this.m_eventCache.Sort(delegate(SPFileVersionEvent evt1, SPFileVersionEvent evt2)
					{
						if (evt1.ID < evt2.ID)
						{
							return -1;
						}
						if (evt1.ID > evt2.ID)
						{
							return 1;
						}
						return 0;
					});
				});
			}
			return this.m_eventCache;
		}

		// Token: 0x0600D4C9 RID: 54473 RVA: 0x0054533C File Offset: 0x0054353C
		internal void AddVersionEvent(SPFileVersionEvent versionEvent)
		{
			if (versionEvent == null)
			{
				throw new ArgumentNullException("versionEvent");
			}
			this.RunWithVersionCheck(delegate
			{
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				try
				{
					guid = this.SiteId;
					guid2 = this.DocId;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddDocVersionEvent(new Guid?(this.SiteId), new Guid?(this.DocId), new int?((int)versionEvent.Type), new int?(versionEvent.UserId), new DateTime?(versionEvent.Time), new int?(versionEvent.VersionId)))
					{
						this.SqlSession.ExecuteNonQuery(spsqlCommand);
						if (spsqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(spsqlCommand.ReturnValue);
						}
					}
					this.InvalidateCache();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5904479U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Failed to add {0} for file {1} in {2}. Error: {3}", new object[]
					{
						versionEvent.ToString(),
						guid2,
						guid,
						ex.ToString()
					});
				}
			});
		}

		// Token: 0x0600D4CA RID: 54474 RVA: 0x00545384 File Offset: 0x00543584
		private void RunWithVersionCheck(Action action)
		{
			if (!this.m_file.Web.Site.ContentDatabase.SupportsDocVersionEvents)
			{
				string text = "Current content database has not been upgraded to required version to support file version events.";
				ULS.SendTraceTag(5904480U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
				return;
			}
			action();
		}

		// Token: 0x0600D4CB RID: 54475 RVA: 0x005453CC File Offset: 0x005435CC
		private void InvalidateCache()
		{
			this.m_eventCache = null;
		}

		// Token: 0x0400869F RID: 34463
		private SPFile m_file;

		// Token: 0x040086A0 RID: 34464
		private List<SPFileVersionEvent> m_eventCache;

		// Token: 0x02001487 RID: 5255
		private enum AllDocVersionEventsTableColumn
		{
			// Token: 0x040086A3 RID: 34467
			SiteId,
			// Token: 0x040086A4 RID: 34468
			DocId,
			// Token: 0x040086A5 RID: 34469
			UIVersion,
			// Token: 0x040086A6 RID: 34470
			Id,
			// Token: 0x040086A7 RID: 34471
			Type,
			// Token: 0x040086A8 RID: 34472
			Time,
			// Token: 0x040086A9 RID: 34473
			UserId
		}
	}
}
