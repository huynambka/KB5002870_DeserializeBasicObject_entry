using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001C80 RID: 7296
	internal static class SPKillSwitchFileSystemCache
	{
		// Token: 0x170057CB RID: 22475
		// (get) Token: 0x060120BE RID: 73918 RVA: 0x006F2712 File Offset: 0x006F0912
		public static bool Initialized
		{
			get
			{
				return File.Exists(SPKillSwitchFileSystemCache.s_FileCachePath);
			}
		}

		// Token: 0x170057CC RID: 22476
		// (get) Token: 0x060120BF RID: 73919 RVA: 0x006F271E File Offset: 0x006F091E
		public static string CacheDirectory
		{
			get
			{
				return Path.GetDirectoryName(SPKillSwitchFileSystemCache.s_FileCachePath);
			}
		}

		// Token: 0x170057CD RID: 22477
		// (get) Token: 0x060120C0 RID: 73920 RVA: 0x006F272A File Offset: 0x006F092A
		public static string CacheFileName
		{
			get
			{
				return Path.GetFileName(SPKillSwitchFileSystemCache.s_FileCachePath);
			}
		}

		// Token: 0x060120C1 RID: 73921 RVA: 0x006F2738 File Offset: 0x006F0938
		public static void Refresh(string filePath, HashSet<Guid> newKillSwitches)
		{
			string text = SPKillSwitchFileSystemCache.GuidsToString(newKillSwitches);
			SPKillSwitchFileSystemCache.WriteFile(filePath, text);
		}

		// Token: 0x060120C2 RID: 73922 RVA: 0x006F2754 File Offset: 0x006F0954
		public static void Refresh(HashSet<Guid> newKillSwitches)
		{
			string text = SPKillSwitchFileSystemCache.GuidsToString(newKillSwitches);
			SPKillSwitchFileSystemCache.WriteFile(text);
		}

		// Token: 0x060120C3 RID: 73923 RVA: 0x006F276E File Offset: 0x006F096E
		private static void WriteFile(string fileContent)
		{
			SPKillSwitchFileSystemCache.WriteFile(SPKillSwitchFileSystemCache.s_FileCachePath, fileContent);
		}

		// Token: 0x060120C4 RID: 73924 RVA: 0x006F277C File Offset: 0x006F097C
		private static void WriteFile(string filePath, string fileContent)
		{
			for (int i = 1; i <= 3; i++)
			{
				try
				{
					SPKillSwitchFileSystemCache.EnsureCacheDirectory();
					using (SecurityContext.RevertToSelf())
					{
						FileInfo fileInfo = new FileInfo(filePath);
						using (FileStream fileStream = fileInfo.Open(FileMode.Create, FileAccess.Write, FileShare.None))
						{
							if (fileStream != null)
							{
								using (StreamWriter streamWriter = new StreamWriter(fileStream))
								{
									streamWriter.Write(fileContent);
									streamWriter.Flush();
								}
							}
						}
					}
					break;
				}
				catch (IOException ex)
				{
					ULS.SendTraceTag(9205276U, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.Medium, "RefreshKillSwitchFileCache: IOException in refreshing killswitch file cache. Attempt: [{0}], Exception: {1}", new object[]
					{
						i,
						ex.ToString()
					});
					if (i >= 3)
					{
						ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.High, "RefreshKillSwitchFileCache: IOException in refreshing killswitch file cache. Attempt: [{0}], Exception: {1}", new object[]
						{
							i,
							ex.ToString()
						});
						throw;
					}
				}
				Thread.Sleep(1000);
			}
		}

		// Token: 0x060120C5 RID: 73925 RVA: 0x006F28AC File Offset: 0x006F0AAC
		private static string ReadFile()
		{
			return SPKillSwitchFileSystemCache.ReadFile(SPKillSwitchFileSystemCache.s_FileCachePath);
		}

		// Token: 0x060120C6 RID: 73926 RVA: 0x006F28B8 File Offset: 0x006F0AB8
		private static string ReadFile(string filePath)
		{
			string text = string.Empty;
			for (int i = 1; i <= 3; i++)
			{
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						FileInfo fileInfo = new FileInfo(filePath);
						if (fileInfo == null || !fileInfo.Exists)
						{
							text = null;
							break;
						}
						using (FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read))
						{
							if (fileStream != null)
							{
								using (StreamReader streamReader = new StreamReader(fileStream))
								{
									text = streamReader.ReadToEnd();
								}
							}
						}
						break;
					}
				}
				catch (IOException ex)
				{
					ULS.SendTraceTag(9205277U, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.Medium, "RefreshKillSwitchFileCache: IOException in reading killswitch file cache.  Attempt: [{0}], Exception: {1}", new object[]
					{
						i,
						ex.ToString()
					});
					if (i >= 3)
					{
						ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.High, "RefreshKillSwitchFileCache: Failed to read killswitch file cache after [{0}] attempts. Last exception: {1}", new object[]
						{
							i,
							ex.ToString()
						});
						throw;
					}
				}
				Thread.Sleep(1000);
			}
			return text;
		}

		// Token: 0x060120C7 RID: 73927 RVA: 0x006F29F8 File Offset: 0x006F0BF8
		public static HashSet<Guid> GetKillSwitches()
		{
			return SPKillSwitchFileSystemCache.GetKillSwitches(SPKillSwitchFileSystemCache.s_FileCachePath);
		}

		// Token: 0x060120C8 RID: 73928 RVA: 0x006F2A04 File Offset: 0x006F0C04
		public static HashSet<Guid> GetKillSwitches(string cacheFilePath)
		{
			string text = SPKillSwitchFileSystemCache.ReadFile(cacheFilePath);
			return SPKillSwitchFileSystemCache.StringToGuids(text);
		}

		// Token: 0x060120C9 RID: 73929 RVA: 0x006F2A1E File Offset: 0x006F0C1E
		internal static void EnsureCacheDirectory()
		{
			SPKillSwitchFileSystemCache.EnsureCacheDirectory(false);
		}

		// Token: 0x060120CA RID: 73930 RVA: 0x006F2A28 File Offset: 0x006F0C28
		internal static void EnsureCacheDirectory(bool ensureAcl)
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					if (ensureAcl || !Directory.Exists(SPKillSwitchFileSystemCache.CacheDirectory))
					{
						SPServer.CreateDirectory(SPKillSwitchFileSystemCache.CacheDirectory, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9266624U, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.Unexpected, "EnsureCacheDirectory: Exception when creating killswitch cache directory: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060120CB RID: 73931 RVA: 0x006F2AAC File Offset: 0x006F0CAC
		internal static string GuidsToString(HashSet<Guid> guids)
		{
			string text = string.Empty;
			if (guids != null)
			{
				text = string.Join<Guid>(",", guids);
			}
			return text;
		}

		// Token: 0x060120CC RID: 73932 RVA: 0x006F2AD0 File Offset: 0x006F0CD0
		internal static HashSet<Guid> StringToGuids(string str)
		{
			if (str == null)
			{
				return null;
			}
			HashSet<Guid> hashSet = new HashSet<Guid>();
			if (string.IsNullOrEmpty(str))
			{
				return hashSet;
			}
			char[] array = ",".ToCharArray();
			foreach (string text in str.Split(array))
			{
				Guid guid;
				if (Guid.TryParse(text, out guid))
				{
					hashSet.Add(guid);
				}
				else
				{
					ULS.SendTraceTag(9205278U, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.High, "StringToKillSwitches: Failed to parse string [{0}] to a Guid.", new object[] { text });
				}
			}
			return hashSet;
		}

		// Token: 0x0400BC75 RID: 48245
		private const int RetryCount = 3;

		// Token: 0x0400BC76 RID: 48246
		private const string KillSwitchSeparator = ",";

		// Token: 0x0400BC77 RID: 48247
		private static readonly string s_FileCachePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft\\SharePoint\\KillSwitch\\cache.ini");
	}
}
