using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPKillSwitchFileSystemCache
{
	private const int RetryCount = 3;

	private const string KillSwitchSeparator = ",";

	private static readonly string s_FileCachePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft\\SharePoint\\KillSwitch\\cache.ini");

	public static bool Initialized => File.Exists(s_FileCachePath);

	public static string CacheDirectory => Path.GetDirectoryName(s_FileCachePath);

	public static string CacheFileName => Path.GetFileName(s_FileCachePath);

	public static void Refresh(string filePath, HashSet<Guid> newKillSwitches)
	{
		string fileContent = GuidsToString(newKillSwitches);
		WriteFile(filePath, fileContent);
	}

	public static void Refresh(HashSet<Guid> newKillSwitches)
	{
		string fileContent = GuidsToString(newKillSwitches);
		WriteFile(fileContent);
	}

	private static void WriteFile(string fileContent)
	{
		WriteFile(s_FileCachePath, fileContent);
	}

	private static void WriteFile(string filePath, string fileContent)
	{
		for (int i = 1; i <= 3; i++)
		{
			try
			{
				EnsureCacheDirectory();
				using (SecurityContext.RevertToSelf())
				{
					FileInfo fileInfo = new FileInfo(filePath);
					using FileStream fileStream = fileInfo.Open(FileMode.Create, FileAccess.Write, FileShare.None);
					if (fileStream != null)
					{
						using (StreamWriter streamWriter = new StreamWriter(fileStream))
						{
							streamWriter.Write(fileContent);
							streamWriter.Flush();
							break;
						}
					}
					break;
				}
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(9205276u, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.Medium, "RefreshKillSwitchFileCache: IOException in refreshing killswitch file cache. Attempt: [{0}], Exception: {1}", i, ex.ToString());
				if (i >= 3)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.High, "RefreshKillSwitchFileCache: IOException in refreshing killswitch file cache. Attempt: [{0}], Exception: {1}", i, ex.ToString());
					throw;
				}
			}
			Thread.Sleep(1000);
		}
	}

	private static string ReadFile()
	{
		return ReadFile(s_FileCachePath);
	}

	private static string ReadFile(string filePath)
	{
		string result = string.Empty;
		for (int i = 1; i <= 3; Thread.Sleep(1000), i++)
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					FileInfo fileInfo = new FileInfo(filePath);
					if (fileInfo == null || !fileInfo.Exists)
					{
						result = null;
						break;
					}
					using FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
					if (fileStream != null)
					{
						using StreamReader streamReader = new StreamReader(fileStream);
						result = streamReader.ReadToEnd();
					}
				}
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(9205277u, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.Medium, "RefreshKillSwitchFileCache: IOException in reading killswitch file cache.  Attempt: [{0}], Exception: {1}", i, ex.ToString());
				if (i >= 3)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.High, "RefreshKillSwitchFileCache: Failed to read killswitch file cache after [{0}] attempts. Last exception: {1}", i, ex.ToString());
					throw;
				}
				continue;
			}
			break;
		}
		return result;
	}

	public static HashSet<Guid> GetKillSwitches()
	{
		return GetKillSwitches(s_FileCachePath);
	}

	public static HashSet<Guid> GetKillSwitches(string cacheFilePath)
	{
		string str = ReadFile(cacheFilePath);
		return StringToGuids(str);
	}

	internal static void EnsureCacheDirectory()
	{
		EnsureCacheDirectory(ensureAcl: false);
	}

	internal static void EnsureCacheDirectory(bool ensureAcl)
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				if (ensureAcl || !Directory.Exists(CacheDirectory))
				{
					SPServer.CreateDirectory(CacheDirectory, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9266624u, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.Unexpected, "EnsureCacheDirectory: Exception when creating killswitch cache directory: {0}", ex.ToString());
		}
	}

	internal static string GuidsToString(HashSet<Guid> guids)
	{
		string result = string.Empty;
		if (guids != null)
		{
			result = string.Join(",", guids);
		}
		return result;
	}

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
		char[] separator = ",".ToCharArray();
		string[] array = str.Split(separator);
		foreach (string text in array)
		{
			if (Guid.TryParse(text, out var result))
			{
				hashSet.Add(result);
				continue;
			}
			ULS.SendTraceTag(9205278u, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.High, "StringToKillSwitches: Failed to parse string [{0}] to a Guid.", text);
		}
		return hashSet;
	}
}
