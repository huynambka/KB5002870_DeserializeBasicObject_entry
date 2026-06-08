using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPExtensionMapCache : SPFileSystemSubCache<Guid, SPDatabaseExtensionLookup>
{
	private string m_CacheConfigurationFilename = "cache.ini";

	private string m_CacheLogFilename;

	private static SPExtensionMapCache s_ExtensionMapCache = null;

	private static DataContractSerializer s_DataSerializer = new DataContractSerializer(typeof(SPDatabaseExtensionLookup));

	private static ConcurrentDictionary<Guid, SPExtensionMapCacheLogEntry> s_DictCacheActivity = new ConcurrentDictionary<Guid, SPExtensionMapCacheLogEntry>();

	private static int s_DictCacheActivityBufferSize = 10;

	private static readonly DateTime s_ObsoleteDate = new DateTime(2017, 8, 31);

	private Guid s_DiscardOldCacheKillSwitch = new Guid("c20b8dba-3eba-4c3a-afa6-ca6232897686");

	private string s_DiscardOldCacheDescription = "DiscardOldCacheKillSwitch";

	private string s_DiscardOldCacheModifiedDate = "9/4/2017";

	private string CacheLogFilename
	{
		get
		{
			if (m_CacheLogFilename == null)
			{
				m_CacheLogFilename = $"Cache-{Process.GetCurrentProcess().Id}.log";
			}
			return m_CacheLogFilename;
		}
	}

	public bool IsFileSystemCacheEnabled => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableFileSystemExtensionMapCache);

	public bool IsRecordingEnabled => SPFarm.CheckFlag((ServerDebugFlags)10005);

	internal static SPExtensionMapCache Local
	{
		get
		{
			if (s_ExtensionMapCache == null)
			{
				s_ExtensionMapCache = new SPExtensionMapCache();
				s_ExtensionMapCache.Initialize(SPAdministrationServiceUtilities.ConfigurationDirectoryPath, SPSiteFileSystemCacheHelper.NumberSubFolders);
				s_ExtensionMapCache.InvalidateCache(initializeOnly: true);
			}
			return s_ExtensionMapCache;
		}
	}

	protected override string CacheDirectoryName => "ExtensionMapCache";

	public Dictionary<Guid, int> GetFromCache(Guid siteSubscriptionId)
	{
		return base[siteSubscriptionId]?.Data;
	}

	public void RefreshCache(Guid siteSubscriptionId, Dictionary<Guid, int> data)
	{
		SPDatabaseExtensionLookup sPDatabaseExtensionLookup = new SPDatabaseExtensionLookup();
		sPDatabaseExtensionLookup.Data = data;
		base[siteSubscriptionId] = sPDatabaseExtensionLookup;
	}

	public void LogActivity(SPExtensionMapCacheActivity activity, Guid subscriptionId, object data1, object data2)
	{
		if (IsRecordingEnabled)
		{
			DateTime now = DateTime.Now;
			SPExtensionMapCacheLogEntry sPExtensionMapCacheLogEntry = new SPExtensionMapCacheLogEntry();
			sPExtensionMapCacheLogEntry.TimeStamp = now;
			sPExtensionMapCacheLogEntry.ProcessName = SPSecurity.ProcessName;
			sPExtensionMapCacheLogEntry.ProcessId = SPSecurity.ProcessId;
			sPExtensionMapCacheLogEntry.ThreadId = SPGlobal.GetUnmanagedThreadId();
			sPExtensionMapCacheLogEntry.Activity = activity;
			sPExtensionMapCacheLogEntry.SiteSubscriptionId = subscriptionId;
			sPExtensionMapCacheLogEntry.Data1 = ((data1 == null) ? string.Empty : data1.ToString());
			sPExtensionMapCacheLogEntry.Data2 = ((data2 == null) ? string.Empty : data2.ToString());
			Guid key = Guid.NewGuid();
			s_DictCacheActivity[key] = sPExtensionMapCacheLogEntry;
			if (s_DictCacheActivity.Count > s_DictCacheActivityBufferSize)
			{
				FlushActivityLog();
			}
		}
	}

	public void FlushActivityLog()
	{
		ConcurrentDictionary<Guid, SPExtensionMapCacheLogEntry> value = new ConcurrentDictionary<Guid, SPExtensionMapCacheLogEntry>();
		value = Interlocked.Exchange(ref s_DictCacheActivity, value);
		FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, CacheLogFilename));
		StreamWriter streamWriter = null;
		streamWriter = ((!fileInfo.Exists) ? fileInfo.CreateText() : fileInfo.AppendText());
		if (streamWriter == null)
		{
			return;
		}
		streamWriter.AutoFlush = true;
		try
		{
			foreach (SPExtensionMapCacheLogEntry value2 in value.Values)
			{
				streamWriter.WriteLine(value2.ToString());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7177628u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Lost [{0}] extension map activity log entries in [{1}] due to exception: {2}.", value.Values.Count, CacheLogFilename, ex);
		}
		finally
		{
			streamWriter.Close();
		}
	}

	public List<SPExtensionMapCacheLogEntry> ReadActivityLog(DateTime startTime, DateTime endTime)
	{
		FlushActivityLog();
		FileInfo fileInfo = new FileInfo(Path.Combine(Local.CacheDirectory, CacheLogFilename));
		List<SPExtensionMapCacheLogEntry> list = new List<SPExtensionMapCacheLogEntry>();
		if (fileInfo.Exists)
		{
			using FileStream stream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
			using StreamReader streamReader = new StreamReader(stream);
			string s;
			while ((s = streamReader.ReadLine()) != null)
			{
				SPExtensionMapCacheLogEntry sPExtensionMapCacheLogEntry = SPExtensionMapCacheLogEntry.Parse(s);
				if (!(sPExtensionMapCacheLogEntry.TimeStamp < startTime) && !(sPExtensionMapCacheLogEntry.TimeStamp > endTime))
				{
					list.Add(sPExtensionMapCacheLogEntry);
				}
			}
		}
		return list;
	}

	internal override void InvalidateCache()
	{
		InvalidateCache(initializeOnly: false);
	}

	internal override void InvalidateCache(bool initializeOnly)
	{
		base.InvalidateCache(initializeOnly);
		ULS.SendTraceTag(8222931u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "InvalidateCache called with [{0}]", initializeOnly);
		if (!initializeOnly)
		{
			ULS.SendTraceTag(8222932u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalidate the entire ExtensionMap file cache");
			SetLastRefreshRowVersion(0L);
		}
	}

	internal long GetLastRefreshRowVersion()
	{
		long result = 0L;
		FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, m_CacheConfigurationFilename));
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
					ULS.SendTraceTag(7177629u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Corrupt Extension map {0} detected. Defer to the next refreshed.", m_CacheConfigurationFilename);
					result = long.MaxValue;
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(7177630u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Corrupt Extension Map {0} detected. Defer to the next refreshed.", m_CacheConfigurationFilename);
					result = long.MaxValue;
				}
			}
		}
		return result;
	}

	internal void SetLastRefreshRowVersion(long rowVersion)
	{
		FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, m_CacheConfigurationFilename));
		using FileStream stream = fileInfo.Open(FileMode.Create, FileAccess.Write, FileShare.None);
		using StreamWriter streamWriter = new StreamWriter(stream);
		streamWriter.WriteLine(rowVersion.ToString(NumberFormatInfo.InvariantInfo));
		streamWriter.Flush();
	}

	internal SPDatabaseExtensionLookup ReadFromXml(XmlReader xr)
	{
		return s_DataSerializer.ReadObject(xr) as SPDatabaseExtensionLookup;
	}

	internal void WriteToXml(Stream fs, SPDatabaseExtensionLookup value)
	{
		s_DataSerializer.WriteObject(fs, value);
	}

	protected override SPDatabaseExtensionLookup FetchValueFromFileSystemSubCache(Guid siteSubscriptionId)
	{
		SPDatabaseExtensionLookup result = null;
		FileInfo cacheFileInfoFromSubCacheKey = GetCacheFileInfoFromSubCacheKey(siteSubscriptionId);
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				if (!cacheFileInfoFromSubCacheKey.Exists)
				{
					ULS.SendTraceTag(7903362u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Extension map for subscription {0} does not exist in file system cache", siteSubscriptionId);
					return null;
				}
				if (!SPKillSwitch.IsActivated(s_DiscardOldCacheKillSwitch, s_DiscardOldCacheDescription, s_DiscardOldCacheModifiedDate) && cacheFileInfoFromSubCacheKey.LastWriteTime < s_ObsoleteDate)
				{
					ULS.SendTraceTag(24646940u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Extension map for subscription {0} is too old, and should be discarded", siteSubscriptionId);
					return null;
				}
				using FileStream fileStream = SPServer.OpenFile(cacheFileInfoFromSubCacheKey, forWriting: false);
				if (fileStream == null)
				{
					ULS.SendTraceTag(7903363u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Extension map for subscription {0} cannot be read from file system cache", siteSubscriptionId);
					return null;
				}
				using XmlReader xr = XmlReader.Create(fileStream);
				result = ReadFromXml(xr);
			}
		}
		catch (UnauthorizedAccessException)
		{
			result = null;
		}
		catch (XmlException)
		{
			result = null;
		}
		catch (FileNotFoundException)
		{
			result = null;
		}
		catch (SerializationException)
		{
			result = null;
		}
		catch (DirectoryNotFoundException)
		{
			result = null;
		}
		catch (Exception)
		{
			result = null;
			throw;
		}
		return result;
	}

	protected override void PutValueToFileSystemSubCache(Guid siteSubscriptionId, SPDatabaseExtensionLookup value)
	{
		string fullName = GetCacheFileInfoFromSubCacheKey(siteSubscriptionId).FullName;
		FileInfo fi = new FileInfo(fullName + ".tmp");
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				using (FileStream fs = SPServer.OpenFile(fi, forWriting: true))
				{
					WriteToXml(fs, value);
				}
				SPServer.CopyFile(fi, fullName, overwrite: true);
				SPServer.DeleteFileOrDirectory(fi);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7177631u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The entry cannot be added to the file system extension map cache.  The item will be placed in the cache on the next fetch. {0}", ex.ToString());
		}
	}

	protected override bool RemoveFromFileSystemSubCache(Guid siteSubscriptionId)
	{
		FileInfo cacheFileInfoFromSubCacheKey = GetCacheFileInfoFromSubCacheKey(siteSubscriptionId);
		if (!SPFarm.CheckFlag((ServerDebugFlags)52011))
		{
			return SPSiteFileSystemCacheHelper.TryDeleteFile(cacheFileInfoFromSubCacheKey, 5);
		}
		bool exists = cacheFileInfoFromSubCacheKey.Exists;
		if (exists)
		{
			SPSiteFileSystemCacheHelper.DeleteFileWithRetry(cacheFileInfoFromSubCacheKey, 5);
		}
		return exists;
	}

	internal override FileInfo GetCacheFileInfoFromSubCacheKey(Guid siteSubscriptionId)
	{
		string cacheDirectory = base.CacheDirectory;
		new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
		string text = siteSubscriptionId.ToString();
		if (base.NumberOfSubFolders != 0)
		{
			byte[] value = siteSubscriptionId.ToByteArray();
			text = Path.Combine(SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(BitConverter.ToUInt64(value, 0) % base.NumberOfSubFolders), text);
		}
		return new FileInfo(Path.Combine(cacheDirectory, text + ".xml"));
	}
}
