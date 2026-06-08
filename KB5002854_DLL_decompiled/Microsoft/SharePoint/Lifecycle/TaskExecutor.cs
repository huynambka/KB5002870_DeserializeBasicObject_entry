using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle;

internal sealed class TaskExecutor
{
	private class AsyncWorkItem
	{
		private SPAppTask task;

		private AsyncDelegateTaskSuccess success;

		private SqlSession session;

		public SPAppTask Task => task;

		public AsyncDelegateTaskSuccess TaskSuccess => success;

		public SqlSession Session => session;

		public AsyncWorkItem(SPAppTask task, AsyncDelegateTaskSuccess success, SqlSession session)
		{
			this.task = task;
			this.success = success;
			this.session = session;
		}
	}

	private class DatabaseSessionThreadStartParameter
	{
		private SqlSession session;

		private SPContentDatabase contentDatabase;

		private int haltSuggestionIndex;

		public int HaltSuggestionIndex => haltSuggestionIndex;

		public SqlSession SqlSession => session;

		public SPContentDatabase ContentDatabase => contentDatabase;

		public DatabaseSessionThreadStartParameter(SqlSession session, SPContentDatabase contentDatabase, int haltSuggestionIndex)
		{
			this.session = session;
			this.contentDatabase = contentDatabase;
			this.haltSuggestionIndex = haltSuggestionIndex;
		}
	}

	private delegate void WorkItem();

	private delegate void CleanupWork();

	private delegate IEnumerable<WorkItem> WorkItemEnumerator(SqlSession session, SPContentDatabase contentDatabase);

	private class WakeWorkerThreadEventSet : IDisposable
	{
		private AutoResetEvent[] eventSet;

		public WakeWorkerThreadEventSet(int numberOfEvents)
		{
			eventSet = new AutoResetEvent[numberOfEvents];
			for (int i = 0; i < numberOfEvents; i++)
			{
				eventSet[i] = new AutoResetEvent(initialState: false);
			}
		}

		public void SetAll()
		{
			AutoResetEvent[] array = eventSet;
			foreach (AutoResetEvent autoResetEvent in array)
			{
				autoResetEvent.Set();
			}
		}

		public bool WaitOne(int index, int timeoutInMsec)
		{
			return eventSet[index].WaitOne(timeoutInMsec);
		}

		public void Dispose()
		{
			for (int i = 0; i < eventSet.Length; i++)
			{
				eventSet[i].Dispose();
			}
		}
	}

	private const int numberOfSynchronousWorkers = 4;

	private const int numberOfAsyncWorkers = 1;

	private bool haltOrderIssued;

	private AutoResetEvent checkIfShouldIssueHaltOrderEvent;

	private WakeWorkerThreadEventSet wakeupWorkerEvents;

	private static object haltSuggestionsLock = new object();

	private static bool[] haltSuggestions;

	private static object[] threadTaskPullLocks;

	private static Random rand = new Random();

	internal static int taskCheckInterval = 5000;

	internal static int asyncSleepTime = 20000;

	private object runTasksLock = new object();

	private List<AsyncWorkItem> asyncDelegatePool = new List<AsyncWorkItem>();

	private object addToAsyncDelegatePoolLock = new object();

	private List<AsyncWorkItem> addToAsyncDelegatePool = new List<AsyncWorkItem>();

	private List<AsyncWorkItem> removeFromAsyncDelegatePool = new List<AsyncWorkItem>();

	[ThreadStatic]
	private static int thisThreadHaltSuggestionsIndex;

	private static List<SPContentDatabase> priorityDatabases = new List<SPContentDatabase>();

	private static object priorityDatabasesLock = new object();

	private static List<SPContentDatabase> tempPriorityDatabases = new List<SPContentDatabase>();

	private static object tempPriorityDatabasesLock = new object();

