using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class CleanupWorker
{
	private abstract class CleanupTask
	{
		public abstract bool Execute();
	}

	private class DirectoryDeleteTask : CleanupTask
	{
		private readonly string path;

		public DirectoryDeleteTask(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			this.path = path;
		}

		public override bool Execute()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				if (Directory.Exists(path))
				{
					Directory.Delete(path, recursive: true);
				}
			});
			ULS.SendTraceTag(1443547u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DirectoryDeleteTask.Execute(Path={0}): Directory deleted.", path);
			return true;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "DirectoryDeleteTask(Path={0})", new object[1] { path });
		}
	}

	private class FileDeleteTask : CleanupTask
	{
		private readonly string path;

		private readonly long length;

		public FileDeleteTask(string path, long length)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (length < 0)
			{
				length = 0L;
			}
			this.path = path;
			this.length = length;
		}

		public override bool Execute()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			});
			if (length > 0)
			{
				DiskCache.UpdateTotalByteCount(checked(-length));
			}
			ULS.SendTraceTag(1443548u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "FileDeleteTask.Execute(Path={0}, Length={1}): File deleted.", path, length);
			return true;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "FileDeleteTask(Path={0}, Length={1})", new object[2] { path, length });
		}
	}

	private const string ThreadName = "VisioServiceApp.CleanupWorker";

	private static readonly ConcurrentQueue<CleanupTask> queue = new ConcurrentQueue<CleanupTask>();

	private static readonly Thread thread = new Thread(Run);

	private static readonly AutoResetEvent wakeEvent = new AutoResetEvent(initialState: false);

	private static readonly AutoResetEvent doneEvent = new AutoResetEvent(initialState: false);

	private static readonly TimeSpan wakeTimeout = TimeSpan.FromMinutes(5.0);

	private static readonly TimeSpan doneTimeout = TimeSpan.FromSeconds(30.0);

	private static bool isShutdownRequested;

	public static void Start()
	{
		ULS.SendTraceTag(1443536u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "CleanupWorker.Start");
		if (thread.ThreadState != ThreadState.Unstarted)
		{
			throw new InvalidOperationException();
		}
		thread.IsBackground = true;
		thread.Name = "VisioServiceApp.CleanupWorker";
		thread.Start();
	}

	public static void Shutdown()
	{
		ULS.SendTraceTag(1443537u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "CleanupWorker.Shutdown");
		isShutdownRequested = true;
		Wake();
		if (doneEvent.WaitOne(doneTimeout))
		{
			ULS.SendTraceTag(1443538u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "CleanupWorker.Shutdown: Thread complete.");
		}
		else
		{
			ULS.SendTraceTag(1443539u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "CleanupWorker.Shutdown: Thread shutdown.");
		}
	}

	public static void EnqueueDirectory(string path)
	{
		ULS.SendTraceTag(1443540u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "CleanupWorker.EnqueueDirectory(Path={0})", path);
		queue.Enqueue(new DirectoryDeleteTask(path));
	}

	public static void EnqueueFile(string path, long length)
	{
		ULS.SendTraceTag(1443541u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "CleanupWorker.EnqueueFile(Path={0}, Length={1})", path, length);
		queue.Enqueue(new FileDeleteTask(path, length));
	}

	public static void Wake()
	{
		if (queue.Count > 0)
		{
			wakeEvent.Set();
		}
	}

	private static void Run()
	{
		ULS.CorrelationStart(Guid.NewGuid());
		try
		{
			ULS.SendTraceTag(1443542u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "CleanupWorker.Run: Thread running.");
			while (!isShutdownRequested)
			{
				ProcessQueue();
				if (wakeEvent.WaitOne(wakeTimeout))
				{
					ULS.SendTraceTag(1443543u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "CleanupWorker.Run: Thread woken on demand.");
				}
				else
				{
					ULS.SendTraceTag(1443544u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "CleanupWorker.Run: Thread woken on timeout.");
				}
			}
			ULS.SendTraceTag(1443545u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "CleanupWorker.Run: Shutdown requested.");
			ProcessQueue();
		}
		finally
		{
			doneEvent.Set();
			ULS.CorrelationEnd();
		}
	}

	private static void ProcessQueue()
	{
		int count = queue.Count;
		int num = 0;
		CleanupTask result;
		while (num < count && queue.TryDequeue(out result))
		{
			num = checked(num + 1);
			bool flag = true;
			try
			{
				if (result.Execute())
				{
					flag = false;
				}
			}
			catch (Exception ex)
			{
				flag = true;
				ULS.SendTraceTag(1443546u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "CleanupWorker.ProcessQueue: {0}: Exception={1}", result.ToString(), ex.ToString());
			}
			if (flag)
			{
				queue.Enqueue(result);
			}
		}
	}
}
