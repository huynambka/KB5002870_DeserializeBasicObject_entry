using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001674 RID: 5748
	internal class SPSiteLookupFileSystemCache : SPFileSystemSubCache<string, SPSiteLookupInfo>
	{
		// Token: 0x1700475D RID: 18269
		// (get) Token: 0x0600E97B RID: 59771 RVA: 0x005B46A8 File Offset: 0x005B28A8
		protected override string CacheDirectoryName
		{
			get
			{
				return "SiteLookupCache";
			}
		}

		// Token: 0x0600E97C RID: 59772 RVA: 0x005B46B0 File Offset: 0x005B28B0
		protected override SPSiteLookupInfo FetchValueFromFileSystemSubCache(string pathAndWebAppId)
		{
			SPSiteLookupInfo spsiteLookupInfo = null;
			FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(pathAndWebAppId);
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

		// Token: 0x0600E97D RID: 59773 RVA: 0x005B47C0 File Offset: 0x005B29C0
		protected override void PutValueToFileSystemSubCache(string pathAndWebAppId, SPSiteLookupInfo sInfo)
		{
			string fullName = this.GetCacheFileInfoFromSubCacheKey(pathAndWebAppId).FullName;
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
				ULS.SendTraceTag(6107595U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The entry cannot be added to the file system site lookup cache.  The item will be placed in the cache on the next fetch. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600E97E RID: 59774 RVA: 0x005B4894 File Offset: 0x005B2A94
		protected override bool RemoveFromFileSystemSubCache(string pathAndWebAppId)
		{
			FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(pathAndWebAppId);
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

		// Token: 0x0600E97F RID: 59775 RVA: 0x005B48D0 File Offset: 0x005B2AD0
		internal override FileInfo GetCacheFileInfoFromSubCacheKey(string pathAndWebAppId)
		{
			string cacheDirectory = base.CacheDirectory;
			new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
			string text = SPSiteFileSystemCacheHelper.GetValidFilenameFromSitePath(pathAndWebAppId);
			if (base.NumberOfSubFolders > 0U)
			{
				byte[] bytes = Encoding.ASCII.GetBytes(pathAndWebAppId);
				ulong hashCode = SPSiteFileSystemCacheHelper.GetHashCode(bytes);
				text = SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(hashCode % (ulong)base.NumberOfSubFolders) + "\\" + text;
			}
			return new FileInfo(Path.Combine(cacheDirectory, text + ".xml"));
		}
	}
}
