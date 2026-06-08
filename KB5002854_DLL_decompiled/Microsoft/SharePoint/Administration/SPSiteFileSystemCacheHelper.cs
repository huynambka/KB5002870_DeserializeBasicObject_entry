using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteFileSystemCacheHelper
{
	internal static uint NumberSubFolders = 1000u;

	private static char[] CombinedSitePathKeyDelimiter = new char[1] { '&' };

	internal static DataContractSerializer SiteLookupInfoSerializer = new DataContractSerializer(typeof(SPSiteLookupInfo));

	internal static DataContractSerializer SiteMultiUrlLookupInfoSerializer = new DataContractSerializer(typeof(SPSiteMultiUrlLookupInfo));

	internal static string GetSubFolderNameByIndex(ulong index)
	{
		return index.ToString("D8");
	}

	internal static string GetCombinedSitePathKey(Guid applicationId, string sitePath)
	{
		return $"{sitePath}{new string(CombinedSitePathKeyDelimiter)}{applicationId}";
	}

	internal static void ParseCombinedSitePathKey(string pathAndWebAppId, out string sitePath, out Guid applicationId)
	{
		applicationId = Guid.Empty;
		sitePath = null;
		string[] array = pathAndWebAppId.Trim().Split(CombinedSitePathKeyDelimiter);
		if (array.Length == 2 && Guid.TryParse(array[1].Trim(), out applicationId))
		{
			sitePath = array[0].Trim();
		}
	}

	internal static string GetValidFilenameFromSitePath(string path)
	{
		return path.Replace(':', '$').Replace('/', '#');
	}

	internal static string GetSitePathFromValidFilename(string filename)
	{
		return filename.Replace('$', ':').Replace('#', '/');
	}

	internal static bool ParseSubCacheTypeAndKeyFromCacheFilename(string absFilePath, out Type type, out object[] lookupKey)
	{
		type = typeof(object);
		lookupKey = null;
		bool result = false;
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(absFilePath);
		if (absFilePath.StartsWith(SPSiteCache.SiteLookupFSCache.CacheDirectory))
		{
			type = SPSiteCache.SiteLookupFSCache.GetType();
			string sitePathFromValidFilename = GetSitePathFromValidFilename(fileNameWithoutExtension);
			string sitePath = null;
			Guid applicationId = Guid.Empty;
			ParseCombinedSitePathKey(sitePathFromValidFilename, out sitePath, out applicationId);
			if (sitePath != null && applicationId != Guid.Empty)
			{
				lookupKey = new object[2];
				lookupKey[0] = sitePath;
				lookupKey[1] = applicationId;
				result = true;
			}
		}
		else if (absFilePath.StartsWith(SPSiteCache.SiteIdLookupFSCache.CacheDirectory))
		{
			type = SPSiteCache.SiteIdLookupFSCache.GetType();
			string sitePathFromValidFilename2 = GetSitePathFromValidFilename(fileNameWithoutExtension);
			Guid result2 = Guid.Empty;
			if (Guid.TryParse(sitePathFromValidFilename2, out result2))
			{
				lookupKey = new object[1];
				lookupKey[0] = result2;
				result = true;
			}
		}
		else if (absFilePath.StartsWith(SPSiteCache.SiteMultiUrlLookupFSCache.CacheDirectory))
		{
			type = SPSiteCache.SiteMultiUrlLookupFSCache.GetType();
			string sitePathFromValidFilename3 = GetSitePathFromValidFilename(fileNameWithoutExtension);
			lookupKey = new object[1];
			lookupKey[0] = sitePathFromValidFilename3;
			result = true;
		}
		else
		{
			ULS.ShipAssertTag(6304795u, ULSCat.msoulscat_WSS_Topology, false, "Unsupported cache file for file system site cache: {0}.", absFilePath);
		}
		return result;
	}

	internal static ulong GetHashCode(byte[] data)
	{
		return GetHashCode(data, 18397679294719823053uL);
	}

	private unsafe static ulong GetHashCode(byte[] key, ulong seed)
	{
		int num = key.Length;
		ulong num2 = seed ^ (ulong)(num * -4132994306676758123L);
		fixed (byte* ptr = &key[0])
		{
			ulong* ptr2 = (ulong*)ptr;
			ulong* ptr3 = (ulong*)ptr + num / 8;
			while (ptr2 != ptr3)
			{
				ulong num3 = *(ptr2++);
				num3 *= 14313749767032793493uL;
				num3 ^= num3 >> 47;
				num3 *= 14313749767032793493uL;
				num2 ^= num3;
				num2 *= 14313749767032793493uL;
			}
			ushort* ptr4 = (ushort*)ptr2;
			switch (num & 7)
			{
			case 7:
				num2 ^= (ulong)ptr4[6] << 48;
				break;
			case 6:
				num2 ^= (ulong)ptr4[5] << 40;
				break;
			case 5:
				num2 ^= (ulong)ptr4[4] << 32;
				break;
			case 4:
				num2 ^= (ulong)ptr4[3] << 24;
				break;
			case 3:
				num2 ^= (ulong)ptr4[2] << 16;
				break;
			case 2:
				num2 ^= (ulong)ptr4[1] << 8;
				break;
			case 1:
				num2 ^= *ptr4;
				break;
			}
			num2 *= 14313749767032793493uL;
		}
		num2 ^= num2 >> 47;
		num2 *= 14313749767032793493uL;
		return num2 ^ (num2 >> 47);
	}

	internal static bool TryDeleteFile(FileInfo fi, int maxRetryCount)
	{
		bool flag = false;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				if (fi.Exists)
				{
					DeleteFileWithRetry(fi, maxRetryCount);
					ULS.SendTraceTag(8779212u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleted file {0} from file system cache in elevated context.", fi.ToString());
					return true;
				}
				ULS.SendTraceTag(17429794u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "File {0} does not exist in elevated context and will retry in non-elevated context.", fi.ToString());
				flag = true;
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(17429795u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "UnauthorizedAccessException caught while deleting file {0} within an elevated context. Exception will be ignored and operation will be retired in non-elevated context. {1}", fi.ToString(), ex.ToString());
			flag = true;
		}
		catch (Win32Exception ex2)
		{
			if (5 != ex2.NativeErrorCode)
			{
				ULS.SendTraceTag(17429825u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Win32Exception caught while deleting file {0} within an elevated context. Exception will be ignored and operation will continue. {1}", fi.ToString(), ex2.ToString());
				return false;
			}
			ULS.SendTraceTag(17429824u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Win32Exception Access is denied caught while deleting file {0} within an elevated context. Exception will be ignored and operation will be retired in non-elevated context. {1}", fi.ToString(), ex2.ToString());
			flag = true;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(8779213u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting file {0} failed within an elevated context. Exception will be ignored and operation will continue. {1}", fi.ToString(), ex3.ToString());
			return false;
		}
		if (flag)
		{
			try
			{
				if (fi.Exists)
				{
					ULS.SendTraceTag(17429826u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to remove file {0} from the file system cache in non-elevated context.", fi.ToString());
					DeleteFileWithRetry(fi, maxRetryCount);
					return true;
				}
				ULS.SendTraceTag(17429827u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "File {0} does not exist in non-elevated context.", fi.ToString());
				return true;
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(17429828u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Deleting file {0} failed within a non-elevated context. Exception will be ignored and operation will continue. {1}", fi.ToString(), ex4.ToString());
				return false;
			}
		}
		return false;
	}

	internal static void DeleteFileWithRetry(FileInfo fi, int maxRetryCount)
	{
		int num = 0;
		do
		{
			try
			{
				fi.Delete();
				break;
			}
			catch (IOException)
			{
				if (num == maxRetryCount)
				{
					throw;
				}
				num++;
				Thread.Sleep(5 * num);
			}
		}
		while (num <= maxRetryCount);
	}
}
