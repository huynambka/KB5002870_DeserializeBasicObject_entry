using System;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPFileSystemSubCache<K, V> : SPCache<K, V>
{
	private ISPFileSystemCache m_ParentFileSystemCache;

	private string m_CacheDirectory;

	private uint m_NumberOfSubFolders;

	internal bool Initialized
	{
		get
		{
			if (m_ParentFileSystemCache == null || m_ParentFileSystemCache.Initialized)
			{
				return m_CacheDirectory != null;
			}
			return false;
		}
	}

	internal string CacheDirectory => m_CacheDirectory;

	protected abstract string CacheDirectoryName { get; }

	protected uint NumberOfSubFolders => m_NumberOfSubFolders;

	internal long CacheSizeInByte
	{
		get
		{
			DirectoryInfo dir = new DirectoryInfo(CacheDirectory);
			return GetDirectorySizeInByte(dir);
		}
	}

	protected override V GetValue(K key)
	{
		if (!Initialized)
		{
			return default(V);
		}
		return FetchValueFromFileSystemSubCache(key);
	}

	protected override void SetValue(K key, V value)
	{
		PutValueToFileSystemSubCache(key, value);
	}

	protected override bool RemoveByKey(K key)
	{
		return RemoveFromFileSystemSubCache(key);
	}

	internal override bool Invalidate(K key)
	{
		if (!Enabled)
		{
			return false;
		}
		return Remove(key);
	}

	internal SPFileSystemSubCache()
	{
		Enabled = true;
	}

	internal void Initialize(ISPFileSystemCache parentFileSytemCache, uint numSubFolders)
	{
		m_ParentFileSystemCache = parentFileSytemCache;
		m_NumberOfSubFolders = numSubFolders;
		m_CacheDirectory = Path.Combine(m_ParentFileSystemCache.CacheDirectory, CacheDirectoryName);
	}

	internal void Initialize(string cacheDirectory, uint numSubFolders)
	{
		m_NumberOfSubFolders = numSubFolders;
		m_CacheDirectory = Path.Combine(cacheDirectory, CacheDirectoryName);
	}

	internal virtual void InvalidateCache()
	{
		InvalidateCache(initializeOnly: false);
	}

	internal virtual void InvalidateCache(bool initializeOnly)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(CacheDirectory);
		if (directoryInfo.Exists)
		{
			if (!initializeOnly)
			{
				ULS.SendTraceTag(6107591u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing file system sub cache [{0}] and clearing existing cache files.", CacheDirectory);
				Enabled = false;
				if (m_NumberOfSubFolders != 0)
				{
					DirectoryInfo[] directories = directoryInfo.GetDirectories();
					foreach (DirectoryInfo directoryInfo2 in directories)
					{
						directoryInfo2.Delete(recursive: true);
					}
				}
				else
				{
					FileInfo[] files = directoryInfo.GetFiles();
					foreach (FileInfo fileInfo in files)
					{
						fileInfo.Delete();
					}
				}
			}
		}
		else if (!directoryInfo.Exists)
		{
			SPServer.CreateDirectory(CacheDirectory, SPAclGroupAccessLevel.WSSWPG_Full);
		}
		CreateSubDirectoriesIfNeeded();
		try
		{
			Directory.SetLastWriteTime(directoryInfo.FullName, DateTime.Now);
		}
		catch (IOException)
		{
		}
		Enabled = true;
	}

	private void CreateSubDirectoriesIfNeeded()
	{
		if (m_NumberOfSubFolders == 0)
		{
			return;
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(CacheDirectory);
		if (directoryInfo.Exists)
		{
			for (uint num = 0u; num < m_NumberOfSubFolders; num++)
			{
				string subFolderNameByIndex = SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(num);
				Directory.CreateDirectory(Path.Combine(CacheDirectory, subFolderNameByIndex));
			}
		}
	}

	protected abstract V FetchValueFromFileSystemSubCache(K key);

	protected abstract void PutValueToFileSystemSubCache(K key, V value);

	protected abstract bool RemoveFromFileSystemSubCache(K key);

	internal abstract FileInfo GetCacheFileInfoFromSubCacheKey(K key);

	private long GetDirectorySizeInByte(DirectoryInfo dir)
	{
		long num = 0L;
		num += dir.EnumerateFiles().Sum((FileInfo file) => file.Length);
		return num + dir.EnumerateDirectories().Sum((DirectoryInfo subdir) => GetDirectorySizeInByte(subdir));
	}
}
