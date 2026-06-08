using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000817 RID: 2071
	internal static class SPContentDatabaseLockManager
	{
		// Token: 0x06005516 RID: 21782 RVA: 0x002910EC File Offset: 0x0028F2EC
		public static Guid[] GetLockedDatabaseIds(Guid webApplicationId)
		{
			Guid[] array;
			using (SPContentDatabaseLockManager.s_rwLock.AcquireReaderLock())
			{
				List<Guid> list = new List<Guid>();
				SPServer local = SPServer.Local;
				foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock in SPContentDatabaseLockManager.s_locks)
				{
					SPContentDatabase contentDatabase = spcontentDatabaseLock.ContentDatabase;
					if (contentDatabase != null && spcontentDatabaseLock.LockOwner == local && contentDatabase.WebApplication.Id == webApplicationId)
					{
						list.Add(contentDatabase.Id);
					}
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x06005517 RID: 21783 RVA: 0x002911B4 File Offset: 0x0028F3B4
		public static void AcquireLocks()
		{
			if (!SPContentDatabaseLockManager.SupportsContentDatabaseJobs(SPServer.Local))
			{
				return;
			}
			List<SPContentDatabaseLockManager.SPContentDatabaseLock> list = new List<SPContentDatabaseLockManager.SPContentDatabaseLock>();
			using (SPContentDatabaseLockManager.s_rwLock.AcquireReaderLock())
			{
				foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock in SPContentDatabaseLockManager.s_locks)
				{
					list.Add(spcontentDatabaseLock.Clone());
				}
			}
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock2 in list)
			{
				ULS.SendTraceTag(1681023848U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Existing timer lock, db: {0}, owner: {1}, expires: {2}", new object[]
				{
					(spcontentDatabaseLock2.ContentDatabase != null) ? spcontentDatabaseLock2.ContentDatabase.DisplayName : "Unknown",
					(spcontentDatabaseLock2.LockOwner != null) ? spcontentDatabaseLock2.LockOwner.DisplayName : "None",
					spcontentDatabaseLock2.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo)
				});
			}
			ULS.SendTraceTag(9319111U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Total Existing Shared Timer locks found is {0}", new object[] { list.Count });
			DateTime utcNow = DateTime.UtcNow;
			SPContentDatabaseLockManager.RefreshLockInformation(list, utcNow);
			if (list.Count > 0)
			{
				int num = SPContentDatabaseLockManager.AcquirePreferredLocks(list, utcNow);
				ULS.SendTraceTag(9319112U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Number of preferred locks owned is {0}", new object[] { num });
				int num2 = 0;
				foreach (SPServiceInstance spserviceInstance in SPFarm.Local.TimerService.Instances)
				{
					if (!(spserviceInstance == null) && spserviceInstance is SPTimerServiceInstance && spserviceInstance.Status == SPObjectStatus.Online && SPContentDatabaseLockManager.SupportsContentDatabaseJobs(spserviceInstance.Server))
					{
						num2++;
					}
				}
				int num3 = (int)Math.Ceiling((double)list.Count / (double)num2);
				ULS.SendTraceTag(9319113U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Equal Number of Locks to be distributed between Servers is {0}", new object[] { num3 });
				int num4 = num3 - num;
				ULS.SendTraceTag(9319114U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Number of additional locks desired is {0}", new object[] { num });
				SPContentDatabaseLockManager.AcquireNonPreferredLocks(list, utcNow, num4);
				SPContentDatabaseLockManager.AcquireSurplusLocks(list, utcNow);
			}
			else
			{
				ULS.SendTraceTag(9319115U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Shared List of Timer Locks is Empty");
			}
			using (SPContentDatabaseLockManager.s_rwLock.AcquireWriterLock())
			{
				SPContentDatabaseLockManager.s_locks.Clear();
				SPContentDatabaseLockManager.s_locks.AddRange(list);
			}
		}

		// Token: 0x06005518 RID: 21784 RVA: 0x002914D0 File Offset: 0x0028F6D0
		private static int AcquirePreferredLocks(List<SPContentDatabaseLockManager.SPContentDatabaseLock> tempLocks, DateTime utcNow)
		{
			int num = 0;
			SPTimerServiceInstance local = SPTimerServiceInstance.Local;
			SPServer local2 = SPServer.Local;
			TimeSpan timeSpan = TimeSpan.FromSeconds(300.0);
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock in tempLocks)
			{
				SPContentDatabase contentDatabase = spcontentDatabaseLock.ContentDatabase;
				if (contentDatabase != null && contentDatabase.PreferredTimerServiceInstance == local)
				{
					if (spcontentDatabaseLock.LockOwner == local2)
					{
						if (spcontentDatabaseLock.LockExpiration - timeSpan <= utcNow)
						{
							if (spcontentDatabaseLock.RenewLock())
							{
								num++;
							}
							else
							{
								ULS.SendTraceTag(963016500U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Preferred server ({0}) was unable to renew the lock for content database {1}. The lock is currently owned by another server ({2})", new object[]
								{
									SPServer.Local.DisplayName,
									contentDatabase.DisplayName,
									(spcontentDatabaseLock.LockOwner != null) ? spcontentDatabaseLock.LockOwner.DisplayName : "None"
								});
							}
						}
						else
						{
							num++;
						}
					}
					else if (spcontentDatabaseLock.LockExpiration < utcNow && spcontentDatabaseLock.AcquireLock())
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06005519 RID: 21785 RVA: 0x00291630 File Offset: 0x0028F830
		private static void AcquireNonPreferredLocks(List<SPContentDatabaseLockManager.SPContentDatabaseLock> tempLocks, DateTime utcNow, int numDesiredLocks)
		{
			int num = 0;
			SPServer local = SPServer.Local;
			TimeSpan timeSpan = TimeSpan.FromSeconds(300.0);
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock in tempLocks)
			{
				SPContentDatabase contentDatabase = spcontentDatabaseLock.ContentDatabase;
				if (contentDatabase != null && contentDatabase.PreferredTimerServiceInstance == null && spcontentDatabaseLock.LockOwner == local && spcontentDatabaseLock.LockExpiration - timeSpan > utcNow)
				{
					num++;
				}
			}
			ULS.SendTraceTag(9319116U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Local Server {0} has {1} owned locks which are not in danger of expiration", new object[]
			{
				(local != null) ? local.DisplayName : "Unknown",
				num
			});
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock2 in tempLocks)
			{
				if (numDesiredLocks <= num)
				{
					return;
				}
				SPContentDatabase contentDatabase2 = spcontentDatabaseLock2.ContentDatabase;
				if (contentDatabase2 != null && contentDatabase2.PreferredTimerServiceInstance == null && spcontentDatabaseLock2.LockOwner == local && spcontentDatabaseLock2.LockExpiration - timeSpan <= utcNow && spcontentDatabaseLock2.RenewLock())
				{
					num++;
					ULS.SendTraceTag(9319117U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Existing Lock db:{0}, owner:{1}, expires:{2} was renewed because it was in danger of expiration", new object[]
					{
						(spcontentDatabaseLock2.ContentDatabase != null) ? spcontentDatabaseLock2.ContentDatabase.DisplayName : "Unknown",
						(spcontentDatabaseLock2.LockOwner != null) ? spcontentDatabaseLock2.LockOwner.DisplayName : "None",
						spcontentDatabaseLock2.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo)
					});
				}
			}
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock3 in tempLocks)
			{
				if (numDesiredLocks <= num)
				{
					break;
				}
				SPContentDatabase contentDatabase3 = spcontentDatabaseLock3.ContentDatabase;
				if (contentDatabase3 != null && contentDatabase3.PreferredTimerServiceInstance == null && spcontentDatabaseLock3.LockExpiration <= utcNow && spcontentDatabaseLock3.AcquireLock())
				{
					num++;
				}
			}
		}

		// Token: 0x0600551A RID: 21786 RVA: 0x002918F0 File Offset: 0x0028FAF0
		private static void AcquireSurplusLocks(List<SPContentDatabaseLockManager.SPContentDatabaseLock> tempLocks, DateTime utcNow)
		{
			SPServer local = SPServer.Local;
			List<SPServer> list = new List<SPServer>();
			int num = 0;
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock in tempLocks)
			{
				if (spcontentDatabaseLock.LockExpiration <= utcNow)
				{
					num++;
				}
				else if (!list.Contains(spcontentDatabaseLock.LockOwner))
				{
					list.Add(spcontentDatabaseLock.LockOwner);
				}
			}
			int count = list.Count;
			ULS.SendTraceTag(9319118U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Number of Active Timer Services is {0}", new object[] { count });
			if (count == 0)
			{
				return;
			}
			int num2 = (int)Math.Ceiling((double)num / (double)count);
			int num3 = 0;
			TimeSpan timeSpan = TimeSpan.FromSeconds(120.0);
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock2 in tempLocks)
			{
				if (num2 <= num3)
				{
					return;
				}
				if (spcontentDatabaseLock2.LockOwner == local && spcontentDatabaseLock2.LockExpiration + timeSpan < utcNow && spcontentDatabaseLock2.AcquireLock())
				{
					num3++;
					ULS.SendTraceTag(9319119U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Acquired Surplus lock previously owned, db:{0}, owner:{1}, expires:{2}", new object[]
					{
						(spcontentDatabaseLock2.ContentDatabase != null) ? spcontentDatabaseLock2.ContentDatabase.DisplayName : "Unknown",
						(spcontentDatabaseLock2.LockOwner != null) ? spcontentDatabaseLock2.LockOwner.DisplayName : "None",
						spcontentDatabaseLock2.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo)
					});
				}
			}
			timeSpan = TimeSpan.FromSeconds(180.0);
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock3 in tempLocks)
			{
				if (num2 <= num3)
				{
					return;
				}
				if (spcontentDatabaseLock3.LockOwner != null && spcontentDatabaseLock3.LockOwner != local && spcontentDatabaseLock3.LockExpiration + timeSpan < utcNow && spcontentDatabaseLock3.AcquireLock())
				{
					num3++;
					ULS.SendTraceTag(9319120U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Surplus lock acquired, db:{0}, owner:{1}, expires:{2}", new object[]
					{
						(spcontentDatabaseLock3.ContentDatabase != null) ? spcontentDatabaseLock3.ContentDatabase.DisplayName : "Unknown",
						(spcontentDatabaseLock3.LockOwner != null) ? spcontentDatabaseLock3.LockOwner.DisplayName : "None",
						spcontentDatabaseLock3.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo)
					});
				}
			}
			timeSpan = TimeSpan.FromSeconds(240.0);
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock4 in tempLocks)
			{
				if (spcontentDatabaseLock4.LockExpiration + timeSpan < utcNow && spcontentDatabaseLock4.AcquireLock())
				{
					num3++;
					ULS.SendTraceTag(9319121U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Acquired a very old lock, db:{0} owner:{1} expires:{2}", new object[]
					{
						(spcontentDatabaseLock4.ContentDatabase != null) ? spcontentDatabaseLock4.ContentDatabase.DisplayName : "Unknown",
						(spcontentDatabaseLock4.LockOwner != null) ? spcontentDatabaseLock4.LockOwner.DisplayName : "None",
						spcontentDatabaseLock4.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo)
					});
				}
			}
		}

		// Token: 0x0600551B RID: 21787 RVA: 0x00291D44 File Offset: 0x0028FF44
		private static void RefreshLockInformation(List<SPContentDatabaseLockManager.SPContentDatabaseLock> tempLocks, DateTime utcNow)
		{
			ULS.SendTraceTag(9319122U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Refreshing any stale lock information...");
			List<Guid> list = new List<Guid>();
			SPFarm local = SPFarm.Local;
			foreach (SPService spservice in local.Services)
			{
				SPWebService spwebService = spservice as SPWebService;
				if (!(spwebService == null))
				{
					foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
					{
						foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
						{
							if (spcontentDatabase != null && SPContentDatabaseLockManager.CanProcessContentDatabase(spcontentDatabase))
							{
								list.Add(spcontentDatabase.Id);
							}
						}
					}
				}
			}
			ULS.SendTraceTag(9319123U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found a Total of {0} DB's that can process content DB timer jobs", new object[] { list.Count });
			int i = 0;
			while (i < tempLocks.Count)
			{
				SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock = tempLocks[i];
				SPContentDatabase contentDatabase = spcontentDatabaseLock.ContentDatabase;
				if (contentDatabase == null || !list.Contains(contentDatabase.Id))
				{
					tempLocks.RemoveAt(i);
				}
				else
				{
					i++;
				}
			}
			if (list.Count > tempLocks.Count)
			{
				foreach (Guid guid in list)
				{
					bool flag = false;
					foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock2 in tempLocks)
					{
						if (spcontentDatabaseLock2.ContentDatabase != null && spcontentDatabaseLock2.ContentDatabase.Id == guid)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						tempLocks.Add(new SPContentDatabaseLockManager.SPContentDatabaseLock(guid));
						if (list.Count == tempLocks.Count)
						{
							break;
						}
					}
				}
			}
			TimeSpan timeSpan = TimeSpan.FromMinutes(8.0);
			foreach (SPContentDatabaseLockManager.SPContentDatabaseLock spcontentDatabaseLock3 in tempLocks)
			{
				if (spcontentDatabaseLock3.LockExpiration < utcNow || spcontentDatabaseLock3.LastUpdated + timeSpan < utcNow)
				{
					spcontentDatabaseLock3.RefreshInformation();
					ULS.SendTraceTag(9319124U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Existing timer lock, db: {0}, owner: {1}, expires: {2} has been resfreshed", new object[]
					{
						(spcontentDatabaseLock3.ContentDatabase != null) ? spcontentDatabaseLock3.ContentDatabase.DisplayName : "Unknown",
						(spcontentDatabaseLock3.LockOwner != null) ? spcontentDatabaseLock3.LockOwner.DisplayName : "None",
						spcontentDatabaseLock3.LockExpiration.ToString("HH:mm:ss (M/d)", DateTimeFormatInfo.InvariantInfo)
					});
				}
			}
			ULS.SendTraceTag(9319125U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Refreshing stale lock information is Done");
		}

		// Token: 0x0600551C RID: 21788 RVA: 0x002920C8 File Offset: 0x002902C8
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
			return !(value2 == null) && value2.AllowContentDatabaseJobs;
		}

		// Token: 0x0600551D RID: 21789 RVA: 0x0029211F File Offset: 0x0029031F
		internal static bool CanProcessContentDatabase(SPContentDatabase contentDatabase)
		{
			return !(contentDatabase == null) && contentDatabase.CanBeProcessedByTimerJobs;
		}

		// Token: 0x0600551E RID: 21790 RVA: 0x00292134 File Offset: 0x00290334
		internal static bool CheckCanProcessContentDatabase(SPContentDatabase contentDatabase, bool elevatedLogging)
		{
			if (contentDatabase == null)
			{
				return false;
			}
			bool flag;
			try
			{
				if (contentDatabase.IsReadOnly)
				{
					ULS.SendTraceTag(1681023849U, ULSCat.msoulscat_WSS_Timer, elevatedLogging ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "Content database {0} is read-only so it will not be processed by timer jobs.", new object[] { contentDatabase.DisplayName });
					flag = false;
				}
				else
				{
					try
					{
						contentDatabase.ValidateBackwardsCompatibility();
					}
					catch (SPUpgradeException)
					{
						ULS.SendTraceTag(1681023850U, ULSCat.msoulscat_WSS_Timer, elevatedLogging ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "Content database {0} is not compatible with the current version so it will not be processed by timer jobs.", new object[] { contentDatabase.DisplayName });
						return false;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1701394790U, ULSCat.msoulscat_WSS_Timer, elevatedLogging ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "An exception occured while trying to access the content database {0}: {1}", new object[] { contentDatabase.DisplayName, ex.Message });
						return false;
					}
					if (contentDatabase.Status == SPObjectStatus.Upgrading)
					{
						ULS.SendTraceTag(2097442U, ULSCat.msoulscat_WSS_Timer, elevatedLogging ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "Content database {0} is being upgraded so it will not be processed by timer jobs.", new object[] { contentDatabase.DisplayName });
						flag = false;
					}
					else
					{
						string databaseInformation = contentDatabase.GetDatabaseInformation("ChangeLogExpiration_for_SplitDB");
						if (!string.IsNullOrEmpty(databaseInformation))
						{
							DateTime minValue = DateTime.MinValue;
							if (DateTime.TryParse(databaseInformation, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out minValue))
							{
								if (DateTime.Compare(minValue, DateTime.Now) > 0)
								{
									ULS.SendTraceTag(4506644U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ChangeLogExpiration has not expired, skipping timer jobs for {0}", new object[] { contentDatabase.Name });
									return false;
								}
								ULS.SendTraceTag(4506645U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ChangeLogExpiration has expired for database {0}: expiration [{1}]", new object[] { contentDatabase.Name, databaseInformation });
							}
							else
							{
								ULS.SendTraceTag(4506646U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to parse date/time: {0}", new object[] { databaseInformation });
							}
						}
						flag = true;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4519625U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An exception occured while trying to access the content database {0}: {1}", new object[] { contentDatabase.DisplayName, ex2.Message });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0400342B RID: 13355
		private const int LockTimeoutMinutes = 10;

		// Token: 0x0400342C RID: 13356
		private const int ActiveLockInformationMaxAgeMinutes = 8;

		// Token: 0x0400342D RID: 13357
		private const int RenewBeforeExpireSeconds = 300;

		// Token: 0x0400342E RID: 13358
		private const int OwnedSurplusLockWaitSeconds = 120;

		// Token: 0x0400342F RID: 13359
		private const int NotOwnedSurplusLockWaitSeconds = 180;

		// Token: 0x04003430 RID: 13360
		private const int AlwaysAcquireWaitSeconds = 240;

		// Token: 0x04003431 RID: 13361
		private static SPReaderWriterLock s_rwLock = new SPReaderWriterLock("SPContentDatabaseLockManager");

		// Token: 0x04003432 RID: 13362
		private static List<SPContentDatabaseLockManager.SPContentDatabaseLock> s_locks = new List<SPContentDatabaseLockManager.SPContentDatabaseLock>();

		// Token: 0x02000818 RID: 2072
		private sealed class SPContentDatabaseLock
		{
			// Token: 0x06005520 RID: 21792 RVA: 0x002923C4 File Offset: 0x002905C4
			internal SPContentDatabaseLock(Guid contentDatabaseId)
			{
				this.m_contentDatabaseId = contentDatabaseId;
				this.m_lastUpdated = DateTime.MinValue;
				this.m_lockOwnerId = Guid.Empty;
				this.m_lockExpiration = DateTime.UtcNow.AddSeconds(-30.0);
			}

			// Token: 0x06005521 RID: 21793 RVA: 0x00292410 File Offset: 0x00290610
			public SPContentDatabaseLockManager.SPContentDatabaseLock Clone()
			{
				return (SPContentDatabaseLockManager.SPContentDatabaseLock)base.MemberwiseClone();
			}

			// Token: 0x170017D8 RID: 6104
			// (get) Token: 0x06005522 RID: 21794 RVA: 0x00292420 File Offset: 0x00290620
			public SPContentDatabase ContentDatabase
			{
				get
				{
					SPFarm local = SPFarm.Local;
					if (local == null)
					{
						return null;
					}
					return local.GetObject(this.m_contentDatabaseId) as SPContentDatabase;
				}
			}

			// Token: 0x170017D9 RID: 6105
			// (get) Token: 0x06005523 RID: 21795 RVA: 0x00292450 File Offset: 0x00290650
			public SPServer LockOwner
			{
				get
				{
					if (this.m_lockOwnerId == Guid.Empty)
					{
						return null;
					}
					SPFarm local = SPFarm.Local;
					if (local == null)
					{
						return null;
					}
					return local.GetObject(this.m_lockOwnerId) as SPServer;
				}
			}

			// Token: 0x170017DA RID: 6106
			// (get) Token: 0x06005524 RID: 21796 RVA: 0x00292493 File Offset: 0x00290693
			internal DateTime LockExpiration
			{
				get
				{
					return this.m_lockExpiration;
				}
			}

			// Token: 0x170017DB RID: 6107
			// (get) Token: 0x06005525 RID: 21797 RVA: 0x0029249B File Offset: 0x0029069B
			internal DateTime LastUpdated
			{
				get
				{
					return this.m_lastUpdated;
				}
			}

			// Token: 0x06005526 RID: 21798 RVA: 0x002924A4 File Offset: 0x002906A4
			public void RefreshInformation()
			{
				SPContentDatabase contentDatabase = this.ContentDatabase;
				Guid guid;
				DateTime dateTime;
				if (contentDatabase != null && SPTimerStore.GetLockInformation(this.ContentDatabase, out guid, out dateTime) && guid != Guid.Empty)
				{
					this.m_lockOwnerId = guid;
					this.m_lockExpiration = dateTime.AddMinutes(10.0);
					ULS.SendTraceTag(9319126U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Content Database {0} locked to {1} has been Refreshed with {2} minutes added to the existing lock expiration time", new object[]
					{
						contentDatabase.DisplayName,
						(this.LockOwner != null) ? this.LockOwner.DisplayName : "None",
						10
					});
				}
				this.m_lastUpdated = DateTime.UtcNow;
			}

			// Token: 0x06005527 RID: 21799 RVA: 0x0029255E File Offset: 0x0029075E
			public bool RenewLock()
			{
				return this.AcquireLock();
			}

			// Token: 0x06005528 RID: 21800 RVA: 0x00292568 File Offset: 0x00290768
			public bool AcquireLock()
			{
				SPContentDatabase contentDatabase = this.ContentDatabase;
				if (contentDatabase == null)
				{
					this.m_lastUpdated = DateTime.UtcNow;
					return false;
				}
				SPTimerStore.LockStatus lockStatus;
				Guid guid;
				SPTimerStore.GetContentDatabaseLock(this.ContentDatabase, 10, out lockStatus, out guid);
				switch (lockStatus)
				{
				case SPTimerStore.LockStatus.LockedByOther:
					this.m_lockOwnerId = guid;
					this.m_lastUpdated = DateTime.UtcNow;
					return false;
				case SPTimerStore.LockStatus.LockedByMe:
				case SPTimerStore.LockStatus.LockOverriden:
					this.m_lockOwnerId = SPServer.Local.Id;
					this.m_lockExpiration = DateTime.UtcNow.AddMinutes(10.0);
					this.m_lastUpdated = DateTime.UtcNow;
					return true;
				}
				ULS.SendTraceTag(963016501U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An error occurred while trying to acquire the lock for the content database: {0}", new object[] { this.ContentDatabase.DisplayName });
				return false;
			}

			// Token: 0x04003433 RID: 13363
			private Guid m_contentDatabaseId;

			// Token: 0x04003434 RID: 13364
			private Guid m_lockOwnerId;

			// Token: 0x04003435 RID: 13365
			private DateTime m_lockExpiration;

			// Token: 0x04003436 RID: 13366
			private DateTime m_lastUpdated;
		}
	}
}
