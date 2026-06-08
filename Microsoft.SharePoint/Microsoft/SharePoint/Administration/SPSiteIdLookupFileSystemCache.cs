using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001675 RID: 5749
	internal class SPSiteIdLookupFileSystemCache : SPFileSystemSubCache<Guid, SPSiteLookupInfo>
	{
		// Token: 0x1700475E RID: 18270
		// (get) Token: 0x0600E981 RID: 59777 RVA: 0x005B494B File Offset: 0x005B2B4B
		protected override string CacheDirectoryName
		{
			get
			{
				return "SiteIdLookupCache";
			}
		}

		// Token: 0x0600E982 RID: 59778 RVA: 0x005B4954 File Offset: 0x005B2B54
		protected override SPSiteLookupInfo FetchValueFromFileSystemSubCache(Guid siteId)
		{
			SPSiteLookupInfo spsiteLookupInfo = null;
			FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(siteId);
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					if (!cacheFileInfoFromSubCacheKey.Exists)
					{
						return null;
					}
					using (FileStream fileStream = SPServer.OpenFile(cacheFileInfoFromSubCacheKey, false))
					{
						if (fileStream == null)
						{
							return null;
						}
						using (XmlReader xmlReader = XmlReader.Create(fileStream))
						{
							spsiteLookupInfo = SPSiteFileSystemCacheHelper.SiteLookupInfoSerializer.ReadObject(xmlReader) as SPSiteLookupInfo;
						}
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
				spsiteLookupInfo = null;
			}
			catch (XmlException)
			{
				spsiteLookupInfo = null;
			}
			catch (FileNotFoundException)
			{
				spsiteLookupInfo = null;
			}
			catch (SerializationException)
			{
				spsiteLookupInfo = null;
			}
			catch (DirectoryNotFoundException)
			{
				spsiteLookupInfo = null;
			}
			catch (Exception)
			{
				spsiteLookupInfo = null;
				throw;
			}
			return spsiteLookupInfo;
		}

		// Token: 0x0600E983 RID: 59779 RVA: 0x005B4A64 File Offset: 0x005B2C64
		protected override void PutValueToFileSystemSubCache(Guid siteId, SPSiteLookupInfo sInfo)
		{
			string fullName = this.GetCacheFileInfoFromSubCacheKey(siteId).FullName;
			FileInfo fileInfo = new FileInfo(fullName + ".tmp");
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					using (FileStream fileStream = SPServer.OpenFile(fileInfo, true))
					{
						SPSiteFileSystemCacheHelper.SiteLookupInfoSerializer.WriteObject(fileStream, sInfo);
					}
					SPServer.CopyFile(fileInfo, fullName, true);
					SPServer.DeleteFileOrDirectory(new FileInfo(fullName + ".tmp"));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6107596U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The entry cannot be added to the file system site lookup cache.  The item will be placed in the cache on the next fetch. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600E984 RID: 59780 RVA: 0x005B4B38 File Offset: 0x005B2D38
		protected override bool RemoveFromFileSystemSubCache(Guid siteId)
		{
			FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(siteId);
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

		// Token: 0x0600E985 RID: 59781 RVA: 0x005B4B74 File Offset: 0x005B2D74
		internal override FileInfo GetCacheFileInfoFromSubCacheKey(Guid siteId)
		{
			string cacheDirectory = base.CacheDirectory;
			new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
			string text = siteId.ToString();
			if (base.NumberOfSubFolders > 0U)
			{
				byte[] array = siteId.ToByteArray();
				text = SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(BitConverter.ToUInt64(array, 0) % (ulong)base.NumberOfSubFolders) + "\\" + text;
			}
			return new FileInfo(Path.Combine(cacheDirectory, text + ".xml"));
		}
	}
}
