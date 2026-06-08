using System;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000898 RID: 2200
	internal abstract class SPFileSystemSubCache<K, V> : SPCache<K, V>
	{
		// Token: 0x060059DC RID: 23004 RVA: 0x002B2680 File Offset: 0x002B0880
		protected override V GetValue(K key)
		{
			if (!this.Initialized)
			{
				return default(V);
			}
			return this.FetchValueFromFileSystemSubCache(key);
		}

		// Token: 0x060059DD RID: 23005 RVA: 0x002B26A6 File Offset: 0x002B08A6
		protected override void SetValue(K key, V value)
		{
			this.PutValueToFileSystemSubCache(key, value);
		}

		// Token: 0x060059DE RID: 23006 RVA: 0x002B26B0 File Offset: 0x002B08B0
		protected override bool RemoveByKey(K key)
		{
			return this.RemoveFromFileSystemSubCache(key);
		}

		// Token: 0x060059DF RID: 23007 RVA: 0x002B26B9 File Offset: 0x002B08B9
		internal override bool Invalidate(K key)
		{
			return this.Enabled && base.Remove(key);
		}

		// Token: 0x17001915 RID: 6421
		// (get) Token: 0x060059E0 RID: 23008 RVA: 0x002B26CC File Offset: 0x002B08CC
		internal bool Initialized
		{
			get
			{
				return (this.m_ParentFileSystemCache == null || this.m_ParentFileSystemCache.Initialized) && this.m_CacheDirectory != null;
			}
		}

		// Token: 0x17001916 RID: 6422
		// (get) Token: 0x060059E1 RID: 23009 RVA: 0x002B26F1 File Offset: 0x002B08F1
		internal string CacheDirectory
		{
			get
			{
				return this.m_CacheDirectory;
			}
		}

		// Token: 0x17001917 RID: 6423
		// (get) Token: 0x060059E2 RID: 23010
		protected abstract string CacheDirectoryName { get; }

		// Token: 0x17001918 RID: 6424
		// (get) Token: 0x060059E3 RID: 23011 RVA: 0x002B26F9 File Offset: 0x002B08F9
		protected uint NumberOfSubFolders
		{
			get
			{
				return this.m_NumberOfSubFolders;
			}
		}

		// Token: 0x17001919 RID: 6425
		// (get) Token: 0x060059E4 RID: 23012 RVA: 0x002B2704 File Offset: 0x002B0904
		internal long CacheSizeInByte
		{
			get
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(this.CacheDirectory);
				return this.GetDirectorySizeInByte(directoryInfo);
			}
		}

		// Token: 0x060059E5 RID: 23013 RVA: 0x002B2724 File Offset: 0x002B0924
		internal SPFileSystemSubCache()
		{
			this.Enabled = true;
		}

		// Token: 0x060059E6 RID: 23014 RVA: 0x002B2733 File Offset: 0x002B0933
		internal void Initialize(ISPFileSystemCache parentFileSytemCache, uint numSubFolders)
		{
			this.m_ParentFileSystemCache = parentFileSytemCache;
			this.m_NumberOfSubFolders = numSubFolders;
			this.m_CacheDirectory = Path.Combine(this.m_ParentFileSystemCache.CacheDirectory, this.CacheDirectoryName);
		}

		// Token: 0x060059E7 RID: 23015 RVA: 0x002B275F File Offset: 0x002B095F
		internal void Initialize(string cacheDirectory, uint numSubFolders)
		{
			this.m_NumberOfSubFolders = numSubFolders;
			this.m_CacheDirectory = Path.Combine(cacheDirectory, this.CacheDirectoryName);
		}

		// Token: 0x060059E8 RID: 23016 RVA: 0x002B277A File Offset: 0x002B097A
		internal virtual void InvalidateCache()
		{
			this.InvalidateCache(false);
		}

		// Token: 0x060059E9 RID: 23017 RVA: 0x002B2784 File Offset: 0x002B0984
		internal virtual void InvalidateCache(bool initializeOnly)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(this.CacheDirectory);
			if (directoryInfo.Exists)
			{
				if (!initializeOnly)
				{
					ULS.SendTraceTag(6107591U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing file system sub cache [{0}] and clearing existing cache files.", new object[] { this.CacheDirectory });
					this.Enabled = false;
					if (this.m_NumberOfSubFolders > 0U)
					{
						foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
						{
							directoryInfo2.Delete(true);
						}
					}
					else
					{
						foreach (FileInfo fileInfo in directoryInfo.GetFiles())
						{
							fileInfo.Delete();
						}
					}
				}
			}
			else if (!directoryInfo.Exists)
			{
				SPServer.CreateDirectory(this.CacheDirectory, SPAclGroupAccessLevel.WSSWPG_Full);
			}
			this.CreateSubDirectoriesIfNeeded();
			try
			{
				Directory.SetLastWriteTime(directoryInfo.FullName, DateTime.Now);
			}
			catch (IOException)
			{
			}
			this.Enabled = true;
		}

		// Token: 0x060059EA RID: 23018 RVA: 0x002B2880 File Offset: 0x002B0A80
		private void CreateSubDirectoriesIfNeeded()
		{
			if (this.m_NumberOfSubFolders > 0U)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(this.CacheDirectory);
				if (directoryInfo.Exists)
				{
					for (uint num = 0U; num < this.m_NumberOfSubFolders; num += 1U)
					{
						string subFolderNameByIndex = SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex((ulong)num);
						Directory.CreateDirectory(Path.Combine(this.CacheDirectory, subFolderNameByIndex));
					}
				}
			}
		}

		// Token: 0x060059EB RID: 23019
		protected abstract V FetchValueFromFileSystemSubCache(K key);

		// Token: 0x060059EC RID: 23020
		protected abstract void PutValueToFileSystemSubCache(K key, V value);

		// Token: 0x060059ED RID: 23021
		protected abstract bool RemoveFromFileSystemSubCache(K key);

		// Token: 0x060059EE RID: 23022
		internal abstract FileInfo GetCacheFileInfoFromSubCacheKey(K key);

		// Token: 0x060059EF RID: 23023 RVA: 0x002B28E8 File Offset: 0x002B0AE8
		private long GetDirectorySizeInByte(DirectoryInfo dir)
		{
			long num = 0L;
			num += dir.EnumerateFiles().Sum<FileInfo>((FileInfo file) => file.Length);
			return num + dir.EnumerateDirectories().Sum<DirectoryInfo>((DirectoryInfo subdir) => this.GetDirectorySizeInByte(subdir));
		}

		// Token: 0x04003680 RID: 13952
		private ISPFileSystemCache m_ParentFileSystemCache;

		// Token: 0x04003681 RID: 13953
		private string m_CacheDirectory;

		// Token: 0x04003682 RID: 13954
		private uint m_NumberOfSubFolders;
	}
}
