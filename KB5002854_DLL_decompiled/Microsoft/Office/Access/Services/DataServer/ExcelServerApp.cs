using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Hosting;
using Microsoft.Office.Access.Services.BackgroundTasks;
using Microsoft.Office.Access.Services.DataServer.Operations;
using Microsoft.Office.Access.Services.DataServer.WebService;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class ExcelServerApp
{
	internal enum UnusedItemManagerType
	{
		Memory,
		Count
	}

	private class UnusedItemManagerDescription
	{
		private string m_nameForTrace;

		private bool m_deferDispose;

		internal bool DeferDispose => m_deferDispose;

		internal string NameForTrace => m_nameForTrace;

		internal UnusedItemManagerDescription(string nameForTrace, bool deferDispose)
		{
			m_nameForTrace = nameForTrace;
			m_deferDispose = deferDispose;
		}
	}

	private const float MaxFunctioningHealthScore = 1000f;

	private const long HealthScoreCachingIntervalInTicks = 50000000L;

	internal static readonly Version AssemblyVersion = Assembly.GetExecutingAssembly().GetName().Version;

	private static ExcelServerApp s_theInstance = new ExcelServerApp();

	private UnusedItemManagerDescription[] m_unusedItemManagersDescription;

	private SessionManager m_sessionManager;

	private BackgroundTaskManager m_backgroundTaskManager;

	private RNGCryptoServiceProvider m_randomNumberGenerator;

	private RequestManager m_requestManager;

	private UnusedItemManager[] m_unusedItemManagers;

	private MemoryManager m_memoryManager;

	private OperationQueue m_globalOperationQueue;

	private PdhPerformanceCounter m_perfCounterForHealth;

	private SpinLock m_healthScoreLock = default(SpinLock);

	private float m_healthScore;

	private long m_healthScoreUpdateTimeStamp;

	private string m_ecsId;

	private bool m_closed;

	private ServerStateFlags m_serverStateFlags;

	private bool m_autoSaveClosesSession;

	private int m_autoSaveRequestsQueued;

	private ManualResetEvent m_autoSaveJobsCompleteEvent = new ManualResetEvent(initialState: false);

	internal static ExcelServerApp Instance => s_theInstance;

	internal OperationQueue GlobalOperationQueue => m_globalOperationQueue;

	internal string EcsId => m_ecsId;

	internal BackgroundTaskManager BackgroundTaskManager => m_backgroundTaskManager;

	internal MemoryManager MemoryManager => m_memoryManager;

	internal RNGCryptoServiceProvider RandomNumberGenerator => m_randomNumberGenerator;

	internal RequestManager RequestManager => m_requestManager;

	internal SessionManager SessionManager => m_sessionManager;

	internal UnusedItemManager UnusedMemoryItemManager => m_unusedItemManagers[0];

	internal bool InOrderlyShutdown => (m_serverStateFlags & ServerStateFlags.ShuttingDown) == ServerStateFlags.ShuttingDown;

	internal bool AutoSaveClosesSession => m_autoSaveClosesSession;

	internal ServerStateFlags ServerStateFlags => m_serverStateFlags;

	internal float HealthScore
	{
		get
		{
			bool lockTaken = false;
			if (m_healthScoreUpdateTimeStamp > DateTime.Now.Ticks - 50000000)
			{
				return m_healthScore;
			}
			m_healthScoreLock.TryEnter(ref lockTaken);
			if (lockTaken)
			{
				try
				{
					m_healthScoreUpdateTimeStamp = DateTime.Now.Ticks;
					if (MemoryManager.HasAvailableResources())
					{
						if (m_perfCounterForHealth == null)
						{
							m_healthScore = 0f;
						}
						else
						{
							try
							{
								m_healthScore = m_perfCounterForHealth.NextValue();
							}
							catch (InvalidOperationException ex)
							{
								ULS.SendTraceTag(37615042u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.HealthScore: Failed to read perf counter value. Exception: {0}", ex);
								m_healthScore = 0f;
							}
						}
					}
					else
					{
						m_healthScore = 10000f;
					}
					m_healthScoreUpdateTimeStamp = DateTime.Now.Ticks;
				}
				finally
				{
					m_healthScoreLock.Exit();
				}
			}
			return m_healthScore;
		}
	}

	private ExcelServerApp()
	{
		AppDomain.CurrentDomain.DomainUnload += Close;
		Credentials.Init();
		TryBlock tryBlock = delegate
		{
			AccessServerSettings.ApplicationName = Microsoft.Office.Access.Services.OM.ApplicationHost.SessionHostInstance.GetApplicationName();
			AccessServerSettings.EcsInitializeStartUpSettings();
			Initialize();
		};
		TryBlock tryBlock2 = tryBlock;
		CatchBlock catchBlock = delegate(Exception e)
		{
			HelperMethods.HandleShutdown(e, alreadyCalledWatson: true);
		};
		ULS.SendWatsonOnExceptionTag(78347u, UlsInformation.CalculationServer, "ExcelServerApp..ctor: An unhandled exception occurred during boot. Shutting down the server.", fRethrowException: true, tryBlock2, catchBlock, null);
	}

	internal static string CreateTempFilename(string extension)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Path.Combine(AccessServerSettings.EcsTempPathLocation, Guid.NewGuid().ToString()));
		if (!string.IsNullOrEmpty(extension))
		{
			stringBuilder.Append(extension);
		}
		return stringBuilder.ToString();
	}

	internal void OrderlyShutdown(bool takeDownProcess)
	{
		ULS.SendTraceTag(78349u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.OrderlyShutdown: Orderly-Shutdown sequence has been initiated.");
		try
		{
			TransitionServerToOrderlyShutdownState();
			TimeSpan timeSpan = TimeSpan.FromSeconds(600.0);
			TimeSpan timeSpan2 = TimeSpan.FromSeconds(200.0);
			TimeStamp start = new TimeStamp(stamp: true);
			MemoryManager.StalePeriodicCleanupInterval = TimeSpan.FromSeconds(5.0);
			if (timeSpan2 > timeSpan)
			{
				timeSpan2 = timeSpan;
			}
			SessionManager.ProcessSessions(ShutdownUntouchedNonEditSessionDelegate);
			bool flag = WaitForAllSessionsToGoAway(start, timeSpan2, killCleanEditSession: false);
			if (!flag)
			{
				ULS.SendTraceTag(78351u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.OrderlyShutdown: Modifying system so that all auto-saves also cause a shutdown of the session.");
				m_autoSaveClosesSession = true;
				ULS.SendTraceTag(78352u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.OrderlyShutdown: Forcing view sessions to close.");
				SessionManager.ProcessSessions(delegate(Session session)
				{
					if (!session.Site.IsEditMode && session.Site.EwrOwnedSession)
					{
						Operation operation = new SynchronousDelegateOperation(delegate(Operation operation2)
						{
							operation2.SessionSite.Session.SetUnresponsive();
							return (object)null;
						})
						{
							SessionSite = session.Site
						};
						session.Site.OperationQueue.QueueOperationAsync(null, null, operation, QueueOperationFlags.AutoDispose);
					}
				});
				flag = WaitForAllSessionsToGoAway(start, timeSpan, killCleanEditSession: true);
				if (!flag)
				{
					ULS.SendTraceTag(78353u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerApp.OrderlyShutdown: Could not get rid of all the sessions in the server. A rude shutdown will now commence. Sessions left in system: {0}", SessionManager.SessionCount);
					SessionManager.DumpSessions();
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException("Could not get rid of all sessions. Shutting down server.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78354u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ExcelServerApp.OrderlyShutdown: There was an exception when trying to shutdown in an orderly manner. Will now call Close. Error was: {0}", ex);
			Close(null, EventArgs.Empty);
			throw;
		}
		finally
		{
			ULS.SendTraceTag(78355u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.OrderlyShutdown: Orderly shutdown complete");
			if (takeDownProcess)
			{
				HelperMethods.KillProcess();
			}
		}
	}

	internal void TransitionServerToOrderlyShutdownState()
	{
		m_serverStateFlags |= ServerStateFlags.ShuttingDown;
	}

	internal void Close(object sender, EventArgs e)
	{
		if (m_closed)
		{
			return;
		}
		m_closed = true;
		ULS.SendTraceTag(78356u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerApp.Close: AppDomain shutdown initiated");
		ULS.SendTraceTag(78357u, UlsInformation.CalculationServer, ULSTraceLevel.High, "Reason for shutdown was: {0}", HostingEnvironment.ShutdownReason.ToString());
		TryBlock tryBlock = delegate
		{
			m_backgroundTaskManager.Stop();
			for (int i = 0; i < 1; i++)
			{
				m_unusedItemManagers[i].Evict(UnusedItemManager.EvictionMode.EvictStale);
			}
			AutoSaveAllSessions();
			m_sessionManager.Close();
			m_unusedItemManagers[0].Close();
			if (m_perfCounterForHealth != null)
			{
				m_perfCounterForHealth.Close();
				m_perfCounterForHealth.Dispose();
			}
			HelperMethods.SafeDispose(ref m_backgroundTaskManager);
		};
		CatchBlock catchBlock = delegate
		{
			HelperMethods.KillProcess();
		};
		ULS.SendWatsonOnExceptionTag(78358u, UlsInformation.CalculationServer, "ExcelServerApp.Close", fRethrowException: true, tryBlock, catchBlock, null);
		ULSEvent.eventAccSrvServiceStopped.Send();
		ULS.SendTraceTag(78359u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerApp.Close: Application shutdown complete");
	}

	private static void ShutdownCleanEditSessionDelegate(Session session)
	{
		if (session.Site.IsEditMode && !session.Dirty)
		{
			Operation operation = new SynchronousDelegateOperation(ShutdownCleanEditSessionsOperationDelegate);
			operation.SessionSite = session.Site;
			session.Site.OperationQueue.QueueOperationAsync(null, null, operation, QueueOperationFlags.AutoDispose);
		}
	}

	private static void ShutdownUntouchedNonEditSessionDelegate(Session session)
	{
		if (!session.Site.IsEditMode && session.Site.EwrOwnedSession && session.StateId <= 2)
		{
			Operation operation = new SynchronousDelegateOperation(ShutdownUntouchedNonEditSessionsOperationDelegate);
			operation.SessionSite = session.Site;
			session.Site.OperationQueue.QueueOperationAsync(null, null, operation, QueueOperationFlags.AutoDispose);
		}
	}

	private static object ShutdownCleanEditSessionsOperationDelegate(Operation operation)
	{
		Session session = operation.SessionSite.Session;
		if (!session.Dirty)
		{
			session.SetUnresponsive();
		}
		return null;
	}

	private static object ShutdownUntouchedNonEditSessionsOperationDelegate(Operation operation)
	{
		Session session = operation.SessionSite.Session;
		if (session.StateId <= 2)
		{
			session.SetUnresponsive();
		}
		return null;
	}

	private static void PreJitSensitiveMethods()
	{
		Type[] array = new Type[0];
		Type[] array2 = new Type[5]
		{
			typeof(ExcelServerThreadPool.ExecutionState),
			typeof(ExcelServiceBase),
			typeof(LocalThreadPool),
			typeof(ResourceManager),
			typeof(AccessServiceSoap)
		};
		Type[] array3 = array;
		foreach (Type type in array3)
		{
			PreJitAttribute.ProcessAssemblyByType(type);
		}
		Type[] array4 = array2;
		foreach (Type type2 in array4)
		{
			PreJitAttribute.ProcessMethodsInType(type2);
		}
	}

	private static void ClearTempPath()
	{
		string ecsTempPathLocation = AccessServerSettings.EcsTempPathLocation;
		ULS.SendTraceTag(78362u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.ClearTempPath: The Ecs temp path is set to: {0}", ecsTempPathLocation);
		try
		{
			if (Directory.Exists(ecsTempPathLocation))
			{
				ULS.SendTraceTag(78363u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.ClearTempPath: An Ecs temp path already exists, attempting to delete it.");
				Directory.Delete(ecsTempPathLocation, recursive: true);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78364u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerApp.ClearTempPath: Failed to delete existing temp path. Exception: {0}", ex);
		}
		try
		{
			if (!Directory.Exists(ecsTempPathLocation))
			{
				ULS.SendTraceTag(78365u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.ClearTempPath: Attempting to create the Ecs temp path.");
				Directory.CreateDirectory(ecsTempPathLocation);
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(78366u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerApp.ClearTempPath: Failed to create the Ecs temp path. Exception: {0}", ex3);
			throw;
		}
	}

	private bool WaitForAllSessionsToGoAway(TimeStamp start, TimeSpan forceAutoSaveCloseTimespan, bool killCleanEditSession)
	{
		int sessionCount = SessionManager.SessionCount;
		while (start.GetAge() < forceAutoSaveCloseTimespan)
		{
			ULS.SendTraceTag(78367u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerApp.OrderlyShutdown: Waiting for all sessions to go away. Still have {0} sessions active.", sessionCount);
			if (sessionCount == 0)
			{
				break;
			}
			if (killCleanEditSession)
			{
				SessionManager.ProcessSessions(ShutdownCleanEditSessionDelegate);
			}
			Thread.Sleep(5000);
			sessionCount = SessionManager.SessionCount;
		}
		return sessionCount == 0;
	}

	private void AutoSaveAllSessions()
	{
		List<Session> sessionsToAutoSave = new List<Session>();
		SessionManager.ProcessSessionDelegate operation = delegate(Session session)
		{
			if (session.DonePreparing && session.IsResponsive && session.SupportsAutoSave)
			{
				sessionsToAutoSave.Add(session);
			}
		};
		try
		{
			ULS.SendTraceTag(78368u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.Close: Auto-saving all Edit sessions.");
			SessionManager.ProcessSessions(operation);
			m_autoSaveRequestsQueued = sessionsToAutoSave.Count;
			foreach (Session item in sessionsToAutoSave)
			{
				SessionManager.AutoSaveThreadPool.QueueUserWorkItem(AutoSaveSessionJob, item, null);
			}
		}
		finally
		{
			if (m_autoSaveRequestsQueued > 0)
			{
				m_autoSaveJobsCompleteEvent.WaitOne();
			}
			ULS.SendTraceTag(78369u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerApp.Close: All auto-save threads are done. Continue with closing the app.");
			m_autoSaveJobsCompleteEvent.Close();
		}
	}

	private void AutoSaveSessionJob(object param)
	{
	}

	private void Initialize()
	{
		if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.ShowUserOnTrace))
		{
			ULS.OnSendTrace += ULS_OnSendTraceAddUser;
		}
		if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.ShowCallstackOnTrace))
		{
			ULS.OnSendTrace += ULS_OnSendTraceAddStack;
		}
		ULSEvent.eventAccSrvServiceStarting.Send();
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		if (!StringManager.Initialized)
		{
			ULS.SendTraceTag(78370u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ExcelServerApp.Initialize: The StringManager could not be initialized. This usually indicates that there are no resource assemblies (Microsoft.Office.Excel.Server.resources.dll) and/or this assembly does not have any fallback strings embedded in it.");
			throw new InvalidOperationException("The StringManager could not be initialized. This usually indicates that there are no resource assemblies (Microsoft.Office.Excel.Server.resources.dll) and/or this assembly does not have any fallback strings embedded in it.");
		}
		m_unusedItemManagersDescription = new UnusedItemManagerDescription[1]
		{
			new UnusedItemManagerDescription("Unused Memory Item Manager", deferDispose: false)
		};
		m_ecsId = Microsoft.Office.Access.Services.OM.ApplicationHost.SessionHost.GetLocalEcsServerId();
		ClearTempPath();
		RNGCryptoServiceProvider randomNumberGenerator = new RNGCryptoServiceProvider();
		BackgroundTaskManager backgroundTaskManager = new BackgroundTaskManager();
		SessionManager sessionManager = new SessionManager(this);
		RequestManager requestManager = new RequestManager(this);
		OperationQueue globalOperationQueue = new OperationQueue();
		UnusedItemManager[] unusedItemManagers = new UnusedItemManager[1];
		ExcelServerThreadPool.RegisterWithBackgroundTaskManager(backgroundTaskManager);
		PreJitSensitiveMethods();
		try
		{
			m_perfCounterForHealth = new PdhPerformanceCounter("ASP.NET " + RuntimeEnvironment.GetSystemVersion(), "Requests Queued");
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(78400u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "Failed to access the performance counters registry key. Make sure the process account has access to regkey: HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Perflib");
			throw;
		}
		catch (AccessViolationException ex2)
		{
			ULS.SendTraceTag(78401u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "Failed to access the performance counters registry key due to an AccessViolationException. If running on Windows 2008 SP1 server, please make sure QFE KB953290 is applied. Exception: {0}", ex2);
			throw;
		}
		catch (InvalidOperationException ex3)
		{
			ULS.SendTraceTag(37615043u, UlsInformation.CalculationServer, ULSTraceLevel.Monitorable, "Failed to access the performance counters due to an InvalidOperationException. Exception: {0}", ex3);
			m_perfCounterForHealth = null;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(78402u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "Unexpected exception occured while trying to access the performance counters registry key. Exception: {0}", ex4);
			throw;
		}
		m_randomNumberGenerator = randomNumberGenerator;
		m_sessionManager = sessionManager;
		m_requestManager = requestManager;
		m_backgroundTaskManager = backgroundTaskManager;
		m_unusedItemManagers = unusedItemManagers;
		m_globalOperationQueue = globalOperationQueue;
		m_sessionManager.Init();
		m_requestManager.Init();
		for (int i = 0; i < 1; i++)
		{
			UnusedItemManagerDescription unusedItemManagerDescription = m_unusedItemManagersDescription[i];
			UnusedItemManager unusedItemManager = (m_unusedItemManagers[i] = new UnusedItemManager());
			unusedItemManager.Init(unusedItemManagerDescription.NameForTrace);
			unusedItemManager.DeferredDispose = unusedItemManagerDescription.DeferDispose;
		}
		MemoryManager memoryManager = new MemoryManager();
		memoryManager.Init(this, m_unusedItemManagers[0], "Memory Manager", 5000, TaskModel.Dedicated);
		m_memoryManager = memoryManager;
		m_unusedItemManagers[0].SetResourceManager(m_memoryManager);
		backgroundTaskManager.RegisterTask("HealthPerfCounter", LogHealthInPerfCounters, TaskModel.Dedicated);
	}

	private void ULS_OnSendTraceAddUser(ref uint tagID, ref ULSCatBase categoryID, ref ULSTraceLevel level, ref string output)
	{
		if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.ShowUserOnTrace))
		{
			output = "[" + Thread.CurrentPrincipal.Identity.Name + ")" + output;
		}
	}

	private void ULS_OnSendTraceAddStack(ref uint tagID, ref ULSCatBase categoryID, ref ULSTraceLevel level, ref string output)
	{
		if (DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.ShowCallstackOnTrace))
		{
			StackTrace stack = new StackTrace(2, fNeedFileInfo: true);
			output = string.Concat(output, "[[[Originating stack is:", new HelperMethods.ExcelServerStackTracer(stack), "]]]");
		}
	}

	private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		try
		{
			ULS.SendExceptionTag(78403u, UlsInformation.CalculationServer, e.ExceptionObject as Exception, HelperMethods.WatsonErrorMessage, e.ExceptionObject);
			HelperMethods.HandleShutdown(e.ExceptionObject as Exception, alreadyCalledWatson: true);
		}
		catch
		{
		}
	}

	private TimeSpan LogHealthInPerfCounters()
	{
		int val = (int)HealthScore;
		val = Math.Min(val, 1000);
		PerfCounter.Set(PerfCounter.PerfCounterId.EsEcsCurrentHealth, val);
		return TimeSpan.FromSeconds(5.0);
	}
}
