using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030AB RID: 12459
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPUpgradeSiteSession : SPUpgradeSession
	{
		// Token: 0x0601E314 RID: 123668 RVA: 0x00A73391 File Offset: 0x00A71591
		internal SPUpgradeSiteSession(SPFarm farm, SPManager manager, Guid id, bool hasServerLock, bool globalSession, Mode mode)
			: base(farm, manager, id, hasServerLock, globalSession, mode)
		{
		}

		// Token: 0x0601E315 RID: 123669 RVA: 0x00A733B1 File Offset: 0x00A715B1
		public SPUpgradeSiteSession()
		{
		}

		// Token: 0x17009B2C RID: 39724
		// (get) Token: 0x0601E316 RID: 123670 RVA: 0x00A733C8 File Offset: 0x00A715C8
		internal SPSite Site
		{
			get
			{
				if (this.m_site == null)
				{
					this.m_site = new SPSite(base.RootObjectId);
				}
				return this.m_site;
			}
		}

		// Token: 0x17009B2D RID: 39725
		// (get) Token: 0x0601E317 RID: 123671 RVA: 0x00A733E9 File Offset: 0x00A715E9
		// (set) Token: 0x0601E318 RID: 123672 RVA: 0x00A733F1 File Offset: 0x00A715F1
		internal SPUpgradeSession RootUpgradeSession
		{
			get
			{
				return this.m_rootUpgradeSession;
			}
			set
			{
				this.m_rootUpgradeSession = value;
			}
		}

		// Token: 0x17009B2E RID: 39726
		// (get) Token: 0x0601E319 RID: 123673 RVA: 0x00A733FA File Offset: 0x00A715FA
		// (set) Token: 0x0601E31A RID: 123674 RVA: 0x00A73402 File Offset: 0x00A71602
		internal Guid RootUpgradeSessionId
		{
			get
			{
				return this.m_rootUpgradeSessionId;
			}
			set
			{
				this.m_rootUpgradeSessionId = value;
			}
		}

		// Token: 0x17009B2F RID: 39727
		// (get) Token: 0x0601E31B RID: 123675 RVA: 0x00A7340B File Offset: 0x00A7160B
		// (set) Token: 0x0601E31C RID: 123676 RVA: 0x00A73413 File Offset: 0x00A71613
		internal double RootSessionObjectRatio
		{
			get
			{
				return this.m_rootSessionObjectRatio;
			}
			set
			{
				this.m_rootSessionObjectRatio = value;
			}
		}

		// Token: 0x17009B30 RID: 39728
		// (get) Token: 0x0601E31D RID: 123677 RVA: 0x00A7341C File Offset: 0x00A7161C
		internal bool HasRootUpgradeSession
		{
			get
			{
				return this.RootUpgradeSession != null;
			}
		}

		// Token: 0x17009B31 RID: 39729
		// (get) Token: 0x0601E31E RID: 123678 RVA: 0x00A7342A File Offset: 0x00A7162A
		// (set) Token: 0x0601E31F RID: 123679 RVA: 0x00A73432 File Offset: 0x00A71632
		internal SPSiteUpgradeStatus SiteUpgradeStatus
		{
			get
			{
				return this.m_siteUpgradeStatus;
			}
			set
			{
				this.m_siteUpgradeStatus = value;
			}
		}

		// Token: 0x17009B32 RID: 39730
		// (get) Token: 0x0601E320 RID: 123680 RVA: 0x00A7343B File Offset: 0x00A7163B
		// (set) Token: 0x0601E321 RID: 123681 RVA: 0x00A73443 File Offset: 0x00A71643
		internal string DbLogFilePath
		{
			get
			{
				return this.m_dbLogFilePath;
			}
			set
			{
				this.m_dbLogFilePath = value;
			}
		}

		// Token: 0x17009B33 RID: 39731
		// (get) Token: 0x0601E322 RID: 123682 RVA: 0x00A7344C File Offset: 0x00A7164C
		// (set) Token: 0x0601E323 RID: 123683 RVA: 0x00A73454 File Offset: 0x00A71654
		internal string DbErrorFilePath
		{
			get
			{
				return this.m_dbErrorFilePath;
			}
			set
			{
				this.m_dbErrorFilePath = value;
			}
		}

		// Token: 0x17009B34 RID: 39732
		// (get) Token: 0x0601E324 RID: 123684 RVA: 0x00A7345D File Offset: 0x00A7165D
		// (set) Token: 0x0601E325 RID: 123685 RVA: 0x00A73465 File Offset: 0x00A71665
		internal bool MaintenanceLogsEnsured
		{
			get
			{
				return this.m_maintenanceLogEnsured;
			}
			set
			{
				this.m_maintenanceLogEnsured = value;
			}
		}

		// Token: 0x17009B35 RID: 39733
		// (get) Token: 0x0601E326 RID: 123686 RVA: 0x00A7346E File Offset: 0x00A7166E
		// (set) Token: 0x0601E327 RID: 123687 RVA: 0x00A73476 File Offset: 0x00A71676
		internal SPUpgradeLogSiteFile SiteLogFile
		{
			get
			{
				return this.m_siteLogFile;
			}
			set
			{
				this.m_siteLogFile = value;
			}
		}

		// Token: 0x17009B36 RID: 39734
		// (get) Token: 0x0601E328 RID: 123688 RVA: 0x00A7347F File Offset: 0x00A7167F
		// (set) Token: 0x0601E329 RID: 123689 RVA: 0x00A73487 File Offset: 0x00A71687
		internal SPUpgradeLogSiteFile SiteErrorFile
		{
			get
			{
				return this.m_siteErrorFile;
			}
			set
			{
				this.m_siteErrorFile = value;
			}
		}

		// Token: 0x0601E32A RID: 123690 RVA: 0x00A73490 File Offset: 0x00A71690
		internal override void IncrementErrorCount()
		{
			base.ErrorCount++;
			if (this.HasRootUpgradeSession)
			{
				this.m_rootUpgradeSession.IncrementErrorCount();
			}
		}

		// Token: 0x0601E32B RID: 123691 RVA: 0x00A734B3 File Offset: 0x00A716B3
		internal override void IncrementWarningCount()
		{
			base.WarningCount++;
			if (this.HasRootUpgradeSession)
			{
				this.m_rootUpgradeSession.IncrementWarningCount();
			}
		}

		// Token: 0x0601E32C RID: 123692 RVA: 0x00A734D8 File Offset: 0x00A716D8
		internal override void AddToErrorsList(string error)
		{
			if (base.ErrorList.Count <= 30)
			{
				if (base.ErrorList.Count == 30)
				{
					base.ErrorList.Add(null);
				}
				else
				{
					error = base.TrimStackTrace(error);
					base.ErrorList.Add(error);
				}
				if (this.HasRootUpgradeSession)
				{
					this.m_rootUpgradeSession.AddToErrorsList(error);
				}
			}
		}

		// Token: 0x17009B37 RID: 39735
		// (get) Token: 0x0601E32D RID: 123693 RVA: 0x00A7353A File Offset: 0x00A7173A
		// (set) Token: 0x0601E32E RID: 123694 RVA: 0x00A73544 File Offset: 0x00A71744
		internal override double Percentage
		{
			get
			{
				return base.Percentage;
			}
			set
			{
				if (value < 0.0)
				{
					base.Log.InfoTag(3538964U, "Upgrade percentage value {0} less than 0.0", new object[] { value });
					value = 0.0;
				}
				else if (value > 100.0)
				{
					base.Log.InfoTag(3538965U, "Upgrade percentage value {0} greater than 100.0", new object[] { value });
					value = 100.0;
				}
				base.Percentage = value;
				if (this.HasRootUpgradeSession)
				{
					this.RootUpgradeSession.SetOverallProgressPercentage(this.RootUpgradeSession.PreviousPercentage + base.Percentage * this.RootSessionObjectRatio);
				}
			}
		}

		// Token: 0x0601E32F RID: 123695 RVA: 0x00A73600 File Offset: 0x00A71800
		protected override void OverridePersistedStoreProvider()
		{
			base.PersistedStoreProvider = null;
		}

		// Token: 0x0601E330 RID: 123696 RVA: 0x00A73609 File Offset: 0x00A71809
		internal override void CheckPoint()
		{
			if (!this.HasRootUpgradeSession)
			{
				base.CheckPoint();
			}
		}

		// Token: 0x0601E331 RID: 123697 RVA: 0x00A7361C File Offset: 0x00A7181C
		public override void Update()
		{
			string text;
			if (this.MaintenanceLogsEnsured)
			{
				text = this.DbLogFilePath;
			}
			else
			{
				text = "";
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSiteUpgradeSession(new Guid?(base.RootObjectId), new Guid?(base.Id), base.GetStateXml().InnerXml, new int?((int)this.SiteUpgradeStatus), new int?(base.ErrorCount), new int?(base.WarningCount), text))
			{
				this.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				switch (spsqlCommand.ReturnValue)
				{
				case 0:
					break;
				case 1:
					SPLock.ClearSiteSessionById(base.RootObjectId, base.Id);
					throw new SPUpgradeException("Could not save site upgrade session because lock expired.");
				default:
					SPLock.ClearSiteSessionById(base.RootObjectId, base.Id);
					throw new SPUpgradeException("Unexpected return code while acquiring site upgrade lock.");
				}
			}
		}

		// Token: 0x0601E332 RID: 123698 RVA: 0x00A73710 File Offset: 0x00A71910
		public static bool AcquireSiteUpgradeLock(SPSite locksite, Guid lockid, bool checkConcurrentSessionLimit = true)
		{
			bool flag2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AcquireSiteUpgradeSession(new Guid?(locksite.ID), new Guid?(lockid), new bool?(checkConcurrentSessionLimit)))
			{
				locksite.SqlSession.ExecuteNonQuery(spsqlCommand);
				switch (spsqlCommand.ReturnValue)
				{
				case 0:
				{
					bool flag = true;
					SPLock.TrackSiteSession(locksite.ID, lockid);
					flag2 = flag;
					break;
				}
				case 1:
					throw new SPUpgradeException("Another thread is upgrading this Site.");
				case 2:
					throw new SPUpgradeException("The Site is removed from the upgrade queue.");
				case 3:
					throw new SPUpgradeException(SPResource.GetString("SiteUpgradeLimitExceeded", new object[0]));
				default:
					throw new SPUpgradeException("Unexpected return code while acquiring site upgrade lock.");
				}
			}
			return flag2;
		}

		// Token: 0x0601E333 RID: 123699 RVA: 0x00A737D4 File Offset: 0x00A719D4
		public static bool ReleaseSiteUpgradeLock(Guid siteId, Guid sessionId, int siteUpgradeStatus)
		{
			SPLock.ClearSiteSession(siteId);
			bool flag = false;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ReleaseSiteUpgradeSession(new Guid?(siteId), new Guid?(sessionId), new int?(siteUpgradeStatus)))
			{
				using (SPSite spsite = new SPSite(siteId, new SPUserToken(null)))
				{
					spsite.SqlSession.ExecuteNonQuery(spsqlCommand);
					switch (spsqlCommand.ReturnValue)
					{
					case 0:
						flag = true;
						break;
					case 1:
						throw new SPUpgradeException("Could not successfully clear upgrade lock.");
					default:
						throw new SPUpgradeException("Unexpected return code while clearing site upgrade lock.");
					}
				}
			}
			return flag;
		}

		// Token: 0x0601E334 RID: 123700 RVA: 0x00A73888 File Offset: 0x00A71A88
		public static void RefreshSiteUpgradeLock(SPSiteUpgradeSessionRecord record)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_HeartbeatSiteUpgradeSession(new Guid?(record.SiteId), new Guid?(record.SessionId)))
			{
				SPSite spsite = null;
				try
				{
					spsite = new SPSite(record.SiteId, new SPUserToken(null));
					spsite.SqlSession.ExecuteNonQuery(spsqlCommand);
					switch (spsqlCommand.ReturnValue)
					{
					case 0:
						SPLock.TrackSiteSession(record);
						break;
					case 1:
						SPLock.ClearSiteSessionById(record.SiteId, record.SessionId);
						throw new SPUpgradeException("Could not successfully refresh upgrade lock.");
					default:
						SPLock.ClearSiteSessionById(record.SiteId, record.SessionId);
						throw new SPUpgradeException("Unexpected return code while acquiring site upgrade lock.");
					}
				}
				catch (Exception)
				{
					SPLock.ClearSiteSessionById(record.SiteId, record.SessionId);
				}
				finally
				{
					if (spsite != null)
					{
						spsite.Close();
					}
				}
			}
		}

		// Token: 0x0601E335 RID: 123701 RVA: 0x00A73988 File Offset: 0x00A71B88
		internal override void EnsureLogFiles()
		{
			DateTime now = DateTime.Now;
			string text = "SiteUpgrade-";
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0:D4}{1:D2}{2:D2}-{3:D2}{4:D2}{5:D2}-{6}", new object[] { now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, now.Millisecond });
			string text3 = text + text2;
			base.LogFilePath = string.Format(CultureInfo.InvariantCulture, "{0}.log", new object[] { text3 });
			base.ErrorFilePath = string.Format(CultureInfo.InvariantCulture, "{0}-error.log", new object[] { text3 });
			string text4 = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "logdir");
			text4 = Environment.ExpandEnvironmentVariables(text4);
			base.LogFilePath = Path.Combine(text4, base.LogFilePath);
			base.ErrorFilePath = Path.Combine(text4, base.ErrorFilePath);
			if (string.IsNullOrEmpty(base.LogFilePath))
			{
				base.EnsureFile(base.LogFilePath);
			}
			if (string.IsNullOrEmpty(base.ErrorFilePath))
			{
				base.EnsureFile(base.ErrorFilePath);
			}
			string text5 = "_catalogs/MaintenanceLogs/";
			string text6 = text5 + text2;
			this.DbLogFilePath = string.Format(CultureInfo.InvariantCulture, "{0}.txt", new object[] { text6 });
			this.DbErrorFilePath = string.Format(CultureInfo.InvariantCulture, "{0}-error.txt", new object[] { text6 });
			this.SiteLogFile = new SPUpgradeLogSiteFile(base.Id, this.DbLogFilePath, this);
			this.SiteErrorFile = new SPUpgradeLogSiteFile(base.Id, this.DbErrorFilePath, this);
		}

		// Token: 0x17009B38 RID: 39736
		// (get) Token: 0x0601E336 RID: 123702 RVA: 0x00A73B82 File Offset: 0x00A71D82
		// (set) Token: 0x0601E337 RID: 123703 RVA: 0x00A73B8A File Offset: 0x00A71D8A
		internal override string CurrentDelegate
		{
			get
			{
				return this.m_strCurrentDelegate;
			}
			set
			{
				this.m_strCurrentDelegate = value;
				if (this.HasRootUpgradeSession)
				{
					this.m_rootUpgradeSession.m_strCurrentDelegate = value;
				}
			}
		}

		// Token: 0x0401928F RID: 103055
		private SPUpgradeSession m_rootUpgradeSession;

		// Token: 0x04019290 RID: 103056
		[Persisted]
		private Guid m_rootUpgradeSessionId;

		// Token: 0x04019291 RID: 103057
		private double m_rootSessionObjectRatio = 1.0;

		// Token: 0x04019292 RID: 103058
		private SPSiteUpgradeStatus m_siteUpgradeStatus;

		// Token: 0x04019293 RID: 103059
		private SPSite m_site;

		// Token: 0x04019294 RID: 103060
		private bool m_maintenanceLogEnsured;

		// Token: 0x04019295 RID: 103061
		private string m_dbLogFilePath;

		// Token: 0x04019296 RID: 103062
		private string m_dbErrorFilePath;

		// Token: 0x04019297 RID: 103063
		private SPUpgradeLogSiteFile m_siteLogFile;

		// Token: 0x04019298 RID: 103064
		private SPUpgradeLogSiteFile m_siteErrorFile;
	}
}