	public void RunAllQueuedTasks(bool priorityOnly)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "TaskExecutor: RunAllQueuedTasks - priorityOnly '{0}'", new object[1] { priorityOnly })))
		{
			lock (runTasksLock)
			{
				if (priorityOnly)
				{
					ProcessPriorityDatabases();
					return;
				}
				bool flag;
				do
				{
					flag = false;
					List<SPContentDatabase> list = new List<SPContentDatabase>();
					SPFarm localOrThrow = SPFarm.LocalOrThrow;
					IEnumerable<SPWebService> enumerable = new SPPersistedTypeCollection<SPWebService>(localOrThrow);
					foreach (SPWebService item in enumerable)
					{
						foreach (SPWebApplication webApplication in item.WebApplications)
						{
							foreach (SPContentDatabase contentDatabase2 in webApplication.ContentDatabases)
							{
								list.Add(contentDatabase2);
							}
						}
					}
					SPContentDatabase[] array = list.ToArray();
					ULS.SendTraceTag(401859u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor found {0} content databases to work on.", array.Length);
					Shuffle(array);
					SPContentDatabase[] array2 = array;
					foreach (SPContentDatabase contentDatabase in array2)
					{
						flag = ProcessPriorityDatabases();
						if (flag)
						{
							ULS.SendTraceTag(2474112u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Resetting RunAllQueuedTasks because ProcessPriorityDatabases timed out.");
							break;
						}
						flag = ProcessDatabase(contentDatabase);
						if (flag)
						{
							ULS.SendTraceTag(2474113u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Resetting RunAllQueuedTasks because ProcessDatabase timed out.");
							break;
						}
					}
				}
				while (flag);
			}
		}
	}

	private bool ProcessPriorityDatabases()
	{
		bool flag = false;
		RefreshPriorityDatabases();
		while (priorityDatabases.Count != 0)
		{
			lock (priorityDatabasesLock)
			{
				foreach (SPContentDatabase priorityDatabase in priorityDatabases)
				{
					ULS.SendTraceTag(2143312u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor: ProcessPriorityDatabases - starting priority processing for {0}", priorityDatabase.Name);
					flag = ProcessDatabase(priorityDatabase);
					if (flag)
					{
						ULS.SendTraceTag(2474114u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "TaskExecutor: ProcessPriorityDatabases - database {0} exceeded the max halt order time.", priorityDatabase.Name);
					}
				}
			}
			ClearPriorityDatabases();
			RefreshPriorityDatabases();
		}
		return flag;
	}

	internal static void ForcePriorityDatabasesFlush()
	{
		RefreshPriorityDatabases();
		ClearPriorityDatabases();
	}

	private static void ClearPriorityDatabases()
	{
		lock (priorityDatabasesLock)
		{
			priorityDatabases.Clear();
		}
	}

	private static void RefreshPriorityDatabases()
	{
		lock (tempPriorityDatabasesLock)
		{
			lock (priorityDatabasesLock)
			{
				foreach (SPContentDatabase tempPriorityDatabase in tempPriorityDatabases)
				{
					bool flag = false;
					foreach (SPContentDatabase priorityDatabase in priorityDatabases)
					{
						if (tempPriorityDatabase.Id == priorityDatabase.Id)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						priorityDatabases.Add(tempPriorityDatabase);
					}
				}
				tempPriorityDatabases.Clear();
			}
		}
	}

	internal static void PrioritizeDatabase(Guid contentDatabaseId)
	{
		ULS.SendTraceTag(2143313u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor: PrioritizeDatabase - contentDatabaseId {0}", contentDatabaseId);
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		IEnumerable<SPWebService> enumerable = new SPPersistedTypeCollection<SPWebService>(localOrThrow);
		foreach (SPWebService item in enumerable)
		{
			foreach (SPWebApplication webApplication in item.WebApplications)
			{
				foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
				{
					if (contentDatabase.Id == contentDatabaseId)
					{
						PrioritizeDatabase(contentDatabase);
						return;
					}
				}
			}
		}
		ULS.SendTraceTag(2143315u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "TaskExecutor - PrioritizeDatabase: The database {0} does not exist.", contentDatabaseId);
	}

	internal static void PrioritizeDatabase(SPContentDatabase contentDatabase)
	{
		lock (tempPriorityDatabasesLock)
		{
			ULS.SendTraceTag(2143314u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor: PrioritizeDatabase - prioritizing database {0}", contentDatabase.Name);
			tempPriorityDatabases.Add(contentDatabase);
		}
	}

	private void MarkThisThreadDone()
	{
		ULS.SendTraceTag(2409242u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is marking itself done and signalling TaskExecutor to check if a haltOrder can be issued.", Thread.CurrentThread.ManagedThreadId);
		lock (haltSuggestionsLock)
		{
			haltSuggestions[thisThreadHaltSuggestionsIndex] = true;
		}
		checkIfShouldIssueHaltOrderEvent.Set();
	}

	private void MarkThisThreadNotDone()
	{
		ULS.SendTraceTag(2409243u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is marking itself NOT done.", Thread.CurrentThread.ManagedThreadId);
		lock (haltSuggestionsLock)
		{
			haltSuggestions[thisThreadHaltSuggestionsIndex] = false;
		}
	}

	private static void MarkAsyncWorkersNotDone()
	{
		lock (haltSuggestionsLock)
		{
			for (int i = 4; i < haltSuggestions.Length; i++)
			{
				haltSuggestions[i] = false;
			}
		}
	}

	private void MarkSyncWorkersNotDone()
	{
		ULS.SendTraceTag(2409244u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is marking all synchronous workers NOT done and signalling as many sleeping synchronous workers, if any, to wake up and check again for new work.", Thread.CurrentThread.ManagedThreadId);
		lock (haltSuggestionsLock)
		{
			for (int i = 0; i < 4; i++)
			{
				haltSuggestions[i] = false;
			}
			wakeupWorkerEvents.SetAll();
		}
		ULS.SendTraceTag(2487878u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} has finished marking all synchronous workers NOT done.", Thread.CurrentThread.ManagedThreadId);
	}

	private static bool AnyThreadSaysNoHalt()
	{
		return AnyThreadSaysNoHaltRecursive(0);
	}

	private static bool AnyThreadSaysNoHaltRecursive(int lockIndex)
	{
		if (lockIndex == threadTaskPullLocks.Length)
		{
			return AnyThreadSaysNoHaltBaseCase();
		}
		lock (threadTaskPullLocks[lockIndex])
		{
			return AnyThreadSaysNoHaltRecursive(lockIndex + 1);
		}
	}

	private static bool AnyThreadSaysNoHaltBaseCase()
	{
		lock (haltSuggestionsLock)
		{
			bool[] array = haltSuggestions;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i])
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool ProcessDatabase(SPContentDatabase contentDatabase)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "TaskExecutor: ProcessDatabase - contentDatabase '{0}'", new object[1] { contentDatabase.Name })))
		{
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase))
			{
				ULS.SendTraceTag(2373580u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "TaskExecutor - ProcessDatabase: Will not process {0} because SPContentDatabaseLock.CanProcessContentDatabase returned false.", contentDatabase.Name);
				return false;
			}
			SqlSession sqlSession = contentDatabase.SqlSession;
			string connectionStringForLogging = SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString);
			SprocWrappers.CheckForExpiredDownloads(sqlSession);
			ULS.SendTraceTag(1861403u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor checking for work in database {0}.", connectionStringForLogging);
			if (SprocWrappers.PeekIfWorkExists(sqlSession))
			{
				ULS.SendTraceTag(1861404u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor found work in database {0}.", connectionStringForLogging);
				bool result = false;
				haltSuggestions = new bool[5];
				threadTaskPullLocks = new object[5];
				for (int i = 0; i < threadTaskPullLocks.Length; i++)
				{
					threadTaskPullLocks[i] = new object();
				}
				haltOrderIssued = false;
				using (checkIfShouldIssueHaltOrderEvent = new AutoResetEvent(initialState: false))
				{
					using (wakeupWorkerEvents = new WakeWorkerThreadEventSet(5))
					{
						Thread[] array = new Thread[4];
						Thread thread = null;
						try
						{
							ULS.SendTraceTag(401860u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor will work on content database with connection string {0}.", connectionStringForLogging);
							for (int j = 0; j < 4; j++)
							{
								array[j] = new Thread(ExecuteTaskCycle);
								array[j].Name = string.Format(CultureInfo.InvariantCulture, "SyncWorker {0}", new object[1] { j });
								ULS.SendTraceTag(401861u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor will assign thread {1} to content database with connection string {0}.", connectionStringForLogging, array[j].ManagedThreadId);
								array[j].Start(new DatabaseSessionThreadStartParameter(sqlSession, contentDatabase, j));
								ULS.SendTraceTag(401862u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor has started thread {1} on content database with connection string {0}.", connectionStringForLogging, array[j].ManagedThreadId);
							}
							thread = new Thread(ExecuteAsyncDelegatePool);
							thread.Name = "AsyncWorker";
							ULS.SendTraceTag(791636u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor will assign thread {1} to content database with connection string {0} as an async worker.", connectionStringForLogging, thread.ManagedThreadId);
							thread.Start(new DatabaseSessionThreadStartParameter(sqlSession, contentDatabase, 4));
							ULS.SendTraceTag(791637u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor has started thread {1} on content database with connection string {0} as an async worker.", connectionStringForLogging, thread.ManagedThreadId);
							DateTime dateTime = DateTime.UtcNow.AddMinutes(10.0);
							while (AnyThreadSaysNoHalt())
							{
								ULS.SendTraceTag(2409245u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor waiting on a need to check for halt order.");
								TimeSpan timeSpan = dateTime.Subtract(DateTime.UtcNow);
								if (timeSpan < new TimeSpan(0L))
								{
									result = true;
									break;
								}
								checkIfShouldIssueHaltOrderEvent.WaitOne(timeSpan);
								ULS.SendTraceTag(2409246u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor was signalled to check for halt order.");
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(2433348u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "TaskExecutor encountered an exception while running worker threads:", ex.ToString());
							throw;
						}
						finally
						{
							haltOrderIssued = true;
							ULS.SendTraceTag(401863u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor has issued a haltOrder. Threads {1} should wrap up on content database with connection string {0}.", connectionStringForLogging, GetThreadWorkersString(array));
							wakeupWorkerEvents.SetAll();
							Thread[] array2 = array;
							foreach (Thread thread2 in array2)
							{
								ULS.SendTraceTag(401864u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor is joining thread {1} on content database with connection string {0}.", connectionStringForLogging, thread2.ManagedThreadId);
								thread2?.Join();
								ULS.SendTraceTag(401865u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor has joined thread {1} on content database with connection string {0}.", connectionStringForLogging, thread2.ManagedThreadId);
							}
							ULS.SendTraceTag(791638u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor is joining async thread {1} on content database with connection string {0}.", connectionStringForLogging, thread.ManagedThreadId);
							thread?.Join();
							ULS.SendTraceTag(791639u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor has joined joining async thread {1} on content database with connection string {0}.", connectionStringForLogging, thread.ManagedThreadId);
						}
					}
				}
				checkIfShouldIssueHaltOrderEvent = null;
				wakeupWorkerEvents = null;
				return result;
			}
			ULS.SendTraceTag(1861405u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor did not find work in database {0}.", connectionStringForLogging);
			return false;
		}
	}

	private static string GetThreadWorkersString(Thread[] workers)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (Thread thread in workers)
		{
			num++;
			stringBuilder.Append(thread.ManagedThreadId);
			if (num < workers.Length)
			{
				stringBuilder.Append(",");
			}
		}
		return stringBuilder.ToString();
	}

	internal static void Shuffle<T>(T[] input)
	{
		for (int num = input.Length - 1; num >= 1; num--)
		{
			int num2 = rand.Next(0, num + 1);
			T val = input[num2];
			input[num2] = input[num];
			input[num] = val;
		}
	}

	private void FinishTask(SqlSession session, SPAppTask t, TaskSuccess success)
	{
		if (success is AsyncDelegateTaskSuccess success2)
		{
			lock (addToAsyncDelegatePoolLock)
			{
				addToAsyncDelegatePool.Add(new AsyncWorkItem(t, success2, session));
			}
			MarkAsyncWorkersNotDone();
			return;
		}
		bool? success3 = success.GetSuccess();
		bool? flag = success3;
		if (flag != true && flag.HasValue && success.FailureReason != null)
		{
			SprocWrappers.AddAppInstanceErrorById(session, success.FailureReason.ToXml(), t.Task.SiteId, t.Task.AppInstanceId);
		}
		SprocWrappers.FinishTask(session, t, success3.Value);
		MarkSyncWorkersNotDone();
	}

	private void ExecuteAsyncDelegatePool(object sessionAsObject)
	{
		DatabaseSessionThreadStartParameter databaseSessionThreadStartParameter = sessionAsObject as DatabaseSessionThreadStartParameter;
		thisThreadHaltSuggestionsIndex = databaseSessionThreadStartParameter.HaltSuggestionIndex;
		SqlSession sqlSession = databaseSessionThreadStartParameter.SqlSession;
		SPContentDatabase contentDatabase = databaseSessionThreadStartParameter.ContentDatabase;
		ExecuteWorkWithHaltInterlock(GetAsyncDelegateWorkItemEnumerable, sqlSession, contentDatabase);
	}

	private IEnumerable<WorkItem> GetAsyncDelegateWorkItemEnumerable(SqlSession session, SPContentDatabase contentDatabase)
	{
		while (asyncDelegatePool.Count > 0 || addToAsyncDelegatePool.Count > 0)
		{
			lock (addToAsyncDelegatePoolLock)
			{
				asyncDelegatePool.AddRange(addToAsyncDelegatePool);
				addToAsyncDelegatePool.Clear();
			}
			foreach (AsyncWorkItem workItem in asyncDelegatePool)
			{
				yield return delegate
				{
					SPAppTask task = workItem.Task;
					if (task.Task.User != null && task.Task.User.UserToken != null && task.Task.User.UserToken.IsSystemAccount)
					{
						using (new SPSecurity.SPAppAllowRunAsSystemAccountScope())
						{
							DoAsyncTaskCore(session, workItem);
							return;
						}
					}
					DoAsyncTaskCore(session, workItem);
				};
			}
			foreach (AsyncWorkItem item in removeFromAsyncDelegatePool)
			{
				asyncDelegatePool.Remove(item);
			}
			removeFromAsyncDelegatePool.Clear();
			Thread.Sleep(asyncSleepTime);
		}
	}

	private void DoAsyncTaskCore(SqlSession session, AsyncWorkItem workItem)
	{
		SPAppTask task = workItem.Task;
		using (new SPAsyncThreadDiagnosticsContext(task.Task.JobId, ULSTraceLevel.Unexpected))
		{
			ULS.SendTraceTag(1115532u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Starting async followup for task {0} in job {1}", task.Task.DatabaseTaskId, task.Task.JobId);
			AsyncDelegateTaskSuccess taskSuccess = workItem.TaskSuccess;
			bool? flag;
			using (new TaskContext(task.Task, workItem.Session))
			{
				try
				{
					flag = taskSuccess.GetSuccess();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2167259u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Async followup for task {0} in job {1} threw an exception: {2}", task.Task.DatabaseTaskId, task.Task.JobId, ex.ToString());
					flag = false;
					SPAppInstanceErrorDetails currentError = SPAppInstanceErrorTracker.GetCurrentError(ex);
					SprocWrappers.AddAppInstanceErrorById(session, currentError.ToXml(), task.Task.SiteId, task.Task.AppInstanceId);
				}
			}
			if (flag.HasValue)
			{
				bool? flag2 = flag;
				if (flag2 != true && flag2.HasValue && taskSuccess.FailureReason != null)
				{
					SprocWrappers.AddAppInstanceErrorById(session, taskSuccess.FailureReason.ToXml(), task.Task.SiteId, task.Task.AppInstanceId);
				}
				SprocWrappers.FinishTask(session, task, flag.Value);
				MarkSyncWorkersNotDone();
				removeFromAsyncDelegatePool.Add(workItem);
			}
		}
	}

	private void ExecuteWorkWithHaltInterlock(WorkItemEnumerator getEnumerator, SqlSession session, SPContentDatabase contentDatabase)
	{
		Thread currentThread = Thread.CurrentThread;
		while (!haltOrderIssued)
		{
			ULS.SendTraceTag(401868u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Thread {0} does not see a halt order and is checking for a task.", currentThread.ManagedThreadId);
			try
			{
				IEnumerator<WorkItem> enumerator = getEnumerator(session, contentDatabase).GetEnumerator();
				while (true)
				{
					WorkItem current;
					lock (threadTaskPullLocks[thisThreadHaltSuggestionsIndex])
					{
						if (!enumerator.MoveNext())
						{
							break;
						}
						current = enumerator.Current;
						if (haltSuggestions[thisThreadHaltSuggestionsIndex])
						{
							ULS.SendTraceTag(401870u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} believed it was finished, but now does not.", currentThread.ManagedThreadId);
						}
						MarkThisThreadNotDone();
						goto IL_00c2;
					}
					IL_00c2:
					current();
					if (haltOrderIssued)
					{
						ULS.SendTraceTag(401874u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} will not check for another task because a haltOrder was issued.", currentThread.ManagedThreadId);
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(312970u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while creating MonitoredTaskExecution. {0}", ex.ToString());
			}
			finally
			{
				ULS.SendTraceTag(2487879u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is entering the finally block of ExecuteWorkWithHaltInterlock.", currentThread.ManagedThreadId);
				if (!haltSuggestions[thisThreadHaltSuggestionsIndex])
				{
					ULS.SendTraceTag(401875u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} did not believe it was finished, but now does.", currentThread.ManagedThreadId);
				}
				MarkThisThreadDone();
				if (wakeupWorkerEvents.WaitOne(thisThreadHaltSuggestionsIndex, taskCheckInterval))
				{
					if (haltOrderIssued)
					{
						ULS.SendTraceTag(2409247u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is responding to the halt order and waking up from its {1} msec sleep. TaskExecutor should terminate immediately following this.", currentThread.ManagedThreadId, taskCheckInterval);
					}
					else
					{
						ULS.SendTraceTag(2409248u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} has been asked to wake up and look for more work.", currentThread.ManagedThreadId);
					}
				}
				else
				{
					ULS.SendTraceTag(2409249u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} slept for {1} msec and no halt order has been issued so it is waking up to look for more work.", currentThread.ManagedThreadId, taskCheckInterval);
				}
			}
		}
	}

	private IEnumerable<WorkItem> GetSynchronousDelegateWorkItemEnumerable(SqlSession session, SPContentDatabase database)
	{
		SPAppTask t;
		bool foundTask = SprocWrappers.TryPullTask(session, out t);
		while (foundTask)
		{
			yield return delegate
			{
				using (new SPAsyncThreadDiagnosticsContext(t.Task.JobId, ULSTraceLevel.Unexpected))
				{
					Thread currentThread = Thread.CurrentThread;
					MonitoredTaskExecution monitoredTaskExecution = new MonitoredTaskExecution(t, session, database);
					ULS.SendTraceTag(401871u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Thread {0} is starting its task.", currentThread.ManagedThreadId);
					TaskSuccess taskSuccess = monitoredTaskExecution.Run();
					ULS.SendTraceTag(401872u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Thread {0} completed its task.", currentThread.ManagedThreadId);
					FinishTask(session, t, taskSuccess);
					ULS.SendTraceTag(401873u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Thread {0} reported success = {1}.", currentThread.ManagedThreadId, taskSuccess);
				}
			};
			foundTask = SprocWrappers.TryPullTask(session, out t);
		}
	}

	private void ExecuteTaskCycle(object parameterObject)
	{
		DatabaseSessionThreadStartParameter databaseSessionThreadStartParameter = parameterObject as DatabaseSessionThreadStartParameter;
		thisThreadHaltSuggestionsIndex = databaseSessionThreadStartParameter.HaltSuggestionIndex;
		SqlSession sqlSession = databaseSessionThreadStartParameter.SqlSession;
		SPContentDatabase contentDatabase = databaseSessionThreadStartParameter.ContentDatabase;
		ExecuteWorkWithHaltInterlock(GetSynchronousDelegateWorkItemEnumerable, sqlSession, contentDatabase);
	}
}
