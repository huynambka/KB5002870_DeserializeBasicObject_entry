using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Session
{
	// Token: 0x02001EFA RID: 7930
	internal class SPSiteSessionStore : ISiteSessionStore
	{
		// Token: 0x06013A94 RID: 80532 RVA: 0x0079F6F8 File Offset: 0x0079D8F8
		internal SPSiteSessionStore(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (site.ContentDatabase == null)
			{
				throw new ArgumentException("site.ContentDatabase is null");
			}
			this._database = site.ContentDatabase;
			this.siteCollectionId = site.ID;
			if (site.SiteSubscription != null)
			{
				this._siteSubscriptionId = site.SiteSubscription.Id;
			}
		}

		// Token: 0x06013A95 RID: 80533 RVA: 0x0079F770 File Offset: 0x0079D970
		public void Remove(ISiteSession siteSession)
		{
			if (siteSession == null)
			{
				throw new ArgumentNullException("siteSession");
			}
			if (string.IsNullOrEmpty(siteSession.SessionId))
			{
				throw new ArgumentOutOfRangeException("siteSession.SessionId");
			}
			if (siteSession.SiteId != this.siteCollectionId)
			{
				throw new ArgumentOutOfRangeException("siteSession.SiteId");
			}
			if (!this._database.SupportsSiteSession)
			{
				throw new NotSupportedException();
			}
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteSiteSession(new Guid?(siteSession.SiteId), siteSession.SessionId))
				{
					this._database.SqlSession.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new SPException("Unexpected return code while deleting site session in site collection.", spsqlCommand.ReturnValue);
					}
					ULS.SendTraceTag(23081306U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: site session '{0}' was deleted succesfully in site collection {1}.", new object[] { siteSession.SessionId, this.siteCollectionId });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23081307U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not delete site session '{0}' in site collection {1}: Exception {2}.", new object[] { siteSession.SessionId, this.siteCollectionId, ex });
				throw;
			}
		}

		// Token: 0x06013A96 RID: 80534 RVA: 0x0079F8C0 File Offset: 0x0079DAC0
		public void RemoveFromAllSessions(SiteSessionItemCategory category, Guid key)
		{
			if (!this._database.SupportsSiteSession)
			{
				throw new NotSupportedException();
			}
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RemoveValueFromSiteSessions(new Guid?(this.siteCollectionId), new byte?((byte)category), new Guid?(key)))
				{
					this._database.SqlSession.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new SPException("Unexpected return code while RemoveFromAllSessions.", spsqlCommand.ReturnValue);
					}
					ULS.SendTraceTag(23081308U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: item [category={0}, key={1}] was deleted succesfully from all sessions in site collection {2}.", new object[] { category, key, this.siteCollectionId });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23081309U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not RemoveFromAllSessions in site collection {0}: Exception {1}.", new object[] { this.siteCollectionId, ex });
				throw;
			}
		}

		// Token: 0x06013A97 RID: 80535 RVA: 0x0079F9D4 File Offset: 0x0079DBD4
		public void Set(ISiteSession siteSession)
		{
			if (siteSession == null)
			{
				throw new ArgumentNullException("siteSession");
			}
			if (string.IsNullOrEmpty(siteSession.SessionId))
			{
				throw new ArgumentOutOfRangeException("siteSession.SessionId");
			}
			if (siteSession.SiteId != this.siteCollectionId)
			{
				throw new ArgumentOutOfRangeException("siteSession.SiteId");
			}
			if (!this._database.SupportsSiteSession)
			{
				throw new NotSupportedException();
			}
			try
			{
				int? num = null;
				if (!SPKillSwitch.IsActivated(new Guid("8D1623A9-CA06-40B5-9BE3-3B83D7C20F99"), "9/22/2017", "SiteSessionsDailyLimit Support") && this._database.StoredProceduresSchemaVersion > new Version("16.0.248.0"))
				{
					num = new int?(this.SiteSessionsDailyLimit);
				}
				SPStoredProceduresContent.tvpArrayOfSessionItems tvpArrayOfSessionItems;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetSiteSession(new Guid?(siteSession.SiteId), siteSession.SessionId, new DateTime?(siteSession.Expiration), out tvpArrayOfSessionItems, num))
				{
					foreach (ISiteSessionItem siteSessionItem in siteSession.Items)
					{
						tvpArrayOfSessionItems.Add((byte)siteSessionItem.Category, siteSessionItem.Key, new int?(siteSessionItem.IntValue), (siteSessionItem.Expiration != null) ? siteSessionItem.Expiration : null);
					}
					this._database.SqlSession.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						if (returnValue != 1816)
						{
							throw new SPException("Unexpected return code while setting site session.", spsqlCommand.ReturnValue);
						}
						ULS.SendTraceTag(24933469U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: New site sessions are over daily limit [{2}] in site collection {0}. Could not create new site session {1}.", new object[] { this.siteCollectionId, siteSession.SessionId, this.SiteSessionsDailyLimit });
						throw new SPException("New site sessions are over daily limit in the site collection.", -2147023080);
					}
					else
					{
						ULS.SendTraceTag(23081310U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: site session '{0}' was added / updated succesfully in site collection {1}.", new object[] { siteSession.SessionId, this.siteCollectionId });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23081311U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not set site session '{0}' in site collection {1}: Exception {2}.", new object[] { siteSession.SessionId, this.siteCollectionId, ex });
				throw;
			}
		}

		// Token: 0x06013A98 RID: 80536 RVA: 0x0079FC8C File Offset: 0x0079DE8C
		public bool TryGet(string sessionId, out ISiteSession siteSession)
		{
			siteSession = null;
			if (string.IsNullOrEmpty(sessionId))
			{
				throw new ArgumentOutOfRangeException("sessionId");
			}
			if (!this._database.SupportsSiteSession)
			{
				throw new NotSupportedException();
			}
			bool flag;
			try
			{
				SqlParameter sqlParameter;
				SqlParameter sqlParameter2;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_getSiteSession(new Guid?(this.siteCollectionId), sessionId, out sqlParameter, out sqlParameter2))
				{
					using (SqlDataReader sqlDataReader = this._database.SqlSession.ExecuteReader(spsqlCommand, true))
					{
						siteSession = new SPSiteSession(this.siteCollectionId, sessionId, DateTime.UtcNow);
						if (sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								SPSessionItem spsessionItem = new SPSessionItem();
								spsessionItem.Category = (SiteSessionItemCategory)sqlDataReader.GetByte(0);
								spsessionItem.Key = sqlDataReader.GetGuid(1);
								spsessionItem.IntValue = (sqlDataReader.IsDBNull(2) ? spsessionItem.IntValue : sqlDataReader.GetInt32(2));
								if (!sqlDataReader.IsDBNull(3))
								{
									DateTime dateTime = sqlDataReader.GetDateTime(3);
									spsessionItem.Expiration = new DateTime?(DateTime.SpecifyKind(dateTime, DateTimeKind.Utc));
								}
								siteSession.Set(spsessionItem);
							}
						}
					}
					if ((bool)sqlParameter2.Value)
					{
						DateTime dateTime2 = (DateTime)sqlParameter.Value;
						siteSession.Expiration = DateTime.SpecifyKind(dateTime2, DateTimeKind.Utc);
						ULS.SendTraceTag(23081312U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: site session '{0}' was loaded succesfully in site collection {1}.", new object[] { sessionId, this.siteCollectionId });
						flag = true;
					}
					else
					{
						siteSession = null;
						ULS.SendTraceTag(23081313U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "No existing site session '{0}' in site collection {1}.", new object[] { sessionId, this.siteCollectionId });
						flag = false;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23081314U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not get site session '{0}' in site collection {1}: Exception {2}.", new object[] { sessionId, this.siteCollectionId, ex });
				throw;
			}
			return flag;
		}

		// Token: 0x06013A99 RID: 80537 RVA: 0x0079FECC File Offset: 0x0079E0CC
		public void Merge(ISiteSessionMeta siteSessionMeta, IEnumerable<ISiteSessionItem> itemsToBeUpdated, IEnumerable<ISiteSessionItem> itemsToBeDeleted)
		{
			if (siteSessionMeta == null)
			{
				throw new ArgumentNullException("sessionId");
			}
			if (string.IsNullOrEmpty(siteSessionMeta.SessionId))
			{
				throw new ArgumentOutOfRangeException("siteSession.SessionId");
			}
			if (siteSessionMeta.SiteId != this.siteCollectionId)
			{
				throw new ArgumentOutOfRangeException("siteSession.SiteId");
			}
			try
			{
				SPStoredProceduresContent.tvpArrayOfSessionItems tvpArrayOfSessionItems;
				SPStoredProceduresContent.tvpArrayOfSessionItems tvpArrayOfSessionItems2;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_MergeSiteSession(new Guid?(siteSessionMeta.SiteId), siteSessionMeta.SessionId, new DateTime?(siteSessionMeta.Expiration), new int?(this.SiteSessionsDailyLimit), out tvpArrayOfSessionItems, out tvpArrayOfSessionItems2))
				{
					if (itemsToBeUpdated != null)
					{
						foreach (ISiteSessionItem siteSessionItem in itemsToBeUpdated)
						{
							tvpArrayOfSessionItems.Add((byte)siteSessionItem.Category, siteSessionItem.Key, new int?(siteSessionItem.IntValue), (siteSessionItem.Expiration != null) ? siteSessionItem.Expiration : null);
						}
					}
					if (itemsToBeDeleted != null)
					{
						foreach (ISiteSessionItem siteSessionItem2 in itemsToBeDeleted)
						{
							tvpArrayOfSessionItems2.Add((byte)siteSessionItem2.Category, siteSessionItem2.Key, new int?(siteSessionItem2.IntValue), (siteSessionItem2.Expiration != null) ? siteSessionItem2.Expiration : null);
						}
					}
					this._database.SqlSession.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						if (returnValue != 1816)
						{
							throw new SPException("Unexpected return code while setting site session.", spsqlCommand.ReturnValue);
						}
						ULS.SendTraceTag(34092179U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: New site sessions are over daily limit [{2}] in site collection {0}. Could not create new site session {1}.", new object[] { this.siteCollectionId, siteSessionMeta.SessionId, this.SiteSessionsDailyLimit });
						throw new SPException("New site sessions are over daily limit in the site collection.", -2147023080);
					}
					else
					{
						ULS.SendTraceTag(34092178U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: site session '{0}' was merged succesfully in site collection {1}.", new object[] { siteSessionMeta.SessionId, this.siteCollectionId });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34092180U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not merge to site session '{0}' in site collection {1}: Exception {2}.", new object[] { siteSessionMeta.SessionId, this.siteCollectionId, ex });
				throw;
			}
		}

		// Token: 0x17005F1F RID: 24351
		// (get) Token: 0x06013A9A RID: 80538 RVA: 0x007A01B8 File Offset: 0x0079E3B8
		internal int SiteSessionsDailyLimit
		{
			get
			{
				if (this._siteSessionsDailyLimit == null)
				{
					this._siteSessionsDailyLimit = new int?(10000);
					if (this._siteSubscriptionId != null)
					{
						try
						{
							SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(this._siteSubscriptionId);
							int num;
							if (settings.TryGetProperty("SiteSessionsDailyLimit", out num))
							{
								this._siteSessionsDailyLimit = new int?(num);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(24933470U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not get SiteSessionsDailyLimit from SPSiteSubscriptionSettings. Site collection: {0}: Exception: {1}.", new object[]
							{
								this.siteCollectionId,
								ex.ToString()
							});
						}
					}
				}
				return this._siteSessionsDailyLimit.Value;
			}
		}

		// Token: 0x17005F20 RID: 24352
		// (get) Token: 0x06013A9B RID: 80539 RVA: 0x007A026C File Offset: 0x0079E46C
		internal bool SupportsMerge
		{
			get
			{
				return !SPKillSwitch.IsActivated(new Guid("96853974-C58A-419F-8F2A-DC0B9244B8A0"), "12/15/2017", "SiteSessions Supports Merge") && this._database.StoredProceduresSchemaVersion > new Version("16.0.270.0");
			}
		}

		// Token: 0x0400CCDC RID: 52444
		private const int SPSITESESSIONS_DAILYLIMIT_DEFAULT = 10000;

		// Token: 0x0400CCDD RID: 52445
		internal const string SiteSessionsDailyLimitPropertyName = "SiteSessionsDailyLimit";

		// Token: 0x0400CCDE RID: 52446
		private SPContentDatabase _database;

		// Token: 0x0400CCDF RID: 52447
		private Guid siteCollectionId = Guid.Empty;

		// Token: 0x0400CCE0 RID: 52448
		private SPSiteSubscriptionIdentifier _siteSubscriptionId;

		// Token: 0x0400CCE1 RID: 52449
		private int? _siteSessionsDailyLimit;

		// Token: 0x02001EFB RID: 7931
		private enum SessionItemFields
		{
			// Token: 0x0400CCE3 RID: 52451
			Category,
			// Token: 0x0400CCE4 RID: 52452
			Name,
			// Token: 0x0400CCE5 RID: 52453
			IntValue,
			// Token: 0x0400CCE6 RID: 52454
			Expiration
		}
	}
}
