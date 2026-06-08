using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class DelayedFileSystemWatcher : FileSystemWatcher
{
	internal struct ChangeParams
	{
		public object Source { get; set; }

		public FileSystemEventArgs FileSystemArgs { get; set; }
	}

	private ConcurrentDictionary<string, ChangeParams> Queue = new ConcurrentDictionary<string, ChangeParams>();

	private ULSCatBase m_Category;

	private static bool s_SendOrderedNotifications;

	private static bool s_SendOrderedNotificationsInitialized;

	public TimeSpan RefreshFrequency { get; set; }

	public bool LoadAll { get; set; }

	private Thread EventProcessorThread { get; set; }

	protected ULSCatBase Category
	{
		get
		{
			return m_Category;
		}
		set
		{
			m_Category = value;
		}
	}

	private bool OrderedChanges { get; set; }

	private bool SendOrderedNotifications
	{
		get
		{
			if (!s_SendOrderedNotificationsInitialized)
			{
				s_SendOrderedNotifications = !File.Exists(System.IO.Path.Combine(SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath, "UnorderedNotifications.ini"));
				s_SendOrderedNotificationsInitialized = true;
			}
			return s_SendOrderedNotifications;
		}
	}

	public event FileSystemEventHandler ObjectChanged;

	public event FileSystemEventHandler ObjectChangesToOrder;

	public DelayedFileSystemWatcher(string path, bool orderedChanges)
		: this(path, null, orderedChanges, ULSCat.msoulscat_WSS_Topology)
	{
	}

	public DelayedFileSystemWatcher(string path)
		: this(path, null, orderedChanges: false, ULSCat.msoulscat_WSS_Topology)
	{
	}

	internal DelayedFileSystemWatcher(string path, List<WatcherChangeTypes> ignoredWatcherChangeTypes, bool orderedChanges, ULSCatBase category)
	{
		Category = category;
		ULS.SendTraceTag(5306050u, Category, ULSTraceLevel.Medium, "Start monitoring path [{0}] in app domain id [{1}] and name [{2}], app pool name [{3}].", path, AppDomain.CurrentDomain.Id, AppDomain.CurrentDomain.FriendlyName, SPSecurity.CurrentProcessIsWebServer() ? SPUtility.GetApplicationPoolName() : "N/A");
		base.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
		RefreshFrequency = new TimeSpan(0, 0, 15);
		base.InternalBufferSize = 65536;
		base.Path = path;
		OrderedChanges = orderedChanges;
		if (ignoredWatcherChangeTypes == null || !ignoredWatcherChangeTypes.Contains(WatcherChangeTypes.Created))
		{
			base.Created += OnTouch;
		}
		if (ignoredWatcherChangeTypes == null || !ignoredWatcherChangeTypes.Contains(WatcherChangeTypes.Deleted))
		{
			base.Deleted += OnTouch;
		}
		if (ignoredWatcherChangeTypes == null || !ignoredWatcherChangeTypes.Contains(WatcherChangeTypes.Changed))
		{
			base.Changed += OnTouch;
		}
		if (ignoredWatcherChangeTypes == null || !ignoredWatcherChangeTypes.Contains(WatcherChangeTypes.Renamed))
		{
			base.Renamed += OnTouch;
		}
		EventProcessorThread = new Thread(ProcessQueuedOperations);
		EventProcessorThread.IsBackground = true;
		EventProcessorThread.Priority = ThreadPriority.Lowest;
		EventProcessorThread.Name = "SPFileSystemWatcher event processor";
		EventProcessorThread.Start();
		base.EnableRaisingEvents = true;
	}

	private void OnTouch(object source, FileSystemEventArgs e)
	{
		Queue[e.FullPath] = new ChangeParams
		{
			Source = source,
			FileSystemArgs = e
		};
	}

	protected virtual void OnPostQueueProcess()
	{
	}

	protected virtual void OnPreQueueProcess()
	{
	}

	protected virtual bool AcquireLock()
	{
		return true;
	}

	protected virtual void ReleaseLock()
	{
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			base.Dispose(disposing);
			if (EventProcessorThread != null)
			{
				ULS.SendTraceTag(24381527u, Category, ULSTraceLevel.Medium, "Stop monitoring path [{0}] in app domain id [{1}] and name [{2}], app pool name [{3}].", base.Path, AppDomain.CurrentDomain.Id, AppDomain.CurrentDomain.FriendlyName, SPSecurity.CurrentProcessIsWebServer() ? SPUtility.GetApplicationPoolName() : "N/A");
				EventProcessorThread.Abort();
				EventProcessorThread = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5788254u, Category, ULSTraceLevel.Medium, "DelayedFileSystemWatcher.Dispose failed with this exception.  This is probably fine since this function is usually only called when a process is ending or the config db object is updated. {0}", ex.ToString());
		}
	}

	public void DoLoadAll()
	{
		try
		{
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(17946083u), Category, TraceSeverity.Medium, "DelayedFileSystemWatcher.DoLoadAll", new SPCPUCycleCounter(), new SPSqlQueryCounter()))
			{
				ULS.SendTraceTag(17946112u, Category, ULSTraceLevel.High, "DelayedFileSystemWatcher.DoLoadAll: Loading [{0}] files in [{1}] path.", base.Filter, base.Path);
				int num = 0;
				DirectoryInfo directoryInfo = new DirectoryInfo(base.Path);
				IEnumerable<FileInfo> enumerable = directoryInfo.EnumerateFiles(base.Filter);
				foreach (FileInfo item in enumerable)
				{
					ULS.SendTraceTag(17946113u, Category, ULSTraceLevel.Medium, "DelayedFileSystemWatcher.DoLoadAll: Queuing load for [{0}]", item.FullName);
					FileSystemEventArgs e = new FileSystemEventArgs(WatcherChangeTypes.Changed, item.DirectoryName, item.Name);
					OnTouch(this, e);
					num++;
				}
				ULS.SendTraceTag(17946114u, Category, ULSTraceLevel.High, "DelayedFileSystemWatcher.DoLoadAll: Successfully queued {0} files from {1}.", num, base.Path);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17946115u, Category, ULSTraceLevel.Monitorable, "DelayedFileSystemWatcher.DoLoadAll failed with this exception.  This is probably fine since the necessary entries will be loaded as needed. {0}", ex.ToString());
		}
	}

	private void ProcessQueuedOperations()
	{
		while (true)
		{
			ProcessQueuedOperationsInternal(calledFromRefreshCache: false);
			Thread.Sleep(RefreshFrequency);
		}
	}

	internal void ProcessQueuedOperationsInternal(bool calledFromRefreshCache)
	{
		try
		{
			if (LoadAll)
			{
				DoLoadAll();
				LoadAll = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17946116u, Category, ULSTraceLevel.Unexpected, "DoLoadAll failed. {0}", ex.ToString());
		}
		if (Queue.Count <= 0)
		{
			return;
		}
		bool flag = false;
		try
		{
			flag = calledFromRefreshCache || AcquireLock();
			if (!flag)
			{
				return;
			}
			try
			{
				OnPreQueueProcess();
				using (new SPMonitoredScope("Firing DelayedFileSystemWatcher notifications", TraceSeverity.Medium, new SPCPUCycleCounter(), new SPSqlQueryCounter()))
				{
					ConcurrentDictionary<string, ChangeParams> concurrentDictionary = Interlocked.Exchange(ref Queue, new ConcurrentDictionary<string, ChangeParams>());
					ULS.SendTraceTag(4997504u, Category, ULSTraceLevel.Medium, "{0} file changes detected", concurrentDictionary.Count);
					if (SendOrderedNotifications && OrderedChanges)
					{
						if (this.ObjectChangesToOrder != null)
						{
							this.ObjectChangesToOrder(concurrentDictionary, null);
						}
					}
					else
					{
						foreach (KeyValuePair<string, ChangeParams> item in concurrentDictionary)
						{
							if (this.ObjectChanged != null)
							{
								this.ObjectChanged(item.Value.Source, item.Value.FileSystemArgs);
							}
						}
					}
				}
				OnPostQueueProcess();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4997505u, Category, ULSTraceLevel.Medium, "Background file change notifications failed. {0}", ex2.ToString());
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17946117u, Category, ULSTraceLevel.Verbose, "Exception while trying to acquire file watcher lock. {0}", ex3.ToString());
		}
		finally
		{
			if (flag && !calledFromRefreshCache)
			{
				ReleaseLock();
			}
		}
	}
}
