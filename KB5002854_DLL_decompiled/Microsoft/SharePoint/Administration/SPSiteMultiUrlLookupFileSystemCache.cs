using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteMultiUrlLookupFileSystemCache : SPFileSystemSubCache<string, SPSiteMultiUrlLookupInfo>
{
	protected override string CacheDirectoryName => "SiteMultiUrlLookupCache";

	protected override SPSiteMultiUrlLookupInfo FetchValueFromFileSystemSubCache(string path)
	{
		SPSiteMultiUrlLookupInfo result = null;
		FileInfo cacheFileInfoFromSubCacheKey = GetCacheFileInfoFromSubCacheKey(path);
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
				using XmlReader reader = XmlReader.Create(fileStream);
				result = SPSiteFileSystemCacheHelper.SiteMultiUrlLookupInfoSerializer.ReadObject(reader) as SPSiteMultiUrlLookupInfo;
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

	protected override void PutValueToFileSystemSubCache(string path, SPSiteMultiUrlLookupInfo sInfo)
	{
		string fullName = GetCacheFileInfoFromSubCacheKey(path).FullName;
		FileInfo fi = new FileInfo(fullName + ".tmp");
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				using (FileStream stream = SPServer.OpenFile(fi, forWriting: true))
				{
					SPSiteFileSystemCacheHelper.SiteMultiUrlLookupInfoSerializer.WriteObject(stream, sInfo);
				}
				SPServer.CopyFile(fi, fullName, overwrite: true);
				SPServer.DeleteFileOrDirectory(new FileInfo(fullName + ".tmp"));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6107597u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The entry cannot be added to the file system siteId lookup cache.  The item will be placed in the cache on the next fetch. {0}", ex.ToString());
		}
	}

	protected override bool RemoveFromFileSystemSubCache(string path)
	{
		FileInfo cacheFileInfoFromSubCacheKey = GetCacheFileInfoFromSubCacheKey(path);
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

	internal override FileInfo GetCacheFileInfoFromSubCacheKey(string path)
	{
		string cacheDirectory = base.CacheDirectory;
		new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
		string text = SPSiteFileSystemCacheHelper.GetValidFilenameFromSitePath(path);
		if (base.NumberOfSubFolders != 0)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(path);
			ulong hashCode = SPSiteFileSystemCacheHelper.GetHashCode(bytes);
			text = SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(hashCode % base.NumberOfSubFolders) + "\\" + text;
		}
		return new FileInfo(Path.Combine(cacheDirectory, text + ".xml"));
	}
}
