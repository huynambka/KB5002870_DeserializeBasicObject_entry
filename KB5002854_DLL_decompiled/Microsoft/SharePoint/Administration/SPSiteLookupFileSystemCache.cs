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

internal class SPSiteLookupFileSystemCache : SPFileSystemSubCache<string, SPSiteLookupInfo>
{
	protected override string CacheDirectoryName => "SiteLookupCache";

	protected override SPSiteLookupInfo FetchValueFromFileSystemSubCache(string pathAndWebAppId)
	{
		SPSiteLookupInfo result = null;
		FileInfo cacheFileInfoFromSubCacheKey = GetCacheFileInfoFromSubCacheKey(pathAndWebAppId);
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
				result = SPSiteFileSystemCacheHelper.SiteLookupInfoSerializer.ReadObject(reader) as SPSiteLookupInfo;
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

	protected override void PutValueToFileSystemSubCache(string pathAndWebAppId, SPSiteLookupInfo sInfo)
	{
		string fullName = GetCacheFileInfoFromSubCacheKey(pathAndWebAppId).FullName;
		FileInfo fi = new FileInfo(fullName + ".tmp");
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				using (FileStream stream = SPServer.OpenFile(fi, forWriting: true))
				{
					SPSiteFileSystemCacheHelper.SiteLookupInfoSerializer.WriteObject(stream, sInfo);
				}
				SPServer.CopyFile(fi, fullName, overwrite: true);
				SPServer.DeleteFileOrDirectory(new FileInfo(fullName + ".tmp"));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6107595u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The entry cannot be added to the file system site lookup cache.  The item will be placed in the cache on the next fetch. {0}", ex.ToString());
		}
	}

	protected override bool RemoveFromFileSystemSubCache(string pathAndWebAppId)
	{
		FileInfo cacheFileInfoFromSubCacheKey = GetCacheFileInfoFromSubCacheKey(pathAndWebAppId);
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

	internal override FileInfo GetCacheFileInfoFromSubCacheKey(string pathAndWebAppId)
	{
		string cacheDirectory = base.CacheDirectory;
		new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
		string text = SPSiteFileSystemCacheHelper.GetValidFilenameFromSitePath(pathAndWebAppId);
		if (base.NumberOfSubFolders != 0)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(pathAndWebAppId);
			ulong hashCode = SPSiteFileSystemCacheHelper.GetHashCode(bytes);
			text = SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(hashCode % base.NumberOfSubFolders) + "\\" + text;
		}
		return new FileInfo(Path.Combine(cacheDirectory, text + ".xml"));
	}
}
