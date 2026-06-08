using System;
using System.Threading;
using Microsoft.AnalysisServices.BackEnd.Telemetry;

namespace Microsoft.AnalysisServices.BackEnd;

public class BackgroundEngineThread : IDisposable
{
	public delegate void WorkFunction();

	private const int DOEVENTS_FREQUENCY = 50;

	private static BackgroundEngineThread instance;

	private Thread thread;

	private volatile WaitCallback workDelegate;

	private volatile object workParameter;

	private volatile Exception workException;

	private Semaphore workSemaphore;

	private Semaphore doneSemaphore;

	private Thread executingThread;

	private bool disposed;

	public static bool Enabled { get; set; }

	public BackgroundThreadCheckEventsCallback CheckEventsCallback { get; set; }

	public static BackgroundEngineThread Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new BackgroundEngineThread();
			}
			return instance;
		}
	}

	private BackgroundEngineThread()
	{
		if (Enabled)
		{
			thread = new Thread(ThreadLoop);
			thread.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
			thread.Name = "BackgroundEngineThread";
			thread.IsBackground = true;
			workSemaphore = new Semaphore(0, 1);
			doneSemaphore = new Semaphore(0, 1);
			thread.Start();
		}
	}

	public void DoWork(WaitCallback workCode, object parameter)
	{
		if (!Enabled || Thread.CurrentThread == executingThread)
		{
			workCode(parameter);
			return;
		}
		lock (this)
		{
			workDelegate = workCode;
			workParameter = parameter;
			workException = null;
			workSemaphore.Release();
			bool enableCallsOnMainThread = TelemetryFacade.EnableCallsOnMainThread;
			TelemetryFacade.EnableCallsOnMainThread = false;
			while (!doneSemaphore.WaitOne(50, exitContext: false))
			{
				try
				{
					if (CheckEventsCallback != null)
					{
						CheckEventsCallback();
					}
				}
				catch (Exception)
				{
				}
			}
			TelemetryFacade.EnableCallsOnMainThread = enableCallsOnMainThread;
			workDelegate = null;
			workParameter = null;
			if (workException != null)
			{
				throw workException;
			}
		}
	}

	public void DoWork(WorkFunction workCode)
	{
		DoWork(delegate
		{
			workCode();
		}, null);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	~BackgroundEngineThread()
	{
		Dispose(disposing: false);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && !disposed)
		{
			if (doneSemaphore != null)
			{
				doneSemaphore.Close();
			}
			if (workSemaphore != null)
			{
				workSemaphore.Close();
			}
			disposed = true;
		}
	}

	private void ThreadLoop()
	{
		CurrentGeminiThread.Type = GeminiThreadType.Background;
		while (true)
		{
			workSemaphore.WaitOne();
			try
			{
				Interlocked.Exchange(ref executingThread, Thread.CurrentThread);
				workDelegate(workParameter);
			}
			catch (Exception ex)
			{
				workException = ex;
			}
			finally
			{
				Interlocked.Exchange(ref executingThread, null);
				doneSemaphore.Release();
			}
		}
	}
}
