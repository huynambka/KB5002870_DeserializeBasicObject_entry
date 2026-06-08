using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPTenantStore : IDisposable
{
	internal static class SpoCommonHelper
	{
		internal static void ValidateGuidAgainstEmpty(string message, Guid guid)
		{
			if (guid == Guid.Empty)
			{
				throw new ArgumentNullException(message);
			}
		}
	}

	internal static class SPODiagnosticsCategoryNames
	{
		internal static string TenantOM = "Tenant OM";
	}

	internal static class SPODiagnosticsService
	{
		internal static ULSTraceLevel TraceSeverityToULSTraceLevel(TraceSeverity severity)
		{
			return severity switch
			{
				TraceSeverity.High => ULSTraceLevel.High, 
				TraceSeverity.Medium => ULSTraceLevel.Medium, 
				TraceSeverity.Monitorable => ULSTraceLevel.Monitorable, 
				TraceSeverity.None => ULSTraceLevel.Verbose, 
				TraceSeverity.Unexpected => ULSTraceLevel.Unexpected, 
				TraceSeverity.Verbose => ULSTraceLevel.Verbose, 
				TraceSeverity.VerboseEx => ULSTraceLevel.VerboseEx, 
				_ => ULSTraceLevel.Medium, 
			};
		}

		internal static ULSTraceLevel EventSeverityToULSTraceLevel(EventSeverity severity)
		{
			return severity switch
			{
				EventSeverity.Error => ULSTraceLevel.High, 
				EventSeverity.ErrorCritical => ULSTraceLevel.Monitorable, 
				EventSeverity.ErrorSecurityBreach => ULSTraceLevel.Monitorable, 
				EventSeverity.ErrorServiceUnavailable => ULSTraceLevel.Monitorable, 
				EventSeverity.FailureAudit => ULSTraceLevel.Medium, 
				EventSeverity.Information => ULSTraceLevel.Medium, 
				EventSeverity.None => ULSTraceLevel.Verbose, 
				EventSeverity.Success => ULSTraceLevel.Verbose, 
				EventSeverity.SuccessAudit => ULSTraceLevel.Medium, 
				EventSeverity.Verbose => ULSTraceLevel.Verbose, 
				EventSeverity.Warning => ULSTraceLevel.Medium, 
				_ => ULSTraceLevel.Medium, 
			};
		}

		internal static void WriteTraceTag(uint tag, string category, TraceSeverity severity, string message, params object[] values)
		{
			ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_General, TraceSeverityToULSTraceLevel(severity), message, values);
		}

		internal static void WriteEventTag(uint tag, string category, EventSeverity severity, string message, params object[] values)
		{
			ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_General, EventSeverityToULSTraceLevel(severity), message, values);
		}
	}

	internal class FieldMetaInfo
	{
		internal string Name { get; set; }

		internal SPFieldType Type { get; set; }

		internal bool IsRequired { get; set; }
	}

	private class FlightEntry
	{
		public DateTime TimeStamp { get; set; }

		public bool FlightValue { get; set; }

		public FlightEntry(bool flightValue)
		{
			TimeStamp = DateTime.UtcNow;
			FlightValue = flightValue;
		}
	}

	internal class TenantStoreCacheEntry
	{
		public DateTime TimeStamp { get; set; }

		public SPTenantStore TenantStore { get; set; }

		public TenantStoreCacheEntry(SPTenantStore tenantStore)
		{
			TimeStamp = DateTime.UtcNow;
			TenantStore = tenantStore;
		}
	}

	[DataContract]
	public class TenantStoreDiskCacheEntry
	{
		[DataMember]
		public DateTime TimeStamp { get; set; }

		[DataMember]
		public Guid CompanyId { get; set; }

		[DataMember]
		public Guid SiteSubscriptionId { get; set; }

		[DataMember]
		public Guid SiteId { get; set; }

		[DataMember]
		public Guid DatabaseId { get; set; }

		public Hashtable PropBag { get; set; }

		[DataMember]
		public Hashtable SerializablePropBag { get; set; }

		public TenantStoreDiskCacheEntry(Hashtable propBag, Guid companyId, Guid siteSubscriptionId, Guid siteId, Guid databaseId)
		{
			TimeStamp = DateTime.UtcNow;
			CompanyId = companyId;
			SiteSubscriptionId = siteSubscriptionId;
			SiteId = siteId;
			DatabaseId = databaseId;
			PropBag = propBag;
		}

		public TenantStoreDiskCacheEntry()
		{
			TimeStamp = DateTime.UtcNow;
			CompanyId = Guid.Empty;
			SiteSubscriptionId = Guid.Empty;
			SiteId = Guid.Empty;
			DatabaseId = Guid.Empty;
			PropBag = new Hashtable();
		}

		internal void PreSerialize()
		{
			if (PropBag == null || PropBag.Keys == null || PropBag.Keys.Count <= 0 || PropBag.Values == null || PropBag.Values.Count <= 0)
			{
				throw new InvalidOperationException("PropBag is null during PreSerialize");
			}
			SerializablePropBag = new Hashtable();
			foreach (string key in PropBag.Keys)
			{
				string value = PropBag[key] as string;
				MetaInfoProperty metaInfoProperty = PropBag[key] as MetaInfoProperty;
				if (!string.IsNullOrEmpty(value))
				{
					SerializablePropBag.Add(key, value);
				}
				else if (metaInfoProperty != null)
				{
					value = (string)((metaInfoProperty.Value == null) ? string.Empty : metaInfoProperty.Value);
					SerializablePropBag.Add(key, value);
				}
			}
		}

		internal void PostDeserialize()
		{
			if (SerializablePropBag == null || SerializablePropBag.Keys == null || SerializablePropBag.Keys.Count <= 0 || SerializablePropBag.Values == null || SerializablePropBag.Values.Count <= 0)
			{
				throw new InvalidOperationException("SerializablePropBag is null during PostDeserialize");
			}
			PropBag = new Hashtable();
			foreach (string key in SerializablePropBag.Keys)
			{
				string value = SerializablePropBag[key] as string;
				if (!string.IsNullOrEmpty(value))
				{
					MetaInfoProperty value2 = new MetaInfoProperty(key, value);
					PropBag.Add(key, value2);
				}
			}
		}
	}

	internal class TenantStoreDiskCache : SPFileSystemSubCache<Guid, TenantStoreDiskCacheEntry>
	{
		private const int CacheSchemaVersion = 3;

		private const int PreviousVersionsToCleanup = 3;

		private const string CacheDirectoryBaseName = "TenantStoreDiskCache";

		private const string ConfigurationFileNameExtension = ".cache.ini";

		private const string DatabaseListFileName = "DatabaseList.ini";

		private const uint NumberOfSubdirectories = 1000u;

		internal static DataContractSerializer TenantStoreDiskCacheEntrySerializer = new DataContractSerializer(typeof(TenantStoreDiskCacheEntry));

		protected override string CacheDirectoryName => "TenantStoreDiskCache." + 3;

		internal void TryInvalidateCache()
		{
			TryInvalidateCache(initializeOnly: false);
		}

		internal void TryInvalidateCache(bool initializeOnly)
		{
			try
			{
				base.InvalidateCache(initializeOnly);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20558049u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "TenantStoreDiskCache: TryInvalidateCache threw an exception (ignoring): [{0}]", ex.ToString());
			}
		}

		internal TenantStoreDiskCache()
		{
			using (SecurityContext.RevertToSelf())
			{
				Initialize(SPAdministrationServiceUtilities.ConfigurationDirectoryPath, 1000u);
				TryInvalidateCache(initializeOnly: true);
				try
				{
					int num = 2;
					while (num > 0 && num >= 0)
					{
						string text = Path.Combine(SPAdministrationServiceUtilities.ConfigurationDirectoryPath, "TenantStoreDiskCache." + num);
						DirectoryInfo directoryInfo = new DirectoryInfo(text);
						if (directoryInfo.Exists)
						{
							DirectoryInfo[] directories = directoryInfo.GetDirectories();
							foreach (DirectoryInfo directoryInfo2 in directories)
							{
								ULS.SendTraceTag(19690782u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache: attempting to clean up previous cache sub directory {0}", directoryInfo2.Name);
								directoryInfo2.Delete(recursive: true);
							}
							ULS.SendTraceTag(19690783u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache: attempting to clean up previous cache directory {0}", directoryInfo.Name);
							directoryInfo.Delete();
						}
						else
						{
							ULS.SendTraceTag(19690784u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache: previous version of cache does not exist at directory {0}, skipping...", text);
						}
						num--;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19690785u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache: ERROR cleaning up previous cache versions from disk: Ignoring... Exception: {0}", ex.ToString());
				}
			}
		}

		protected override TenantStoreDiskCacheEntry FetchValueFromFileSystemSubCache(Guid cacheKey)
		{
			TenantStoreDiskCacheEntry tenantStoreDiskCacheEntry = null;
			FileInfo cacheFileInfoFromSubCacheKey = GetCacheFileInfoFromSubCacheKey(cacheKey);
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					if (!cacheFileInfoFromSubCacheKey.Exists)
					{
						return null;
					}
					using FileStream fileStream = SPServer.OpenFile(cacheFileInfoFromSubCacheKey, forWriting: false);
					if (fileStream == null)
					{
						return null;
					}
					using (XmlReader reader = XmlReader.Create(fileStream))
					{
						tenantStoreDiskCacheEntry = TenantStoreDiskCacheEntrySerializer.ReadObject(reader) as TenantStoreDiskCacheEntry;
					}
					tenantStoreDiskCacheEntry.PostDeserialize();
					ULS.SendTraceTag(19690786u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache:FetchValueFromFileSystemSubCache: CacheKey[{0}] - Read [{1}] bytes from file [{2}].", cacheKey.ToString(), fileStream.Length, cacheFileInfoFromSubCacheKey.Name);
				}
			}
			catch (UnauthorizedAccessException)
			{
				tenantStoreDiskCacheEntry = null;
			}
			catch (XmlException)
			{
				tenantStoreDiskCacheEntry = null;
			}
			catch (FileNotFoundException)
			{
				tenantStoreDiskCacheEntry = null;
			}
			catch (SerializationException)
			{
				tenantStoreDiskCacheEntry = null;
			}
			catch (DirectoryNotFoundException)
			{
				tenantStoreDiskCacheEntry = null;
			}
			catch (Exception)
			{
				tenantStoreDiskCacheEntry = null;
				throw;
			}
			return tenantStoreDiskCacheEntry;
		}

		protected override void PutValueToFileSystemSubCache(Guid cacheKey, TenantStoreDiskCacheEntry dce)
		{
			string fullName = GetCacheFileInfoFromSubCacheKey(cacheKey).FullName;
			FileInfo fileInfo = new FileInfo(fullName + ".tmp");
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					using (FileStream fileStream = SPServer.OpenFile(fileInfo, forWriting: true))
					{
						dce.PreSerialize();
						TenantStoreDiskCacheEntrySerializer.WriteObject(fileStream, dce);
						ULS.SendTraceTag(19690787u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache:PutValueToFileSystemSubCache: CacheKey[{0}] - Wrote [{1}] bytes to file [{2}].", cacheKey.ToString(), fileStream.Length, fileInfo.Name);
					}
					SPServer.CopyFile(fileInfo, fullName, overwrite: true);
					SPServer.DeleteFileOrDirectory(new FileInfo(fullName + ".tmp"));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19690816u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TenantStoreDiskCache: The entry with cacheKey {0} cannot be added to the file system site lookup cache.  The item will be placed in the cache on the next fetch. Exception: {1}", cacheKey.ToString(), ex.ToString());
			}
		}

		protected override bool RemoveFromFileSystemSubCache(Guid cacheKey)
		{
			FileInfo cacheFileInfoFromSubCacheKey = GetCacheFileInfoFromSubCacheKey(cacheKey);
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

		internal override FileInfo GetCacheFileInfoFromSubCacheKey(Guid cacheKey)
		{
			string cacheDirectory = base.CacheDirectory;
			new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
			string text = SPSiteFileSystemCacheHelper.GetValidFilenameFromSitePath(cacheKey.ToString());
			if (base.NumberOfSubFolders != 0)
			{
				byte[] bytes = Encoding.ASCII.GetBytes(cacheKey.ToString());
				ulong hashCode = SPSiteFileSystemCacheHelper.GetHashCode(bytes);
				text = SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(hashCode % base.NumberOfSubFolders) + "\\" + text;
			}
			return new FileInfo(Path.Combine(cacheDirectory, text + ".xml"));
		}

		internal SPTenantStore LoadFromFileSystemCache(Guid cacheKey, bool useTenantStoreCache, Guid companyId, Guid siteSubscriptionId, Guid siteID, string siteUrl, int freshnessDelayToleranceInMinutes)
		{
			ULS.SendTraceTag(19690817u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromFileSystemCache: Try File System access cache for cacheKey [{0}], useTenantStoreCache [{1}], companyId [{2}], siteSubscriptionId [{3}], siteID [{4}], siteUrl [{5}].", cacheKey, useTenantStoreCache, companyId, siteSubscriptionId, siteID, string.IsNullOrEmpty(siteUrl) ? "<empty>" : siteUrl);
			TenantStoreDiskCacheEntry tenantStoreDiskCacheEntry = FetchValueFromFileSystemSubCache(cacheKey);
			if (tenantStoreDiskCacheEntry != null && tenantStoreDiskCacheEntry.PropBag != null)
			{
				if (companyId != Guid.Empty && tenantStoreDiskCacheEntry.CompanyId != companyId && tenantStoreDiskCacheEntry.SiteSubscriptionId != companyId)
				{
					ULS.SendTraceTag(19690818u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LoadFromFileSystemCache: Tenant Store Disk Cache stored companyId {0} is NOT equal to requested companyId {1} for cacheKey: {2}", tenantStoreDiskCacheEntry.CompanyId, companyId, cacheKey);
					return null;
				}
				if (siteSubscriptionId != Guid.Empty && tenantStoreDiskCacheEntry.SiteSubscriptionId != siteSubscriptionId && tenantStoreDiskCacheEntry.CompanyId != siteSubscriptionId)
				{
					ULS.SendTraceTag(19690819u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LoadFromFileSystemCache: Tenant Store Disk Cache stored siteSubscriptionId {0} is NOT equal to requested siteSubscriptionId {1} for cacheKey: {2}", tenantStoreDiskCacheEntry.SiteSubscriptionId, siteSubscriptionId, cacheKey);
					return null;
				}
				if (siteID != Guid.Empty && tenantStoreDiskCacheEntry.SiteId != siteID)
				{
					ULS.SendTraceTag(19690820u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LoadFromFileSystemCache: Tenant Store Disk Cache stored siteId {0} is NOT equal to requested siteID {1} for cacheKey: {2}", tenantStoreDiskCacheEntry.SiteId, siteID, cacheKey);
					return null;
				}
				DateTime dateTime = DateTime.UtcNow.AddMinutes(-(propertyCacheFlushTTLInMin / 4));
				try
				{
					if (tenantStoreDiskCacheEntry.TimeStamp < dateTime)
					{
						DateTime dateTime2 = dateTime;
						if (dateTime2 < dateTime)
						{
							RemoveFromFileSystemCache(cacheKey);
							ULS.SendTraceTag(24645897u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "LoadFromFileSystemCache: Tenant Store Disk Cache too old for: CompanyId [{0}], SiteSubscriptionId [{1}], SiteId [{2}], DatabaseId [{3}], TimeStamp [{4}]: Invalidating and loading from DB.", tenantStoreDiskCacheEntry.CompanyId, tenantStoreDiskCacheEntry.SiteSubscriptionId, tenantStoreDiskCacheEntry.SiteId, tenantStoreDiskCacheEntry.DatabaseId, tenantStoreDiskCacheEntry.TimeStamp.ToString());
							return null;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23372033u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "LoadFromFileSystemCache: Tenant Store could not be validated for: CompanyId [{0}], SiteSubscriptionId [{1}], SiteId [{2}], DatabaseId [{3}]: Exception: [{4}].", tenantStoreDiskCacheEntry.CompanyId, tenantStoreDiskCacheEntry.SiteSubscriptionId, tenantStoreDiskCacheEntry.SiteId, tenantStoreDiskCacheEntry.DatabaseId, ex.ToString());
					return null;
				}
				try
				{
					SPTenantStore result = new SPTenantStore(tenantStoreDiskCacheEntry.PropBag, tenantStoreDiskCacheEntry.CompanyId, tenantStoreDiskCacheEntry.SiteSubscriptionId, tenantStoreDiskCacheEntry.SiteId, tenantStoreDiskCacheEntry.DatabaseId, useTenantStoreCache);
					ULS.SendTraceTag(19690822u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromFileSystemCache: Tenant Store Cache loaded from file system with data for cacheKey: {0}", cacheKey);
					return result;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(19690823u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromFileSystemCache: Tenant Store Cache could not be loaded from file system with data for cacheKey: {0}, Exception: {1}. Reverting to DB access.", cacheKey, ex2.ToString());
				}
			}
			return null;
		}

		internal void WriteToFileSystemCache(Guid cacheKey, Hashtable fundamentalPropertyBag, Guid companyId, Guid siteSubscriptionId, Guid siteId, Guid databaseId)
		{
			if (fundamentalPropertyBag == null || fundamentalPropertyBag.Keys == null || fundamentalPropertyBag.Keys.Count <= 0 || fundamentalPropertyBag.Values == null || fundamentalPropertyBag.Values.Count <= 0)
			{
				throw new ArgumentNullException("fundamentalPropertyBag");
			}
			if (cacheKey == Guid.Empty)
			{
				throw new ArgumentNullException("cacheKey");
			}
			DateTime utcNow = DateTime.UtcNow;
			TenantStoreDiskCacheEntry value = new TenantStoreDiskCacheEntry(fundamentalPropertyBag, companyId, siteSubscriptionId, siteId, databaseId);
			PutValueToFileSystemSubCache(cacheKey, value);
			ULS.SendTraceTag(19690824u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteToFileSystemCache: inserted propBag into FileSystem Cache for cacheKey [{0}].", cacheKey);
			BackoffTenantStoreCacheIfNecessary(utcNow, "WriteToFileSystemCache - Core");
			utcNow = DateTime.UtcNow;
			string text = Path.Combine(base.CacheDirectory, "DatabaseList.ini");
			string text2 = text + Guid.NewGuid().ToString() + ".tmp";
			List<string> list = new List<string>();
			string[] array = null;
			using (SecurityContext.RevertToSelf())
			{
				try
				{
					array = File.ReadAllLines(text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20739937u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WriteToFileSystemCache: Could not load existing databaseList on disk, ignoring and assuming first run. Exception: [{0}]", ex);
					array = null;
				}
				if (array == null || array.Length <= 0)
				{
					ULS.SendTraceTag(20739938u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WriteToFileSystemCache: No data stored in databaseList on disk - looks like RefreshFromAllContentDatabases has not executed yet");
					return;
				}
				string[] array2 = array;
				foreach (string item in array2)
				{
					list.Add(item);
				}
				try
				{
					if (!list.Contains(databaseId.ToString()))
					{
						list.Add(databaseId.ToString());
						File.WriteAllLines(text2, list.ToArray());
						SPServer.CopyFile(new FileInfo(text2), text, overwrite: true);
						SPServer.DeleteFileOrDirectory(new FileInfo(text2));
						ULS.SendTraceTag(20739939u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteToFileSystemCache: Added ContentDBId [{0}] to databaseList on disk", databaseId);
					}
					else
					{
						ULS.SendTraceTag(20739968u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteToFileSystemCache: ContentDBId [{0}] already in databaseList on disk", databaseId);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20739969u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WriteToFileSystemCache: Bad data stored in databaseList on disk, emptying that data and ignoring Exception: [{0}]", ex2);
					throw;
				}
			}
			BackoffTenantStoreCacheIfNecessary(utcNow, "WriteToFileSystemCache - DatabaseList");
		}

		internal void RemoveFromFileSystemCache(Guid cacheKey)
		{
			RemoveFromFileSystemSubCache(cacheKey);
		}

		internal DateTime GetLastRefreshTime(Guid dbId, bool notFoundIsMin)
		{
			if (dbId == Guid.Empty)
			{
				throw new ArgumentException("dbId");
			}
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DateTime result = DateTime.UtcNow.AddMinutes(-propertyCacheTTLInMin);
					string path = dbId.ToString() + ".cache.ini";
					FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, path));
					if (fileInfo.Exists)
					{
						using FileStream stream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
						using StreamReader streamReader = new StreamReader(stream);
						string text = streamReader.ReadLine();
						if (text != null)
						{
							try
							{
								result = DateTime.Parse(text, DateTimeFormatInfo.InvariantInfo);
							}
							catch (FormatException)
							{
								ULS.SendTraceTag(19963986u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Corrupt TenantStoreDiskCache configuration file [{0}] detected. Using its last-write time [{1}] as the best approximation.", fileInfo.Name, fileInfo.LastWriteTimeUtc);
								result = fileInfo.LastWriteTimeUtc;
							}
						}
					}
					else if (notFoundIsMin)
					{
						ULS.SendTraceTag(23372034u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TenantStoreDiskCache configuration file [{0}] NOT found: is RefreshFromAllContentDatabases even running?", fileInfo.Name);
						return DateTime.MinValue;
					}
					return result;
				}
			}
			catch
			{
			}
			return DateTime.MinValue;
		}

		internal void SetLastRefreshTime(DateTime lastRefreshTime, Guid dbId)
		{
			if (dbId == Guid.Empty)
			{
				throw new ArgumentException("dbId");
			}
			using (SecurityContext.RevertToSelf())
			{
				string path = dbId.ToString() + ".cache.ini";
				FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, path));
				using FileStream stream = fileInfo.Open(FileMode.Create, FileAccess.Write, FileShare.None);
				using StreamWriter streamWriter = new StreamWriter(stream);
				streamWriter.WriteLine(lastRefreshTime.ToString(DateTimeFormatInfo.InvariantInfo));
				streamWriter.Flush();
			}
		}

		internal List<SPContentDatabase> GetDatabasesHoldingTenantStoresOnDisk(List<SPContentDatabase> databaseListAll)
		{
			List<SPContentDatabase> list = new List<SPContentDatabase>();
			if (databaseListAll == null || databaseListAll.Count <= 0)
			{
				return list;
			}
			string text = Path.Combine(base.CacheDirectory, "DatabaseList.ini");
			string[] array = null;
			bool flag = false;
			using (SecurityContext.RevertToSelf())
			{
				if (SPTenantStoreDiskCacheRefreshJobDefinition.SRandom.Random(0, 10) >= 9)
				{
					array = null;
				}
				else
				{
					try
					{
						array = File.ReadAllLines(text);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20739970u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: Could not load existing databaseList on disk, ignoring and assuming first run. Exception: [{0}]", ex);
						array = null;
					}
				}
				if (array == null || array.Length <= 0)
				{
					DateTime dateTime = DateTime.UtcNow.AddMinutes(-propertyCacheFlushTTLInMin);
					ULS.SendTraceTag(20739971u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: First-time or forced access to databaseList on disk - ready to compute from cached tenant stores");
					try
					{
						List<string> list2 = new List<string>();
						DirectoryInfo directoryInfo = new DirectoryInfo(base.CacheDirectory);
						if (directoryInfo.Exists)
						{
							DirectoryInfo[] directories = directoryInfo.GetDirectories();
							foreach (DirectoryInfo directoryInfo2 in directories)
							{
								ULS.SendTraceTag(20739972u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: attempting to scan sub directory {0}", directoryInfo2.Name);
								try
								{
									FileInfo[] files = directoryInfo2.GetFiles();
									foreach (FileInfo fileInfo in files)
									{
										TenantStoreDiskCacheEntry tenantStoreDiskCacheEntry = null;
										try
										{
											using FileStream fileStream = SPServer.OpenFile(fileInfo, forWriting: false);
											if (fileStream == null)
											{
												continue;
											}
											using (XmlReader reader = XmlReader.Create(fileStream))
											{
												tenantStoreDiskCacheEntry = TenantStoreDiskCacheEntrySerializer.ReadObject(reader) as TenantStoreDiskCacheEntry;
											}
											tenantStoreDiskCacheEntry.PostDeserialize();
											ULS.SendTraceTag(20739973u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: Read [{0}] bytes from file [{1}].", fileStream.Length, fileInfo.Name);
											goto IL_01fc;
										}
										catch (Exception ex2)
										{
											ULS.SendTraceTag(20739974u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetDatabasesHoldingTenantStoresOnDisk: Could not read TenantStoreDiskCacheEntry from file [{0}], ignoring Exception: [{1}]", fileInfo.Name, ex2);
											tenantStoreDiskCacheEntry = null;
											goto IL_01fc;
										}
										IL_01fc:
										if (tenantStoreDiskCacheEntry == null)
										{
											continue;
										}
										if (tenantStoreDiskCacheEntry.TimeStamp < dateTime)
										{
											try
											{
												if (cacheTenantStoreOnDisk == null)
												{
													lock (lockTenantStoreCache)
													{
														if (cacheTenantStoreOnDisk == null)
														{
															cacheTenantStoreOnDisk = new TenantStoreDiskCache();
														}
													}
												}
												bool flag2 = cacheTenantStoreOnDisk.RemoveFromFileSystemSubCache(tenantStoreDiskCacheEntry.CompanyId);
												if (tenantStoreDiskCacheEntry.CompanyId != tenantStoreDiskCacheEntry.SiteSubscriptionId)
												{
													flag2 = flag2 && cacheTenantStoreOnDisk.RemoveFromFileSystemSubCache(tenantStoreDiskCacheEntry.SiteSubscriptionId);
												}
												if (flag2 && cacheTenantStoreOnDisk.RemoveFromFileSystemSubCache(tenantStoreDiskCacheEntry.SiteId))
												{
													ULS.SendTraceTag(22061969u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: Purged old cache entry with key: CompanyId [{0}], SiteSubscriptionId [{1}], SiteId [{2}], DatabaseId [{3}].", tenantStoreDiskCacheEntry.CompanyId, tenantStoreDiskCacheEntry.SiteSubscriptionId, tenantStoreDiskCacheEntry.SiteId, tenantStoreDiskCacheEntry.DatabaseId);
													tenantStoreDiskCacheEntry = null;
												}
											}
											catch (Exception ex3)
											{
												ULS.SendTraceTag(22061970u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: Could NOT purge old cache entry with key: CompanyId [{0}], SiteSubscriptionId [{1}], SiteId [{2}], DatabaseId [{3}]: Exception [{4}].", tenantStoreDiskCacheEntry.CompanyId, tenantStoreDiskCacheEntry.SiteSubscriptionId, tenantStoreDiskCacheEntry.SiteId, tenantStoreDiskCacheEntry.DatabaseId, ex3.ToString());
											}
										}
										if (tenantStoreDiskCacheEntry != null)
										{
											string text2 = tenantStoreDiskCacheEntry.DatabaseId.ToString();
											if (!list2.Contains(text2))
											{
												list2.Add(text2);
												ULS.SendTraceTag(20739975u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: Found new DatabaesId to refresh from: [{0}].", text2);
											}
										}
									}
								}
								catch (Exception ex4)
								{
									ULS.SendTraceTag(20739976u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetDatabasesHoldingTenantStoresOnDisk: Could not read all TenantStoreDiskCacheEntries from directory [{0}], ignoring Exception: [{1}]", directoryInfo2.Name, ex4);
									flag = true;
								}
							}
						}
						else
						{
							ULS.SendTraceTag(20739977u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: cache does not exist at directory {0}, skipping...", base.CacheDirectory);
						}
						if (list2 != null && list2.Count > 0)
						{
							array = list2.ToArray();
						}
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(20739978u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetDatabasesHoldingTenantStoresOnDisk: First-time or forced load: Could not process existing databaseList on disk from cacheDirectory [{0}], ignoring Exception: [{1}]", base.CacheDirectory, ex5);
						array = null;
						flag = true;
					}
					if (array != null && array.Length > 0 && !flag)
					{
						bool flag3 = true;
						try
						{
							File.WriteAllLines(text, array);
						}
						catch (IOException)
						{
							try
							{
								Thread.Sleep(MaxLatencyBeforeBackoffInSec * 1000);
								File.WriteAllLines(text, array);
							}
							catch (IOException)
							{
								flag3 = false;
							}
						}
						ULS.SendTraceTag(20739979u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: First-time or forced load: {2} file [{0}] with [{1}] databases.", text, array.Length, flag3 ? "Successfully updated" : "Could NOT update");
					}
				}
				if (array == null || array.Length <= 0)
				{
					if (flag)
					{
						ULS.SendTraceTag(20739980u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: Error finding out the list of databases used, so do not prune databaseListAll");
						list = databaseListAll;
					}
					else
					{
						ULS.SendTraceTag(20739981u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: No data stored in databaseList on disk, so no need to refresh from databases");
					}
				}
				else
				{
					foreach (SPContentDatabase item in databaseListAll)
					{
						if (array.Contains(item.Id.ToString()))
						{
							ULS.SendTraceTag(20739982u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetDatabasesHoldingTenantStoresOnDisk : Adding Database [{0}] to databaseList.", item.Name);
							list.Add(item);
						}
						else
						{
							ULS.SendTraceTag(20739983u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetDatabasesHoldingTenantStoresOnDisk : Skipping Database [{0}] since no cached tenant store from it on disk.", item.Name);
						}
					}
				}
			}
			return list;
		}

		internal static DateTime GetTenantStorePropertiesChanged(Guid siteSubscriptionId, Guid siteId, string siteUrl)
		{
			DateTime dateTime = DateTime.UtcNow;
			SPContentDatabase sPContentDatabase = null;
			try
			{
				ISPSiteLookupInfo iSPSiteLookupInfo = null;
				if (siteId == Guid.Empty)
				{
					if (string.IsNullOrEmpty(siteUrl))
					{
						throw new ArgumentException("GetTenantStorePropertiesChanged: at least one of siteId or siteUrl must be specified!");
					}
					iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(new Uri(siteUrl), SPFarm.LocalOrThrow);
					if (iSPSiteLookupInfo == null)
					{
						throw new InvalidOperationException("GetTenantStorePropertiesChanged: could not find ISPSiteLookupInfo for siteUrl [" + siteUrl + "]!");
					}
					siteId = iSPSiteLookupInfo.SiteId;
				}
				else
				{
					iSPSiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.LocalOrThrow);
					if (iSPSiteLookupInfo == null)
					{
						throw new InvalidOperationException("GetTenantStorePropertiesChanged: could not find ISPSiteLookupInfo for siteId [" + siteId.ToString() + "]!");
					}
				}
				sPContentDatabase = SPFarm.Local.ConfigurationDatabase.GetObject(iSPSiteLookupInfo.DatabaseId) as SPContentDatabase;
				if (sPContentDatabase == null)
				{
					throw new InvalidOperationException("GetTenantStorePropertiesChanged: could not get ContentDatabase for siteId [" + siteId.ToString() + "]!");
				}
				if (!sPContentDatabase.SupportsGetSitePropertiesChanged)
				{
					ULS.SendTraceTag(20301471u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetTenantStorePropertiesChanged: ContentDB [{0}] does not support GetTenantStorePropertiesChanged yet! Has this flight been turned on without checking for DOU, or is this contentDB missing the DOU?", sPContentDatabase.Name);
					return dateTime;
				}
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSitePropertiesChanged(siteId))
				{
					using SqlDataReader sqlDataReader = sPContentDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.Default);
					while (sqlDataReader.Read())
					{
						try
						{
							if (sqlDataReader.IsDBNull(0))
							{
								ULS.SendTraceTag(20301472u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStorePropertiesChanged: Null datetime returned for siteId [{0}], skipping.", siteId.ToString());
							}
							else
							{
								dateTime = sqlDataReader.GetDateTime(0);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20301473u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStorePropertiesChanged: Could not get LastPropertiesChange for siteId [{0}]. Exception: [{1}]", siteId.ToString(), ex.ToString());
						}
					}
				}
				ULS.SendTraceTag(20301474u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetTenantStorePropertiesChanged: SiteSubscriptionId [{0}], SiteId [{1}], LastPropertiesChange[{2}].", siteSubscriptionId, siteId, dateTime);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20301475u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStorePropertiesChanged: Failed for siteId [{0}]. Exception: [{1}]", siteId.ToString(), ex2.ToString());
			}
			return dateTime;
		}

		internal static void SetTenantStorePropertiesChanged(SPContentDatabase contentDB, Guid siteSubscriptionId, Guid siteId)
		{
			if (contentDB == null)
			{
				throw new ArgumentNullException("contentDB");
			}
			if (siteId == Guid.Empty)
			{
				throw new ArgumentNullException("siteId");
			}
			if (!contentDB.SupportsLastPropertiesChange)
			{
				ULS.SendTraceTag(19963987u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SetTenantStorePropertiesChanged: ContentDB [{0}] does not support LastPropertiesChange yet! Has the tenant store disk cache flight been turned on without checking for DOU, or is this contentDB missing the DOU?", contentDB.Name);
				return;
			}
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetSitePropertiesChanged(siteId);
			ULS.SendTraceTag(19963988u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetTenantStorePropertiesChanged: start for SiteSubscriptionId [{0}], SiteId [{1}].", siteSubscriptionId, siteId);
			contentDB.SqlSession.ExecuteNonQuery(sPSqlCommand);
			ULS.SendTraceTag(19963989u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetTenantStorePropertiesChanged: end for SiteSubscriptionId [{0}], SiteId [{1}].", siteSubscriptionId, siteId);
		}

		internal static List<Guid> GetTenantStoresWithPropertiesChanged(SPContentDatabase contentDB, DateTime lastPropertiesChangeSeen, out DateTime maxLastPropertiesChange)
		{
			List<Guid> list = new List<Guid>();
			maxLastPropertiesChange = lastPropertiesChangeSeen;
			if (contentDB == null)
			{
				throw new ArgumentNullException("contentDB");
			}
			if (!contentDB.SupportsLastPropertiesChange)
			{
				ULS.SendTraceTag(19963990u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetTenantStoresWithPropertiesChanged: ContentDB [{0}] does not support LastPropertiesChange yet! Has the tenant store disk cache flight been turned on without checking for DOU, or is this contentDB missing the DOU?", contentDB.Name);
				return list;
			}
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSitesWithPropertiesChanged(lastPropertiesChangeSeen, 10043);
			ULS.SendTraceTag(19963991u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetTenantStoresWithPropertiesChanged: start with lastPropertiesChangeSeen [{0}] for ContentDB [{1}].", lastPropertiesChangeSeen, contentDB.Name);
			using (SqlDataReader sqlDataReader = contentDB.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.Default))
			{
				while (sqlDataReader.Read())
				{
					try
					{
						if (sqlDataReader.IsDBNull(0))
						{
							ULS.SendTraceTag(19963992u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStoresWithPropertiesChanged: Null SiteId returned, skipping.");
							continue;
						}
						if (sqlDataReader.IsDBNull(1))
						{
							ULS.SendTraceTag(19963993u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStoresWithPropertiesChanged: Null SiteSubscriptionId returned, skipping.");
							continue;
						}
						if (sqlDataReader.IsDBNull(2))
						{
							ULS.SendTraceTag(19963994u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStoresWithPropertiesChanged: Null LastPropertiesChange returned, skipping.");
							continue;
						}
						Guid guid = sqlDataReader.GetGuid(0);
						Guid guid2 = sqlDataReader.GetGuid(1);
						DateTime dateTime = sqlDataReader.GetDateTime(2);
						if (dateTime > maxLastPropertiesChange)
						{
							maxLastPropertiesChange = dateTime;
						}
						if (!list.Contains(guid2))
						{
							ULS.SendTraceTag(19963995u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetTenantStoresWithPropertiesChanged: Added SiteSubscriptionId [{0}], SiteId [{1}], LastPropertiesChange [{2}].", guid2, guid, dateTime);
							list.Add(guid2);
						}
						else
						{
							ULS.SendTraceTag(19963996u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetTenantStoresWithPropertiesChanged: Skipped SiteSubscriptionId [{0}], SiteId [{1}], LastPropertiesChange [{3}] -- already added.", guid2, guid, dateTime);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(19963997u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStoresWithPropertiesChanged: Could not decode siteId or siteSubscriptionId from sproc, skipping their refresh in this iteration. Exception: [{0}]", ex.ToString());
					}
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				string text = $"GetTenantStoresWithPropertiesChanged: lastPropertiesChangeSeen [{lastPropertiesChangeSeen}] for Database [{contentDB.Name}] is too old: no data returned!";
				ULS.SendTraceTag(19963998u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
				throw new InvalidOperationException(text);
			}
			ULS.SendTraceTag(19963999u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetTenantStoresWithPropertiesChanged: end for ContentDB [{0}]: Found [{1}] subscription changes, cmd.ReturnValue [{2}].", contentDB.Name, list.Count, sPSqlCommand.ReturnValue);
			return list;
		}
	}

	internal class SPTenantStoreDiskCacheRefreshJobDefinition : SPJobDefinition
	{
		public static class SRandom
		{
			private static Random random = new Random(DateTime.Now.Millisecond);

			public static int Random(int min, int max)
			{
				return random.Next(min, max);
			}
		}

		internal static string DefaultName = "SPTenantStoreDiskCacheRefreshJobDefinition";

		internal static string DefaultDescription = "Refreshes the TenantStoreDiskCache from the tenant fundamental sites in Content DBs.";

		internal static string JobSchedule => "every 5 minutes between 0 and 59";

		public override string DisplayName => DefaultName;

		public override string Description => DefaultDescription;

		public SPTenantStoreDiskCacheRefreshJobDefinition()
		{
		}

		public SPTenantStoreDiskCacheRefreshJobDefinition(string name, SPTimerService service)
			: base(name, service, null, SPJobLockType.None)
		{
			base.IsDisabled = false;
			base.Schedule = SPSchedule.FromString(JobSchedule);
		}

		protected override void Validate()
		{
			if (base.IsDisabled)
			{
				throw new SPException(SPResource.GetString("JobCannotBeDisabled", DisplayName));
			}
			base.Validate();
		}

		public override void Delete()
		{
			throw new InvalidOperationException("This job definition can only be deleted internally.");
		}

		public override void Execute(Guid targetInstanceId)
		{
			try
			{
				int num = SRandom.Random(0, 600000);
				ULS.SendTraceTag(19964000u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStoreDiskCacheRefreshJobDefinition : Refresh started at {0}, sleeping for {1} millisec", DateTime.UtcNow, num);
				Thread.Sleep(num);
				RefreshFromAllContentDatabases();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19964001u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStoreDiskCacheRefreshJobDefinition : Exception during refresh {0}", ex.ToString());
			}
			finally
			{
				ULS.SendTraceTag(19964002u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStoreDiskCacheRefreshJobDefinition : Refresh ended at {0}", DateTime.UtcNow);
			}
		}

		private static IEnumerable<T> OrderRandomly<T>(IEnumerable<T> items)
		{
			Random random = new Random();
			List<T> copy = items.ToList();
			while (copy.Count > 0)
			{
				int index = random.Next(copy.Count);
				yield return copy[index];
				copy.RemoveAt(index);
			}
		}

		internal void RefreshFromAllContentDatabases()
		{
			if (!ShouldUseTenantStoreCache("RefreshFromAllContentDatabases"))
			{
				ULS.SendTraceTag(19964003u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : ShouldUseTenantStoreCache flight is OFF: nothing to do.", DateTime.UtcNow);
				return;
			}
			try
			{
				List<SPContentDatabase> list = new List<SPContentDatabase>();
				if (SPWebService.ContentService != null && SPWebService.ContentService.WebApplications != null && SPWebService.ContentService.WebApplications.Count > 0)
				{
					foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
					{
						if (webApplication == null)
						{
							continue;
						}
						SPContentDatabaseCollection contentDatabases = webApplication.ContentDatabases;
						if (contentDatabases == null || contentDatabases.Count <= 0)
						{
							ULS.SendTraceTag(23422417u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : WebApp [{0}] has no content databases, skipping...", webApplication.Name);
							continue;
						}
						ULS.SendTraceTag(23422418u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : WebApp [{0}] has content databases, checking...", webApplication.Name);
						for (int i = 0; i < webApplication.ContentDatabases.Count; i++)
						{
							try
							{
								SPContentDatabase sPContentDatabase = webApplication.ContentDatabases[i];
								ULS.SendTraceTag(23623898u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "RefreshFromAllContentDatabases : Adding Database [{0}] to list.", sPContentDatabase.Name);
								list.Add(sPContentDatabase);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(23422419u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RefreshFromAllContentDatabases : Error adding Database at index [{0}] to list: ignoring Exception: [{1}]", i, ex.ToString());
							}
						}
					}
					ULS.SendTraceTag(19964032u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : List has [{0}] databases to start with before pruning and randomizing the list.", list.Count);
					List<SPContentDatabase> list2 = null;
					if (!SPKillSwitch.IsActivated(RestrictDiskCacheRefreshToCachedTenantDBsKillSwitch, RestrictDiskCacheRefreshToCachedTenantDBsKillSwitchLastModifiedDate, RestrictDiskCacheRefreshToCachedTenantDBsKillSwitchLabel) && list != null)
					{
						if (cacheTenantStoreOnDisk == null)
						{
							lock (lockTenantStoreCache)
							{
								if (cacheTenantStoreOnDisk == null)
								{
									cacheTenantStoreOnDisk = new TenantStoreDiskCache();
								}
							}
						}
						list2 = cacheTenantStoreOnDisk.GetDatabasesHoldingTenantStoresOnDisk(list);
					}
					else
					{
						list2 = list;
					}
					IEnumerable<SPContentDatabase> enumerable = OrderRandomly(list2);
					ULS.SendTraceTag(19964033u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : List has [{0}] databases out of a possible [{1}].", list2.Count, list.Count);
					int num = 0;
					int num2 = 0;
					foreach (SPContentDatabase item in enumerable)
					{
						DateTime dateTime = DateTime.UtcNow;
						DateTime dateTime2 = DateTime.UtcNow.AddMinutes(-propertyCacheTTLInMin);
						try
						{
							ULS.SendTraceTag(19964034u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "RefreshFromAllContentDatabases : Processing Database [{0}] ...", item.Name);
							List<Guid> list3 = null;
							if (cacheTenantStoreOnDisk == null)
							{
								lock (lockTenantStoreCache)
								{
									if (cacheTenantStoreOnDisk == null)
									{
										cacheTenantStoreOnDisk = new TenantStoreDiskCache();
									}
								}
							}
							dateTime = cacheTenantStoreOnDisk.GetLastRefreshTime(item.Id, notFoundIsMin: false);
							try
							{
								list3 = TenantStoreDiskCache.GetTenantStoresWithPropertiesChanged(item, dateTime, out var maxLastPropertiesChange);
								if (maxLastPropertiesChange.AddMinutes(propertyCacheTTLInMin) > dateTime2)
								{
									dateTime2 = maxLastPropertiesChange;
								}
							}
							catch (InvalidOperationException ex2)
							{
								ULS.SendTraceTag(19964035u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "RefreshFromAllContentDatabases : LastRefreshTime [{0}] is too old (found when accessing ContentDB [{1}]): must rebuild the whole disk cache. Exception: [{2}].", dateTime, item.Name, ex2.ToString());
								if (cacheTenantStoreOnDisk == null)
								{
									lock (lockTenantStoreCache)
									{
										if (cacheTenantStoreOnDisk == null)
										{
											cacheTenantStoreOnDisk = new TenantStoreDiskCache();
										}
									}
								}
								cacheTenantStoreOnDisk.TryInvalidateCache();
								cacheTenantStoreOnDisk.SetLastRefreshTime(dateTime2, item.Id);
								ULS.SendTraceTag(19964036u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "RefreshFromAllContentDatabases : Tenant Store Disk Cache in [{0}] has been invalidated at [{1}] due to expired lastRefreshTime.", cacheTenantStoreOnDisk.CacheDirectory, DateTime.UtcNow);
								goto end_IL_02f4;
							}
							int num3 = 0;
							int num4 = 0;
							foreach (Guid item2 in list3)
							{
								try
								{
									ULS.SendTraceTag(19964037u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : Processing siteSubscriptionId [{0}] ...", item2.ToString());
									if (cacheTenantStoreOnDisk == null)
									{
										lock (lockTenantStoreCache)
										{
											if (cacheTenantStoreOnDisk == null)
											{
												cacheTenantStoreOnDisk = new TenantStoreDiskCache();
											}
										}
									}
									cacheTenantStoreOnDisk.RemoveFromFileSystemCache(item2);
									string fundamentalSiteUrl = GetFundamentalSiteUrl(item2);
									SPTenantStore sPTenantStore = new SPTenantStore(LoadSPSite(Guid.Empty, fundamentalSiteUrl), isCachedObject: false);
									sPTenantStore.RefreshFundamentalSite(force: true, refreshPropertyBag: true);
									cacheTenantStoreOnDisk.WriteToFileSystemCache(sPTenantStore.CompanyId, sPTenantStore.m_fundamentalSitePropertyBag, sPTenantStore.CompanyId, sPTenantStore.SiteSubscriptionId, sPTenantStore.SiteId, sPTenantStore.DatabaseId);
									if (sPTenantStore.CompanyId != sPTenantStore.SiteSubscriptionId)
									{
										cacheTenantStoreOnDisk.WriteToFileSystemCache(sPTenantStore.SiteSubscriptionId, sPTenantStore.m_fundamentalSitePropertyBag, sPTenantStore.CompanyId, sPTenantStore.SiteSubscriptionId, sPTenantStore.SiteId, sPTenantStore.DatabaseId);
									}
									cacheTenantStoreOnDisk.WriteToFileSystemCache(sPTenantStore.SiteId, sPTenantStore.m_fundamentalSitePropertyBag, sPTenantStore.CompanyId, sPTenantStore.SiteSubscriptionId, sPTenantStore.SiteId, sPTenantStore.DatabaseId);
									num3++;
								}
								catch (Exception ex3)
								{
									ULS.SendTraceTag(19964038u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : Exception [{0}] detected while processing site subscription [{1}]. Defer to the next site subscription.", ex3.ToString(), item2.ToString());
									num4++;
								}
							}
							ULS.SendTraceTag(19964039u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : Database [{0}]: [{1}] site subscriptions successfully processed, [{2}] site subscriptions failed to be processed, out of total [{3}] site subscriptions.", item.Name, num3, num4, list3.Count);
							num++;
							if (cacheTenantStoreOnDisk == null)
							{
								lock (lockTenantStoreCache)
								{
									if (cacheTenantStoreOnDisk == null)
									{
										cacheTenantStoreOnDisk = new TenantStoreDiskCache();
									}
								}
							}
							cacheTenantStoreOnDisk.SetLastRefreshTime(dateTime2, item.Id);
							end_IL_02f4:;
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(19964040u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : Exception [{0}] detected while processing database [{1}]. Defer to the next database.", ex4.ToString(), item.Name);
							if (ex4 is SqlException ex5)
							{
								ULS.SendTraceTag(20558050u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : Ignoring SqlException [{0}] on ContentDB [{1}] -- continue to next database.", ex5.ToString(), item.Name);
								cacheTenantStoreOnDisk.SetLastRefreshTime(dateTime2, item.Id);
								continue;
							}
							num2++;
							if (!(dateTime < DateTime.UtcNow.AddMinutes(-(4 * propertyCacheTTLInMin))))
							{
								continue;
							}
							if (cacheTenantStoreOnDisk == null)
							{
								lock (lockTenantStoreCache)
								{
									if (cacheTenantStoreOnDisk == null)
									{
										cacheTenantStoreOnDisk = new TenantStoreDiskCache();
									}
								}
							}
							cacheTenantStoreOnDisk.TryInvalidateCache();
							cacheTenantStoreOnDisk.SetLastRefreshTime(dateTime2, item.Id);
							ULS.SendTraceTag(19964041u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "RefreshFromAllContentDatabases : Tenant Store Disk Cache in [{0}] has been invalidated at [{1}] due to irrecoverable problems with ContentDB [{2}].", cacheTenantStoreOnDisk.CacheDirectory, DateTime.UtcNow, item.Name);
						}
					}
					ULS.SendTraceTag(19964042u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : [{0}] databases successfully processed, [{1}] databases failed to be processed, out of total [{2}] databases.", num, num2, list2.Count);
				}
				else
				{
					ULS.SendTraceTag(23422420u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RefreshFromAllContentDatabases : Either SPWebService.ContentService is NULL or it has no WebApplications - nothing to do!");
				}
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(19964043u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : Exception [{0}] detected. Defer to the next refresh cycle.", ex6.ToString());
			}
		}
	}

	public delegate T GetPropertyFromList<T>(SPList list) where T : class;

	public const string PropertyName_AdOU = "AdOU";

	public const string PropertyName_DisplayName = "DisplayName";

	public const string PropertyName_SubscriptionName = "SubscriptionName";

	public const string PropertyName_DsFqdn = "DsFqdn";

	public const string PropertyName_VerifiedDomainName = "VerifiedDomainName";

	public const string PropertyName_ReleaseTrack = "ReleaseTrack";

	internal const string PropertyName_AllFeaturePacks = "AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127";

	public const string PropertyName_AutoQuota = "AutoQuotaEnabled";

	internal const string PropertyName_LastSubscriptionQuotaNotification = "LastSubscriptionQuotaNotification";

	internal const string PropertyName_SubscriptionLockedDueToOverUsage = "SubscriptionLockedDueToOverUsage";

	internal const string PropertyName_IsNewTenant = "IsNewTenant";

	private static readonly Guid EnableCachedIsNewTenantKillSwitchGuid = new Guid("d171ca8e-7cf3-4bd7-83b9-c3acf3212de9");

	private static readonly string EnableCachedIsNewTenantKillSwitchLastModifiedDate = "04/20/2016";

	private static readonly string EnableCachedIsNewTenantKillSwitchLabel = "SPTenantStore_EnableCachedIsNewTenantKillSwitch";

	private static readonly Guid EnableSPWebUnsafeUpdatesKillSwitchGuid = new Guid("1c9ddbe2-9fb8-4be0-9bd4-9076b1855f7a");

	private static readonly string EnableSPWebUnsafeUpdatesKillSwitchLastModifiedDate = "06/02/2016";

	private static readonly string EnableSPWebUnsafeUpdatesKillSwitchLabel = "SPTenantStore_EnableSPWebUnsafeUpdates";

	private static readonly Guid UseTenantStoreDiskCacheKillSwitch = new Guid("90490afc-14c9-437e-ab29-579da149189c");

	private static readonly string UseTenantStoreDiskCacheKillSwitchLastModifiedDate = "02/08/2016";

	private static readonly string UseTenantStoreDiskCacheKillSwitchLabel = "SPTenantStore_UseTenantStoreDiskCacheKillSwitch";

	private static readonly Guid RestrictDiskCacheRefreshToCachedTenantDBsKillSwitch = new Guid("535a0a89-67dd-4c6f-abca-4d3cb58d340f");

	private static readonly string RestrictDiskCacheRefreshToCachedTenantDBsKillSwitchLastModifiedDate = "11/11/2016";

	private static readonly string RestrictDiskCacheRefreshToCachedTenantDBsKillSwitchLabel = "SPTenantStore_RestrictDiskCacheRefreshToCachedTenantDBsKillSwitch";

	private static readonly Guid GranularLockTenantStoreCacheKillSwitch = new Guid("2de7ecdd-5e6c-4e07-84e8-154f831b28bc");

	private static readonly string GranularLockTenantStoreCacheKillSwitchLastModified = "4/7/2017";

	private static readonly string GranularLockTenantStoreCacheKillSwitchLabel = "SPTenantStore_GranularLockTenantStoreCacheKillSwitch";

	private static readonly Guid DefaultLoadTenantStoreWithCacheKillSwitch = new Guid("36826dc2-81ce-4972-a3f7-abe81bdde517");

	private static readonly string DefaultLoadTenantStoreWithCacheKillSwitchLastModified = "5/20/2017";

	private static readonly string DefaultLoadTenantStoreWithCacheKillSwitchLabel = "SPTenantStore_DefaultLoadTenantStoreWithCacheKillSwitch";

	private Guid m_companyId;

	private Guid m_siteSubscriptionId;

	private Guid m_siteId;

	private Guid m_databaseId;

	private SPSite m_fundamentalSite;

	private bool m_propertiesFresh;

	private Hashtable m_fundamentalSitePropertyBag;

	private Dictionary<string, object> m_CachedListProperties = new Dictionary<string, object>();

	private static int flightCacheTTLInSeconds = 900;

	private static SPVolatileCache<string, FlightEntry> cacheFlight = new SPVolatileCache<string, FlightEntry>();

	internal static int propertyCacheTTLInMin = 15;

	internal static int propertyCacheBackoffInMin = 1;

	internal static int MaxLatencyBeforeBackoffInSec = 5;

	internal static int propertyCacheFlushTTLInMin = 480;

	internal static int propertyCacheMaxTTLInMin = 20160;

	internal static int propertyCacheMinTTLInMin = 1;

	internal static int MaxDatabasesForFullRefresh = 100;

	private static SPVolatileCache<Guid, TenantStoreCacheEntry> cacheTenantStore = new SPVolatileCache<Guid, TenantStoreCacheEntry>("Tenant Store Cache");

	private static string s_currentProcessName = string.Empty;

	private static string s_currentMachineName = string.Empty;

	private static TenantStoreDiskCache cacheTenantStoreOnDisk = null;

	private static object lockTenantStoreCacheFlight = new object();

	private static DateTime whenCheckedTenantStoreCacheFlight = DateTime.MinValue;

	private static bool shouldUseTenantStoreCache = false;

	private static object lockTenantStoreCache = new object();

	private bool m_IsCachedObject;

	private object m_lockTenantStoreRefresh = new object();

	private object lockSafeGetPropertyFromList = new object();

	public Dictionary<string, object> CachedListProperties => m_CachedListProperties;

	public bool IsCachedObject => m_IsCachedObject;

	public static bool UseTenantStoreForTenantMetadata
	{
		get
		{
			return false;
		}
		set
		{
			SetPropertyToFarm(FundamentalSiteConstants.UseTenantStoreForTenantMetadataPropertyName, value);
		}
	}

	public static bool UseTenantStoreForHeartbeatTenantsOnly
	{
		get
		{
			return false;
		}
		set
		{
			SetPropertyToFarm(FundamentalSiteConstants.UseTenantStoreForHeartbeatTenantsOnlyPropertyName, value);
		}
	}

	public static bool UseTenantStoreForFeaturePacks
	{
		get
		{
			return false;
		}
		set
		{
			SetPropertyToFarm(FundamentalSiteConstants.UseTenantStoreForFeaturePacksPropertyName, value);
		}
	}

	public static bool BypassSubscriptionSettingsServiceOnWrite
	{
		get
		{
			return GetFlightValue(FundamentalSiteConstants.BypassSubscriptionSettingsServiceOnWritePropertyName);
		}
		set
		{
			SetPropertyToFarm(FundamentalSiteConstants.BypassSubscriptionSettingsServiceOnWritePropertyName, value);
		}
	}

	public static bool ShouldReadFromTenantStore
	{
		get
		{
			return false;
		}
		set
		{
			SetPropertyToFarm(FundamentalSiteConstants.ShouldReadFromTenantStorePropertyName, value);
		}
	}

	public static bool FastReadFromTenantStore
	{
		get
		{
			return false;
		}
		set
		{
			SetPropertyToFarm(FundamentalSiteConstants.FastReadFromTenantStorePropertyName, value);
		}
	}

	public Guid CompanyId => m_companyId;

	public Guid SiteSubscriptionId
	{
		get
		{
			if (m_siteSubscriptionId == Guid.Empty)
			{
				if (FundamentalSite == null || FundamentalSite.SiteSubscription == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no site subscription id defined for this tenant object [CompanyId={0}].", new object[1] { CompanyId }));
				}
				m_siteSubscriptionId = FundamentalSite.SiteSubscription.Id.Id;
			}
			return m_siteSubscriptionId;
		}
	}

	public Guid SiteId
	{
		get
		{
			if (m_siteId == Guid.Empty)
			{
				if (FundamentalSite == null || !(FundamentalSite.ID != Guid.Empty))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no siteId defined for the fundamental site of this tenant object [CompanyId={0}].", new object[1] { CompanyId }));
				}
				m_siteId = FundamentalSite.ID;
			}
			return m_siteId;
		}
	}

	public Guid DatabaseId
	{
		get
		{
			if (m_databaseId == Guid.Empty)
			{
				m_databaseId = Database.Id;
			}
			return m_databaseId;
		}
	}

	public SPContentDatabase Database
	{
		get
		{
			if (FundamentalSite != null && FundamentalSite.ContentDatabase != null)
			{
				return FundamentalSite.ContentDatabase;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no content database defined for this tenant object [CompanyId={0}].", new object[1] { CompanyId }));
		}
	}

	public string DatabaseName
	{
		get
		{
			if (FundamentalSite != null && FundamentalSite.ContentDatabase != null)
			{
				return FundamentalSite.ContentDatabase.Name;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no content database defined for this tenant object [CompanyId={0}].", new object[1] { CompanyId }));
		}
	}

	public SPSiteSubscription SiteSubscription => FundamentalSite.SiteSubscription;

	internal SPSite FundamentalSite
	{
		get
		{
			if (m_fundamentalSite == null)
			{
				RefreshFundamentalSite(force: true);
			}
			if (m_fundamentalSite != null)
			{
				return m_fundamentalSite;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no fundamental site defined for this tenant object [CompanyId={0}].", new object[1] { CompanyId }));
		}
	}

	public SPWeb FundamentalWeb => FundamentalSite.RootWeb;

	public SPServiceContext ServiceContext => SPServiceContext.GetContext(FundamentalSite);

	public bool IsNewTenant
	{
		get
		{
			using (new SPMonitoredScope("SPTenantStore.IsNewTenant", TraceSeverity.Medium))
			{
				if (SPKillSwitch.IsActivated(EnableCachedIsNewTenantKillSwitchGuid, EnableCachedIsNewTenantKillSwitchLastModifiedDate, EnableCachedIsNewTenantKillSwitchLabel))
				{
					ULS.SendTraceTag(18655387u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPTenantStore.IsNewTenant: Killswitch EnableCachedIsNewTenantKillSwitch [{0}] is ENABLED", new object[1] { EnableCachedIsNewTenantKillSwitchGuid }));
					if (SiteSubscription == null || SiteSubscription.Sites == null)
					{
						throw new InvalidOperationException("The SiteSubscription is not initialized correctly.");
					}
					return SiteSubscription.Sites.Count <= 1;
				}
				string property = GetProperty("IsNewTenant");
				if (!string.IsNullOrEmpty(property))
				{
					bool result = true;
					if (bool.TryParse(property, out result))
					{
						return result;
					}
					ULS.SendTraceTag(18655388u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SPTenantStore.IsNewTenant: Error converting propbag [{0}]'s value [{1}] to bool", new object[2] { "IsNewTenant", property }));
				}
				ULS.SendTraceTag(18655389u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStore.IsNewTenant: Not found in propbag; computing site count for this tenant's subscription on the fly");
				if (SiteSubscription == null || SiteSubscription.Sites == null)
				{
					throw new InvalidOperationException("The SiteSubscription is not initialized correctly.");
				}
				bool flag = SiteSubscription.Sites.Count <= 1;
				if (!flag)
				{
					ULS.SendTraceTag(18655390u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPTenantStore.IsNewTenant: Persisting its computed value [{0}] into propbag since it is immutable from this point onwards", new object[1] { flag }));
					AddOrUpdateProperty("IsNewTenant", flag.ToString(), allowUnsafeUpdates: true);
				}
				else
				{
					ULS.SendTraceTag(18655391u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.CurrentCulture, "SPTenantStore.IsNewTenant: NOT Persisting its computed value [{0}] into propbag since it was computed as TRUE and is not immutable", new object[1] { flag }));
				}
				return flag;
			}
		}
	}

	internal static Guid DefaultPropertySetId => Guid.Empty;

	internal static long DefaultVersion => 1L;

	internal static bool ShouldUseTenantStoreCache(string methodName)
	{
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan value = new TimeSpan(0, propertyCacheTTLInMin, 0);
		try
		{
			lock (lockTenantStoreCacheFlight)
			{
				if (utcNow.Subtract(value) > whenCheckedTenantStoreCacheFlight)
				{
					whenCheckedTenantStoreCacheFlight = utcNow;
					shouldUseTenantStoreCache = true;
					if (string.IsNullOrEmpty(s_currentMachineName) || string.IsNullOrEmpty(s_currentProcessName))
					{
						Process currentProcess = Process.GetCurrentProcess();
						s_currentMachineName = currentProcess.MachineName;
						s_currentProcessName = currentProcess.ProcessName;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18096274u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ShouldUseTenantStoreCache: Error checking flight: Reverting to 'false' - Exception: {0}", ex.ToString());
			shouldUseTenantStoreCache = false;
		}
		if (shouldUseTenantStoreCache)
		{
			ULS.SendTraceTag(18096275u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ShouldUseTenantStoreCache: Using Tenant Store Cache for method: {0}", methodName);
		}
		return shouldUseTenantStoreCache;
	}

	internal static void BackoffTenantStoreCacheIfNecessary(DateTime startTime, string methodName)
	{
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow.AddSeconds(-MaxLatencyBeforeBackoffInSec) > startTime)
			{
				lock (lockTenantStoreCacheFlight)
				{
					whenCheckedTenantStoreCacheFlight = utcNow.AddMinutes(propertyCacheBackoffInMin - propertyCacheTTLInMin);
					shouldUseTenantStoreCache = false;
					TimeSpan timeSpan = utcNow - startTime;
					ULS.SendTraceTag(21897441u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "BackoffTenantStoreCacheIfNecessary: Temporarily backing off from Tenant Store Disk Cache after method: [{0}] for [{1}] minutes due to high cache latency [{2}] sec; startTime [{3}], endTime [{4}], StackTrace: [{5}]", methodName, propertyCacheBackoffInMin, timeSpan.TotalSeconds, startTime, utcNow, GetStackTrace());
					return;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21897442u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BackoffTenantStoreCacheIfNecessary: Error trying to backoff: maintaining status quo - Exception: {0}", ex.ToString());
		}
	}

	internal static void AddTenantStorePropertyUsageLog(Guid siteSubscriptionId, string propertyName, string currentValue, string targetValue, TenantStorePropertyOperationType operationType, TenantPropertyOperationTargetStore targetStore = TenantPropertyOperationTargetStore.FunSite)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			ULS.SendTraceTag(23950786u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTenantStore.AddTenantStorePropertyUsageLog: propertyName is null, skip usage log.");
			return;
		}
		if (currentValue == null)
		{
			currentValue = "";
			ULS.SendTraceTag(23950787u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStore.AddTenantStorePropertyUsageLog: currentValue is null, set it to empty.");
		}
		if (targetValue == null)
		{
			targetValue = "";
			ULS.SendTraceTag(23950788u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStore.AddTenantStorePropertyUsageLog: targetValue is null, set it to empty.");
		}
		try
		{
			int num = -1;
			if (SPContext.IsCurrentContextInitialized)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null)
				{
					num = web.CurrentUser.ID;
				}
			}
			SiteSubscriptionPropertyUsageLog usageEvent = new SiteSubscriptionPropertyUsageLog(num, propertyName, currentValue, targetValue, SPSecurity.ProcessName, SPSecurity.ProcessId, (int)operationType, (int)targetStore);
			SPSimpleUsageEventLog.WriteLog(usageEvent);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23950789u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTenantStore.AddTenantStorePropertyUsageLog: error adding usage log, site subscription id:{0}, property name:{1}, old value:{2}, new value:{3}, action type:{4}, exception:{5}.", siteSubscriptionId, propertyName, currentValue, targetValue, operationType, ex.ToString());
		}
	}

	internal void MarkNotCached()
	{
		m_IsCachedObject = false;
	}

	private static SPTenantStore LoadFromDBOrCache(Guid cacheKey, bool useTenantStoreCache, Guid companyId, Guid siteSubscriptionId, Guid siteID, string siteUrl, int freshnessDelayToleranceInMinutes)
	{
		ULS.SendTraceTag(18096276u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LoadFromDBOrCache: Enter: cacheKey [{0}], useTenantStoreCache [{1}], siteID [{2}], siteUrl [{3}], freshnessDelay[{4}].", cacheKey, useTenantStoreCache, siteID, string.IsNullOrEmpty(siteUrl) ? "<empty>" : siteUrl, freshnessDelayToleranceInMinutes);
		if (freshnessDelayToleranceInMinutes < propertyCacheMinTTLInMin || freshnessDelayToleranceInMinutes > propertyCacheMaxTTLInMin)
		{
			throw new ArgumentException("freshnessDelayToleranceInMinutes [" + freshnessDelayToleranceInMinutes + "] must be between [" + propertyCacheMinTTLInMin + "] and [" + propertyCacheMaxTTLInMin + "]");
		}
		bool flag = !SPKillSwitch.IsActivated(UseTenantStoreDiskCacheKillSwitch, UseTenantStoreDiskCacheKillSwitchLastModifiedDate, UseTenantStoreDiskCacheKillSwitchLabel) && ShouldUseTenantStoreCache("LoadFromDBOrCache");
		bool flag2 = flag && freshnessDelayToleranceInMinutes >= propertyCacheTTLInMin;
		bool flag3 = false;
		DateTime utcNow = DateTime.UtcNow;
		bool flag4 = !SPKillSwitch.IsActivated(GranularLockTenantStoreCacheKillSwitch, GranularLockTenantStoreCacheKillSwitchLastModified, GranularLockTenantStoreCacheKillSwitchLabel);
		bool flag5 = false;
		if (!useTenantStoreCache && flag2)
		{
			try
			{
				if (flag3)
				{
					DateTime tenantStorePropertiesChanged = TenantStoreDiskCache.GetTenantStorePropertiesChanged(siteSubscriptionId, siteID, siteUrl);
					DateTime utcNow2 = DateTime.UtcNow;
					TimeSpan value = new TimeSpan(0, freshnessDelayToleranceInMinutes, 0);
					if (tenantStorePropertiesChanged <= utcNow2.Subtract(value))
					{
						if (cacheTenantStoreOnDisk == null)
						{
							lock (lockTenantStoreCache)
							{
								if (cacheTenantStoreOnDisk == null)
								{
									cacheTenantStoreOnDisk = new TenantStoreDiskCache();
								}
							}
						}
						SPTenantStore sPTenantStore = cacheTenantStoreOnDisk.LoadFromFileSystemCache(cacheKey, useTenantStoreCache, companyId, siteSubscriptionId, siteID, siteUrl, freshnessDelayToleranceInMinutes);
						BackoffTenantStoreCacheIfNecessary(utcNow, "LoadFromDBOrCache - noMemCache");
						if (sPTenantStore != null)
						{
							return sPTenantStore;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20301504u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "LoadFromDBOrCache: Could not perform optimization for non-cache access for cacheKey [{0)], reverting to DB Access. Exception: {1}", cacheKey, ex.ToString());
			}
		}
		try
		{
			if (!useTenantStoreCache)
			{
				if (flag5 && cacheTenantStoreOnDisk == null)
				{
					lock (lockTenantStoreCache)
					{
						if (cacheTenantStoreOnDisk == null)
						{
							cacheTenantStoreOnDisk = new TenantStoreDiskCache();
						}
					}
				}
				SPTenantStore sPTenantStore2 = new SPTenantStore(LoadSPSite(siteID, siteUrl), useTenantStoreCache);
				sPTenantStore2.RefreshFundamentalSite(force: true, flag);
				if (flag5)
				{
					cacheTenantStoreOnDisk.WriteToFileSystemCache(cacheKey, sPTenantStore2.m_fundamentalSitePropertyBag, sPTenantStore2.CompanyId, sPTenantStore2.SiteSubscriptionId, sPTenantStore2.SiteId, sPTenantStore2.DatabaseId);
				}
				return sPTenantStore2;
			}
			Monitor.Enter(lockTenantStoreCache);
			try
			{
				if (flag && cacheTenantStoreOnDisk == null)
				{
					cacheTenantStoreOnDisk = new TenantStoreDiskCache();
				}
				TenantStoreCacheEntry retval = null;
				if (cacheTenantStore.TryGetValue(cacheKey, out retval) && retval != null && retval.TenantStore != null)
				{
					ULS.SendTraceTag(18096277u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LoadFromDBOrCache: Tenant Store Cache hit for cacheKey: {0}", cacheKey);
					DateTime utcNow3 = DateTime.UtcNow;
					TimeSpan value2 = new TimeSpan(0, freshnessDelayToleranceInMinutes, 0);
					if (utcNow3.Subtract(value2) <= retval.TimeStamp)
					{
						ULS.SendTraceTag(18096278u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LoadFromDBOrCache: Tenant Store Cache up to date for cacheKey: {0}", cacheKey);
						return retval.TenantStore;
					}
					ULS.SendTraceTag(18096279u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromDBOrCache: Tenant Store Cache expired for cacheKey: {0}", cacheKey);
					if (flag4)
					{
						Monitor.Exit(lockTenantStoreCache);
					}
					if (flag2)
					{
						SPTenantStore sPTenantStore3 = cacheTenantStoreOnDisk.LoadFromFileSystemCache(cacheKey, useTenantStoreCache, companyId, siteSubscriptionId, siteID, siteUrl, freshnessDelayToleranceInMinutes);
						BackoffTenantStoreCacheIfNecessary(utcNow, "LoadFromDBOrCache - existsInMemCache");
						if (sPTenantStore3 != null)
						{
							if (flag4)
							{
								Monitor.Enter(lockTenantStoreCache);
							}
							if (cacheTenantStore.TryGetValue(cacheKey, out retval) && retval != null && retval.TenantStore != null)
							{
								retval.TenantStore.MarkNotCached();
								retval.TenantStore.Dispose();
								cacheTenantStore.Invalidate(cacheKey);
							}
							retval = new TenantStoreCacheEntry(sPTenantStore3);
							cacheTenantStore.FindAndAddValue(cacheKey, retval);
							if (flag4)
							{
								Monitor.Exit(lockTenantStoreCache);
							}
							return sPTenantStore3;
						}
					}
					SPTenantStore sPTenantStore4 = new SPTenantStore(LoadSPSite(siteID, siteUrl), useTenantStoreCache);
					sPTenantStore4.RefreshFundamentalSite(force: true, flag);
					if (flag4)
					{
						Monitor.Enter(lockTenantStoreCache);
					}
					if (cacheTenantStore.TryGetValue(cacheKey, out retval) && retval != null && retval.TenantStore != null)
					{
						retval.TenantStore.MarkNotCached();
						retval.TenantStore.Dispose();
						cacheTenantStore.Invalidate(cacheKey);
					}
					retval = new TenantStoreCacheEntry(sPTenantStore4);
					cacheTenantStore.FindAndAddValue(cacheKey, retval);
					if (flag4)
					{
						Monitor.Exit(lockTenantStoreCache);
					}
					ULS.SendTraceTag(18096280u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromDBOrCache: Tenant Store Cache reloaded with fresh data for cacheKey: {0}", cacheKey);
					if (flag)
					{
						cacheTenantStoreOnDisk.WriteToFileSystemCache(cacheKey, sPTenantStore4.m_fundamentalSitePropertyBag, sPTenantStore4.CompanyId, sPTenantStore4.SiteSubscriptionId, sPTenantStore4.SiteId, sPTenantStore4.DatabaseId);
					}
					return sPTenantStore4;
				}
				ULS.SendTraceTag(18096281u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromDBOrCache: Tenant Store Cache miss for cacheKey: {0}", cacheKey);
				if (flag4)
				{
					Monitor.Exit(lockTenantStoreCache);
				}
				if (flag2)
				{
					SPTenantStore sPTenantStore5 = cacheTenantStoreOnDisk.LoadFromFileSystemCache(cacheKey, useTenantStoreCache, companyId, siteSubscriptionId, siteID, siteUrl, freshnessDelayToleranceInMinutes);
					BackoffTenantStoreCacheIfNecessary(utcNow, "LoadFromDBOrCache - notInMemCache");
					if (sPTenantStore5 != null)
					{
						if (flag4)
						{
							Monitor.Enter(lockTenantStoreCache);
						}
						if (cacheTenantStore.TryGetValue(cacheKey, out retval) && retval != null && retval.TenantStore != null)
						{
							retval.TenantStore.MarkNotCached();
							retval.TenantStore.Dispose();
							cacheTenantStore.Invalidate(cacheKey);
						}
						retval = new TenantStoreCacheEntry(sPTenantStore5);
						cacheTenantStore.FindAndAddValue(cacheKey, retval);
						if (flag4)
						{
							Monitor.Exit(lockTenantStoreCache);
						}
						return sPTenantStore5;
					}
				}
				SPTenantStore sPTenantStore6 = new SPTenantStore(LoadSPSite(siteID, siteUrl), useTenantStoreCache);
				sPTenantStore6.RefreshFundamentalSite(force: true, flag);
				if (flag4)
				{
					Monitor.Enter(lockTenantStoreCache);
				}
				if (cacheTenantStore.TryGetValue(cacheKey, out retval) && retval != null && retval.TenantStore != null)
				{
					retval.TenantStore.MarkNotCached();
					retval.TenantStore.Dispose();
					cacheTenantStore.Invalidate(cacheKey);
				}
				retval = new TenantStoreCacheEntry(sPTenantStore6);
				cacheTenantStore.FindAndAddValue(cacheKey, retval);
				if (flag4)
				{
					Monitor.Exit(lockTenantStoreCache);
				}
				ULS.SendTraceTag(18096282u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromDBOrCache: Tenant Store Cache loaded with data for cacheKey: {0}", cacheKey);
				if (flag)
				{
					cacheTenantStoreOnDisk.WriteToFileSystemCache(cacheKey, sPTenantStore6.m_fundamentalSitePropertyBag, sPTenantStore6.CompanyId, sPTenantStore6.SiteSubscriptionId, sPTenantStore6.SiteId, sPTenantStore6.DatabaseId);
				}
				return sPTenantStore6;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(18096283u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "LoadFromDBOrCache: Reverting to not using the cache for cacheKey: {0}. Exception: {1}", cacheKey, ex2.ToString());
				return new SPTenantStore(LoadSPSite(siteID, siteUrl), isCachedObject: false);
			}
		}
		finally
		{
			try
			{
				Monitor.Exit(lockTenantStoreCache);
			}
			catch (SynchronizationLockException)
			{
			}
		}
	}

	[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use LoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
	public static SPTenantStore LoadFromSiteSubscriptionId(Guid siteSubscriptionId)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			throw new ArgumentNullException("siteSubscriptionId");
		}
		return LoadFromSiteSubscriptionId(siteSubscriptionId, !SPKillSwitch.IsActivated(DefaultLoadTenantStoreWithCacheKillSwitch, DefaultLoadTenantStoreWithCacheKillSwitchLastModified, DefaultLoadTenantStoreWithCacheKillSwitchLabel));
	}

	public static SPTenantStore LoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			throw new ArgumentNullException("siteSubscriptionId");
		}
		return LoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache, propertyCacheTTLInMin);
	}

	public static SPTenantStore LoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			throw new ArgumentNullException("siteSubscriptionId");
		}
		return LoadFromDBOrCache(siteSubscriptionId, useTenantStoreCache, Guid.Empty, siteSubscriptionId, Guid.Empty, GetFundamentalSiteUrl(siteSubscriptionId), freshnessDelayToleranceInMinutes);
	}

	[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use TryLoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
	public static SPTenantStore TryLoadFromSiteSubscriptionId(Guid siteSubscriptionId)
	{
		return TryLoadFromSiteSubscriptionId(siteSubscriptionId, !SPKillSwitch.IsActivated(DefaultLoadTenantStoreWithCacheKillSwitch, DefaultLoadTenantStoreWithCacheKillSwitchLastModified, DefaultLoadTenantStoreWithCacheKillSwitchLabel));
	}

	public static SPTenantStore TryLoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache)
	{
		return TryLoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache, propertyCacheTTLInMin);
	}

	public static SPTenantStore TryLoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
	{
		try
		{
			return LoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache, freshnessDelayToleranceInMinutes);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(6838494u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SubscriptionId: {0}", siteSubscriptionId);
			return null;
		}
		catch (DirectoryNotFoundException)
		{
			ULS.SendTraceTag(6838495u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SubscriptionId: {0}", siteSubscriptionId);
			return null;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(6838496u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SubscriptionId: {3}\nError when attempting to open SPTenantStore. {0}\n{1}\n{2}", ex3.GetType(), ex3.Message, ex3.StackTrace, siteSubscriptionId);
			return null;
		}
	}

	[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use LoadFromCompanyId(Guid companyId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
	public static SPTenantStore LoadFromCompanyId(Guid companyId)
	{
		if (companyId == Guid.Empty)
		{
			throw new ArgumentNullException("companyId");
		}
		return LoadFromCompanyId(companyId, !SPKillSwitch.IsActivated(DefaultLoadTenantStoreWithCacheKillSwitch, DefaultLoadTenantStoreWithCacheKillSwitchLastModified, DefaultLoadTenantStoreWithCacheKillSwitchLabel));
	}

	public static SPTenantStore LoadFromCompanyId(Guid companyId, bool useTenantStoreCache)
	{
		if (companyId == Guid.Empty)
		{
			throw new ArgumentNullException("companyId");
		}
		return LoadFromCompanyId(companyId, useTenantStoreCache, propertyCacheTTLInMin);
	}

	public static SPTenantStore LoadFromCompanyId(Guid companyId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
	{
		if (companyId == Guid.Empty)
		{
			throw new ArgumentNullException("companyId");
		}
		return LoadFromDBOrCache(companyId, useTenantStoreCache, companyId, Guid.Empty, Guid.Empty, GetFundamentalSiteUrl(companyId), freshnessDelayToleranceInMinutes);
	}

	[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use TryLoadFromCompanyId(Guid companyId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
	public static SPTenantStore TryLoadFromCompanyId(Guid companyId)
	{
		return TryLoadFromCompanyId(companyId, !SPKillSwitch.IsActivated(DefaultLoadTenantStoreWithCacheKillSwitch, DefaultLoadTenantStoreWithCacheKillSwitchLastModified, DefaultLoadTenantStoreWithCacheKillSwitchLabel));
	}

	public static SPTenantStore TryLoadFromCompanyId(Guid companyId, bool useTenantStoreCache)
	{
		return TryLoadFromCompanyId(companyId, useTenantStoreCache, propertyCacheTTLInMin);
	}

	public static SPTenantStore TryLoadFromCompanyId(Guid companyId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
	{
		try
		{
			return LoadFromCompanyId(companyId, useTenantStoreCache, freshnessDelayToleranceInMinutes);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(6838497u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "File not found exception when attempting to open SPTenantStore from subscription");
			return null;
		}
		catch (DirectoryNotFoundException)
		{
			ULS.SendTraceTag(6838498u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Directory not found exception when attempting to open SPTenantStore from subscription");
			return null;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(6838499u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error when attempting to open SPTenantStore. {0}\n{1}\n{2}", ex3.GetType(), ex3.Message, ex3.StackTrace);
			return null;
		}
	}

	[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use LoadFromWorkItem(SPWorkItem workItem, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
	public static SPTenantStore LoadFromWorkItem(SPWorkItem workItem)
	{
		if (workItem == null)
		{
			throw new ArgumentNullException("workItem");
		}
		return LoadFromWorkItem(workItem, useTenantStoreCache: false);
	}

	public static SPTenantStore LoadFromWorkItem(SPWorkItem workItem, bool useTenantStoreCache)
	{
		if (workItem == null)
		{
			throw new ArgumentNullException("workItem");
		}
		return LoadFromSiteId(workItem.SiteId, useTenantStoreCache);
	}

	[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use LoadFromSiteId(Guid siteId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
	public static SPTenantStore LoadFromSiteId(Guid siteId)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentNullException("siteId");
		}
		return LoadFromSiteId(siteId, useTenantStoreCache: false);
	}

	public static SPTenantStore LoadFromSiteId(Guid siteId, bool useTenantStoreCache)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentNullException("siteId");
		}
		return LoadFromSiteId(siteId, useTenantStoreCache, propertyCacheTTLInMin);
	}

	public static SPTenantStore LoadFromSiteId(Guid siteId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentNullException("siteId");
		}
		return LoadFromDBOrCache(siteId, useTenantStoreCache, Guid.Empty, Guid.Empty, siteId, null, freshnessDelayToleranceInMinutes);
	}

	public static SPTenantStore CreateOrLoad(Guid companyId)
	{
		if (companyId == Guid.Empty)
		{
			throw new ArgumentNullException("companyId");
		}
		return CreateOrLoad(companyId, companyId);
	}

	public static SPTenantStore CreateOrLoad(Guid companyId, Guid siteSubscriptionId)
	{
		if (companyId == Guid.Empty)
		{
			throw new ArgumentNullException("companyId");
		}
		if (siteSubscriptionId == Guid.Empty)
		{
			siteSubscriptionId = companyId;
		}
		bool isNewTenant = false;
		SPTenantStore sPTenantStore = new SPTenantStore(EnsureSite(companyId, siteSubscriptionId, out isNewTenant), isCachedObject: false);
		if (isNewTenant)
		{
			SPSiteSubscriptionPropertyCollection.SetDefaultSubscriptionSettings(sPTenantStore);
		}
		return sPTenantStore;
	}

	public static SPTenantStore CreateOrLoad(Guid companyId, Guid siteSubscriptionId, Guid databaseId)
	{
		if (companyId == Guid.Empty)
		{
			throw new ArgumentNullException("companyId");
		}
		ULS.SendTraceTag(20231813u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateOrLoad: Invoked with CompanyId - {0}, SiteSubscriptionId - {1}; DatabaseId - {2}", companyId, siteSubscriptionId, databaseId);
		if (siteSubscriptionId == Guid.Empty)
		{
			siteSubscriptionId = companyId;
		}
		bool isNewTenant = false;
		SPTenantStore sPTenantStore = new SPTenantStore(EnsureSite(companyId, siteSubscriptionId, databaseId, out isNewTenant), isCachedObject: false);
		if (isNewTenant)
		{
			SPSiteSubscriptionPropertyCollection.SetDefaultSubscriptionSettings(sPTenantStore);
		}
		return sPTenantStore;
	}

	internal static bool Exists(Guid companyId, string[] propertiesToCheck = null)
	{
		using SPTenantStore sPTenantStore = TryLoadFromCompanyId(companyId, useTenantStoreCache: true, propertyCacheMaxTTLInMin);
		if (sPTenantStore == null)
		{
			return false;
		}
		return true;
	}

	public void RefreshTenantStore()
	{
		RefreshFundamentalSite(force: true);
	}

	private void RefreshFundamentalSite(bool force)
	{
		RefreshFundamentalSite(force, refreshPropertyBag: false);
	}

	private void RefreshFundamentalSite(bool force, bool refreshPropertyBag)
	{
		lock (m_lockTenantStoreRefresh)
		{
			if (force)
			{
				m_propertiesFresh = false;
			}
			if (m_fundamentalSite == null)
			{
				m_propertiesFresh = false;
			}
			if (!m_propertiesFresh)
			{
				if (m_companyId == Guid.Empty)
				{
					throw new InvalidOperationException("m_companyId");
				}
				if (m_siteSubscriptionId == Guid.Empty)
				{
					m_siteSubscriptionId = m_companyId;
				}
				if (m_fundamentalSite != null)
				{
					m_fundamentalSite.Dispose();
				}
				m_fundamentalSite = LoadSPSiteByUrl(GetFundamentalSiteUrl(m_companyId));
				m_fundamentalSitePropertyBag = null;
				if (refreshPropertyBag)
				{
					GetRootWebPropertiesFromFundamentalSite();
				}
				m_siteSubscriptionId = m_fundamentalSite.SiteSubscription.Id.Id;
				m_CachedListProperties.Clear();
				m_propertiesFresh = true;
			}
		}
	}

	private string GetFundamentalSiteAccessCategoryFromStackTrace(string stackTrace, out bool isBackgroundOperation)
	{
		isBackgroundOperation = false;
		string result = "FUNSITE_Unknown";
		if (string.IsNullOrEmpty(stackTrace))
		{
			return result;
		}
		try
		{
			if (s_currentProcessName.IndexOf("OWSTIMER", StringComparison.OrdinalIgnoreCase) >= 0 || s_currentMachineName.IndexOf("BOT", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				isBackgroundOperation = true;
			}
			if (stackTrace.Contains("ProcessWorkItems") || stackTrace.Contains("CreateTenantWorkflow") || stackTrace.Contains("GetWorkflowTasks") || stackTrace.Contains("ExecuteWorkflow") || stackTrace.Contains("ScheduleTenantWorkItem") || stackTrace.Contains("ExecuteWorkItem") || stackTrace.Contains("Execute @ Invoke @ Invoke") || stackTrace.Contains("InnerInvoke @ Execute @ RunInternal @ Run"))
			{
				result = "FUNSITE_WorkflowORTimer";
				isBackgroundOperation = true;
			}
			else if (stackTrace.Contains("RefreshFromAllContentDatabases"))
			{
				result = "FUNSITE_DiskCacheSeeding";
				isBackgroundOperation = true;
			}
			else if (stackTrace.Contains("TryGetStateFromTenantStore ") || stackTrace.Contains("GroupIdMigrationStateReader") || stackTrace.Contains("GetGroupIdState"))
			{
				result = "FUNSITE_TenantGroupMigration";
				isBackgroundOperation = true;
			}
			else
			{
				result = "FUNSITE_LiveAccess";
			}
		}
		catch (Exception)
		{
			result = "FUNSITE_Exception";
		}
		return result;
	}

	private void GetRootWebPropertiesFromFundamentalSite()
	{
		string stackTrace = GetStackTrace(randomizeForLoad: true);
		bool isBackgroundOperation = false;
		string fundamentalSiteAccessCategoryFromStackTrace = GetFundamentalSiteAccessCategoryFromStackTrace(stackTrace, out isBackgroundOperation);
		string format = (m_IsCachedObject ? ("SPTenantStore: GetRootWebPropertiesFromFundamentalSite of Category=[" + fundamentalSiteAccessCategoryFromStackTrace + "] invoked for cached Tenant=[{0}], CallStack=[{1}]") : ("SPTenantStore: GetRootWebPropertiesFromFundamentalSite of Category=[" + fundamentalSiteAccessCategoryFromStackTrace + "] invoked for uncached Tenant=[{0}], CallStack=[{1}]"));
		string output = string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			m_companyId.ToString(),
			stackTrace
		});
		if (m_IsCachedObject)
		{
			if (isBackgroundOperation)
			{
				ULS.SendTraceTag(21553373u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
			}
			else
			{
				ULS.SendTraceTag(21553374u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
			}
		}
		else if (isBackgroundOperation)
		{
			ULS.SendTraceTag(21553375u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
		}
		else
		{
			ULS.SendTraceTag(4745409u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
		}
		m_fundamentalSitePropertyBag = FundamentalSite.GetRootWebProperties();
	}

	public SPTenantStore()
	{
	}

	private SPTenantStore(SPSite fundamentalSite, bool isCachedObject)
	{
		if (fundamentalSite == null)
		{
			throw new ArgumentNullException("fundamentalSite");
		}
		if (fundamentalSite.PrimaryUri == null)
		{
			throw new ArgumentNullException("fundamentalSite#PrimaryUri");
		}
		string text = fundamentalSite.PrimaryUri.ToString();
		if (!text.StartsWith("http://FUNDAMENTAL_DONOTDELETE_", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Fundamental site URL [URL={0}] does not match correct pattern [pattern={1}]", new object[2] { text, "http://FUNDAMENTAL_DONOTDELETE_" }));
		}
		m_companyId = GetCompanyIdFromUrl(text);
		m_fundamentalSite = fundamentalSite;
		m_IsCachedObject = isCachedObject;
	}

	private void ThrowIfNotCacheableFundamentalPropertyBag(Hashtable fundamentalPropertyBag, Guid companyId, Guid siteSubscriptionId, Guid siteId, out Guid storedCompanyId)
	{
		storedCompanyId = Guid.Empty;
		if (fundamentalPropertyBag == null || fundamentalPropertyBag.Keys == null || fundamentalPropertyBag.Keys.Count <= 0 || fundamentalPropertyBag.Values == null || fundamentalPropertyBag.Values.Count <= 0)
		{
			throw new ArgumentNullException("fundamentalPropertyBag");
		}
		string text = "AdOU".ToLowerInvariant();
		string text2 = GetPropertyNameFromPropertySetIdTypeIdVersion(DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.AdminProperties, DefaultVersion).ToLowerInvariant();
		string text3 = GetPropertyNameFromPropertySetIdTypeIdVersion(DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.Properties, DefaultVersion).ToLowerInvariant();
		if (!fundamentalPropertyBag.ContainsKey(text))
		{
			string message = $"ThrowIfNotCacheableFundamentalPropertyBag for CompanyId {companyId}, SiteSubsId {siteSubscriptionId}, SiteId {siteId}: Property '{text}' is missing in the fundamentalPropertyBag, indicating this tenant may not be fully provisioned, so this cannot be used for caching!";
			throw new ArgumentException(message);
		}
		if (!fundamentalPropertyBag.ContainsKey(text2) || !fundamentalPropertyBag.ContainsKey(text3))
		{
			string output = string.Format("ThrowIfNotCacheableFundamentalPropertyBag for CompanyId {0}, SiteSubsId {1}, SiteId {2}: One or more of the SiteSubscriptionSettings properties ('{4}', '{5}') are missing in the fundamentalPropertyBag, indicating that subscription settings have not been migrated to TenantStore yet, so this cannot be used for caching!", companyId, siteSubscriptionId, siteId, text, text2, text3);
			ULS.SendTraceTag(20236313u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
		}
		if (companyId != Guid.Empty && companyId != storedCompanyId)
		{
			string message2 = string.Format("ThrowIfNotCacheableFundamentalPropertyBag for CompanyId {0}, SiteSubsId {1}, SiteId {2}: Tenant takeover detected: CompanyId stored in the property bag {0} does not match incoming CompanyId {1}", storedCompanyId, companyId);
			throw new ArgumentException(message2);
		}
	}

	private SPTenantStore(Hashtable fundamentalPropertyBag, Guid companyId, Guid siteSubscriptionId, Guid siteId, Guid databaseId, bool isCachedObject)
	{
		if (fundamentalPropertyBag == null || fundamentalPropertyBag.Keys == null || fundamentalPropertyBag.Keys.Count <= 0 || fundamentalPropertyBag.Values == null || fundamentalPropertyBag.Values.Count <= 0)
		{
			throw new ArgumentNullException("fundamentalPropertyBag");
		}
		if (companyId == Guid.Empty && siteSubscriptionId == Guid.Empty && siteId == Guid.Empty)
		{
			throw new ArgumentException("At least ONE of companyId, siteSubscriptionId or siteId must be non-null");
		}
		Guid storedCompanyId = Guid.Empty;
		ThrowIfNotCacheableFundamentalPropertyBag(fundamentalPropertyBag, companyId, siteSubscriptionId, siteId, out storedCompanyId);
		m_fundamentalSitePropertyBag = fundamentalPropertyBag;
		m_companyId = storedCompanyId;
		m_siteSubscriptionId = siteSubscriptionId;
		m_siteId = siteId;
		m_databaseId = databaseId;
		m_IsCachedObject = isCachedObject;
	}

	private static Guid GetCompanyIdFromUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		if (!url.StartsWith("http://FUNDAMENTAL_DONOTDELETE_", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Fundamental site URL [URL={0}] does not match correct pattern [pattern={1}]", new object[2] { url, "http://FUNDAMENTAL_DONOTDELETE_" }));
		}
		return new Guid(url.TrimEnd('/').Substring("http://FUNDAMENTAL_DONOTDELETE_".Length));
	}

	private static SPSite LoadSPSite(Guid siteId, string url)
	{
		if (siteId == Guid.Empty && string.IsNullOrEmpty(url))
		{
			throw new ArgumentException("At least one valid argument need to be specified.", "siteId_url");
		}
		SPSite sPSite = (string.IsNullOrEmpty(url) ? new SPSite(siteId, SPUserToken.SystemAccount) : new SPSite(url, SPUserToken.SystemAccount));
		if (sPSite != null && sPSite.SiteSubscription == null)
		{
			SPSite.InvalidateCacheEntry(new Uri(sPSite.Url), sPSite.ID);
			sPSite.Dispose();
			sPSite = (string.IsNullOrEmpty(url) ? new SPSite(siteId, SPUserToken.SystemAccount) : new SPSite(url, SPUserToken.SystemAccount));
		}
		return sPSite;
	}

	private static SPSite LoadSPSiteByUrl(string url)
	{
		return LoadSPSite(Guid.Empty, url);
	}

	private static SPSite LoadSPSiteById(Guid Id)
	{
		return LoadSPSite(Id, string.Empty);
	}

	private static bool IsSiteProvisioned(string url)
	{
		if (!SPSite.Exists(new Uri(url), checkContentDb: true))
		{
			return false;
		}
		using SPSite sPSite = LoadSPSiteByUrl(url);
		if (sPSite == null || sPSite.RootWeb == null)
		{
			return false;
		}
		return sPSite.RootWeb.Provisioned;
	}

	private static SPSite EnsureSite(Guid companyId, Guid siteSubscriptionId, out bool isNewTenant)
	{
		SpoCommonHelper.ValidateGuidAgainstEmpty("companyId", companyId);
		SpoCommonHelper.ValidateGuidAgainstEmpty("siteSubscriptionId", siteSubscriptionId);
		SPWebApplication defaultWebApplicationOrThrow = GetDefaultWebApplicationOrThrow();
		string fundamentalSiteUrl = GetFundamentalSiteUrl(companyId);
		SPSite sPSite = null;
		isNewTenant = false;
		if (IsSiteProvisioned(fundamentalSiteUrl))
		{
			SPODiagnosticsService.WriteTraceTag(4335045u, SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Fundamental Site {0} fully created. Loading fundamental site...", fundamentalSiteUrl);
			sPSite = LoadSPSiteByUrl(fundamentalSiteUrl);
		}
		else
		{
			if (SPSite.Exists(new Uri(fundamentalSiteUrl)))
			{
				SPODiagnosticsService.WriteTraceTag(4335046u, SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.High, "Fundamental Site {0} partially created. Force deletion of the site.", fundamentalSiteUrl);
				using (sPSite = LoadSPSiteByUrl(fundamentalSiteUrl))
				{
					sPSite.ContentDatabase.ForceDeleteSite(sPSite.ID, gradualDelete: true, restorable: false);
				}
			}
			SPSiteSubscription siteSubscription = SPSiteSubscription.Create(siteSubscriptionId);
			string name = WindowsIdentity.GetCurrent().Name;
			SPODiagnosticsService.WriteEventTag(3289u, SPODiagnosticsCategoryNames.TenantOM, EventSeverity.Information, "Creating Fundamental SiteCollection [SiteSubscriptionId={0}, Url={1}, Owner={2}].", siteSubscriptionId, fundamentalSiteUrl, WindowsIdentity.GetCurrent().Name);
			SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
			sPSiteCollectionAddParameters.CompatibilityLevel = 15;
			sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
			sPSiteCollectionAddParameters.SiteUrl = fundamentalSiteUrl;
			sPSiteCollectionAddParameters.Title = "Fundamental Site for SharePoint Tenants.";
			sPSiteCollectionAddParameters.Description = "This is the fundamental site for SharePoint Tenants.";
			sPSiteCollectionAddParameters.LCID = 1033u;
			sPSiteCollectionAddParameters.WebTemplate = "FunSite#0";
			sPSiteCollectionAddParameters.OwnerEmail = name;
			sPSiteCollectionAddParameters.OwnerLogin = name;
			sPSiteCollectionAddParameters.OwnerName = name;
			sPSiteCollectionAddParameters.SecondaryContactEmail = null;
			sPSiteCollectionAddParameters.SecondaryContactLogin = null;
			sPSiteCollectionAddParameters.SecondaryContactName = null;
			sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = true;
			sPSiteCollectionAddParameters.CreateFromSiteMaster = true;
			SPSiteCollectionAddParameters sPSiteCollectionAddParameters2 = sPSiteCollectionAddParameters;
			OverrideCompatibilityRestriction(sPSiteCollectionAddParameters2);
			sPSite = defaultWebApplicationOrThrow.Sites.Add(sPSiteCollectionAddParameters2);
			isNewTenant = true;
		}
		if (!sPSite.RootWeb.Provisioned)
		{
			SPODiagnosticsService.WriteTraceTag(4048586u, SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, "The FunSite {0} is partially provisioned.", fundamentalSiteUrl);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to fully create funsite {0}.", new object[1] { fundamentalSiteUrl }));
		}
		if (companyId.CompareTo(siteSubscriptionId) != 0)
		{
			sPSite.SetUrl(new Uri(GetFundamentalSiteUrl(siteSubscriptionId)), SPUrlZone.Intranet);
		}
		foreach (SPWeb allWeb in sPSite.AllWebs)
		{
			SPODiagnosticsService.WriteTraceTag(4048587u, SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Verbose, "Setting the FunSite Web {0} as NoCrawl.", allWeb.ID);
			allWeb.NoCrawl = true;
			allWeb.Update();
			allWeb.Dispose();
		}
		return sPSite;
	}

	private static SPSite EnsureSite(Guid companyId, Guid siteSubscriptionId, Guid databaseId, out bool isNewTenant)
	{
		SpoCommonHelper.ValidateGuidAgainstEmpty("companyId", companyId);
		SpoCommonHelper.ValidateGuidAgainstEmpty("siteSubscriptionId", siteSubscriptionId);
		SPWebApplication defaultWebApplicationOrThrow = GetDefaultWebApplicationOrThrow();
		string fundamentalSiteUrl = GetFundamentalSiteUrl(companyId);
		SPSite sPSite = null;
		isNewTenant = false;
		if (IsSiteProvisioned(fundamentalSiteUrl))
		{
			SPODiagnosticsService.WriteTraceTag(0u, SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Fundamental Site {0} fully created. Loading fundamental site...", fundamentalSiteUrl);
			sPSite = LoadSPSiteByUrl(fundamentalSiteUrl);
		}
		else
		{
			if (SPSite.Exists(new Uri(fundamentalSiteUrl)))
			{
				SPODiagnosticsService.WriteTraceTag(0u, SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.High, "Fundamental Site {0} partially created. Force deletion of the site.", fundamentalSiteUrl);
				using (sPSite = LoadSPSiteByUrl(fundamentalSiteUrl))
				{
					sPSite.ContentDatabase.ForceDeleteSite(sPSite.ID, gradualDelete: true, restorable: false);
				}
			}
			SPSiteSubscription siteSubscription = SPSiteSubscription.Create(siteSubscriptionId);
			string name = WindowsIdentity.GetCurrent().Name;
			SPODiagnosticsService.WriteEventTag(0u, SPODiagnosticsCategoryNames.TenantOM, EventSeverity.Information, "Creating Fundamental SiteCollection [SiteSubscriptionId={0}, Url={1}, Owner={2}, DatabaseId={3}].", siteSubscriptionId, fundamentalSiteUrl, WindowsIdentity.GetCurrent().Name, databaseId);
			SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
			sPSiteCollectionAddParameters.CompatibilityLevel = 15;
			sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
			sPSiteCollectionAddParameters.SiteUrl = fundamentalSiteUrl;
			sPSiteCollectionAddParameters.Title = "Fundamental Site for SharePoint Tenants.";
			sPSiteCollectionAddParameters.Description = "This is the fundamental site for SharePoint Tenants.";
			sPSiteCollectionAddParameters.LCID = 1033u;
			sPSiteCollectionAddParameters.WebTemplate = "FunSite#0";
			sPSiteCollectionAddParameters.OwnerEmail = name;
			sPSiteCollectionAddParameters.OwnerLogin = name;
			sPSiteCollectionAddParameters.OwnerName = name;
			sPSiteCollectionAddParameters.SecondaryContactEmail = null;
			sPSiteCollectionAddParameters.SecondaryContactLogin = null;
			sPSiteCollectionAddParameters.SecondaryContactName = null;
			sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = true;
			sPSiteCollectionAddParameters.CreateFromSiteMaster = true;
			sPSiteCollectionAddParameters.ContentDatabase = ((databaseId != Guid.Empty) ? (SPFarm.Local.GetObject(databaseId) as SPContentDatabase) : null);
			SPSiteCollectionAddParameters sPSiteCollectionAddParameters2 = sPSiteCollectionAddParameters;
			OverrideCompatibilityRestriction(sPSiteCollectionAddParameters2);
			sPSite = defaultWebApplicationOrThrow.Sites.Add(sPSiteCollectionAddParameters2);
			isNewTenant = true;
		}
		if (!sPSite.RootWeb.Provisioned)
		{
			SPODiagnosticsService.WriteTraceTag(0u, SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, "The FunSite {0} is partially provisioned.", fundamentalSiteUrl);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to fully create funsite {0}.", new object[1] { fundamentalSiteUrl }));
		}
		if (companyId.CompareTo(siteSubscriptionId) != 0)
		{
			sPSite.SetUrl(new Uri(GetFundamentalSiteUrl(siteSubscriptionId)), SPUrlZone.Intranet);
		}
		foreach (SPWeb allWeb in sPSite.AllWebs)
		{
			SPODiagnosticsService.WriteTraceTag(0u, SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Verbose, "Setting the FunSite Web {0} as NoCrawl.", allWeb.ID);
			allWeb.NoCrawl = true;
			allWeb.Update();
			allWeb.Dispose();
		}
		return sPSite;
	}

	public void EnsureSiteFeatureUpgraded(Guid featureId)
	{
		EnsureSiteFeatureUpgraded(FundamentalSite, featureId);
	}

	internal static void EnsureSiteFeatureUpgraded(SPSite site, Guid featureId)
	{
		SPFeature sPFeature = null;
		using (new SPMonitoredScope("SPTenantStore.EnsureSiteFeatureUpgraded: Fetch site root web and features.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			SPWeb sPWeb = null;
			sPWeb = (SPCommonKillSwitches.IsOpenWebWithRelativeUrlKillSwitchActivated() ? site.OpenWeb("/", 512) : site.OpenWeb(site.ServerRelativeUrl, 512));
			SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941964u), SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Opened root web '{0}'.", sPWeb.Url);
		}
		using (new SPMonitoredScope("SPTenantStore.EnsureSiteFeatureUpgraded: Checking if feature needs upgrade.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			try
			{
				sPFeature = site.Features[featureId];
				if (sPFeature == null)
				{
					SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941965u), SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Feature '{0}' is not enabled on site '{1}.", featureId, site.Url);
					return;
				}
				if (sPFeature.Version.Equals(sPFeature.Definition.Version))
				{
					SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941966u), SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Feature '{0}' is already upgraded on site '{1}.", featureId, site.Url);
					return;
				}
			}
			catch (Exception ex)
			{
				SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941968u), SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, "Failed to retrieve feature {0} on site {1}. Ex: {2}", featureId.ToString("D"), site.Url, ex);
				return;
			}
		}
		using (new SPMonitoredScope("SPTenantStore.EnsureSiteFeatureUpgraded: Upgrading feature.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941969u), SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Feature '{0}' is at version '{1}', definition is '{2}', upgrading feature on site '{3}.", featureId, sPFeature.Version, sPFeature.Definition.Version, site.Url);
			string text = null;
			try
			{
				IEnumerable<Exception> enumerable = sPFeature.Upgrade(force: false);
				if (enumerable == null)
				{
					return;
				}
				bool flag = sPFeature.Version.Equals(sPFeature.Definition.Version);
				foreach (Exception item in enumerable)
				{
					if (text == null)
					{
						text = ((!flag) ? string.Format(CultureInfo.InvariantCulture, "Feature upgrade incomplete for {0} {1}. Exception: ", new object[2]
						{
							sPFeature.Definition.NameAndIdString,
							sPFeature.ScopeAndLocationString
						}) : string.Format(CultureInfo.InvariantCulture, "Feature upgrade succeeded with warnings for {0} {1}. Warning: ", new object[2]
						{
							sPFeature.Definition.NameAndIdString,
							sPFeature.ScopeAndLocationString
						}));
					}
					string text2 = ((item.InnerException == null) ? item.Message : (item.Message + "  (Inner Exception: " + item.InnerException.Message + ")"));
					SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941970u), SPODiagnosticsCategoryNames.TenantOM, flag ? TraceSeverity.Medium : TraceSeverity.Unexpected, text + text2);
					if (flag)
					{
						SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941971u), SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, text + text2);
					}
					else
					{
						SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941972u), SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, text + text2);
					}
				}
			}
			catch (Exception ex2)
			{
				SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941973u), SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, "Feature upgrade failed for {0} {1}. Ex: {2}", sPFeature.Definition.NameAndIdString, sPFeature.ScopeAndLocationString, ex2);
			}
		}
	}

	private static void OverrideCompatibilityRestriction(SPSiteCollectionAddParameters parameters)
	{
		Type type = parameters.GetType();
		PropertyInfo property = type.GetProperty("OverrideCompatibilityRestriction", BindingFlags.Instance | BindingFlags.NonPublic);
		if (property == null)
		{
			throw new InvalidOperationException("Cannot find OverrideCompatibilityRestriction property");
		}
		property.SetValue(parameters, true);
	}

	private static string GetFundamentalSiteUrl(Guid companyId)
	{
		SpoCommonHelper.ValidateGuidAgainstEmpty("companyId", companyId);
		return "http://FUNDAMENTAL_DONOTDELETE_" + companyId;
	}

	private static SPWebApplication GetDefaultWebApplicationOrThrow()
	{
		SPWebService contentService = SPWebService.ContentService;
		SPWebApplication sPWebApplication = null;
		if (contentService != null)
		{
			foreach (SPWebApplication webApplication in contentService.WebApplications)
			{
				Uri responseUri = webApplication.GetResponseUri(SPUrlZone.Default);
				if (responseUri != null && responseUri.Port == 80)
				{
					sPWebApplication = webApplication;
				}
			}
		}
		if (sPWebApplication == null)
		{
			throw new InvalidOperationException("Cannot find default web application to start site creation.");
		}
		return sPWebApplication;
	}

	private static bool GetFlightValue(string flightName, bool defaultValue = false)
	{
		FlightEntry flightEntry = cacheFlight[flightName];
		if (flightEntry != null)
		{
			if (!((DateTime.UtcNow - flightEntry.TimeStamp).TotalSeconds > (double)flightCacheTTLInSeconds))
			{
				return flightEntry.FlightValue;
			}
			cacheFlight[flightName] = null;
		}
		bool propertyFromFarm = GetPropertyFromFarm(SPFarm.Local, flightName, defaultValue);
		cacheFlight[flightName] = new FlightEntry(propertyFromFarm);
		return propertyFromFarm;
	}

	private static bool GetPropertyFromFarm(SPFarm farm, string propertyName, bool defaultValue = false)
	{
		if (farm == null || farm.Properties == null)
		{
			throw new ArgumentNullException("farm");
		}
		try
		{
			if (farm.Properties.ContainsKey(propertyName))
			{
				return (bool)farm.Properties[propertyName];
			}
			return defaultValue;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5284866u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}: cannot access Properties of SPFarm.Local. Falling back to {1}... Exception: {2}", propertyName, ex.ToString(), defaultValue);
			return defaultValue;
		}
	}

	private static void SetPropertyToFarm(string propertyName, bool value)
	{
		cacheFlight[propertyName] = null;
		Action action = delegate
		{
			if (SPFarm.Local.Properties.ContainsKey(propertyName))
			{
				SPFarm.Local.Properties[propertyName] = value;
			}
			else
			{
				SPFarm.Local.Properties.Add(propertyName, value);
			}
			SPFarm.Local.Update();
		};
		try
		{
			action();
		}
		catch (SPUpdatedConcurrencyException ex)
		{
			ULS.SendTraceTag(5284867u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}: concurrency exception while updating SPFarm.Local. Trying again... Exception: {1}", propertyName, ex.ToString());
			action();
		}
	}

	public void Dispose()
	{
		if (m_fundamentalSite != null && !m_IsCachedObject)
		{
			m_fundamentalSite.Dispose();
			m_fundamentalSite = null;
		}
	}

	public static SPWebApplication GetDefaultContentWebApplicationOrThrow()
	{
		return GetDefaultWebApplicationOrThrow();
	}

	internal static string GetPropertyNameFromPropertySetIdTypeIdVersion(Guid propertySetId, Guid typeId, long version)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(typeId.ToString());
		stringBuilder.Append(":");
		stringBuilder.Append(version.ToString(CultureInfo.InvariantCulture));
		return stringBuilder.ToString();
	}

	internal static string GetPropertyNameFromTypeId(Guid typeId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(typeId.ToString());
		stringBuilder.Append(":");
		stringBuilder.Append(DefaultVersion.ToString(CultureInfo.InvariantCulture));
		return stringBuilder.ToString();
	}

	internal static string GetStackTrace()
	{
		return GetStackTrace(randomizeForLoad: false);
	}

	internal static string GetStackTrace(bool randomizeForLoad)
	{
		try
		{
			if (!randomizeForLoad || SPTenantStoreDiskCacheRefreshJobDefinition.SRandom.Random(0, 1000) >= 999)
			{
				StackTrace stackTrace = new StackTrace(1);
				StringBuilder stringBuilder = new StringBuilder();
				StackFrame[] frames = stackTrace.GetFrames();
				foreach (StackFrame stackFrame in frames)
				{
					stringBuilder.Append(" @ ");
					stringBuilder.Append(stackFrame.GetMethod().Name);
				}
				return stringBuilder.ToString();
			}
			return " @ SKIP GETTING STACK TRACE";
		}
		catch
		{
			return " @ ERROR GETTING STACK TRACE";
		}
	}

	private void RefreshTenantStoreCache(string methodName, bool isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled)
	{
		if (string.IsNullOrEmpty(methodName))
		{
			throw new ArgumentNullException("methodName");
		}
		if (!SPKillSwitch.IsActivated(UseTenantStoreDiskCacheKillSwitch, UseTenantStoreDiskCacheKillSwitchLastModifiedDate, UseTenantStoreDiskCacheKillSwitchLabel) && ShouldUseTenantStoreCache(methodName))
		{
			bool flag = false;
			try
			{
				if (m_fundamentalSitePropertyBag == null || isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled)
				{
					lock (m_lockTenantStoreRefresh)
					{
						if (m_fundamentalSitePropertyBag == null || isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled)
						{
							GetRootWebPropertiesFromFundamentalSite();
						}
					}
				}
				TenantStoreDiskCache.SetTenantStorePropertiesChanged(Database, SiteSubscriptionId, SiteId);
				flag = true;
				lock (lockTenantStoreCache)
				{
					if (cacheTenantStoreOnDisk == null)
					{
						cacheTenantStoreOnDisk = new TenantStoreDiskCache();
					}
				}
				cacheTenantStoreOnDisk.WriteToFileSystemCache(CompanyId, m_fundamentalSitePropertyBag, CompanyId, SiteSubscriptionId, SiteId, DatabaseId);
				if (CompanyId != SiteSubscriptionId)
				{
					cacheTenantStoreOnDisk.WriteToFileSystemCache(SiteSubscriptionId, m_fundamentalSitePropertyBag, CompanyId, SiteSubscriptionId, SiteId, DatabaseId);
				}
				cacheTenantStoreOnDisk.WriteToFileSystemCache(SiteId, m_fundamentalSitePropertyBag, CompanyId, SiteSubscriptionId, SiteId, DatabaseId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19690825u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}: Could not update Tenant Store Disk Cache for CompanyId [{1}]. Exception: [{2}]. Ignoring...", methodName, m_companyId.ToString(), ex.ToString());
				if (!flag)
				{
					TenantStoreDiskCache.SetTenantStorePropertiesChanged(Database, SiteSubscriptionId, SiteId);
				}
			}
		}
		if (m_IsCachedObject)
		{
			return;
		}
		lock (lockTenantStoreCache)
		{
			cacheTenantStore.Invalidate(SiteSubscriptionId);
			if (CompanyId != SiteSubscriptionId)
			{
				cacheTenantStore.Invalidate(CompanyId);
			}
			cacheTenantStore.Invalidate(SiteId);
		}
	}

	public void AddOrUpdateProperty(string propertyName, string targetValue)
	{
		AddOrUpdateProperty(propertyName, targetValue, allowUnsafeUpdates: false);
	}

	public void AddOrUpdateProperty(string propertyName, string targetValue, bool allowUnsafeUpdates)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (targetValue != null && targetValue.Length > SPWebService.ContentService.MaxTenantStoreValueLength)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Value cannot be longger than {0}.", new object[1] { SPWebService.ContentService.MaxTenantStoreValueLength }));
		}
		propertyName = propertyName.ToLowerInvariant();
		bool isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled = !m_IsCachedObject;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			RefreshFundamentalSite(isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled);
			if (FundamentalSite.RootWeb.AllProperties.ContainsKey(propertyName))
			{
				string text = (string)FundamentalSite.RootWeb.GetProperty(propertyName);
				SPSiteSubscriptionSettings.ThrowIfCriticalPropertyEmpty(SiteSubscriptionId, propertyName, targetValue, text, typeof(string));
				string output = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: AddOrUpdateProperty: Changing value for [propertyName={0}], [currentValue={1}], [targetValue={2}], Tenant=[{3}]", propertyName, text, targetValue, SiteSubscriptionId.ToString());
				ULS.SendTraceTag(4745415u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
				if (SPKillSwitch.IsActivated(EnableSPWebUnsafeUpdatesKillSwitchGuid, EnableSPWebUnsafeUpdatesKillSwitchLastModifiedDate, EnableSPWebUnsafeUpdatesKillSwitchLabel))
				{
					FundamentalSite.RootWeb.SetProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
					FundamentalSite.RootWeb.Update();
				}
				else if (allowUnsafeUpdates && !FundamentalSite.RootWeb.AllowUnsafeUpdates)
				{
					DoSPWebUnsafeUpdate(FundamentalSite.RootWeb, delegate
					{
						FundamentalSite.RootWeb.SetProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
					});
				}
				else
				{
					FundamentalSite.RootWeb.SetProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
					FundamentalSite.RootWeb.Update();
				}
				AddTenantStorePropertyUsageLog(SiteSubscriptionId, propertyName, text, targetValue, TenantStorePropertyOperationType.Update);
			}
			else
			{
				string output2 = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: AddOrUpdateProperty: Adding value for [propertyName={0}] to [targetValue={1}], Tenant=[{2}]", new object[3]
				{
					propertyName,
					targetValue,
					SiteSubscriptionId.ToString()
				});
				ULS.SendTraceTag(4745416u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output2);
				if (SPKillSwitch.IsActivated(EnableSPWebUnsafeUpdatesKillSwitchGuid, EnableSPWebUnsafeUpdatesKillSwitchLastModifiedDate, EnableSPWebUnsafeUpdatesKillSwitchLabel))
				{
					FundamentalSite.RootWeb.AddProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
					FundamentalSite.RootWeb.Update();
				}
				else if (allowUnsafeUpdates && !FundamentalSite.RootWeb.AllowUnsafeUpdates)
				{
					DoSPWebUnsafeUpdate(FundamentalSite.RootWeb, delegate
					{
						FundamentalSite.RootWeb.AddProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
					});
				}
				else
				{
					FundamentalSite.RootWeb.AddProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
					FundamentalSite.RootWeb.Update();
				}
				AddTenantStorePropertyUsageLog(SiteSubscriptionId, propertyName, "", targetValue, TenantStorePropertyOperationType.Add);
			}
			if (!isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled && m_fundamentalSitePropertyBag != null)
			{
				string empty = string.Empty;
				if (m_fundamentalSitePropertyBag.ContainsKey(propertyName))
				{
					((MetaInfoProperty)m_fundamentalSitePropertyBag[propertyName]).Value = ((targetValue == null) ? string.Empty : targetValue);
				}
				else if (m_fundamentalSitePropertyBag.ContainsKey(empty = propertyName.Replace(":", "\\:")))
				{
					((MetaInfoProperty)m_fundamentalSitePropertyBag[empty]).Value = ((targetValue == null) ? string.Empty : targetValue);
				}
				else
				{
					MetaInfoProperty value = new MetaInfoProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
					m_fundamentalSitePropertyBag.Add(propertyName, value);
				}
			}
			RefreshTenantStoreCache("AddOrUpdateProperty", isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled);
		});
	}

	private void DoSPWebUnsafeUpdate(SPWeb web, Action action)
	{
		ULS.SendTraceTag(19204056u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"SPTenantStore.DoSPWebUnsafeUpdate called. StackTrace: {GetStackTrace()}");
		SPSecurity.RunWithAllowUnsafeUpdates(web, delegate
		{
			action();
			web.Update();
		});
	}

	public void RemoveProperty(string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		propertyName = propertyName.ToLowerInvariant();
		bool isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled = !m_IsCachedObject;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			RefreshFundamentalSite(isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled);
			if (FundamentalSite.RootWeb.AllProperties.ContainsKey(propertyName))
			{
				string text = (string)FundamentalSite.RootWeb.GetProperty(propertyName);
				SPSiteSubscriptionSettings.ThrowIfCriticalPropertyEmpty(SiteSubscriptionId, propertyName, string.Empty, text, typeof(string));
				string output = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: RemoveProperty: Removing value for [propertyName={0}], [currentValue={1}], Tenant=[{2}]", new object[3]
				{
					propertyName,
					text,
					SiteSubscriptionId.ToString()
				});
				ULS.SendTraceTag(4745417u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, output);
				FundamentalSite.RootWeb.DeleteProperty(propertyName);
				FundamentalSite.RootWeb.Update();
				AddTenantStorePropertyUsageLog(SiteSubscriptionId, propertyName, text, "", TenantStorePropertyOperationType.Delete);
			}
			else
			{
				string output2 = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: RemoveProperty: No existing value for [propertyName={0}], Tenant=[{1}]: doing nothing in remove", new object[2]
				{
					propertyName,
					SiteSubscriptionId.ToString()
				});
				ULS.SendTraceTag(4745418u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output2);
				AddTenantStorePropertyUsageLog(SiteSubscriptionId, propertyName, "", "", TenantStorePropertyOperationType.Delete);
			}
			if (!isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled && m_fundamentalSitePropertyBag != null)
			{
				string empty = string.Empty;
				if (m_fundamentalSitePropertyBag.ContainsKey(propertyName))
				{
					m_fundamentalSitePropertyBag.Remove(propertyName);
				}
				else if (m_fundamentalSitePropertyBag.ContainsKey(empty = propertyName.Replace(":", "\\:")))
				{
					m_fundamentalSitePropertyBag.Remove(empty);
				}
			}
			RefreshTenantStoreCache("RemoveProperty", isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled);
		});
	}

	public string GetProperty(string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		propertyName = propertyName.ToLowerInvariant();
		string result = string.Empty;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			if (!SPKillSwitch.IsActivated(UseTenantStoreDiskCacheKillSwitch, UseTenantStoreDiskCacheKillSwitchLastModifiedDate, UseTenantStoreDiskCacheKillSwitchLabel) && ShouldUseTenantStoreCache("GetProperty"))
			{
				if (m_fundamentalSitePropertyBag == null)
				{
					RefreshFundamentalSite(force: false);
				}
			}
			else
			{
				RefreshFundamentalSite(force: false);
			}
			if (FastReadFromTenantStore && FundamentalSite.ContentDatabase.SupportsFastReadRootWebProperties)
			{
				if (m_fundamentalSitePropertyBag == null)
				{
					lock (m_lockTenantStoreRefresh)
					{
						if (m_fundamentalSitePropertyBag == null)
						{
							ULS.SendTraceTag(18106199u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTenantStore.GetProperty: Refreshing properties of Tenant [" + m_companyId.ToString() + "] by calling GetRootWebProperties()");
							GetRootWebPropertiesFromFundamentalSite();
						}
					}
				}
				string empty = string.Empty;
				if (m_fundamentalSitePropertyBag.ContainsKey(propertyName))
				{
					result = (string)((MetaInfoProperty)m_fundamentalSitePropertyBag[propertyName]).Value;
				}
				else if (m_fundamentalSitePropertyBag.ContainsKey(empty = propertyName.Replace(":", "\\:")))
				{
					result = (string)((MetaInfoProperty)m_fundamentalSitePropertyBag[empty]).Value;
				}
				else
				{
					result = string.Empty;
				}
			}
			else
			{
				if (FastReadFromTenantStore)
				{
					ULS.SendTraceTag(6850210u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FastRead is turn on while the content database does not support FastReadRootWebProperties yet. Fall back to the original mode.");
				}
				if (FundamentalSite.RootWeb.AllProperties.ContainsKey(propertyName))
				{
					string text = (string)FundamentalSite.RootWeb.GetProperty(propertyName);
					string output = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: GetProperty: Getting value for [propertyName={0}], [currentValue={1}], Tenant=[{2}]", new object[3]
					{
						propertyName,
						text,
						m_siteSubscriptionId.ToString()
					});
					ULS.SendTraceTag(4745419u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
					result = text;
				}
				else
				{
					string output2 = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: GetProperty: No existing value for [propertyName={0}], Tenant=[{1}]", new object[2]
					{
						propertyName,
						SiteSubscriptionId.ToString()
					});
					ULS.SendTraceTag(4745420u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output2);
					result = string.Empty;
				}
			}
		});
		return result;
	}

	public T SafeGetPropertyFromList<T>(string propertyName, string listName, GetPropertyFromList<T> getPropertyFromListFunc) where T : class
	{
		object value = null;
		T val = null;
		lock (lockSafeGetPropertyFromList)
		{
			if (IsCachedObject && CachedListProperties.TryGetValue(propertyName, out value))
			{
				ULS.SendTraceTag(18428830u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPTenant.SafeGetPropertyFromList - SiteSubscriptionId [{0}], ListName [{1}], PropertyName [{2}], TenantStore.IsCachedObject [{3}] - Cache hit!", m_siteSubscriptionId, listName, propertyName, IsCachedObject));
				val = (T)value;
				return val;
			}
			ULS.SendTraceTag(18428831u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPTenant.SafeGetPropertyFromList - SiteSubscriptionId [{0}], ListName [{1}], PropertyName [{2}], TenantStore.IsCachedObject [{3}] - " + (IsCachedObject ? "Cache miss!" : "Codepath not using SPTenant ListProperties cache, but should consider using it"), m_siteSubscriptionId, listName, propertyName, IsCachedObject));
			using (new SPMonitoredScope("SPTenantStore.SafeGetPropertyFromList - Cache miss|Cache not in use", TraceSeverity.Medium))
			{
				SPList list = null;
				if (IsCachedObject)
				{
					using SPTenantStore sPTenantStore = LoadFromSiteSubscriptionId(SiteSubscriptionId, useTenantStoreCache: false);
					list = sPTenantStore.TryGetList(listName);
				}
				else
				{
					list = TryGetList(listName);
				}
				try
				{
					val = getPropertyFromListFunc(list);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18428832u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPTenant.SafeGetPropertyFromList - SiteSubscriptionId [{0}], ListName [{1}], PropertyName [{2}, TenantStore.IsCachedObject [{3}] - Exception thrown during getPropertyFromListFunc delegate! Details: {4}", m_siteSubscriptionId, listName, propertyName, IsCachedObject, ex.ToString()));
				}
				if (IsCachedObject)
				{
					if (!EqualityComparer<T>.Default.Equals(val, null))
					{
						CachedListProperties[propertyName] = val;
					}
					else
					{
						ULS.SendTraceTag(18428833u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPTenant.SafeGetPropertyFromList - SiteSubscriptionId [{0}], ListName [{1}], PropertyName [{2}], TenantStore.IsCachedObject [{3}] - evaluated as Null. Hence not caching!", m_siteSubscriptionId, listName, propertyName, IsCachedObject));
					}
				}
			}
		}
		return val;
	}

	public SPList TryGetList(string listName)
	{
		if (string.IsNullOrEmpty(listName))
		{
			throw new ArgumentNullException("listName");
		}
		SPList sPList = null;
		try
		{
			SPListCollection lists = FundamentalSite.RootWeb.Lists;
			sPList = lists.TryGetList(listName);
		}
		catch (NullReferenceException)
		{
			RefreshFundamentalSite(force: true);
			SPListCollection lists2 = FundamentalSite.RootWeb.Lists;
			sPList = lists2.TryGetList(listName);
		}
		finally
		{
			string output = string.Format(CultureInfo.InvariantCulture, "SPTenantStore::TryGetList, SiteSubscriptionId [{0}], ListName [{1}], IsNull [{2}], StackTrace [{3}].", m_siteSubscriptionId.ToString(), listName, (sPList == null).ToString(), GetStackTrace());
			ULS.SendTraceTag(18190742u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
		}
		return sPList;
	}

	public SPList AddGenericList(string listName, string listDescription)
	{
		SPList sPList = TryGetList(listName);
		if (sPList != null)
		{
			return sPList;
		}
		Guid uniqueId = FundamentalSite.RootWeb.Lists.Add(listName, listDescription, SPListTemplateType.GenericList);
		SPListCollection lists = FundamentalSite.RootWeb.Lists;
		SPList list = lists.GetList(uniqueId, fetchMetadata: false);
		string output = string.Format(CultureInfo.InvariantCulture, "SPTenantStore::AddGenericList, SiteSubscriptionId [{0}], ListName [{1}], IsNull [{2}], StackTrace [{3}].", m_siteSubscriptionId.ToString(), listName, (list == null).ToString(), GetStackTrace());
		ULS.SendTraceTag(18190743u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
		return list;
	}

	internal SPList EnsureList(string listName, string listDescription, FieldMetaInfo[] fields)
	{
		SPList sPList = AddGenericList(listName, listDescription);
		bool flag = false;
		foreach (FieldMetaInfo fieldMetaInfo in fields)
		{
			if (!sPList.Fields.ContainsField(fieldMetaInfo.Name))
			{
				sPList.Fields.Add(fieldMetaInfo.Name, fieldMetaInfo.Type, fieldMetaInfo.IsRequired);
				flag = true;
			}
		}
		if (flag)
		{
			sPList.Update();
		}
		string output = string.Format(CultureInfo.InvariantCulture, "SPTenantStore::EnsureList, SiteSubscriptionId [{0}], ListName [{1}], Changed [{2}], StackTrace [{3}].", m_siteSubscriptionId.ToString(), listName, flag.ToString(), GetStackTrace());
		ULS.SendTraceTag(18190744u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
		return sPList;
	}

	public SPWorkItemCollection CreateWorkItemCollection(Guid workItemTypeId)
	{
		return new SPWorkItemCollection(FundamentalSite, workItemTypeId);
	}

	public void GetWorkItems(SPWorkItemCollection workItems, out uint pdwColCount, out uint pdwRowCount, out object pvarWorkItems)
	{
		FundamentalSite.GetWorkItems(workItems, out pdwColCount, out pdwRowCount, out pvarWorkItems);
	}

	public Guid AddWorkItem(Guid workItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, byte[] rgbBinaryPayload, string strTextPayload, Guid gProcessingId, bool useExponentialRetryBackOff)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: AddWorkItem: workItemId='{0}', schdDateTime='{1}', gWorkItemType='{2}', gWorkItemSubType='{3}', strTextPayload='{4}', gProcessingId='{5}', useExponentialRetryBackOff='{6}'", workItemId.ToString(), schdDateTime.ToString(), gWorkItemType.ToString(), gWorkItemSubType.ToString(), strTextPayload, gProcessingId.ToString(), useExponentialRetryBackOff.ToString());
		ULS.SendTraceTag(4745421u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output, "Tenant", SiteSubscriptionId);
		return FundamentalSite.AddWorkItem(workItemId, schdDateTime, gWorkItemType, gWorkItemSubType, m_fundamentalSite.RootWeb.ID, m_fundamentalSite.ID, -1, fSetWebId: false, CompanyId, Guid.Empty, -1, rgbBinaryPayload, strTextPayload, gProcessingId, useExponentialRetryBackOff);
	}

	public static Dictionary<Guid, Dictionary<string, string>> CrawlTenantMetadataInDatabase(SPContentDatabase contentDB, string[] propertiesToCrawl)
	{
		if (contentDB == null)
		{
			throw new ArgumentNullException("contentDB");
		}
		if (propertiesToCrawl == null || propertiesToCrawl.Length <= 0)
		{
			throw new ArgumentNullException("propertiesToCrawl");
		}
		Dictionary<Guid, Dictionary<string, string>> dictionary = new Dictionary<Guid, Dictionary<string, string>>();
		string propertyNameFromTypeId = GetPropertyNameFromTypeId(SPSiteSubscriptionSettingsObjectType.AdminProperties);
		string propertyNameFromTypeId2 = GetPropertyNameFromTypeId(SPSiteSubscriptionSettingsObjectType.Properties);
		int num = 0;
		SPSiteQuery sPSiteQuery = new SPSiteQuery(contentDB);
		sPSiteQuery.TemplateId = 10043;
		ULS.SendTraceTag(4813789u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CrawlTenantMetadataInDatabase: Executing Crawl Query with PathFilter '{0}' on ContentDB '{1}'.", sPSiteQuery.PathFilter, contentDB.Name);
		SPSiteInfoCollection sPSiteInfoCollection = sPSiteQuery.Execute();
		if (sPSiteInfoCollection == null)
		{
			return dictionary;
		}
		foreach (SPSiteInfo item in sPSiteInfoCollection)
		{
			num++;
			if (item == null)
			{
				continue;
			}
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			Guid siteSubscriptionId = item.SiteSubscriptionId;
			Guid siteId = item.SiteId;
			try
			{
				using (SPSite sPSite = LoadSPSiteById(item.SiteId))
				{
					if (!sPSite.HostName.StartsWith("fundamental_donotdelete", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					string empty = string.Empty;
					Dictionary<string, object> dictionary3 = null;
					Dictionary<string, object> dictionary4 = null;
					foreach (string text in propertiesToCrawl)
					{
						empty = string.Empty;
						try
						{
							if (sPSite.RootWeb.AllProperties.ContainsKey(text))
							{
								empty = sPSite.RootWeb.GetProperty(text).ToString();
								dictionary2.Add(text, empty);
								continue;
							}
							bool flag = false;
							if (sPSite.RootWeb.AllProperties.ContainsKey(propertyNameFromTypeId))
							{
								empty = (string)sPSite.RootWeb.GetProperty(propertyNameFromTypeId);
								if (dictionary3 == null)
								{
									dictionary3 = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(empty);
								}
								if (dictionary3.ContainsKey(text))
								{
									empty = dictionary3[text].ToString();
									dictionary2.Add(text, empty);
									flag = true;
								}
							}
							if (!flag && sPSite.RootWeb.AllProperties.ContainsKey(propertyNameFromTypeId2))
							{
								empty = (string)sPSite.RootWeb.GetProperty(propertyNameFromTypeId2);
								if (dictionary4 == null)
								{
									dictionary4 = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(empty);
								}
								if (dictionary4.ContainsKey(text))
								{
									empty = dictionary4[text].ToString();
									dictionary2.Add(text, empty);
									flag = true;
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(4813790u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CrawlTenantMetadataInDatabase: unknown exception while getting property '{0}': not returing current value '{1}' during the crawl... Exception: '{2}'", text, empty, ex.ToString());
						}
					}
					goto IL_0284;
				}
				IL_0284:
				dictionary.Add(siteSubscriptionId, dictionary2);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4813791u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CrawlTenantMetadataInDatabase: unknown exception while processing site with SiteId '{0}' and SiteSubscriptionId '{1}' during the crawl; not returning any properties... Exception: '{2}'", siteId.ToString(), siteSubscriptionId.ToString(), ex2.ToString());
			}
		}
		ULS.SendTraceTag(4813792u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CrawlTenantMetadataInDatabase: Processed '{0}' results and returing '{1}' property-sets for ContentDB '{2}'.", num, dictionary.Keys.Count, contentDB.Name);
		return dictionary;
	}
}
