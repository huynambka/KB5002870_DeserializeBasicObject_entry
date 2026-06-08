using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Session;

internal class SPSiteSessionStore : ISiteSessionStore
{
	private enum SessionItemFields
	{
		Category,
		Name,
		IntValue,
		Expiration
	}

	private const int SPSITESESSIONS_DAILYLIMIT_DEFAULT = 10000;

	internal const string SiteSessionsDailyLimitPropertyName = "SiteSessionsDailyLimit";

	private SPContentDatabase _database;

	private Guid siteCollectionId = Guid.Empty;

	private SPSiteSubscriptionIdentifier _siteSubscriptionId;

	private int? _siteSessionsDailyLimit;

	internal int SiteSessionsDailyLimit
	{
		get
		{
			if (!_siteSessionsDailyLimit.HasValue)
			{
				_siteSessionsDailyLimit = 10000;
				if (_siteSubscriptionId != null)
				{
					try
					{
						SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(_siteSubscriptionId);
						if (settings.TryGetProperty("SiteSessionsDailyLimit", out int value))
						{
							_siteSessionsDailyLimit = value;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24933470u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not get SiteSessionsDailyLimit from SPSiteSubscriptionSettings. Site collection: {0}: Exception: {1}.", siteCollectionId, ex.ToString());
					}
				}
			}
			return _siteSessionsDailyLimit.Value;
		}
	}

	internal bool SupportsMerge
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("96853974-C58A-419F-8F2A-DC0B9244B8A0"), "12/15/2017", "SiteSessions Supports Merge"))
			{
				return _database.StoredProceduresSchemaVersion > new Version("16.0.270.0");
			}
			return false;
		}
	}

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
		_database = site.ContentDatabase;
		siteCollectionId = site.ID;
		if (site.SiteSubscription != null)
		{
			_siteSubscriptionId = site.SiteSubscription.Id;
		}
	}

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
		if (siteSession.SiteId != siteCollectionId)
		{
			throw new ArgumentOutOfRangeException("siteSession.SiteId");
		}
		if (!_database.SupportsSiteSession)
		{
			throw new NotSupportedException();
		}
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteSiteSession(siteSession.SiteId, siteSession.SessionId);
			_database.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				ULS.SendTraceTag(23081306u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: site session '{0}' was deleted succesfully in site collection {1}.", siteSession.SessionId, siteCollectionId);
				return;
			}
			throw new SPException("Unexpected return code while deleting site session in site collection.", sPSqlCommand.ReturnValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23081307u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not delete site session '{0}' in site collection {1}: Exception {2}.", siteSession.SessionId, siteCollectionId, ex);
			throw;
		}
	}

	public void RemoveFromAllSessions(SiteSessionItemCategory category, Guid key)
	{
		if (!_database.SupportsSiteSession)
		{
			throw new NotSupportedException();
		}
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RemoveValueFromSiteSessions(siteCollectionId, (byte)category, key);
			_database.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				ULS.SendTraceTag(23081308u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: item [category={0}, key={1}] was deleted succesfully from all sessions in site collection {2}.", category, key, siteCollectionId);
				return;
			}
			throw new SPException("Unexpected return code while RemoveFromAllSessions.", sPSqlCommand.ReturnValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23081309u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not RemoveFromAllSessions in site collection {0}: Exception {1}.", siteCollectionId, ex);
			throw;
		}
	}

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
		if (siteSession.SiteId != siteCollectionId)
		{
			throw new ArgumentOutOfRangeException("siteSession.SiteId");
		}
		if (!_database.SupportsSiteSession)
		{
			throw new NotSupportedException();
		}
		try
		{
			int? sessionsLimit = null;
			if (!SPKillSwitch.IsActivated(new Guid("8D1623A9-CA06-40B5-9BE3-3B83D7C20F99"), "9/22/2017", "SiteSessionsDailyLimit Support") && _database.StoredProceduresSchemaVersion > new Version("16.0.248.0"))
			{
				sessionsLimit = SiteSessionsDailyLimit;
			}
			SPStoredProceduresContent.tvpArrayOfSessionItems SessionItems;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetSiteSession(siteSession.SiteId, siteSession.SessionId, siteSession.Expiration, out SessionItems, sessionsLimit);
			foreach (ISiteSessionItem item in siteSession.Items)
			{
				SessionItems.Add((byte)item.Category, item.Key, item.IntValue, item.Expiration.HasValue ? item.Expiration : ((DateTime?)null));
			}
			_database.SqlSession.ExecuteNonQuery(sPSqlCommand);
			switch (sPSqlCommand.ReturnValue)
			{
			case 0:
				ULS.SendTraceTag(23081310u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: site session '{0}' was added / updated succesfully in site collection {1}.", siteSession.SessionId, siteCollectionId);
				break;
			case 1816:
				ULS.SendTraceTag(24933469u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: New site sessions are over daily limit [{2}] in site collection {0}. Could not create new site session {1}.", siteCollectionId, siteSession.SessionId, SiteSessionsDailyLimit);
				throw new SPException("New site sessions are over daily limit in the site collection.", -2147023080);
			default:
				throw new SPException("Unexpected return code while setting site session.", sPSqlCommand.ReturnValue);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23081311u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not set site session '{0}' in site collection {1}: Exception {2}.", siteSession.SessionId, siteCollectionId, ex);
			throw;
		}
	}

	public bool TryGet(string sessionId, out ISiteSession siteSession)
	{
		siteSession = null;
		if (string.IsNullOrEmpty(sessionId))
		{
			throw new ArgumentOutOfRangeException("sessionId");
		}
		if (!_database.SupportsSiteSession)
		{
			throw new NotSupportedException();
		}
		try
		{
			SqlParameter SessionExpiration;
			SqlParameter SessionExists;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_getSiteSession(siteCollectionId, sessionId, out SessionExpiration, out SessionExists);
			using (SqlDataReader sqlDataReader = _database.SqlSession.ExecuteReader(sPSqlCommand, retryForDeadLock: true))
			{
				siteSession = new SPSiteSession(siteCollectionId, sessionId, DateTime.UtcNow);
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						SPSessionItem sPSessionItem = new SPSessionItem();
						sPSessionItem.Category = (SiteSessionItemCategory)sqlDataReader.GetByte(0);
						sPSessionItem.Key = sqlDataReader.GetGuid(1);
						sPSessionItem.IntValue = (sqlDataReader.IsDBNull(2) ? sPSessionItem.IntValue : sqlDataReader.GetInt32(2));
						if (!sqlDataReader.IsDBNull(3))
						{
							DateTime dateTime = sqlDataReader.GetDateTime(3);
							sPSessionItem.Expiration = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
						}
						siteSession.Set(sPSessionItem);
					}
				}
			}
			if ((bool)SessionExists.Value)
			{
				DateTime value = (DateTime)SessionExpiration.Value;
				siteSession.Expiration = DateTime.SpecifyKind(value, DateTimeKind.Utc);
				ULS.SendTraceTag(23081312u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: site session '{0}' was loaded succesfully in site collection {1}.", sessionId, siteCollectionId);
				return true;
			}
			siteSession = null;
			ULS.SendTraceTag(23081313u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "No existing site session '{0}' in site collection {1}.", sessionId, siteCollectionId);
			return false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23081314u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not get site session '{0}' in site collection {1}: Exception {2}.", sessionId, siteCollectionId, ex);
			throw;
		}
	}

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
		if (siteSessionMeta.SiteId != siteCollectionId)
		{
			throw new ArgumentOutOfRangeException("siteSession.SiteId");
		}
		try
		{
			SPStoredProceduresContent.tvpArrayOfSessionItems ItemsToBeUpdated;
			SPStoredProceduresContent.tvpArrayOfSessionItems ItemsToBeDeleted;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_MergeSiteSession(siteSessionMeta.SiteId, siteSessionMeta.SessionId, siteSessionMeta.Expiration, SiteSessionsDailyLimit, out ItemsToBeUpdated, out ItemsToBeDeleted);
			if (itemsToBeUpdated != null)
			{
				foreach (ISiteSessionItem item in itemsToBeUpdated)
				{
					ItemsToBeUpdated.Add((byte)item.Category, item.Key, item.IntValue, item.Expiration.HasValue ? item.Expiration : ((DateTime?)null));
				}
			}
			if (itemsToBeDeleted != null)
			{
				foreach (ISiteSessionItem item2 in itemsToBeDeleted)
				{
					ItemsToBeDeleted.Add((byte)item2.Category, item2.Key, item2.IntValue, item2.Expiration.HasValue ? item2.Expiration : ((DateTime?)null));
				}
			}
			_database.SqlSession.ExecuteNonQuery(sPSqlCommand);
			switch (sPSqlCommand.ReturnValue)
			{
			case 0:
				ULS.SendTraceTag(34092178u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPSiteSessionStore: site session '{0}' was merged succesfully in site collection {1}.", siteSessionMeta.SessionId, siteCollectionId);
				break;
			case 1816:
				ULS.SendTraceTag(34092179u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: New site sessions are over daily limit [{2}] in site collection {0}. Could not create new site session {1}.", siteCollectionId, siteSessionMeta.SessionId, SiteSessionsDailyLimit);
				throw new SPException("New site sessions are over daily limit in the site collection.", -2147023080);
			default:
				throw new SPException("Unexpected return code while setting site session.", sPSqlCommand.ReturnValue);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34092180u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSiteSessionStore: Could not merge to site session '{0}' in site collection {1}: Exception {2}.", siteSessionMeta.SessionId, siteCollectionId, ex);
			throw;
		}
	}
}
