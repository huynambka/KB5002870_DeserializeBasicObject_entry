using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Timers;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPTemplateFileSystemWatcher
{
	private sealed class SPTemplateCacheManager
	{
		private SPTemplateFileSystemWatcher m_TemplateFileWatcher;

		public SPTemplateCacheManager(SPTemplateFileSystemWatcher watcher)
		{
			m_TemplateFileWatcher = watcher;
		}

		public void InvalidateUnManagedCache()
		{
			SPRequest sPRequest = null;
			try
			{
				using (new SPMonitoredScope("Flush Unmanaged Cache Scope"))
				{
					m_TemplateFileWatcher.RefreshInstalledLocales();
					sPRequest = SPGlobal.CreateSPRequestAndSetIdentity(null, "SPTemplateFileSystemWatcher", bNotGlobalAdminCode: true, null, bNotAddToContext: true, null, null, null, bIgnoreTokenTimeout: false, bAsAnonymous: true);
					sPRequest.FlushTemplateCache();
					ULS.SendTraceTag(930493286u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Flush Template Manager");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(930493287u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fail to flush the template manager {0}", ex.Message);
			}
			finally
			{
				sPRequest?.ReleaseResources();
			}
		}
	}

	public enum TemplateFileType
	{
		Unknown,
		WebTemp
	}

	private FileSystemWatcher m_WatcherCurrent;

	private FileSystemWatcher m_WatcherPrevious;

	private SPTemplateCacheManager m_CacheManager;

	private NotifyFilters m_Filters = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite;

	private string m_TemplateRootCurrent = SPUtility.GetVersionedGenericSetupPath("template", 15);

	private string m_TemplateRootPrevious = SPUtility.GetVersionedGenericSetupPath("template", 14);

	private static SPTemplateFileSystemWatcher m_Instance = new SPTemplateFileSystemWatcher();

	private List<int> m_InstalledLCIDsPrevious;

	private List<int> m_InstalledLCIDsCurrent;

	private System.Timers.Timer m_FlushTimer = new System.Timers.Timer();

	private Regex m_WebTempRegMatch = new Regex("^webtemp.*\\.xml$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private int m_NumOfFileChanges;

	public static SPTemplateFileSystemWatcher Local => m_Instance;

	public string TemplateRoot => m_TemplateRootCurrent;

	public int[] InstalledLCIDsCurrent
	{
		get
		{
			if (m_InstalledLCIDsCurrent == null)
			{
				RefreshInstalledLocales();
			}
			return m_InstalledLCIDsCurrent.ToArray();
		}
	}

	public int[] InstalledLCIDsPrevious
	{
		get
		{
			if (m_InstalledLCIDsPrevious == null)
			{
				RefreshInstalledLocales();
			}
			return m_InstalledLCIDsPrevious.ToArray();
		}
	}

	private SPTemplateCacheManager CacheManager
	{
		get
		{
			if (m_CacheManager == null)
			{
				m_CacheManager = new SPTemplateCacheManager(this);
			}
			return m_CacheManager;
		}
	}

	internal int NumOfFileChanges
	{
		get
		{
			return m_NumOfFileChanges;
		}
		set
		{
			m_NumOfFileChanges = 0;
		}
	}

	private SPTemplateFileSystemWatcher()
	{
	}

	public void Initialize()
	{
		if (m_WatcherCurrent == null)
		{
			ULS.SendTraceTag(930493288u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Template File System Watcher is initialized");
			RefreshInstalledLocales();
			m_WatcherCurrent = InitializeWatcher(m_TemplateRootCurrent, "*.xml");
			m_WatcherPrevious = InitializeWatcher(m_TemplateRootPrevious, "*.xml");
			m_FlushTimer.Elapsed += FlushCacheTimerJob;
			m_FlushTimer.Interval = 30000.0;
			m_FlushTimer.Start();
			AppDomain.CurrentDomain.DomainUnload += CurrentDomain_DomainUnload;
		}
	}

	public void RefreshInstalledLocales()
	{
		List<int> list = new List<int>();
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(15);
		foreach (SPLanguage item in globalInstalledLanguages)
		{
			list.Add(item.LCID);
		}
		m_InstalledLCIDsCurrent = list;
		List<int> list2 = new List<int>();
		globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(14);
		foreach (SPLanguage item2 in globalInstalledLanguages)
		{
			list2.Add(item2.LCID);
		}
		m_InstalledLCIDsPrevious = list2;
	}

	internal void StopFlushTimer()
	{
		m_FlushTimer.Stop();
	}

	internal void StartFlushTimer()
	{
		m_FlushTimer.Start();
	}

	private FileSystemWatcher InitializeWatcher(string path, string filter)
	{
		ULS.SendTraceTag(930493289u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The watcher is created on {0} with filter", path, filter);
		FileSystemWatcher fileSystemWatcher = new FileSystemWatcher(path, filter);
		fileSystemWatcher.Changed += OnChanged;
		fileSystemWatcher.Created += OnCreated;
		fileSystemWatcher.Deleted += OnDeleted;
		fileSystemWatcher.Renamed += OnRenamed;
		fileSystemWatcher.NotifyFilter = m_Filters;
		fileSystemWatcher.IncludeSubdirectories = true;
		fileSystemWatcher.EnableRaisingEvents = true;
		return fileSystemWatcher;
	}

	private void OnCreated(object sender, FileSystemEventArgs e)
	{
		ULS.SendTraceTag(930493290u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "A template file {0} is created", e.FullPath);
		OnTemplateFileChanged(e.FullPath);
	}

	private void OnChanged(object sender, FileSystemEventArgs e)
	{
		ULS.SendTraceTag(930493291u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "A tempalte file {0} is changed", e.FullPath);
		OnTemplateFileChanged(e.FullPath);
	}

	private void OnRenamed(object sender, RenamedEventArgs e)
	{
		ULS.SendTraceTag(930493292u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "A tempalte file is renamed from {0} to {1}", e.FullPath, e.OldFullPath);
		OnTemplateFileChanged(e.FullPath);
	}

	private void OnDeleted(object sender, FileSystemEventArgs e)
	{
		ULS.SendTraceTag(930493293u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "A tempalte file {0} is deleted", e.FullPath);
		OnTemplateFileChanged(e.FullPath);
	}

	private void FlushCacheTimerJob(object sender, ElapsedEventArgs e)
	{
		if (m_NumOfFileChanges > 0)
		{
			Interlocked.Exchange(ref m_NumOfFileChanges, 0);
			CacheManager.InvalidateUnManagedCache();
		}
	}

	private void OnTemplateFileChanged(string fullPath)
	{
		string text = null;
		if (fullPath.StartsWith(m_TemplateRootCurrent, StringComparison.OrdinalIgnoreCase))
		{
			text = fullPath.Substring(m_TemplateRootCurrent.Length);
		}
		else
		{
			if (!fullPath.StartsWith(m_TemplateRootPrevious, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			text = fullPath.Substring(m_TemplateRootPrevious.Length);
		}
		TemplateFileType templateFileType = GetTemplateFileType(text);
		TemplateFileType templateFileType2 = templateFileType;
		if (templateFileType2 == TemplateFileType.WebTemp)
		{
			Interlocked.Increment(ref m_NumOfFileChanges);
		}
	}

	public TemplateFileType GetTemplateFileType(string relativePath)
	{
		TemplateFileType result = TemplateFileType.Unknown;
		string[] array = relativePath.Split(new string[1] { "\\" }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 3 && IsInstalledLCID(array[0]) && array[1].Equals("xml", StringComparison.OrdinalIgnoreCase) && IsWebTempFile(array[2]))
		{
			result = TemplateFileType.WebTemp;
		}
		return result;
	}

	private bool IsInstalledLCID(string id)
	{
		bool result = false;
		int result2 = 0;
		if (int.TryParse(id, out result2))
		{
			result = m_InstalledLCIDsCurrent.Contains(result2) || m_InstalledLCIDsPrevious.Contains(result2);
		}
		return result;
	}

	private bool IsWebTempFile(string file)
	{
		if (string.IsNullOrEmpty(file))
		{
			return false;
		}
		return m_WebTempRegMatch.IsMatch(file);
	}

	private void CurrentDomain_DomainUnload(object sender, EventArgs e)
	{
		if (m_WatcherCurrent != null)
		{
			m_WatcherCurrent.Dispose();
		}
		if (m_WatcherPrevious != null)
		{
			m_WatcherPrevious.Dispose();
		}
		if (m_FlushTimer != null)
		{
			m_FlushTimer.Dispose();
		}
	}
}
