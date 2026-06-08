using System;
using System.Globalization;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001673 RID: 5747
	internal class SPSiteFileSystemCache : ISPFileSystemCache
	{
		// Token: 0x0600E96A RID: 59754 RVA: 0x005B4353 File Offset: 0x005B2553
		internal SPSiteFileSystemCache()
		{
			this.m_Enabled = true;
			this.m_SiteLookupCache = new SPSiteLookupFileSystemCache();
			this.m_SiteIdLookupCache = new SPSiteIdLookupFileSystemCache();
			this.m_SiteMultiUrlLookupCache = new SPSiteMultiUrlLookupFileSystemCache();
		}

		// Token: 0x0600E96B RID: 59755 RVA: 0x005B4390 File Offset: 0x005B2590
		internal void Initialize()
		{
			this.m_CacheDirectory = SPAdministrationServiceUtilities.ConfigurationDirectoryPath + "SiteMap\\";
			this.m_SiteLookupCache.Initialize(this, SPSiteFileSystemCacheHelper.NumberSubFolders);
			this.m_SiteIdLookupCache.Initialize(this, SPSiteFileSystemCacheHelper.NumberSubFolders);
			this.m_SiteMultiUrlLookupCache.Initialize(this, SPSiteFileSystemCacheHelper.NumberSubFolders);
		}

		// Token: 0x0600E96C RID: 59756 RVA: 0x005B43E5 File Offset: 0x005B25E5
		internal void InvalidateCache()
		{
			this.InvalidateCache(false);
		}

		// Token: 0x0600E96D RID: 59757 RVA: 0x005B43F0 File Offset: 0x005B25F0
		internal void InvalidateCache(bool initializeOnly)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(this.ISPFSCache.CacheDirectory);
			if (!directoryInfo.Exists)
			{
				SPServer.CreateDirectory(this.ISPFSCache.CacheDirectory, SPAclGroupAccessLevel.WSSWPG_Full);
			}
			this.SiteLookupCache.InvalidateCache(initializeOnly);
			this.SiteIdLookupCache.InvalidateCache(initializeOnly);
			this.SiteMultiUrlLookupCache.InvalidateCache(initializeOnly);
			this.LastRefreshRowVersion = 0L;
			this.ISPFSCache.Enabled = true;
		}

		// Token: 0x17004755 RID: 18261
		// (get) Token: 0x0600E96E RID: 59758 RVA: 0x005B4460 File Offset: 0x005B2660
		// (set) Token: 0x0600E96F RID: 59759 RVA: 0x005B4468 File Offset: 0x005B2668
		internal long LastRefreshRowVersion
		{
			get
			{
				return this.GetLastRefreshRowVersion();
			}
			set
			{
				this.SetLastRefreshRowVersion(value);
			}
		}

		// Token: 0x17004756 RID: 18262
		// (get) Token: 0x0600E970 RID: 59760 RVA: 0x005B4471 File Offset: 0x005B2671
		internal SPSiteLookupFileSystemCache SiteLookupCache
		{
			get
			{
				return this.m_SiteLookupCache;
			}
		}

		// Token: 0x17004757 RID: 18263
		// (get) Token: 0x0600E971 RID: 59761 RVA: 0x005B4479 File Offset: 0x005B2679
		internal SPSiteIdLookupFileSystemCache SiteIdLookupCache
		{
			get
			{
				return this.m_SiteIdLookupCache;
			}
		}

		// Token: 0x17004758 RID: 18264
		// (get) Token: 0x0600E972 RID: 59762 RVA: 0x005B4481 File Offset: 0x005B2681
		internal SPSiteMultiUrlLookupFileSystemCache SiteMultiUrlLookupCache
		{
			get
			{
				return this.m_SiteMultiUrlLookupCache;
			}
		}

		// Token: 0x17004759 RID: 18265
		// (get) Token: 0x0600E973 RID: 59763 RVA: 0x005B4489 File Offset: 0x005B2689
		internal ISPFileSystemCache ISPFSCache
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700475A RID: 18266
		// (get) Token: 0x0600E974 RID: 59764 RVA: 0x005B448C File Offset: 0x005B268C
		bool ISPFileSystemCache.Initialized
		{
			get
			{
				return this.m_CacheDirectory != null;
			}
		}

		// Token: 0x1700475B RID: 18267
		// (get) Token: 0x0600E975 RID: 59765 RVA: 0x005B449A File Offset: 0x005B269A
		string ISPFileSystemCache.CacheDirectory
		{
			get
			{
				return this.m_CacheDirectory;
			}
		}

		// Token: 0x1700475C RID: 18268
		// (get) Token: 0x0600E976 RID: 59766 RVA: 0x005B44A2 File Offset: 0x005B26A2
		// (set) Token: 0x0600E977 RID: 59767 RVA: 0x005B44AA File Offset: 0x005B26AA
		bool ISPFileSystemCache.Enabled
		{
			get
			{
				return this.m_Enabled;
			}
			set
			{
				this.m_Enabled = value;
			}
		}

		// Token: 0x0600E978 RID: 59768 RVA: 0x005B44B4 File Offset: 0x005B26B4
		private long GetLastRefreshRowVersion()
		{
			long num = 0L;
			FileInfo fileInfo = new FileInfo(Path.Combine(this.ISPFSCache.CacheDirectory, this.m_CacheConfigurationFilename));
			if (fileInfo.Exists)
			{
				using (FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					using (StreamReader streamReader = new StreamReader(fileStream))
					{
						string text = streamReader.ReadLine();
						if (text != null)
						{
							try
							{
								num = long.Parse(text, NumberFormatInfo.InvariantInfo);
							}
							catch (OverflowException)
							{
								ULS.SendTraceTag(6107593U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Corrupt SiteMap cache.ini detected. Defer to the next refreshed.");
								num = long.MaxValue;
							}
							catch (FormatException)
							{
								ULS.SendTraceTag(6107594U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Corrupt SiteMap cache.ini detected. Defer to the next refreshed.");
								num = long.MaxValue;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0600E979 RID: 59769 RVA: 0x005B45AC File Offset: 0x005B27AC
		private void SetLastRefreshRowVersion(long rowVersion)
		{
			this.SetLastRefreshRowVersionWithRetries(rowVersion);
		}

		// Token: 0x0600E97A RID: 59770 RVA: 0x005B45B8 File Offset: 0x005B27B8
		private void SetLastRefreshRowVersionWithRetries(long rowVersion)
		{
			int num = 1;
			for (;;)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(Path.Combine(this.ISPFSCache.CacheDirectory, this.m_CacheConfigurationFilename));
					using (FileStream fileStream = fileInfo.Open(FileMode.Create, FileAccess.Write, FileShare.None))
					{
						using (StreamWriter streamWriter = new StreamWriter(fileStream))
						{
							streamWriter.WriteLine(rowVersion.ToString(NumberFormatInfo.InvariantInfo));
							streamWriter.Flush();
						}
					}
					break;
				}
				catch (IOException ex)
				{
					if (num >= SPConstants.MaxFileAccessAttempts)
					{
						throw;
					}
					ULS.SendTraceTag(36714339U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "IOException in SetLastRefreshRowVersionWithRetries. Try # {0}. Retrying. Exception message :{1}", new object[] { num, ex.Message });
					Thread.Sleep(SPServer.GetDelay(num));
				}
				num++;
			}
		}

		// Token: 0x040092AF RID: 37551
		private bool m_Enabled;

		// Token: 0x040092B0 RID: 37552
		private string m_CacheDirectory;

		// Token: 0x040092B1 RID: 37553
		private string m_CacheConfigurationFilename = "cache.ini";

		// Token: 0x040092B2 RID: 37554
		private SPSiteLookupFileSystemCache m_SiteLookupCache;

		// Token: 0x040092B3 RID: 37555
		private SPSiteIdLookupFileSystemCache m_SiteIdLookupCache;

		// Token: 0x040092B4 RID: 37556
		private SPSiteMultiUrlLookupFileSystemCache m_SiteMultiUrlLookupCache;
	}
}
