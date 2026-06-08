using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Timers;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A0D RID: 2573
	internal sealed class SPTemplateFileSystemWatcher
	{
		// Token: 0x17001E99 RID: 7833
		// (get) Token: 0x06006BF1 RID: 27633 RVA: 0x0032DA96 File Offset: 0x0032BC96
		public static SPTemplateFileSystemWatcher Local
		{
			get
			{
				return SPTemplateFileSystemWatcher.m_Instance;
			}
		}

		// Token: 0x17001E9A RID: 7834
		// (get) Token: 0x06006BF2 RID: 27634 RVA: 0x0032DA9D File Offset: 0x0032BC9D
		public string TemplateRoot
		{
			get
			{
				return this.m_TemplateRootCurrent;
			}
		}

		// Token: 0x17001E9B RID: 7835
		// (get) Token: 0x06006BF3 RID: 27635 RVA: 0x0032DAA5 File Offset: 0x0032BCA5
		public int[] InstalledLCIDsCurrent
		{
			get
			{
				if (this.m_InstalledLCIDsCurrent == null)
				{
					this.RefreshInstalledLocales();
				}
				return this.m_InstalledLCIDsCurrent.ToArray();
			}
		}

		// Token: 0x17001E9C RID: 7836
		// (get) Token: 0x06006BF4 RID: 27636 RVA: 0x0032DAC0 File Offset: 0x0032BCC0
		public int[] InstalledLCIDsPrevious
		{
			get
			{
				if (this.m_InstalledLCIDsPrevious == null)
				{
					this.RefreshInstalledLocales();
				}
				return this.m_InstalledLCIDsPrevious.ToArray();
			}
		}

		// Token: 0x17001E9D RID: 7837
		// (get) Token: 0x06006BF5 RID: 27637 RVA: 0x0032DADB File Offset: 0x0032BCDB
		private SPTemplateFileSystemWatcher.SPTemplateCacheManager CacheManager
		{
			get
			{
				if (this.m_CacheManager == null)
				{
					this.m_CacheManager = new SPTemplateFileSystemWatcher.SPTemplateCacheManager(this);
				}
				return this.m_CacheManager;
			}
		}

		// Token: 0x17001E9E RID: 7838
		// (get) Token: 0x06006BF6 RID: 27638 RVA: 0x0032DAF7 File Offset: 0x0032BCF7
		// (set) Token: 0x06006BF7 RID: 27639 RVA: 0x0032DAFF File Offset: 0x0032BCFF
		internal int NumOfFileChanges
		{
			get
			{
				return this.m_NumOfFileChanges;
			}
			set
			{
				this.m_NumOfFileChanges = 0;
			}
		}

		// Token: 0x06006BF8 RID: 27640 RVA: 0x0032DB08 File Offset: 0x0032BD08
		private SPTemplateFileSystemWatcher()
		{
		}

		// Token: 0x06006BF9 RID: 27641 RVA: 0x0032DB64 File Offset: 0x0032BD64
		public void Initialize()
		{
			if (this.m_WatcherCurrent == null)
			{
				ULS.SendTraceTag(930493288U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Template File System Watcher is initialized");
				this.RefreshInstalledLocales();
				this.m_WatcherCurrent = this.InitializeWatcher(this.m_TemplateRootCurrent, "*.xml");
				this.m_WatcherPrevious = this.InitializeWatcher(this.m_TemplateRootPrevious, "*.xml");
				this.m_FlushTimer.Elapsed += this.FlushCacheTimerJob;
				this.m_FlushTimer.Interval = 30000.0;
				this.m_FlushTimer.Start();
				AppDomain.CurrentDomain.DomainUnload += this.CurrentDomain_DomainUnload;
			}
		}

		// Token: 0x06006BFA RID: 27642 RVA: 0x0032DC14 File Offset: 0x0032BE14
		public void RefreshInstalledLocales()
		{
			List<int> list = new List<int>();
			SPLanguageCollection splanguageCollection = SPLanguageSettings.GetGlobalInstalledLanguages(15);
			foreach (object obj in splanguageCollection)
			{
				SPLanguage splanguage = (SPLanguage)obj;
				list.Add(splanguage.LCID);
			}
			this.m_InstalledLCIDsCurrent = list;
			List<int> list2 = new List<int>();
			splanguageCollection = SPLanguageSettings.GetGlobalInstalledLanguages(14);
			foreach (object obj2 in splanguageCollection)
			{
				SPLanguage splanguage2 = (SPLanguage)obj2;
				list2.Add(splanguage2.LCID);
			}
			this.m_InstalledLCIDsPrevious = list2;
		}

		// Token: 0x06006BFB RID: 27643 RVA: 0x0032DCF0 File Offset: 0x0032BEF0
		internal void StopFlushTimer()
		{
			this.m_FlushTimer.Stop();
		}

		// Token: 0x06006BFC RID: 27644 RVA: 0x0032DCFD File Offset: 0x0032BEFD
		internal void StartFlushTimer()
		{
			this.m_FlushTimer.Start();
		}

		// Token: 0x06006BFD RID: 27645 RVA: 0x0032DD0C File Offset: 0x0032BF0C
		private FileSystemWatcher InitializeWatcher(string path, string filter)
		{
			ULS.SendTraceTag(930493289U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The watcher is created on {0} with filter", new object[] { path, filter });
			FileSystemWatcher fileSystemWatcher = new FileSystemWatcher(path, filter);
			fileSystemWatcher.Changed += this.OnChanged;
			fileSystemWatcher.Created += this.OnCreated;
			fileSystemWatcher.Deleted += this.OnDeleted;
			fileSystemWatcher.Renamed += this.OnRenamed;
			fileSystemWatcher.NotifyFilter = this.m_Filters;
			fileSystemWatcher.IncludeSubdirectories = true;
			fileSystemWatcher.EnableRaisingEvents = true;
			return fileSystemWatcher;
		}

		// Token: 0x06006BFE RID: 27646 RVA: 0x0032DDAC File Offset: 0x0032BFAC
		private void OnCreated(object sender, FileSystemEventArgs e)
		{
			ULS.SendTraceTag(930493290U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "A template file {0} is created", new object[] { e.FullPath });
			this.OnTemplateFileChanged(e.FullPath);
		}

		// Token: 0x06006BFF RID: 27647 RVA: 0x0032DDEC File Offset: 0x0032BFEC
		private void OnChanged(object sender, FileSystemEventArgs e)
		{
			ULS.SendTraceTag(930493291U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "A tempalte file {0} is changed", new object[] { e.FullPath });
			this.OnTemplateFileChanged(e.FullPath);
		}

		// Token: 0x06006C00 RID: 27648 RVA: 0x0032DE2C File Offset: 0x0032C02C
		private void OnRenamed(object sender, RenamedEventArgs e)
		{
			ULS.SendTraceTag(930493292U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "A tempalte file is renamed from {0} to {1}", new object[] { e.FullPath, e.OldFullPath });
			this.OnTemplateFileChanged(e.FullPath);
		}

		// Token: 0x06006C01 RID: 27649 RVA: 0x0032DE78 File Offset: 0x0032C078
		private void OnDeleted(object sender, FileSystemEventArgs e)
		{
			ULS.SendTraceTag(930493293U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "A tempalte file {0} is deleted", new object[] { e.FullPath });
			this.OnTemplateFileChanged(e.FullPath);
		}

		// Token: 0x06006C02 RID: 27650 RVA: 0x0032DEB8 File Offset: 0x0032C0B8
		private void FlushCacheTimerJob(object sender, ElapsedEventArgs e)
		{
			if (this.m_NumOfFileChanges > 0)
			{
				Interlocked.Exchange(ref this.m_NumOfFileChanges, 0);
				this.CacheManager.InvalidateUnManagedCache();
			}
		}

		// Token: 0x06006C03 RID: 27651 RVA: 0x0032DEDC File Offset: 0x0032C0DC
		private void OnTemplateFileChanged(string fullPath)
		{
			string text;
			if (fullPath.StartsWith(this.m_TemplateRootCurrent, StringComparison.OrdinalIgnoreCase))
			{
				text = fullPath.Substring(this.m_TemplateRootCurrent.Length);
			}
			else
			{
				if (!fullPath.StartsWith(this.m_TemplateRootPrevious, StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
				text = fullPath.Substring(this.m_TemplateRootPrevious.Length);
			}
			SPTemplateFileSystemWatcher.TemplateFileType templateFileType = this.GetTemplateFileType(text);
			SPTemplateFileSystemWatcher.TemplateFileType templateFileType2 = templateFileType;
			if (templateFileType2 != SPTemplateFileSystemWatcher.TemplateFileType.WebTemp)
			{
				return;
			}
			Interlocked.Increment(ref this.m_NumOfFileChanges);
		}

		// Token: 0x06006C04 RID: 27652 RVA: 0x0032DF50 File Offset: 0x0032C150
		public SPTemplateFileSystemWatcher.TemplateFileType GetTemplateFileType(string relativePath)
		{
			SPTemplateFileSystemWatcher.TemplateFileType templateFileType = SPTemplateFileSystemWatcher.TemplateFileType.Unknown;
			string[] array = relativePath.Split(new string[] { "\\" }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 3 && this.IsInstalledLCID(array[0]) && array[1].Equals("xml", StringComparison.OrdinalIgnoreCase) && this.IsWebTempFile(array[2]))
			{
				templateFileType = SPTemplateFileSystemWatcher.TemplateFileType.WebTemp;
			}
			return templateFileType;
		}

		// Token: 0x06006C05 RID: 27653 RVA: 0x0032DFA8 File Offset: 0x0032C1A8
		private bool IsInstalledLCID(string id)
		{
			bool flag = false;
			int num = 0;
			if (int.TryParse(id, out num))
			{
				flag = this.m_InstalledLCIDsCurrent.Contains(num) || this.m_InstalledLCIDsPrevious.Contains(num);
			}
			return flag;
		}

		// Token: 0x06006C06 RID: 27654 RVA: 0x0032DFE2 File Offset: 0x0032C1E2
		private bool IsWebTempFile(string file)
		{
			return !string.IsNullOrEmpty(file) && this.m_WebTempRegMatch.IsMatch(file);
		}

		// Token: 0x06006C07 RID: 27655 RVA: 0x0032DFFA File Offset: 0x0032C1FA
		private void CurrentDomain_DomainUnload(object sender, EventArgs e)
		{
			if (this.m_WatcherCurrent != null)
			{
				this.m_WatcherCurrent.Dispose();
			}
			if (this.m_WatcherPrevious != null)
			{
				this.m_WatcherPrevious.Dispose();
			}
			if (this.m_FlushTimer != null)
			{
				this.m_FlushTimer.Dispose();
			}
		}

		// Token: 0x04003F7B RID: 16251
		private FileSystemWatcher m_WatcherCurrent;

		// Token: 0x04003F7C RID: 16252
		private FileSystemWatcher m_WatcherPrevious;

		// Token: 0x04003F7D RID: 16253
		private SPTemplateFileSystemWatcher.SPTemplateCacheManager m_CacheManager;

		// Token: 0x04003F7E RID: 16254
		private NotifyFilters m_Filters = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite;

		// Token: 0x04003F7F RID: 16255
		private string m_TemplateRootCurrent = SPUtility.GetVersionedGenericSetupPath("template", 15);

		// Token: 0x04003F80 RID: 16256
		private string m_TemplateRootPrevious = SPUtility.GetVersionedGenericSetupPath("template", 14);

		// Token: 0x04003F81 RID: 16257
		private static SPTemplateFileSystemWatcher m_Instance = new SPTemplateFileSystemWatcher();

		// Token: 0x04003F82 RID: 16258
		private List<int> m_InstalledLCIDsPrevious;

		// Token: 0x04003F83 RID: 16259
		private List<int> m_InstalledLCIDsCurrent;

		// Token: 0x04003F84 RID: 16260
		private global::System.Timers.Timer m_FlushTimer = new global::System.Timers.Timer();

		// Token: 0x04003F85 RID: 16261
		private Regex m_WebTempRegMatch = new Regex("^webtemp.*\\.xml$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x04003F86 RID: 16262
		private int m_NumOfFileChanges;

		// Token: 0x02000A0E RID: 2574
		private sealed class SPTemplateCacheManager
		{
			// Token: 0x06006C09 RID: 27657 RVA: 0x0032E041 File Offset: 0x0032C241
			public SPTemplateCacheManager(SPTemplateFileSystemWatcher watcher)
			{
				this.m_TemplateFileWatcher = watcher;
			}

			// Token: 0x06006C0A RID: 27658 RVA: 0x0032E050 File Offset: 0x0032C250
			public void InvalidateUnManagedCache()
			{
				SPRequest sprequest = null;
				try
				{
					using (new SPMonitoredScope("Flush Unmanaged Cache Scope"))
					{
						this.m_TemplateFileWatcher.RefreshInstalledLocales();
						sprequest = SPGlobal.CreateSPRequestAndSetIdentity(null, "SPTemplateFileSystemWatcher", true, null, true, null, null, null, false, true);
						sprequest.FlushTemplateCache();
						ULS.SendTraceTag(930493286U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Flush Template Manager");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(930493287U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fail to flush the template manager {0}", new object[] { ex.Message });
				}
				finally
				{
					if (sprequest != null)
					{
						sprequest.ReleaseResources();
					}
				}
			}

			// Token: 0x04003F87 RID: 16263
			private SPTemplateFileSystemWatcher m_TemplateFileWatcher;
		}

		// Token: 0x02000A0F RID: 2575
		public enum TemplateFileType
		{
			// Token: 0x04003F89 RID: 16265
			Unknown,
			// Token: 0x04003F8A RID: 16266
			WebTemp
		}
	}
}
