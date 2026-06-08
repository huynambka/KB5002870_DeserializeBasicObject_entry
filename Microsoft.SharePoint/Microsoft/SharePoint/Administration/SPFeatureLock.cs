using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008C5 RID: 2245
	internal sealed class SPFeatureLock
	{
		// Token: 0x06005D03 RID: 23811 RVA: 0x002C7980 File Offset: 0x002C5B80
		internal SPFeatureLock(SPSite site, Guid lockerId)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.m_site = site;
			this.m_lastUpdated = DateTime.MinValue;
			this.m_lockerId = lockerId;
			this.m_lockExpiration = DateTime.UtcNow.AddSeconds(-30.0);
		}

		// Token: 0x17001A07 RID: 6663
		// (get) Token: 0x06005D04 RID: 23812 RVA: 0x002C79DD File Offset: 0x002C5BDD
		public SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x17001A08 RID: 6664
		// (get) Token: 0x06005D05 RID: 23813 RVA: 0x002C79E5 File Offset: 0x002C5BE5
		public Guid LockerId
		{
			get
			{
				return this.m_lockerId;
			}
		}

		// Token: 0x17001A09 RID: 6665
		// (get) Token: 0x06005D06 RID: 23814 RVA: 0x002C79ED File Offset: 0x002C5BED
		internal DateTime LockExpiration
		{
			get
			{
				return this.m_lockExpiration;
			}
		}

		// Token: 0x17001A0A RID: 6666
		// (get) Token: 0x06005D07 RID: 23815 RVA: 0x002C79F5 File Offset: 0x002C5BF5
		internal DateTime LastUpdated
		{
			get
			{
				return this.m_lastUpdated;
			}
		}

		// Token: 0x06005D08 RID: 23816 RVA: 0x002C7A00 File Offset: 0x002C5C00
		public bool ReleaseLock()
		{
			if (!this.Site.ContentDatabase.SupportsFeatureLock)
			{
				return false;
			}
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ReleaseFeatureLock(new Guid?(this.Site.SiteId), new Guid?(this.LockerId)))
				{
					this.Site.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(17367698U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occured while trying to acquire a lock for a content database ({0}): {1}", new object[]
				{
					this.Site.SiteId,
					ex.Message
				});
				return false;
			}
			return true;
		}

		// Token: 0x06005D09 RID: 23817 RVA: 0x002C7ACC File Offset: 0x002C5CCC
		public bool AcquireLock(Guid featureId, out FeatureLockStatus lockStatus)
		{
			lockStatus = FeatureLockStatus.Unknown;
			if (this.Site == null)
			{
				this.m_lastUpdated = DateTime.UtcNow;
				return false;
			}
			Guid guid;
			SPFeatureLock.AcquireLock(this.Site, featureId, this.LockerId, this.m_lockTimeoutMinutes, out lockStatus, out guid);
			switch (lockStatus)
			{
			case FeatureLockStatus.LockedByOther:
				this.m_lastUpdated = DateTime.UtcNow;
				return false;
			case FeatureLockStatus.LockedByMe:
			case FeatureLockStatus.LockOverriden:
				this.m_lockExpiration = DateTime.UtcNow.AddMinutes((double)this.m_lockTimeoutMinutes);
				this.m_lastUpdated = DateTime.UtcNow;
				return true;
			}
			ULS.SendTraceTag(17367699U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An error occurred while trying to acquire the lock for the Site: {0}", new object[] { this.Site.SiteId });
			return false;
		}

		// Token: 0x06005D0A RID: 23818 RVA: 0x002C7B98 File Offset: 0x002C5D98
		private static void AcquireLock(SPSite site, Guid featureId, Guid lockerId, int lockTimeout, out FeatureLockStatus lockStatus, out Guid overrideLockerId)
		{
			lockStatus = FeatureLockStatus.Unknown;
			overrideLockerId = Guid.Empty;
			if (!site.ContentDatabase.SupportsFeatureLock)
			{
				ULS.SendTraceTag(17367700U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An error occurred trying to acquire the lock for the Site: {0}, The Database {1} does not Support FeatureLock Functionality", new object[]
				{
					site.SiteId,
					site.ContentDatabase.Name
				});
				return;
			}
			try
			{
				SqlParameter sqlParameter;
				SqlParameter sqlParameter2;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetFeatureLock(new Guid?(site.SiteId), new Guid?(featureId), new Guid?(lockerId), new int?(lockTimeout), out sqlParameter, out sqlParameter2))
				{
					site.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						lockStatus = FeatureLockStatus.Error;
					}
					if (sqlParameter.Value != DBNull.Value)
					{
						lockStatus = (FeatureLockStatus)sqlParameter.Value;
					}
					if (sqlParameter2.Value != DBNull.Value)
					{
						overrideLockerId = (Guid)sqlParameter2.Value;
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(17367701U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occured while trying to acquire a lock for site ({0}): {1}", new object[] { site.SiteId, ex.Message });
			}
		}

		// Token: 0x04003820 RID: 14368
		private Guid m_lockerId;

		// Token: 0x04003821 RID: 14369
		private DateTime m_lockExpiration;

		// Token: 0x04003822 RID: 14370
		private DateTime m_lastUpdated;

		// Token: 0x04003823 RID: 14371
		private SPSite m_site;

		// Token: 0x04003824 RID: 14372
		private int m_lockTimeoutMinutes = 5;
	}
}
