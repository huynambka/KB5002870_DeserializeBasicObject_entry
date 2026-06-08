using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPContentDatabaseLockManager
{
	private sealed class SPContentDatabaseLock
	{
		private Guid m_contentDatabaseId;

		private Guid m_lockOwnerId;

		private DateTime m_lockExpiration;

		private DateTime m_lastUpdated;

		public SPContentDatabase ContentDatabase
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					return null;
				}
				return local.GetObject(m_contentDatabaseId) as SPContentDatabase;
			}
		}

		public SPServer LockOwner
		{
			get
			{
				if (m_lockOwnerId == Guid.Empty)
				{
					return null;
				}
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					return null;
				}
				return local.GetObject(m_lockOwnerId) as SPServer;
			}
		}

		internal DateTime LockExpiration => m_lockExpiration;

		internal DateTime LastUpdated => m_lastUpdated;

		internal SPContentDatabaseLock(Guid contentDatabaseId)
		{
			m_contentDatabaseId = contentDatabaseId;
			m_lastUpdated = DateTime.MinValue;
			m_lockOwnerId = Guid.Empty;
			m_lockExpiration = DateTime.UtcNow.AddSeconds(-30.0);
		}

		public SPContentDatabaseLock Clone()
		{
			return (SPContentDatabaseLock)MemberwiseClone();
		}

		public void RefreshInformation()
		{
			SPContentDatabase contentDatabase = ContentDatabase;
			if (contentDatabase != null && SPTimerStore.GetLockInformation(ContentDatabase, out var lockOwnerId, out var lockedTime) && lockOwnerId != Guid.Empty)
			{
				m_lockOwnerId = lockOwnerId;
				m_lockExpiration = lockedTime.AddMinutes(10.0);
				ULS.SendTraceTag(9319126u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Content Database {0} locked to {1} has been Refreshed with {2} minutes added to the existing lock expiration time", contentDatabase.DisplayName, (LockOwner != null) ? LockOwner.DisplayName : "None", 10);
			}
			m_lastUpdated = DateTime.UtcNow;
		}

		public bool RenewLock()
		{
			return AcquireLock();
		}

		public bool AcquireLock()
		{
			SPContentDatabase contentDatabase = ContentDatabase;
			if (contentDatabase == null)
			{
				m_lastUpdated = DateTime.UtcNow;
				return false;
			}
			SPTimerStore.GetContentDatabaseLock(ContentDatabase, 10, out var lockStatus, out var overrideServerId);
			switch (lockStatus)
			{
			case SPTimerStore.LockStatus.LockedByMe:
			case SPTimerStore.LockStatus.LockOverriden:
				m_lockOwnerId = SPServer.Local.Id;
				m_lockExpiration = DateTime.UtcNow.AddMinutes(10.0);
				m_lastUpdated = DateTime.UtcNow;
				return true;
			case SPTimerStore.LockStatus.LockedByOther:
				m_lockOwnerId = overrideServerId;
				m_lastUpdated = DateTime.UtcNow;
				return false;
			default:
				ULS.SendTraceTag(963016501u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An error occurred while trying to acquire the lock for the content database: {0}", ContentDatabase.DisplayName);
				return false;
			}
		}
	}

	private const int LockTimeoutMinutes = 10;

	private const int ActiveLockInformationMaxAgeMinutes = 8;

	private const int RenewBeforeExpireSeconds = 300;

	private const int OwnedSurplusLockWaitSeconds = 120;

	private const int NotOwnedSurplusLockWaitSeconds = 180;

	private const int AlwaysAcquireWaitSeconds = 240;

	private static SPReaderWriterLock s_rwLock = new SPReaderWriterLock("SPContentDatabaseLockManager");

	private static List<SPContentDatabaseLock> s_locks = new List<SPContentDatabaseLock>();

	public static Guid[] GetLockedDatabaseIds(Guid webApplicationId)
	{
		using (s_rwLock.AcquireReaderLock())
		{
			List<Guid> list = new List<Guid>();
			SPServer local = SPServer.Local;
			foreach (SPContentDatabaseLock s_lock in s_locks)
			{
				SPContentDatabase contentDatabase = s_lock.ContentDatabase;
				if (contentDatabase != null && s_lock.LockOwner == local && contentDatabase.WebApplication.Id == webApplicationId)
				{
					list.Add(contentDatabase.Id);
				}
			}
			return list.ToArray();
		}
	}

	public static void AcquireLocks()
	{
		if (!SupportsContentDatabaseJobs(SPServer.Local))
		{
			return;
		}
		List<SPContentDatabaseLock> list = new List<SPContentDatabaseLock>();
		using (s_rwLock.AcquireReaderLock())
		{
			foreach (SPContentDatabaseLock s_lock in s_locks)
			{
				list.Add(s_lock.Clone());
			}
		}
		foreach (SPContentDatabaseLock item in list)
		{
			ULS.SendTraceTag(1681023848u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Existing timer lock, db: {0}, owner: {1}, expires: {2}", (item.ContentDatabase != null) ? item.ContentDatabase.DisplayName : "Unknown", (item.LockOwner != null) ? item.LockOwner.DisplayName : "None", item.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo));
		}
		ULS.SendTraceTag(9319111u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Total Existing Shared Timer locks found is {0}", list.Count);
		DateTime utcNow = DateTime.UtcNow;
		RefreshLockInformation(list, utcNow);
		if (list.Count > 0)
		{
			int num = AcquirePreferredLocks(list, utcNow);
			ULS.SendTraceTag(9319112u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Number of preferred locks owned is {0}", num);
			int num2 = 0;
			foreach (SPServiceInstance instance in SPFarm.Local.TimerService.Instances)
			{
				if (!(instance == null) && instance is SPTimerServiceInstance && instance.Status == SPObjectStatus.Online && SupportsContentDatabaseJobs(instance.Server))
				{
					num2++;
				}
			}
			int num3 = (int)Math.Ceiling((double)list.Count / (double)num2);
			ULS.SendTraceTag(9319113u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Equal Number of Locks to be distributed between Servers is {0}", num3);
			int numDesiredLocks = num3 - num;
			ULS.SendTraceTag(9319114u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Number of additional locks desired is {0}", num);
			AcquireNonPreferredLocks(list, utcNow, numDesiredLocks);
			AcquireSurplusLocks(list, utcNow);
		}
		else
		{
			ULS.SendTraceTag(9319115u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Shared List of Timer Locks is Empty");
		}
		using (s_rwLock.AcquireWriterLock())
		{
			s_locks.Clear();
			s_locks.AddRange(list);
		}
	}

	private static int AcquirePreferredLocks(List<SPContentDatabaseLock> tempLocks, DateTime utcNow)
	{
		int num = 0;
		SPTimerServiceInstance local = SPTimerServiceInstance.Local;
		SPServer local2 = SPServer.Local;
		TimeSpan timeSpan = TimeSpan.FromSeconds(300.0);
		foreach (SPContentDatabaseLock tempLock in tempLocks)
		{
			SPContentDatabase contentDatabase = tempLock.ContentDatabase;
			if (!(contentDatabase != null) || !(contentDatabase.PreferredTimerServiceInstance == local))
			{
				continue;
			}
			if (tempLock.LockOwner == local2)
			{
				if (tempLock.LockExpiration - timeSpan <= utcNow)
				{
					if (tempLock.RenewLock())
					{
						num++;
						continue;
					}
					ULS.SendTraceTag(963016500u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Preferred server ({0}) was unable to renew the lock for content database {1}. The lock is currently owned by another server ({2})", SPServer.Local.DisplayName, contentDatabase.DisplayName, (tempLock.LockOwner != null) ? tempLock.LockOwner.DisplayName : "None");
				}
				else
				{
					num++;
				}
			}
			else if (tempLock.LockExpiration < utcNow && tempLock.AcquireLock())
			{
				num++;
			}
		}
		return num;
	}

	private static void AcquireNonPreferredLocks(List<SPContentDatabaseLock> tempLocks, DateTime utcNow, int numDesiredLocks)
	{
		int num = 0;
		SPServer local = SPServer.Local;
		TimeSpan timeSpan = TimeSpan.FromSeconds(300.0);
		foreach (SPContentDatabaseLock tempLock in tempLocks)
		{
			SPContentDatabase contentDatabase = tempLock.ContentDatabase;
			if (contentDatabase != null && contentDatabase.PreferredTimerServiceInstance == null && tempLock.LockOwner == local && tempLock.LockExpiration - timeSpan > utcNow)
			{
				num++;
			}
		}
		ULS.SendTraceTag(9319116u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Local Server {0} has {1} owned locks which are not in danger of expiration", (local != null) ? local.DisplayName : "Unknown", num);
		foreach (SPContentDatabaseLock tempLock2 in tempLocks)
		{
			if (numDesiredLocks <= num)
			{
				return;
			}
			SPContentDatabase contentDatabase2 = tempLock2.ContentDatabase;
			if (contentDatabase2 != null && contentDatabase2.PreferredTimerServiceInstance == null && tempLock2.LockOwner == local && tempLock2.LockExpiration - timeSpan <= utcNow && tempLock2.RenewLock())
			{
				num++;
				ULS.SendTraceTag(9319117u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Existing Lock db:{0}, owner:{1}, expires:{2} was renewed because it was in danger of expiration", (tempLock2.ContentDatabase != null) ? tempLock2.ContentDatabase.DisplayName : "Unknown", (tempLock2.LockOwner != null) ? tempLock2.LockOwner.DisplayName : "None", tempLock2.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo));
			}
		}
		foreach (SPContentDatabaseLock tempLock3 in tempLocks)
		{
			if (numDesiredLocks <= num)
			{
				break;
			}
			SPContentDatabase contentDatabase3 = tempLock3.ContentDatabase;
			if (contentDatabase3 != null && contentDatabase3.PreferredTimerServiceInstance == null && tempLock3.LockExpiration <= utcNow && tempLock3.AcquireLock())
			{
				num++;
			}
		}
	}

	private static void AcquireSurplusLocks(List<SPContentDatabaseLock> tempLocks, DateTime utcNow)
	{
		SPServer local = SPServer.Local;
		List<SPServer> list = new List<SPServer>();
		int num = 0;
		foreach (SPContentDatabaseLock tempLock in tempLocks)
		{
			if (tempLock.LockExpiration <= utcNow)
			{
				num++;
			}
			else if (!list.Contains(tempLock.LockOwner))
			{
				list.Add(tempLock.LockOwner);
			}
		}
		int count = list.Count;
		ULS.SendTraceTag(9319118u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Number of Active Timer Services is {0}", count);
		if (count == 0)
		{
			return;
		}
		int num2 = (int)Math.Ceiling((double)num / (double)count);
		int num3 = 0;
		TimeSpan timeSpan = TimeSpan.FromSeconds(120.0);
		foreach (SPContentDatabaseLock tempLock2 in tempLocks)
		{
			if (num2 <= num3)
			{
				return;
			}
			if (tempLock2.LockOwner == local && tempLock2.LockExpiration + timeSpan < utcNow && tempLock2.AcquireLock())
			{
				num3++;
				ULS.SendTraceTag(9319119u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Acquired Surplus lock previously owned, db:{0}, owner:{1}, expires:{2}", (tempLock2.ContentDatabase != null) ? tempLock2.ContentDatabase.DisplayName : "Unknown", (tempLock2.LockOwner != null) ? tempLock2.LockOwner.DisplayName : "None", tempLock2.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo));
			}
		}
		timeSpan = TimeSpan.FromSeconds(180.0);
		foreach (SPContentDatabaseLock tempLock3 in tempLocks)
		{
			if (num2 <= num3)
			{
				return;
			}
			if (tempLock3.LockOwner != null && tempLock3.LockOwner != local && tempLock3.LockExpiration + timeSpan < utcNow && tempLock3.AcquireLock())
			{
				num3++;
				ULS.SendTraceTag(9319120u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Surplus lock acquired, db:{0}, owner:{1}, expires:{2}", (tempLock3.ContentDatabase != null) ? tempLock3.ContentDatabase.DisplayName : "Unknown", (tempLock3.LockOwner != null) ? tempLock3.LockOwner.DisplayName : "None", tempLock3.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo));
			}
		}
		timeSpan = TimeSpan.FromSeconds(240.0);
		foreach (SPContentDatabaseLock tempLock4 in tempLocks)
		{
			if (tempLock4.LockExpiration + timeSpan < utcNow && tempLock4.AcquireLock())
			{
				num3++;
				ULS.SendTraceTag(9319121u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Acquired a very old lock, db:{0} owner:{1} expires:{2}", (tempLock4.ContentDatabase != null) ? tempLock4.ContentDatabase.DisplayName : "Unknown", (tempLock4.LockOwner != null) ? tempLock4.LockOwner.DisplayName : "None", tempLock4.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo));
			}
		}
	}

	private static void RefreshLockInformation(List<SPContentDatabaseLock> tempLocks, DateTime utcNow)
	{
		ULS.SendTraceTag(9319122u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Refreshing any stale lock information...");
		List<Guid> list = new List<Guid>();
		SPFarm local = SPFarm.Local;
		foreach (SPService service in local.Services)
		{
			SPWebService sPWebService = service as SPWebService;
			if (sPWebService == null)
			{
				continue;
			}
			foreach (SPWebApplication webApplication in sPWebService.WebApplications)
			{
				foreach (SPContentDatabase contentDatabase2 in webApplication.ContentDatabases)
				{
					if (contentDatabase2 != null && CanProcessContentDatabase(contentDatabase2))
					{
						list.Add(contentDatabase2.Id);
					}
				}
			}
		}
		ULS.SendTraceTag(9319123u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found a Total of {0} DB's that can process content DB timer jobs", list.Count);
		int num = 0;
		while (num < tempLocks.Count)
		{
			SPContentDatabaseLock sPContentDatabaseLock = tempLocks[num];
			SPContentDatabase contentDatabase = sPContentDatabaseLock.ContentDatabase;
			if (contentDatabase == null || !list.Contains(contentDatabase.Id))
			{
				tempLocks.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		if (list.Count > tempLocks.Count)
		{
			foreach (Guid item in list)
			{
				bool flag = false;
				foreach (SPContentDatabaseLock tempLock in tempLocks)
				{
					if (tempLock.ContentDatabase != null && tempLock.ContentDatabase.Id == item)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					tempLocks.Add(new SPContentDatabaseLock(item));
					if (list.Count == tempLocks.Count)
					{
						break;
					}
				}
			}
		}
		TimeSpan timeSpan = TimeSpan.FromMinutes(8.0);
		foreach (SPContentDatabaseLock tempLock2 in tempLocks)
		{
			if (tempLock2.LockExpiration < utcNow || tempLock2.LastUpdated + timeSpan < utcNow)
			{
				tempLock2.RefreshInformation();
				ULS.SendTraceTag(9319124u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Existing timer lock, db: {0}, owner: {1}, expires: {2} has been resfreshed", (tempLock2.ContentDatabase != null) ? tempLock2.ContentDatabase.DisplayName : "Unknown", (tempLock2.LockOwner != null) ? tempLock2.LockOwner.DisplayName : "None", tempLock2.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo));
			}
		}
		ULS.SendTraceTag(9319125u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Refreshing stale lock information is Done");
	}

	internal static bool SupportsContentDatabaseJobs(SPServer server)
	{
		if (server == null)
		{
			return false;
		}
		SPWebServiceInstance value = server.ServiceInstances.GetValue<SPWebServiceInstance>();
		if (value == null || value.Status != SPObjectStatus.Online)
		{
			return false;
		}
		SPTimerServiceInstance value2 = server.ServiceInstances.GetValue<SPTimerServiceInstance>();
		if (value2 == null || !value2.AllowContentDatabaseJobs)
		{
			return false;
		}
		return true;
	}

	internal static bool CanProcessContentDatabase(SPContentDatabase contentDatabase)
	{
		if (contentDatabase == null)
		{
			return false;
		}
		return contentDatabase.CanBeProcessedByTimerJobs;
	}

	internal static bool CheckCanProcessContentDatabase(SPContentDatabase contentDatabase, bool elevatedLogging)
	{
		if (contentDatabase == null)
		{
			return false;
		}
		try
		{
			if (contentDatabase.IsReadOnly)
			{
				ULS.SendTraceTag(1681023849u, ULSCat.msoulscat_WSS_Timer, elevatedLogging ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "Content database {0} is read-only so it will not be processed by timer jobs.", contentDatabase.DisplayName);
				return false;
			}
			try
			{
				contentDatabase.ValidateBackwardsCompatibility();
			}
			catch (SPUpgradeException)
			{
				ULS.SendTraceTag(1681023850u, ULSCat.msoulscat_WSS_Timer, elevatedLogging ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "Content database {0} is not compatible with the current version so it will not be processed by timer jobs.", contentDatabase.DisplayName);
				return false;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1701394790u, ULSCat.msoulscat_WSS_Timer, elevatedLogging ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "An exception occured while trying to access the content database {0}: {1}", contentDatabase.DisplayName, ex2.Message);
				return false;
			}
			if (contentDatabase.Status == SPObjectStatus.Upgrading)
			{
				ULS.SendTraceTag(2097442u, ULSCat.msoulscat_WSS_Timer, elevatedLogging ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "Content database {0} is being upgraded so it will not be processed by timer jobs.", contentDatabase.DisplayName);
				return false;
			}
			string databaseInformation = contentDatabase.GetDatabaseInformation("ChangeLogExpiration_for_SplitDB");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				DateTime result = DateTime.MinValue;
				if (DateTime.TryParse(databaseInformation, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result))
				{
					if (DateTime.Compare(result, DateTime.Now) > 0)
					{
						ULS.SendTraceTag(4506644u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ChangeLogExpiration has not expired, skipping timer jobs for {0}", contentDatabase.Name);
						return false;
					}
					ULS.SendTraceTag(4506645u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ChangeLogExpiration has expired for database {0}: expiration [{1}]", contentDatabase.Name, databaseInformation);
				}
				else
				{
					ULS.SendTraceTag(4506646u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to parse date/time: {0}", databaseInformation);
				}
			}
			return true;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4519625u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An exception occured while trying to access the content database {0}: {1}", contentDatabase.DisplayName, ex3.Message);
			return false;
		}
	}
}
