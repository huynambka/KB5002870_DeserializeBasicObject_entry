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
	// Token: 0x02001676 RID: 5750
	internal class SPSiteMultiUrlLookupFileSystemCache : SPFileSystemSubCache<string, SPSiteMultiUrlLookupInfo>
	{
		// Token: 0x1700475F RID: 18271
		// (get) Token: 0x0600E987 RID: 59783 RVA: 0x005B4BF1 File Offset: 0x005B2DF1
		protected override string CacheDirectoryName
		{
			get
			{
				return "SiteMultiUrlLookupCache";
			}
		}

		// Token: 0x0600E988 RID: 59784 RVA: 0x005B4BF8 File Offset: 0x005B2DF8
		protected override SPSiteMultiUrlLookupInfo FetchValueFromFileSystemSubCache(string path)
		{
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = null;
			FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(path);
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
							spsiteMultiUrlLookupInfo = SPSiteFileSystemCacheHelper.SiteMultiUrlLookupInfoSerializer.ReadObject(xmlReader) as SPSiteMultiUrlLookupInfo;
						}
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
				spsiteMultiUrlLookupInfo = null;
			}
			catch (XmlException)
			{
				spsiteMultiUrlLookupInfo = null;
			}
			catch (FileNotFoundException)
			{
				spsiteMultiUrlLookupInfo = null;
			}
			catch (SerializationException)
			{
				spsiteMultiUrlLookupInfo = null;
			}
			catch (DirectoryNotFoundException)
			{
				spsiteMultiUrlLookupInfo = null;
			}
			catch (Exception)
			{
				spsiteMultiUrlLookupInfo = null;
				throw;
			}
			return spsiteMultiUrlLookupInfo;
		}

		// Token: 0x0600E989 RID: 59785 RVA: 0x005B4D08 File Offset: 0x005B2F08
		protected override void PutValueToFileSystemSubCache(string path, SPSiteMultiUrlLookupInfo sInfo)
		{
			string fullName = this.GetCacheFileInfoFromSubCacheKey(path).FullName;
			FileInfo fileInfo = new FileInfo(fullName + ".tmp");
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					using (FileStream fileStream = SPServer.OpenFile(fileInfo, true))
					{
						SPSiteFileSystemCacheHelper.SiteMultiUrlLookupInfoSerializer.WriteObject(fileStream, sInfo);
					}
					SPServer.CopyFile(fileInfo, fullName, true);
					SPServer.DeleteFileOrDirectory(new FileInfo(fullName + ".tmp"));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6107597U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The entry cannot be added to the file system siteId lookup cache.  The item will be placed in the cache on the next fetch. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600E98A RID: 59786 RVA: 0x005B4DDC File Offset: 0x005B2FDC
		protected override bool RemoveFromFileSystemSubCache(string path)
		{
			FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(path);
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

		// Token: 0x0600E98B RID: 59787 RVA: 0x005B4E18 File Offset: 0x005B3018
		internal override FileInfo GetCacheFileInfoFromSubCacheKey(string path)
		{
			string cacheDirectory = base.CacheDirectory;
			new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
			string text = SPSiteFileSystemCacheHelper.GetValidFilenameFromSitePath(path);
			if (base.NumberOfSubFolders > 0U)
			{
				byte[] bytes = Encoding.ASCII.GetBytes(path);
				ulong hashCode = SPSiteFileSystemCacheHelper.GetHashCode(bytes);
				text = SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(hashCode % (ulong)base.NumberOfSubFolders) + "\\" + text;
			}
			return new FileInfo(Path.Combine(cacheDirectory, text + ".xml"));
		}
	}
}
