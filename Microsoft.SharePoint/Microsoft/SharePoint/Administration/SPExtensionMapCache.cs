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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000899 RID: 2201
	internal class SPExtensionMapCache : SPFileSystemSubCache<Guid, SPDatabaseExtensionLookup>
	{
		// Token: 0x1700191A RID: 6426
		// (get) Token: 0x060059F2 RID: 23026 RVA: 0x002B293E File Offset: 0x002B0B3E
		private string CacheLogFilename
		{
			get
			{
				if (this.m_CacheLogFilename == null)
				{
					this.m_CacheLogFilename = string.Format("Cache-{0}.log", Process.GetCurrentProcess().Id);
				}
				return this.m_CacheLogFilename;
			}
		}

		// Token: 0x1700191B RID: 6427
		// (get) Token: 0x060059F3 RID: 23027 RVA: 0x002B296D File Offset: 0x002B0B6D
		public bool IsFileSystemCacheEnabled
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableFileSystemExtensionMapCache);
			}
		}

		// Token: 0x1700191C RID: 6428
		// (get) Token: 0x060059F4 RID: 23028 RVA: 0x002B2979 File Offset: 0x002B0B79
		public bool IsRecordingEnabled
		{
			get
			{
				return SPFarm.CheckFlag(ServerDebugFlags.EnableFileSystemExtensionMapCacheRecording);
			}
		}

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x060059F5 RID: 23029 RVA: 0x002B2985 File Offset: 0x002B0B85
		internal static SPExtensionMapCache Local
		{
			get
			{
				if (SPExtensionMapCache.s_ExtensionMapCache == null)
				{
					SPExtensionMapCache.s_ExtensionMapCache = new SPExtensionMapCache();
					SPExtensionMapCache.s_ExtensionMapCache.Initialize(SPAdministrationServiceUtilities.ConfigurationDirectoryPath, SPSiteFileSystemCacheHelper.NumberSubFolders);
					SPExtensionMapCache.s_ExtensionMapCache.InvalidateCache(true);
				}
				return SPExtensionMapCache.s_ExtensionMapCache;
			}
		}

		// Token: 0x1700191E RID: 6430
		// (get) Token: 0x060059F6 RID: 23030 RVA: 0x002B29BC File Offset: 0x002B0BBC
		protected override string CacheDirectoryName
		{
			get
			{
				return "ExtensionMapCache";
			}
		}

		// Token: 0x060059F7 RID: 23031 RVA: 0x002B29C4 File Offset: 0x002B0BC4
		public Dictionary<Guid, int> GetFromCache(Guid siteSubscriptionId)
		{
			SPDatabaseExtensionLookup spdatabaseExtensionLookup = base[siteSubscriptionId];
			if (spdatabaseExtensionLookup != null)
			{
				return spdatabaseExtensionLookup.Data;
			}
			return null;
		}

		// Token: 0x060059F8 RID: 23032 RVA: 0x002B29E4 File Offset: 0x002B0BE4
		public void RefreshCache(Guid siteSubscriptionId, Dictionary<Guid, int> data)
		{
			base[siteSubscriptionId] = new SPDatabaseExtensionLookup
			{
				Data = data
			};
		}

		// Token: 0x060059F9 RID: 23033 RVA: 0x002B2A08 File Offset: 0x002B0C08
		public void LogActivity(SPExtensionMapCacheActivity activity, Guid subscriptionId, object data1, object data2)
		{
			if (this.IsRecordingEnabled)
			{
				DateTime now = DateTime.Now;
				SPExtensionMapCacheLogEntry spextensionMapCacheLogEntry = new SPExtensionMapCacheLogEntry();
				spextensionMapCacheLogEntry.TimeStamp = now;
				spextensionMapCacheLogEntry.ProcessName = SPSecurity.ProcessName;
				spextensionMapCacheLogEntry.ProcessId = SPSecurity.ProcessId;
				spextensionMapCacheLogEntry.ThreadId = SPGlobal.GetUnmanagedThreadId();
				spextensionMapCacheLogEntry.Activity = activity;
				spextensionMapCacheLogEntry.SiteSubscriptionId = subscriptionId;
				spextensionMapCacheLogEntry.Data1 = ((data1 == null) ? string.Empty : data1.ToString());
				spextensionMapCacheLogEntry.Data2 = ((data2 == null) ? string.Empty : data2.ToString());
				Guid guid = Guid.NewGuid();
				SPExtensionMapCache.s_DictCacheActivity[guid] = spextensionMapCacheLogEntry;
				if (SPExtensionMapCache.s_DictCacheActivity.Count > SPExtensionMapCache.s_DictCacheActivityBufferSize)
				{
					this.FlushActivityLog();
				}
			}
		}

		// Token: 0x060059FA RID: 23034 RVA: 0x002B2ABC File Offset: 0x002B0CBC
		public void FlushActivityLog()
		{
			ConcurrentDictionary<Guid, SPExtensionMapCacheLogEntry> concurrentDictionary = new ConcurrentDictionary<Guid, SPExtensionMapCacheLogEntry>();
			concurrentDictionary = Interlocked.Exchange<ConcurrentDictionary<Guid, SPExtensionMapCacheLogEntry>>(ref SPExtensionMapCache.s_DictCacheActivity, concurrentDictionary);
			FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, this.CacheLogFilename));
			StreamWriter streamWriter = null;
			if (fileInfo.Exists)
			{
				streamWriter = fileInfo.AppendText();
			}
			else
			{
				streamWriter = fileInfo.CreateText();
			}
			if (streamWriter != null)
			{
				streamWriter.AutoFlush = true;
				try
				{
					foreach (SPExtensionMapCacheLogEntry spextensionMapCacheLogEntry in concurrentDictionary.Values)
					{
						streamWriter.WriteLine(spextensionMapCacheLogEntry.ToString());
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7177628U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Lost [{0}] extension map activity log entries in [{1}] due to exception: {2}.", new object[]
					{
						concurrentDictionary.Values.Count,
						this.CacheLogFilename,
						ex
					});
				}
				finally
				{
					streamWriter.Close();
				}
			}
		}

		// Token: 0x060059FB RID: 23035 RVA: 0x002B2BD0 File Offset: 0x002B0DD0
		public List<SPExtensionMapCacheLogEntry> ReadActivityLog(DateTime startTime, DateTime endTime)
		{
			this.FlushActivityLog();
			FileInfo fileInfo = new FileInfo(Path.Combine(SPExtensionMapCache.Local.CacheDirectory, this.CacheLogFilename));
			List<SPExtensionMapCacheLogEntry> list = new List<SPExtensionMapCacheLogEntry>();
			if (fileInfo.Exists)
			{
				using (FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					using (StreamReader streamReader = new StreamReader(fileStream))
					{
						string text;
						while ((text = streamReader.ReadLine()) != null)
						{
							SPExtensionMapCacheLogEntry spextensionMapCacheLogEntry = SPExtensionMapCacheLogEntry.Parse(text);
							if (!(spextensionMapCacheLogEntry.TimeStamp < startTime) && !(spextensionMapCacheLogEntry.TimeStamp > endTime))
							{
								list.Add(spextensionMapCacheLogEntry);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060059FC RID: 23036 RVA: 0x002B2C90 File Offset: 0x002B0E90
		internal override void InvalidateCache()
		{
			this.InvalidateCache(false);
		}

		// Token: 0x060059FD RID: 23037 RVA: 0x002B2C9C File Offset: 0x002B0E9C
		internal override void InvalidateCache(bool initializeOnly)
		{
			base.InvalidateCache(initializeOnly);
			ULS.SendTraceTag(8222931U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "InvalidateCache called with [{0}]", new object[] { initializeOnly });
			if (!initializeOnly)
			{
				ULS.SendTraceTag(8222932U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalidate the entire ExtensionMap file cache");
				this.SetLastRefreshRowVersion(0L);
			}
		}

		// Token: 0x060059FE RID: 23038 RVA: 0x002B2CF8 File Offset: 0x002B0EF8
		internal long GetLastRefreshRowVersion()
		{
			long num = 0L;
			FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, this.m_CacheConfigurationFilename));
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
								ULS.SendTraceTag(7177629U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Corrupt Extension map {0} detected. Defer to the next refreshed.", new object[] { this.m_CacheConfigurationFilename });
								num = long.MaxValue;
							}
							catch (FormatException)
							{
								ULS.SendTraceTag(7177630U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Corrupt Extension Map {0} detected. Defer to the next refreshed.", new object[] { this.m_CacheConfigurationFilename });
								num = long.MaxValue;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060059FF RID: 23039 RVA: 0x002B2E14 File Offset: 0x002B1014
		internal void SetLastRefreshRowVersion(long rowVersion)
		{
			FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, this.m_CacheConfigurationFilename));
			using (FileStream fileStream = fileInfo.Open(FileMode.Create, FileAccess.Write, FileShare.None))
			{
				using (StreamWriter streamWriter = new StreamWriter(fileStream))
				{
					streamWriter.WriteLine(rowVersion.ToString(NumberFormatInfo.InvariantInfo));
					streamWriter.Flush();
				}
			}
		}

		// Token: 0x06005A00 RID: 23040 RVA: 0x002B2E98 File Offset: 0x002B1098
		internal SPDatabaseExtensionLookup ReadFromXml(XmlReader xr)
		{
			return SPExtensionMapCache.s_DataSerializer.ReadObject(xr) as SPDatabaseExtensionLookup;
		}

		// Token: 0x06005A01 RID: 23041 RVA: 0x002B2EAA File Offset: 0x002B10AA
		internal void WriteToXml(Stream fs, SPDatabaseExtensionLookup value)
		{
			SPExtensionMapCache.s_DataSerializer.WriteObject(fs, value);
		}

		// Token: 0x06005A02 RID: 23042 RVA: 0x002B2EB8 File Offset: 0x002B10B8
		protected override SPDatabaseExtensionLookup FetchValueFromFileSystemSubCache(Guid siteSubscriptionId)
		{
			SPDatabaseExtensionLookup spdatabaseExtensionLookup = null;
			FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(siteSubscriptionId);
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					if (!cacheFileInfoFromSubCacheKey.Exists)
					{
						ULS.SendTraceTag(7903362U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Extension map for subscription {0} does not exist in file system cache", new object[] { siteSubscriptionId });
						return null;
					}
					if (!SPKillSwitch.IsActivated(this.s_DiscardOldCacheKillSwitch, this.s_DiscardOldCacheDescription, this.s_DiscardOldCacheModifiedDate) && cacheFileInfoFromSubCacheKey.LastWriteTime < SPExtensionMapCache.s_ObsoleteDate)
					{
						ULS.SendTraceTag(24646940U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Extension map for subscription {0} is too old, and should be discarded", new object[] { siteSubscriptionId });
						return null;
					}
					using (FileStream fileStream = SPServer.OpenFile(cacheFileInfoFromSubCacheKey, false))
					{
						if (fileStream == null)
						{
							ULS.SendTraceTag(7903363U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Extension map for subscription {0} cannot be read from file system cache", new object[] { siteSubscriptionId });
							return null;
						}
						using (XmlReader xmlReader = XmlReader.Create(fileStream))
						{
							spdatabaseExtensionLookup = this.ReadFromXml(xmlReader);
						}
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
				spdatabaseExtensionLookup = null;
			}
			catch (XmlException)
			{
				spdatabaseExtensionLookup = null;
			}
			catch (FileNotFoundException)
			{
				spdatabaseExtensionLookup = null;
			}
			catch (SerializationException)
			{
				spdatabaseExtensionLookup = null;
			}
			catch (DirectoryNotFoundException)
			{
				spdatabaseExtensionLookup = null;
			}
			catch (Exception)
			{
				spdatabaseExtensionLookup = null;
				throw;
			}
			return spdatabaseExtensionLookup;
		}

		// Token: 0x06005A03 RID: 23043 RVA: 0x002B30E0 File Offset: 0x002B12E0
		protected override void PutValueToFileSystemSubCache(Guid siteSubscriptionId, SPDatabaseExtensionLookup value)
		{
			string fullName = this.GetCacheFileInfoFromSubCacheKey(siteSubscriptionId).FullName;
			FileInfo fileInfo = new FileInfo(fullName + ".tmp");
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					using (FileStream fileStream = SPServer.OpenFile(fileInfo, true))
					{
						this.WriteToXml(fileStream, value);
					}
					SPServer.CopyFile(fileInfo, fullName, true);
					SPServer.DeleteFileOrDirectory(fileInfo);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7177631U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The entry cannot be added to the file system extension map cache.  The item will be placed in the cache on the next fetch. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06005A04 RID: 23044 RVA: 0x002B31A0 File Offset: 0x002B13A0
		protected override bool RemoveFromFileSystemSubCache(Guid siteSubscriptionId)
		{
			FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(siteSubscriptionId);
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableRevertToSelfInvalidateFileSystemCache))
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

		// Token: 0x06005A05 RID: 23045 RVA: 0x002B31DC File Offset: 0x002B13DC
		internal override FileInfo GetCacheFileInfoFromSubCacheKey(Guid siteSubscriptionId)
		{
			string cacheDirectory = base.CacheDirectory;
			new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
			string text = siteSubscriptionId.ToString();
			if (base.NumberOfSubFolders > 0U)
			{
				byte[] array = siteSubscriptionId.ToByteArray();
				text = Path.Combine(SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(BitConverter.ToUInt64(array, 0) % (ulong)base.NumberOfSubFolders), text);
			}
			return new FileInfo(Path.Combine(cacheDirectory, text + ".xml"));
		}

		// Token: 0x04003684 RID: 13956
		private string m_CacheConfigurationFilename = "cache.ini";

		// Token: 0x04003685 RID: 13957
		private string m_CacheLogFilename;

		// Token: 0x04003686 RID: 13958
		private static SPExtensionMapCache s_ExtensionMapCache = null;

		// Token: 0x04003687 RID: 13959
		private static DataContractSerializer s_DataSerializer = new DataContractSerializer(typeof(SPDatabaseExtensionLookup));

		// Token: 0x04003688 RID: 13960
		private static ConcurrentDictionary<Guid, SPExtensionMapCacheLogEntry> s_DictCacheActivity = new ConcurrentDictionary<Guid, SPExtensionMapCacheLogEntry>();

		// Token: 0x04003689 RID: 13961
		private static int s_DictCacheActivityBufferSize = 10;

		// Token: 0x0400368A RID: 13962
		private static readonly DateTime s_ObsoleteDate = new DateTime(2017, 8, 31);

		// Token: 0x0400368B RID: 13963
		private Guid s_DiscardOldCacheKillSwitch = new Guid("c20b8dba-3eba-4c3a-afa6-ca6232897686");

		// Token: 0x0400368C RID: 13964
		private string s_DiscardOldCacheDescription = "DiscardOldCacheKillSwitch";

		// Token: 0x0400368D RID: 13965
		private string s_DiscardOldCacheModifiedDate = "9/4/2017";
	}
}
