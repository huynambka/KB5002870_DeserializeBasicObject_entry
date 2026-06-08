using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020007C7 RID: 1991
	internal class DelayedFileSystemWatcher : FileSystemWatcher
	{
		// Token: 0x17001565 RID: 5477
		// (get) Token: 0x06004E39 RID: 20025 RVA: 0x0025F9F1 File Offset: 0x0025DBF1
		// (set) Token: 0x06004E3A RID: 20026 RVA: 0x0025F9F9 File Offset: 0x0025DBF9
		public TimeSpan RefreshFrequency { get; set; }

		// Token: 0x17001566 RID: 5478
		// (get) Token: 0x06004E3B RID: 20027 RVA: 0x0025FA02 File Offset: 0x0025DC02
		// (set) Token: 0x06004E3C RID: 20028 RVA: 0x0025FA0A File Offset: 0x0025DC0A
		public bool LoadAll { get; set; }

		// Token: 0x17001567 RID: 5479
		// (get) Token: 0x06004E3D RID: 20029 RVA: 0x0025FA13 File Offset: 0x0025DC13
		// (set) Token: 0x06004E3E RID: 20030 RVA: 0x0025FA1B File Offset: 0x0025DC1B
		private Thread EventProcessorThread { get; set; }

		// Token: 0x17001568 RID: 5480
		// (get) Token: 0x06004E3F RID: 20031 RVA: 0x0025FA24 File Offset: 0x0025DC24
		// (set) Token: 0x06004E40 RID: 20032 RVA: 0x0025FA2C File Offset: 0x0025DC2C
		protected ULSCatBase Category
		{
			get
			{
				return this.m_Category;
			}
			set
			{
				this.m_Category = value;
			}
		}

		// Token: 0x17001569 RID: 5481
		// (get) Token: 0x06004E41 RID: 20033 RVA: 0x0025FA35 File Offset: 0x0025DC35
		// (set) Token: 0x06004E42 RID: 20034 RVA: 0x0025FA3D File Offset: 0x0025DC3D
		private bool OrderedChanges { get; set; }

		// Token: 0x1700156A RID: 5482
		// (get) Token: 0x06004E43 RID: 20035 RVA: 0x0025FA46 File Offset: 0x0025DC46
		private bool SendOrderedNotifications
		{
			get
			{
				if (!DelayedFileSystemWatcher.s_SendOrderedNotificationsInitialized)
				{
					DelayedFileSystemWatcher.s_SendOrderedNotifications = !File.Exists(global::System.IO.Path.Combine(SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath, "UnorderedNotifications.ini"));
					DelayedFileSystemWatcher.s_SendOrderedNotificationsInitialized = true;
				}
				return DelayedFileSystemWatcher.s_SendOrderedNotifications;
			}
		}

		// Token: 0x06004E44 RID: 20036 RVA: 0x0025FA76 File Offset: 0x0025DC76
		public DelayedFileSystemWatcher(string path, bool orderedChanges)
			: this(path, null, orderedChanges, ULSCat.msoulscat_WSS_Topology)
		{
		}

		// Token: 0x06004E45 RID: 20037 RVA: 0x0025FA86 File Offset: 0x0025DC86
		public DelayedFileSystemWatcher(string path)
			: this(path, null, false, ULSCat.msoulscat_WSS_Topology)
		{
		}

		// Token: 0x06004E46 RID: 20038 RVA: 0x0025FA98 File Offset: 0x0025DC98
		internal DelayedFileSystemWatcher(string path, List<WatcherChangeTypes> ignoredWatcherChangeTypes, bool orderedChanges, ULSCatBase category)
		{
			this.Category = category;
			ULS.SendTraceTag(5306050U, this.Category, ULSTraceLevel.Medium, "Start monitoring path [{0}] in app domain id [{1}] and name [{2}], app pool name [{3}].", new object[]
			{
				path,
				AppDomain.CurrentDomain.Id,
				AppDomain.CurrentDomain.FriendlyName,
				SPSecurity.CurrentProcessIsWebServer() ? SPUtility.GetApplicationPoolName() : "N/A"
			});
			base.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
			this.RefreshFrequency = new TimeSpan(0, 0, 15);
			base.InternalBufferSize = 65536;
			base.Path = path;
			this.OrderedChanges = orderedChanges;
			if (ignoredWatcherChangeTypes == null || !ignoredWatcherChangeTypes.Contains(WatcherChangeTypes.Created))
			{
				base.Created += this.OnTouch;
			}
			if (ignoredWatcherChangeTypes == null || !ignoredWatcherChangeTypes.Contains(WatcherChangeTypes.Deleted))
			{
				base.Deleted += this.OnTouch;
			}
			if (ignoredWatcherChangeTypes == null || !ignoredWatcherChangeTypes.Contains(WatcherChangeTypes.Changed))
			{
				base.Changed += this.OnTouch;
			}
			if (ignoredWatcherChangeTypes == null || !ignoredWatcherChangeTypes.Contains(WatcherChangeTypes.Renamed))
			{
				base.Renamed += new RenamedEventHandler(this.OnTouch);
			}
			this.EventProcessorThread = new Thread(new ThreadStart(this.ProcessQueuedOperations));
			this.EventProcessorThread.IsBackground = true;
			this.EventProcessorThread.Priority = ThreadPriority.Lowest;
			this.EventProcessorThread.Name = "SPFileSystemWatcher event processor";
			this.EventProcessorThread.Start();
			base.EnableRaisingEvents = true;
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06004E47 RID: 20039 RVA: 0x0025FC10 File Offset: 0x0025DE10
		// (remove) Token: 0x06004E48 RID: 20040 RVA: 0x0025FC48 File Offset: 0x0025DE48
		public event FileSystemEventHandler ObjectChanged;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06004E49 RID: 20041 RVA: 0x0025FC80 File Offset: 0x0025DE80
		// (remove) Token: 0x06004E4A RID: 20042 RVA: 0x0025FCB8 File Offset: 0x0025DEB8
		public event FileSystemEventHandler ObjectChangesToOrder;

		// Token: 0x06004E4B RID: 20043 RVA: 0x0025FCF0 File Offset: 0x0025DEF0
		private void OnTouch(object source, FileSystemEventArgs e)
		{
			this.Queue[e.FullPath] = new DelayedFileSystemWatcher.ChangeParams
			{
				Source = source,
				FileSystemArgs = e
			};
		}

		// Token: 0x06004E4C RID: 20044 RVA: 0x0025FD27 File Offset: 0x0025DF27
		protected virtual void OnPostQueueProcess()
		{
		}

		// Token: 0x06004E4D RID: 20045 RVA: 0x0025FD29 File Offset: 0x0025DF29
		protected virtual void OnPreQueueProcess()
		{
		}

		// Token: 0x06004E4E RID: 20046 RVA: 0x0025FD2B File Offset: 0x0025DF2B
		protected virtual bool AcquireLock()
		{
			return true;
		}

		// Token: 0x06004E4F RID: 20047 RVA: 0x0025FD2E File Offset: 0x0025DF2E
		protected virtual void ReleaseLock()
		{
		}

		// Token: 0x06004E50 RID: 20048 RVA: 0x0025FD30 File Offset: 0x0025DF30
		protected override void Dispose(bool disposing)
		{
			try
			{
				base.Dispose(disposing);
				if (this.EventProcessorThread != null)
				{
					ULS.SendTraceTag(24381527U, this.Category, ULSTraceLevel.Medium, "Stop monitoring path [{0}] in app domain id [{1}] and name [{2}], app pool name [{3}].", new object[]
					{
						base.Path,
						AppDomain.CurrentDomain.Id,
						AppDomain.CurrentDomain.FriendlyName,
						SPSecurity.CurrentProcessIsWebServer() ? SPUtility.GetApplicationPoolName() : "N/A"
					});
					this.EventProcessorThread.Abort();
					this.EventProcessorThread = null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5788254U, this.Category, ULSTraceLevel.Medium, "DelayedFileSystemWatcher.Dispose failed with this exception.  This is probably fine since this function is usually only called when a process is ending or the config db object is updated. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06004E51 RID: 20049 RVA: 0x0025FDF8 File Offset: 0x0025DFF8
		public void DoLoadAll()
		{
			try
			{
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(17946083U), this.Category, TraceSeverity.Medium, "DelayedFileSystemWatcher.DoLoadAll", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter(),
					new SPSqlQueryCounter()
				}))
				{
					ULS.SendTraceTag(17946112U, this.Category, ULSTraceLevel.High, "DelayedFileSystemWatcher.DoLoadAll: Loading [{0}] files in [{1}] path.", new object[] { base.Filter, base.Path });
					int num = 0;
					DirectoryInfo directoryInfo = new DirectoryInfo(base.Path);
					IEnumerable<FileInfo> enumerable = directoryInfo.EnumerateFiles(base.Filter);
					foreach (FileInfo fileInfo in enumerable)
					{
						ULS.SendTraceTag(17946113U, this.Category, ULSTraceLevel.Medium, "DelayedFileSystemWatcher.DoLoadAll: Queuing load for [{0}]", new object[] { fileInfo.FullName });
						FileSystemEventArgs e = new FileSystemEventArgs(WatcherChangeTypes.Changed, fileInfo.DirectoryName, fileInfo.Name);
						this.OnTouch(this, e);
						num++;
					}
					ULS.SendTraceTag(17946114U, this.Category, ULSTraceLevel.High, "DelayedFileSystemWatcher.DoLoadAll: Successfully queued {0} files from {1}.", new object[] { num, base.Path });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17946115U, this.Category, ULSTraceLevel.Monitorable, "DelayedFileSystemWatcher.DoLoadAll failed with this exception.  This is probably fine since the necessary entries will be loaded as needed. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06004E52 RID: 20050 RVA: 0x0025FFC8 File Offset: 0x0025E1C8
		private void ProcessQueuedOperations()
		{
			for (;;)
			{
				this.ProcessQueuedOperationsInternal(false);
				Thread.Sleep(this.RefreshFrequency);
			}
		}

		// Token: 0x06004E53 RID: 20051 RVA: 0x0025FFE0 File Offset: 0x0025E1E0
		internal void ProcessQueuedOperationsInternal(bool calledFromRefreshCache)
		{
			try
			{
				if (this.LoadAll)
				{
					this.DoLoadAll();
					this.LoadAll = false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17946116U, this.Category, ULSTraceLevel.Unexpected, "DoLoadAll failed. {0}", new object[] { ex.ToString() });
			}
			if (this.Queue.Count > 0)
			{
				bool flag = false;
				try
				{
					flag = calledFromRefreshCache || this.AcquireLock();
					if (flag)
					{
						try
						{
							this.OnPreQueueProcess();
							using (new SPMonitoredScope("Firing DelayedFileSystemWatcher notifications", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
							{
								new SPCPUCycleCounter(),
								new SPSqlQueryCounter()
							}))
							{
								ConcurrentDictionary<string, DelayedFileSystemWatcher.ChangeParams> concurrentDictionary = Interlocked.Exchange<ConcurrentDictionary<string, DelayedFileSystemWatcher.ChangeParams>>(ref this.Queue, new ConcurrentDictionary<string, DelayedFileSystemWatcher.ChangeParams>());
								ULS.SendTraceTag(4997504U, this.Category, ULSTraceLevel.Medium, "{0} file changes detected", new object[] { concurrentDictionary.Count });
								if (this.SendOrderedNotifications && this.OrderedChanges)
								{
									if (this.ObjectChangesToOrder != null)
									{
										this.ObjectChangesToOrder(concurrentDictionary, null);
									}
								}
								else
								{
									foreach (KeyValuePair<string, DelayedFileSystemWatcher.ChangeParams> keyValuePair in concurrentDictionary)
									{
										if (this.ObjectChanged != null)
										{
											this.ObjectChanged(keyValuePair.Value.Source, keyValuePair.Value.FileSystemArgs);
										}
									}
								}
							}
							this.OnPostQueueProcess();
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(4997505U, this.Category, ULSTraceLevel.Medium, "Background file change notifications failed. {0}", new object[] { ex2.ToString() });
						}
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(17946117U, this.Category, ULSTraceLevel.Verbose, "Exception while trying to acquire file watcher lock. {0}", new object[] { ex3.ToString() });
				}
				finally
				{
					if (flag && !calledFromRefreshCache)
					{
						this.ReleaseLock();
					}
				}
			}
		}

		// Token: 0x04002FC1 RID: 12225
		private ConcurrentDictionary<string, DelayedFileSystemWatcher.ChangeParams> Queue = new ConcurrentDictionary<string, DelayedFileSystemWatcher.ChangeParams>();

		// Token: 0x04002FC2 RID: 12226
		private ULSCatBase m_Category;

		// Token: 0x04002FC3 RID: 12227
		private static bool s_SendOrderedNotifications;

		// Token: 0x04002FC4 RID: 12228
		private static bool s_SendOrderedNotificationsInitialized;

		// Token: 0x020007C8 RID: 1992
		internal struct ChangeParams
		{
			// Token: 0x1700156B RID: 5483
			// (get) Token: 0x06004E55 RID: 20053 RVA: 0x0026026A File Offset: 0x0025E46A
			// (set) Token: 0x06004E56 RID: 20054 RVA: 0x00260272 File Offset: 0x0025E472
			public object Source { get; set; }

			// Token: 0x1700156C RID: 5484
			// (get) Token: 0x06004E57 RID: 20055 RVA: 0x0026027B File Offset: 0x0025E47B
			// (set) Token: 0x06004E58 RID: 20056 RVA: 0x00260283 File Offset: 0x0025E483
			public FileSystemEventArgs FileSystemArgs { get; set; }
		}
	}
}
