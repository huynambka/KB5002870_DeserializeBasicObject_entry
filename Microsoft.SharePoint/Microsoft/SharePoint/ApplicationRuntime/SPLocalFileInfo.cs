using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FE3 RID: 4067
	internal class SPLocalFileInfo
	{
		// Token: 0x0600A53A RID: 42298 RVA: 0x00433AEC File Offset: 0x00431CEC
		private SPLocalFileInfo(string physicalPath, byte setupPathVersion)
		{
			this._physicalPath = physicalPath;
			this._setupPathVersion = setupPathVersion;
			FileInfo fileInfo = new FileInfo(physicalPath);
			this._exists = fileInfo.Exists;
			if (this._exists)
			{
				this._cacheKey = physicalPath.ToUpperInvariant();
				this._hash = fileInfo.LastWriteTimeUtc.Ticks.ToString(NumberFormatInfo.InvariantInfo);
				this._name = fileInfo.Name;
			}
		}

		// Token: 0x17003233 RID: 12851
		// (get) Token: 0x0600A53B RID: 42299 RVA: 0x00433B61 File Offset: 0x00431D61
		internal bool Exists
		{
			get
			{
				return this._exists;
			}
		}

		// Token: 0x17003234 RID: 12852
		// (get) Token: 0x0600A53C RID: 42300 RVA: 0x00433B69 File Offset: 0x00431D69
		internal byte SetupPathVersion
		{
			get
			{
				return this._setupPathVersion;
			}
		}

		// Token: 0x17003235 RID: 12853
		// (get) Token: 0x0600A53D RID: 42301 RVA: 0x00433B71 File Offset: 0x00431D71
		internal string CacheKey
		{
			get
			{
				if (!this.Exists)
				{
					throw new FileNotFoundException(SPResource.GetString("FileNotFound", new object[0]));
				}
				return this._cacheKey;
			}
		}

		// Token: 0x17003236 RID: 12854
		// (get) Token: 0x0600A53E RID: 42302 RVA: 0x00433B97 File Offset: 0x00431D97
		internal string Hash
		{
			get
			{
				if (!this.Exists)
				{
					throw new FileNotFoundException(SPResource.GetString("FileNotFound", new object[0]));
				}
				return this._hash;
			}
		}

		// Token: 0x17003237 RID: 12855
		// (get) Token: 0x0600A53F RID: 42303 RVA: 0x00433BBD File Offset: 0x00431DBD
		internal string Name
		{
			get
			{
				if (!this.Exists)
				{
					throw new FileNotFoundException(SPResource.GetString("FileNotFound", new object[0]));
				}
				return this._name;
			}
		}

		// Token: 0x17003238 RID: 12856
		// (get) Token: 0x0600A540 RID: 42304 RVA: 0x00433BE3 File Offset: 0x00431DE3
		internal string VirtualPathProviderCacheKeyPrefix
		{
			get
			{
				if (this._virtualPathProviderCacheKeyPrefix == null)
				{
					this._virtualPathProviderCacheKeyPrefix = this.Name.ToUpperInvariant();
				}
				return this._virtualPathProviderCacheKeyPrefix;
			}
		}

		// Token: 0x17003239 RID: 12857
		// (get) Token: 0x0600A541 RID: 42305 RVA: 0x00433C04 File Offset: 0x00431E04
		internal string PhysicalPath
		{
			get
			{
				return this._physicalPath;
			}
		}

		// Token: 0x0600A542 RID: 42306 RVA: 0x00433C0C File Offset: 0x00431E0C
		internal Stream OpenRead()
		{
			FileInfo fileInfo = new FileInfo(this._physicalPath);
			if (!fileInfo.Exists)
			{
				throw new FileNotFoundException(SPResource.GetString("FileNotFound", new object[0]));
			}
			return fileInfo.OpenRead();
		}

		// Token: 0x0600A543 RID: 42307 RVA: 0x00433C4C File Offset: 0x00431E4C
		private static SPLocalFileInfo GetFromMonitoredDirectories(string physicalPath)
		{
			SPLocalFileInfo splocalFileInfo = null;
			string directoryName = Path.GetDirectoryName(physicalPath);
			string fileName = Path.GetFileName(physicalPath);
			Hashtable spmonitoredDirectories = SPLocalFileInfo._SPMonitoredDirectories;
			if (spmonitoredDirectories != null)
			{
				Hashtable hashtable = spmonitoredDirectories[directoryName] as Hashtable;
				if (hashtable != null)
				{
					splocalFileInfo = hashtable[fileName] as SPLocalFileInfo;
				}
			}
			return splocalFileInfo;
		}

		// Token: 0x0600A544 RID: 42308 RVA: 0x00433C94 File Offset: 0x00431E94
		private static void SaveToMonitoredDirectories(SPLocalFileInfo spLocalFileInfo)
		{
			string physicalPath = spLocalFileInfo.PhysicalPath;
			string directoryName = Path.GetDirectoryName(physicalPath);
			string fileName = Path.GetFileName(physicalPath);
			Hashtable spmonitoredDirectories = SPLocalFileInfo._SPMonitoredDirectories;
			if (spmonitoredDirectories != null)
			{
				Hashtable hashtable = spmonitoredDirectories[directoryName] as Hashtable;
				if (hashtable == null)
				{
					lock (spmonitoredDirectories.SyncRoot)
					{
						hashtable = spmonitoredDirectories[directoryName] as Hashtable;
						if (hashtable == null && SPLocalFileInfo.MonitorDirectory(directoryName))
						{
							hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
							spmonitoredDirectories[directoryName] = hashtable;
						}
					}
				}
				if (hashtable != null)
				{
					lock (hashtable.SyncRoot)
					{
						hashtable[fileName] = spLocalFileInfo;
					}
				}
			}
		}

		// Token: 0x0600A545 RID: 42309 RVA: 0x00433D84 File Offset: 0x00431F84
		internal static SPLocalFileInfo GetSPLocalFileInfo(string physicalPath, bool useFallBackLogic)
		{
			string text = physicalPath.ToLowerInvariant();
			int contextCompatibilityLevel = SPUtility.ContextCompatibilityLevel;
			int num = 0;
			byte b = (byte)SPUtility.GetSetupPathVersionFromCompatibilityLevel((VcompatibilityLevel)contextCompatibilityLevel);
			Match match = SPLocalFileInfo.s_PhysicalPathRegex.Match(text);
			if (match != null && match.Success && match.Groups.Count == 2)
			{
				string value = match.Groups[1].Value;
				if (!string.IsNullOrEmpty(value))
				{
					num = int.Parse(value, CultureInfo.InvariantCulture);
				}
			}
			if (num == 16)
			{
				num = 15;
			}
			if (num > contextCompatibilityLevel)
			{
				ULS.SendTraceTag(2195978U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "physicalPath {0} not aligned with site compatibilityLevel {1}", new object[] { text, contextCompatibilityLevel });
				throw new ArgumentException(SPResource.GetString("ArgumentExceptionPhysicalPath", new object[0]), "physicalPath");
			}
			if (num == 0)
			{
				useFallBackLogic = false;
			}
			if (SPLocalFileInfo._SPMappedPaths.Contains(text))
			{
				physicalPath = (string)SPLocalFileInfo._SPMappedPaths[text];
				ULS.SendTraceTag(2195979U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "physicalPath {0} mapped to {1}", new object[] { text, physicalPath });
			}
			SPLocalFileInfo splocalFileInfo = SPLocalFileInfo.GetFromMonitoredDirectories(physicalPath);
			if (splocalFileInfo == null)
			{
				if (useFallBackLogic)
				{
					string value2 = match.Groups[0].Value;
					int[] array = new int[] { 15, 14, 12 };
					byte[] array2 = new byte[] { 16, 4, 3 };
					string text2 = physicalPath.ToLowerInvariant();
					int i = 0;
					for (i = 0; i < array.Length; i++)
					{
						int num2 = array[i];
						if (num2 <= contextCompatibilityLevel)
						{
							if (num2 == 15)
							{
								num2 = 16;
							}
							string text3 = "\\web server extensions\\" + num2 + "\\";
							string text4 = text2.Replace(value2, text3);
							FileInfo fileInfo = new FileInfo(text4);
							if (fileInfo.Exists)
							{
								string directoryName = Path.GetDirectoryName(text2);
								string directoryName2 = Path.GetDirectoryName(text4);
								if (string.Compare(directoryName, directoryName2, StringComparison.OrdinalIgnoreCase) != 0)
								{
									lock (SPLocalFileInfo._SPMappedPaths.SyncRoot)
									{
										ULS.SendTraceTag(2195980U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "add physicalPath map from {0} to {1}", new object[] { text, text4 });
										SPLocalFileInfo._SPMappedPaths[text] = text4;
									}
								}
								b = array2[i];
								physicalPath = text4;
								break;
							}
						}
					}
					if (i == array.Length)
					{
						throw new FileNotFoundException(SPResource.GetString("FileNotFound", new object[0]));
					}
				}
				splocalFileInfo = new SPLocalFileInfo(physicalPath, b);
				SPLocalFileInfo.SaveToMonitoredDirectories(splocalFileInfo);
			}
			return splocalFileInfo;
		}

		// Token: 0x0600A546 RID: 42310 RVA: 0x00434030 File Offset: 0x00432230
		private static void DeleteSPFileInfo(string physicalPath)
		{
			Hashtable spmonitoredDirectories = SPLocalFileInfo._SPMonitoredDirectories;
			if (spmonitoredDirectories != null)
			{
				string directoryName = Path.GetDirectoryName(physicalPath);
				string fileName = Path.GetFileName(physicalPath);
				Hashtable hashtable = spmonitoredDirectories[directoryName] as Hashtable;
				if (hashtable != null)
				{
					lock (hashtable.SyncRoot)
					{
						hashtable.Remove(fileName);
					}
				}
			}
		}

		// Token: 0x0600A547 RID: 42311 RVA: 0x0043409C File Offset: 0x0043229C
		private static bool MonitorDirectory(string path)
		{
			FileSystemWatcher fileSystemWatcher = new FileSystemWatcher();
			try
			{
				fileSystemWatcher.Path = path;
			}
			catch
			{
				return false;
			}
			fileSystemWatcher.IncludeSubdirectories = false;
			fileSystemWatcher.Filter = "*.*";
			fileSystemWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite | NotifyFilters.CreationTime | NotifyFilters.Security;
			fileSystemWatcher.Changed += SPLocalFileInfo.OnFileChangedEvent;
			fileSystemWatcher.Renamed += SPLocalFileInfo.OnFileRenameEvent;
			fileSystemWatcher.Created += SPLocalFileInfo.OnFileChangedEvent;
			fileSystemWatcher.Deleted += SPLocalFileInfo.OnFileChangedEvent;
			fileSystemWatcher.Error += SPLocalFileInfo.OnFileErrorEvent;
			fileSystemWatcher.EnableRaisingEvents = true;
			return true;
		}

		// Token: 0x0600A548 RID: 42312 RVA: 0x00434154 File Offset: 0x00432354
		private static void OnFileChangedEvent(object sender, FileSystemEventArgs e)
		{
			SPLocalFileInfo.DeleteSPFileInfo(e.FullPath);
		}

		// Token: 0x0600A549 RID: 42313 RVA: 0x00434164 File Offset: 0x00432364
		private static void OnFileErrorEvent(object sender, ErrorEventArgs e)
		{
			Hashtable spmonitoredDirectories = SPLocalFileInfo._SPMonitoredDirectories;
			if (spmonitoredDirectories != null)
			{
				lock (spmonitoredDirectories.SyncRoot)
				{
					spmonitoredDirectories.Clear();
				}
			}
		}

		// Token: 0x0600A54A RID: 42314 RVA: 0x004341B0 File Offset: 0x004323B0
		private static void OnFileRenameEvent(object sender, RenamedEventArgs e)
		{
			SPLocalFileInfo.DeleteSPFileInfo(e.OldFullPath);
			SPLocalFileInfo.DeleteSPFileInfo(e.FullPath);
		}

		// Token: 0x04005F4B RID: 24395
		private const string webServerExtensionPrefix = "\\web server extensions\\";

		// Token: 0x04005F4C RID: 24396
		private string _physicalPath;

		// Token: 0x04005F4D RID: 24397
		private bool _exists;

		// Token: 0x04005F4E RID: 24398
		private string _hash;

		// Token: 0x04005F4F RID: 24399
		private string _cacheKey;

		// Token: 0x04005F50 RID: 24400
		private string _name;

		// Token: 0x04005F51 RID: 24401
		private string _virtualPathProviderCacheKeyPrefix;

		// Token: 0x04005F52 RID: 24402
		private byte _setupPathVersion;

		// Token: 0x04005F53 RID: 24403
		private static Hashtable _SPMonitoredDirectories = new Hashtable(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04005F54 RID: 24404
		private static Hashtable _SPMappedPaths = new Hashtable(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04005F55 RID: 24405
		private static Regex s_PhysicalPathRegex = new Regex("\\\\web server extensions\\\\(\\d{2})\\\\", RegexOptions.Compiled);
	}
}
