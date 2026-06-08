using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001677 RID: 5751
	internal class SPSiteFileSystemCacheHelper
	{
		// Token: 0x0600E98D RID: 59789 RVA: 0x005B4E93 File Offset: 0x005B3093
		internal static string GetSubFolderNameByIndex(ulong index)
		{
			return index.ToString("D8");
		}

		// Token: 0x0600E98E RID: 59790 RVA: 0x005B4EA1 File Offset: 0x005B30A1
		internal static string GetCombinedSitePathKey(Guid applicationId, string sitePath)
		{
			return string.Format("{0}{1}{2}", sitePath, new string(SPSiteFileSystemCacheHelper.CombinedSitePathKeyDelimiter), applicationId);
		}

		// Token: 0x0600E98F RID: 59791 RVA: 0x005B4EC0 File Offset: 0x005B30C0
		internal static void ParseCombinedSitePathKey(string pathAndWebAppId, out string sitePath, out Guid applicationId)
		{
			applicationId = Guid.Empty;
			sitePath = null;
			string[] array = pathAndWebAppId.Trim().Split(SPSiteFileSystemCacheHelper.CombinedSitePathKeyDelimiter);
			if (array.Length != 2)
			{
				return;
			}
			if (Guid.TryParse(array[1].Trim(), out applicationId))
			{
				sitePath = array[0].Trim();
			}
		}

		// Token: 0x0600E990 RID: 59792 RVA: 0x005B4F0D File Offset: 0x005B310D
		internal static string GetValidFilenameFromSitePath(string path)
		{
			return path.Replace(':', '$').Replace('/', '#');
		}

		// Token: 0x0600E991 RID: 59793 RVA: 0x005B4F22 File Offset: 0x005B3122
		internal static string GetSitePathFromValidFilename(string filename)
		{
			return filename.Replace('$', ':').Replace('#', '/');
		}

		// Token: 0x0600E992 RID: 59794 RVA: 0x005B4F38 File Offset: 0x005B3138
		internal static bool ParseSubCacheTypeAndKeyFromCacheFilename(string absFilePath, out Type type, out object[] lookupKey)
		{
			type = typeof(object);
			lookupKey = null;
			bool flag = false;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(absFilePath);
			if (absFilePath.StartsWith(SPSiteCache.SiteLookupFSCache.CacheDirectory))
			{
				type = SPSiteCache.SiteLookupFSCache.GetType();
				string sitePathFromValidFilename = SPSiteFileSystemCacheHelper.GetSitePathFromValidFilename(fileNameWithoutExtension);
				string text = null;
				Guid empty = Guid.Empty;
				SPSiteFileSystemCacheHelper.ParseCombinedSitePathKey(sitePathFromValidFilename, out text, out empty);
				if (text != null && empty != Guid.Empty)
				{
					lookupKey = new object[2];
					lookupKey[0] = text;
					lookupKey[1] = empty;
					flag = true;
				}
			}
			else if (absFilePath.StartsWith(SPSiteCache.SiteIdLookupFSCache.CacheDirectory))
			{
				type = SPSiteCache.SiteIdLookupFSCache.GetType();
				string sitePathFromValidFilename2 = SPSiteFileSystemCacheHelper.GetSitePathFromValidFilename(fileNameWithoutExtension);
				Guid empty2 = Guid.Empty;
				if (Guid.TryParse(sitePathFromValidFilename2, out empty2))
				{
					lookupKey = new object[1];
					lookupKey[0] = empty2;
					flag = true;
				}
			}
			else if (absFilePath.StartsWith(SPSiteCache.SiteMultiUrlLookupFSCache.CacheDirectory))
			{
				type = SPSiteCache.SiteMultiUrlLookupFSCache.GetType();
				string sitePathFromValidFilename3 = SPSiteFileSystemCacheHelper.GetSitePathFromValidFilename(fileNameWithoutExtension);
				lookupKey = new object[1];
				lookupKey[0] = sitePathFromValidFilename3;
				flag = true;
			}
			else
			{
				ULS.ShipAssertTag(6304795U, ULSCat.msoulscat_WSS_Topology, false, "Unsupported cache file for file system site cache: {0}.", new object[] { absFilePath });
			}
			return flag;
		}

		// Token: 0x0600E993 RID: 59795 RVA: 0x005B5077 File Offset: 0x005B3277
		internal static ulong GetHashCode(byte[] data)
		{
			return SPSiteFileSystemCacheHelper.GetHashCode(data, 18397679294719823053UL);
		}

		// Token: 0x0600E994 RID: 59796 RVA: 0x005B5088 File Offset: 0x005B3288
		private unsafe static ulong GetHashCode(byte[] key, ulong seed)
		{
			int num = key.Length;
			ulong num2 = seed ^ (ulong)((long)num * -4132994306676758123L);
			fixed (byte* ptr = &key[0])
			{
				ulong* ptr2 = (ulong*)ptr;
				ulong* ptr3 = (ulong*)ptr + num / 8;
				while (ptr2 != ptr3)
				{
					ulong num3 = *(ptr2++);
					num3 *= 14313749767032793493UL;
					num3 ^= num3 >> 47;
					num3 *= 14313749767032793493UL;
					num2 ^= num3;
					num2 *= 14313749767032793493UL;
				}
				ushort* ptr4 = (ushort*)ptr2;
				switch (num & 7)
				{
				case 1:
					num2 ^= (ulong)(*ptr4);
					break;
				case 2:
					num2 ^= (ulong)ptr4[1] << 8;
					break;
				case 3:
					num2 ^= (ulong)ptr4[2] << 16;
					break;
				case 4:
					num2 ^= (ulong)ptr4[3] << 24;
					break;
				case 5:
					num2 ^= (ulong)ptr4[4] << 32;
					break;
				case 6:
					num2 ^= (ulong)ptr4[5] << 40;
					break;
				case 7:
					num2 ^= (ulong)ptr4[6] << 48;
					break;
				}
				num2 *= 14313749767032793493UL;
			}
			num2 ^= num2 >> 47;
			num2 *= 14313749767032793493UL;
			return num2 ^ (num2 >> 47);
		}

		// Token: 0x0600E995 RID: 59797 RVA: 0x005B51C0 File Offset: 0x005B33C0
		internal static bool TryDeleteFile(FileInfo fi, int maxRetryCount)
		{
			bool flag = false;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					if (fi.Exists)
					{
						SPSiteFileSystemCacheHelper.DeleteFileWithRetry(fi, maxRetryCount);
						ULS.SendTraceTag(8779212U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleted file {0} from file system cache in elevated context.", new object[] { fi.ToString() });
						return true;
					}
					ULS.SendTraceTag(17429794U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "File {0} does not exist in elevated context and will retry in non-elevated context.", new object[] { fi.ToString() });
					flag = true;
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(17429795U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "UnauthorizedAccessException caught while deleting file {0} within an elevated context. Exception will be ignored and operation will be retired in non-elevated context. {1}", new object[]
				{
					fi.ToString(),
					ex.ToString()
				});
				flag = true;
			}
			catch (Win32Exception ex2)
			{
				if (5 != ex2.NativeErrorCode)
				{
					ULS.SendTraceTag(17429825U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Win32Exception caught while deleting file {0} within an elevated context. Exception will be ignored and operation will continue. {1}", new object[]
					{
						fi.ToString(),
						ex2.ToString()
					});
					return false;
				}
				ULS.SendTraceTag(17429824U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Win32Exception Access is denied caught while deleting file {0} within an elevated context. Exception will be ignored and operation will be retired in non-elevated context. {1}", new object[]
				{
					fi.ToString(),
					ex2.ToString()
				});
				flag = true;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(8779213U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting file {0} failed within an elevated context. Exception will be ignored and operation will continue. {1}", new object[]
				{
					fi.ToString(),
					ex3.ToString()
				});
				return false;
			}
			if (flag)
			{
				try
				{
					if (fi.Exists)
					{
						ULS.SendTraceTag(17429826U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to remove file {0} from the file system cache in non-elevated context.", new object[] { fi.ToString() });
						SPSiteFileSystemCacheHelper.DeleteFileWithRetry(fi, maxRetryCount);
						return true;
					}
					ULS.SendTraceTag(17429827U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "File {0} does not exist in non-elevated context.", new object[] { fi.ToString() });
					return true;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(17429828U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Deleting file {0} failed within a non-elevated context. Exception will be ignored and operation will continue. {1}", new object[]
					{
						fi.ToString(),
						ex4.ToString()
					});
					return false;
				}
			}
			return false;
		}

		// Token: 0x0600E996 RID: 59798 RVA: 0x005B5444 File Offset: 0x005B3644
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

		// Token: 0x040092B5 RID: 37557
		internal static uint NumberSubFolders = 1000U;

		// Token: 0x040092B6 RID: 37558
		private static char[] CombinedSitePathKeyDelimiter = new char[] { '&' };

		// Token: 0x040092B7 RID: 37559
		internal static DataContractSerializer SiteLookupInfoSerializer = new DataContractSerializer(typeof(SPSiteLookupInfo));

		// Token: 0x040092B8 RID: 37560
		internal static DataContractSerializer SiteMultiUrlLookupInfoSerializer = new DataContractSerializer(typeof(SPSiteMultiUrlLookupInfo));
	}
}
