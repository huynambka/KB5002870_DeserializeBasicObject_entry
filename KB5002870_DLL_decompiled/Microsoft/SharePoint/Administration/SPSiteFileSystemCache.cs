using System;
using System.Globalization;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteFileSystemCache : ISPFileSystemCache
{
	private bool m_Enabled;

	private string m_CacheDirectory;

	private string m_CacheConfigurationFilename = "cache.ini";

	private SPSiteLookupFileSystemCache m_SiteLookupCache;

	private SPSiteIdLookupFileSystemCache m_SiteIdLookupCache;

	private SPSiteMultiUrlLookupFileSystemCache m_SiteMultiUrlLookupCache;

	internal long LastRefreshRowVersion
	{
		get
		{
			return GetLastRefreshRowVersion();
		}
		set
		{
			SetLastRefreshRowVersion(value);
		}
	}

	internal SPSiteLookupFileSystemCache SiteLookupCache => m_SiteLookupCache;

	internal SPSiteIdLookupFileSystemCache SiteIdLookupCache => m_SiteIdLookupCache;

	internal SPSiteMultiUrlLookupFileSystemCache SiteMultiUrlLookupCache => m_SiteMultiUrlLookupCache;

	internal ISPFileSystemCache ISPFSCache => this;

	bool ISPFileSystemCache.Initialized => m_CacheDirectory != null;

	string ISPFileSystemCache.CacheDirectory => m_CacheDirectory;

	bool ISPFileSystemCache.Enabled
	{
		get
		{
			return m_Enabled;
		}
		set
		{
			m_Enabled = value;
		}
	}

	internal SPSiteFileSystemCache()
	{
		m_Enabled = true;
		m_SiteLookupCache = new SPSiteLookupFileSystemCache();
		m_SiteIdLookupCache = new SPSiteIdLookupFileSystemCache();
		m_SiteMultiUrlLookupCache = new SPSiteMultiUrlLookupFileSystemCache();
	}

	internal void Initialize()
	{
		m_CacheDirectory = SPAdministrationServiceUtilities.ConfigurationDirectoryPath + "SiteMap\\";
		m_SiteLookupCache.Initialize(this, SPSiteFileSystemCacheHelper.NumberSubFolders);
		m_SiteIdLookupCache.Initialize(this, SPSiteFileSystemCacheHelper.NumberSubFolders);
		m_SiteMultiUrlLookupCache.Initialize(this, SPSiteFileSystemCacheHelper.NumberSubFolders);
	}

	internal void InvalidateCache()
	{
		InvalidateCache(initializeOnly: false);
	}

	internal void InvalidateCache(bool initializeOnly)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(ISPFSCache.CacheDirectory);
		if (!directoryInfo.Exists)
		{
			SPServer.CreateDirectory(ISPFSCache.CacheDirectory, SPAclGroupAccessLevel.WSSWPG_Full);
		}
		SiteLookupCache.InvalidateCache(initializeOnly);
		SiteIdLookupCache.InvalidateCache(initializeOnly);
		SiteMultiUrlLookupCache.InvalidateCache(initializeOnly);
		LastRefreshRowVersion = 0L;
		ISPFSCache.Enabled = true;
	}

	private long GetLastRefreshRowVersion()
	{
		long result = 0L;
		FileInfo fileInfo = new FileInfo(Path.Combine(ISPFSCache.CacheDirectory, m_CacheConfigurationFilename));
		if (fileInfo.Exists)
		{
			using FileStream stream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
			using StreamReader streamReader = new StreamReader(stream);
			string text = streamReader.ReadLine();
			if (text != null)
			{
				try
				{
					result = long.Parse(text, NumberFormatInfo.InvariantInfo);
				}
				catch (OverflowException)
				{
					ULS.SendTraceTag(6107593u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Corrupt SiteMap cache.ini detected. Defer to the next refreshed.");
					result = long.MaxValue;
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(6107594u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Corrupt SiteMap cache.ini detected. Defer to the next refreshed.");
					result = long.MaxValue;
				}
			}
		}
		return result;
	}

	private void SetLastRefreshRowVersion(long rowVersion)
	{
		SetLastRefreshRowVersionWithRetries(rowVersion);
	}

	private void SetLastRefreshRowVersionWithRetries(long rowVersion)
	{
		int num = 1;
		while (true)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(Path.Combine(ISPFSCache.CacheDirectory, m_CacheConfigurationFilename));
				using FileStream stream = fileInfo.Open(FileMode.Create, FileAccess.Write, FileShare.None);
				using StreamWriter streamWriter = new StreamWriter(stream);
				streamWriter.WriteLine(rowVersion.ToString(NumberFormatInfo.InvariantInfo));
				streamWriter.Flush();
				break;
			}
			catch (IOException ex)
			{
				if (num >= SPConstants.MaxFileAccessAttempts)
				{
					throw;
				}
				ULS.SendTraceTag(36714339u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "IOException in SetLastRefreshRowVersionWithRetries. Try # {0}. Retrying. Exception message :{1}", num, ex.Message);
				Thread.Sleep(SPServer.GetDelay(num));
			}
			num++;
		}
	}
}
