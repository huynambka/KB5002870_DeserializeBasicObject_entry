using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006D7 RID: 1751
	internal sealed class TaskExecutor
	{
		// Token: 0x06004489 RID: 17545 RVA: 0x0021C008 File Offset: 0x0021A208
		public void RunAllQueuedTasks(bool priorityOnly)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "TaskExecutor: RunAllQueuedTasks - priorityOnly '{0}'", new object[] { priorityOnly })))
			{
				lock (this.runTasksLock)
				{
					if (priorityOnly)
					{
						this.ProcessPriorityDatabases();
					}
					else
					{
						bool flag2;
						do
						{
							flag2 = false;
							List<SPContentDatabase> list = new List<SPContentDatabase>();
							SPFarm localOrThrow = SPFarm.LocalOrThrow;
							IEnumerable<SPWebService> enumerable = new SPPersistedTypeCollection<SPWebService>(localOrThrow);
							foreach (SPWebService spwebService in enumerable)
							{
								foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
								{
									foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
									{
										list.Add(spcontentDatabase);
									}
								}
							}
							SPContentDatabase[] array = list.ToArray();
							ULS.SendTraceTag(401859U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor found {0} content databases to work on.", new object[] { array.Length });
							TaskExecutor.Shuffle<SPContentDatabase>(array);
							foreach (SPContentDatabase spcontentDatabase2 in array)
							{
								flag2 = this.ProcessPriorityDatabases();
								if (flag2)
								{
									ULS.SendTraceTag(2474112U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Resetting RunAllQueuedTasks because ProcessPriorityDatabases timed out.");
									break;
								}
								flag2 = this.ProcessDatabase(spcontentDatabase2);
								if (flag2)
								{
									ULS.SendTraceTag(2474113U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Resetting RunAllQueuedTasks because ProcessDatabase timed out.");
									break;
								}
							}
						}
						while (flag2);
					}
				}
			}
		}

		// Token: 0x0600448A RID: 17546 RVA: 0x0021C248 File Offset: 0x0021A448
		private bool ProcessPriorityDatabases()
		{
			bool flag = false;
			TaskExecutor.RefreshPriorityDatabases();
			while (TaskExecutor.priorityDatabases.Count != 0)
			{
				lock (TaskExecutor.priorityDatabasesLock)
				{
					foreach (SPContentDatabase spcontentDatabase in TaskExecutor.priorityDatabases)
					{
						ULS.SendTraceTag(2143312U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor: ProcessPriorityDatabases - starting priority processing for {0}", new object[] { spcontentDatabase.Name });
						flag = this.ProcessDatabase(spcontentDatabase);
						if (flag)
						{
							ULS.SendTraceTag(2474114U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "TaskExecutor: ProcessPriorityDatabases - database {0} exceeded the max halt order time.", new object[] { spcontentDatabase.Name });
						}
					}
				}
				TaskExecutor.ClearPriorityDatabases();
				TaskExecutor.RefreshPriorityDatabases();
			}
			return flag;
		}

		// Token: 0x0600448B RID: 17547 RVA: 0x0021C344 File Offset: 0x0021A544
		internal static void ForcePriorityDatabasesFlush()
		{
			TaskExecutor.RefreshPriorityDatabases();
			TaskExecutor.ClearPriorityDatabases();
		}

		// Token: 0x0600448C RID: 17548 RVA: 0x0021C350 File Offset: 0x0021A550
		private static void ClearPriorityDatabases()
		{
			lock (TaskExecutor.priorityDatabasesLock)
			{
				TaskExecutor.priorityDatabases.Clear();
			}
		}

		// Token: 0x0600448D RID: 17549 RVA: 0x0021C394 File Offset: 0x0021A594
		private static void RefreshPriorityDatabases()
		{
			lock (TaskExecutor.tempPriorityDatabasesLock)
			{
				lock (TaskExecutor.priorityDatabasesLock)
				{
					foreach (SPContentDatabase spcontentDatabase in TaskExecutor.tempPriorityDatabases)
					{
						bool flag3 = false;
						foreach (SPContentDatabase spcontentDatabase2 in TaskExecutor.priorityDatabases)
						{
							if (spcontentDatabase.Id == spcontentDatabase2.Id)
							{
								flag3 = true;
								break;
							}
						}
						if (!flag3)
						{
							TaskExecutor.priorityDatabases.Add(spcontentDatabase);
						}
					}
					TaskExecutor.tempPriorityDatabases.Clear();
				}
			}
		}

		// Token: 0x0600448E RID: 17550 RVA: 0x0021C4A4 File Offset: 0x0021A6A4
		internal static void PrioritizeDatabase(Guid contentDatabaseId)
		{
			ULS.SendTraceTag(2143313U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor: PrioritizeDatabase - contentDatabaseId {0}", new object[] { contentDatabaseId });
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			IEnumerable<SPWebService> enumerable = new SPPersistedTypeCollection<SPWebService>(localOrThrow);
			foreach (SPWebService spwebService in enumerable)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
					{
						if (spcontentDatabase.Id == contentDatabaseId)
						{
							TaskExecutor.PrioritizeDatabase(spcontentDatabase);
							return;
						}
					}
				}
			}
			ULS.SendTraceTag(2143315U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "TaskExecutor - PrioritizeDatabase: The database {0} does not exist.", new object[] { contentDatabaseId });
		}

		// Token: 0x0600448F RID: 17551 RVA: 0x0021C5DC File Offset: 0x0021A7DC
		internal static void PrioritizeDatabase(SPContentDatabase contentDatabase)
		{
			lock (TaskExecutor.tempPriorityDatabasesLock)
			{
				ULS.SendTraceTag(2143314U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor: PrioritizeDatabase - prioritizing database {0}", new object[] { contentDatabase.Name });
				TaskExecutor.tempPriorityDatabases.Add(contentDatabase);
			}
		}

		// Token: 0x06004490 RID: 17552 RVA: 0x0021C648 File Offset: 0x0021A848
		private void MarkThisThreadDone()
		{
			ULS.SendTraceTag(2409242U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is marking itself done and signalling TaskExecutor to check if a haltOrder can be issued.", new object[] { Thread.CurrentThread.ManagedThreadId });
			lock (TaskExecutor.haltSuggestionsLock)
			{
				TaskExecutor.haltSuggestions[TaskExecutor.thisThreadHaltSuggestionsIndex] = true;
			}
			this.checkIfShouldIssueHaltOrderEvent.Set();
		}

		// Token: 0x06004491 RID: 17553 RVA: 0x0021C6CC File Offset: 0x0021A8CC
		private void MarkThisThreadNotDone()
		{
			ULS.SendTraceTag(2409243U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is marking itself NOT done.", new object[] { Thread.CurrentThread.ManagedThreadId });
			lock (TaskExecutor.haltSuggestionsLock)
			{
				TaskExecutor.haltSuggestions[TaskExecutor.thisThreadHaltSuggestionsIndex] = false;
			}
		}

		// Token: 0x06004492 RID: 17554 RVA: 0x0021C744 File Offset: 0x0021A944
		private static void MarkAsyncWorkersNotDone()
		{
			lock (TaskExecutor.haltSuggestionsLock)
			{
				for (int i = 4; i < TaskExecutor.haltSuggestions.Length; i++)
				{
					TaskExecutor.haltSuggestions[i] = false;
				}
			}
		}

		// Token: 0x06004493 RID: 17555 RVA: 0x0021C798 File Offset: 0x0021A998
		private void MarkSyncWorkersNotDone()
		{
			ULS.SendTraceTag(2409244U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is marking all synchronous workers NOT done and signalling as many sleeping synchronous workers, if any, to wake up and check again for new work.", new object[] { Thread.CurrentThread.ManagedThreadId });
			lock (TaskExecutor.haltSuggestionsLock)
			{
				for (int i = 0; i < 4; i++)
				{
					TaskExecutor.haltSuggestions[i] = false;
				}
				this.wakeupWorkerEvents.SetAll();
			}
			ULS.SendTraceTag(2487878U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} has finished marking all synchronous workers NOT done.", new object[] { Thread.CurrentThread.ManagedThreadId });
		}

		// Token: 0x06004494 RID: 17556 RVA: 0x0021C854 File Offset: 0x0021AA54
		private static bool AnyThreadSaysNoHalt()
		{
			return TaskExecutor.AnyThreadSaysNoHaltRecursive(0);
		}

		// Token: 0x06004495 RID: 17557 RVA: 0x0021C85C File Offset: 0x0021AA5C
		private static bool AnyThreadSaysNoHaltRecursive(int lockIndex)
		{
			if (lockIndex == TaskExecutor.threadTaskPullLocks.Length)
			{
				return TaskExecutor.AnyThreadSaysNoHaltBaseCase();
			}
			bool flag2;
			lock (TaskExecutor.threadTaskPullLocks[lockIndex])
			{
				flag2 = TaskExecutor.AnyThreadSaysNoHaltRecursive(lockIndex + 1);
			}
			return flag2;
		}

		// Token: 0x06004496 RID: 17558 RVA: 0x0021C8B4 File Offset: 0x0021AAB4
		private static bool AnyThreadSaysNoHaltBaseCase()
		{
			lock (TaskExecutor.haltSuggestionsLock)
			{
				bool[] array = TaskExecutor.haltSuggestions;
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

		// Token: 0x06004497 RID: 17559 RVA: 0x0021C918 File Offset: 0x0021AB18
		private bool ProcessDatabase(SPContentDatabase contentDatabase)
		{
			bool flag;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "TaskExecutor: ProcessDatabase - contentDatabase '{0}'", new object[] { contentDatabase.Name })))
			{
				if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase))
				{
					ULS.SendTraceTag(2373580U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "TaskExecutor - ProcessDatabase: Will not process {0} because SPContentDatabaseLock.CanProcessContentDatabase returned false.", new object[] { contentDatabase.Name });
					flag = false;
				}
				else
				{
					SqlSession sqlSession = contentDatabase.SqlSession;
					string connectionStringForLogging = SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString);
					SprocWrappers.CheckForExpiredDownloads(sqlSession);
					ULS.SendTraceTag(1861403U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor checking for work in database {0}.", new object[] { connectionStringForLogging });
					if (SprocWrappers.PeekIfWorkExists(sqlSession))
					{
						ULS.SendTraceTag(1861404U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor found work in database {0}.", new object[] { connectionStringForLogging });
						bool flag2 = false;
						TaskExecutor.haltSuggestions = new bool[5];
						TaskExecutor.threadTaskPullLocks = new object[5];
						for (int i = 0; i < TaskExecutor.threadTaskPullLocks.Length; i++)
						{
							TaskExecutor.threadTaskPullLocks[i] = new object();
						}
						this.haltOrderIssued = false;
						using (this.checkIfShouldIssueHaltOrderEvent = new AutoResetEvent(false))
						{
							using (this.wakeupWorkerEvents = new TaskExecutor.WakeWorkerThreadEventSet(5))
							{
								Thread[] array = new Thread[4];
								Thread thread = null;
								try
								{
									ULS.SendTraceTag(401860U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor will work on content database with connection string {0}.", new object[] { connectionStringForLogging });
									for (int j = 0; j < 4; j++)
									{
										array[j] = new Thread(new ParameterizedThreadStart(this.ExecuteTaskCycle));
										array[j].Name = string.Format(CultureInfo.InvariantCulture, "SyncWorker {0}", new object[] { j });
										ULS.SendTraceTag(401861U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor will assign thread {1} to content database with connection string {0}.", new object[]
										{
											connectionStringForLogging,
											array[j].ManagedThreadId
										});
										array[j].Start(new TaskExecutor.DatabaseSessionThreadStartParameter(sqlSession, contentDatabase, j));
										ULS.SendTraceTag(401862U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor has started thread {1} on content database with connection string {0}.", new object[]
										{
											connectionStringForLogging,
											array[j].ManagedThreadId
										});
									}
									thread = new Thread(new ParameterizedThreadStart(this.ExecuteAsyncDelegatePool));
									thread.Name = "AsyncWorker";
									ULS.SendTraceTag(791636U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor will assign thread {1} to content database with connection string {0} as an async worker.", new object[] { connectionStringForLogging, thread.ManagedThreadId });
									thread.Start(new TaskExecutor.DatabaseSessionThreadStartParameter(sqlSession, contentDatabase, 4));
									ULS.SendTraceTag(791637U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor has started thread {1} on content database with connection string {0} as an async worker.", new object[] { connectionStringForLogging, thread.ManagedThreadId });
									DateTime dateTime = DateTime.UtcNow.AddMinutes(10.0);
									while (TaskExecutor.AnyThreadSaysNoHalt())
									{
										ULS.SendTraceTag(2409245U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor waiting on a need to check for halt order.");
										TimeSpan timeSpan = dateTime.Subtract(DateTime.UtcNow);
										if (timeSpan < new TimeSpan(0L))
										{
											flag2 = true;
											break;
										}
										this.checkIfShouldIssueHaltOrderEvent.WaitOne(timeSpan);
										ULS.SendTraceTag(2409246U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor was signalled to check for halt order.");
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(2433348U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "TaskExecutor encountered an exception while running worker threads:", new object[] { ex.ToString() });
									throw;
								}
								finally
								{
									this.haltOrderIssued = true;
									ULS.SendTraceTag(401863U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "TaskExecutor has issued a haltOrder. Threads {1} should wrap up on content database with connection string {0}.", new object[]
									{
										connectionStringForLogging,
										TaskExecutor.GetThreadWorkersString(array)
									});
									this.wakeupWorkerEvents.SetAll();
									foreach (Thread thread2 in array)
									{
										ULS.SendTraceTag(401864U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor is joining thread {1} on content database with connection string {0}.", new object[] { connectionStringForLogging, thread2.ManagedThreadId });
										if (thread2 != null)
										{
											thread2.Join();
										}
										ULS.SendTraceTag(401865U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor has joined thread {1} on content database with connection string {0}.", new object[] { connectionStringForLogging, thread2.ManagedThreadId });
									}
									ULS.SendTraceTag(791638U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor is joining async thread {1} on content database with connection string {0}.", new object[] { connectionStringForLogging, thread.ManagedThreadId });
									if (thread != null)
									{
										thread.Join();
									}
									ULS.SendTraceTag(791639U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor has joined joining async thread {1} on content database with connection string {0}.", new object[] { connectionStringForLogging, thread.ManagedThreadId });
								}
							}
						}
						this.checkIfShouldIssueHaltOrderEvent = null;
						this.wakeupWorkerEvents = null;
						flag = flag2;
					}
					else
					{
						ULS.SendTraceTag(1861405U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "TaskExecutor did not find work in database {0}.", new object[] { connectionStringForLogging });
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x0021CEEC File Offset: 0x0021B0EC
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

		// Token: 0x06004499 RID: 17561 RVA: 0x0021CF44 File Offset: 0x0021B144
		internal static void Shuffle<T>(T[] input)
		{
			for (int i = input.Length - 1; i >= 1; i--)
			{
				int num = TaskExecutor.rand.Next(0, i + 1);
				T t = input[num];
				input[num] = input[i];
				input[i] = t;
			}
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x0021CF90 File Offset: 0x0021B190
		private void FinishTask(SqlSession session, SPAppTask t, TaskSuccess success)
		{
			AsyncDelegateTaskSuccess asyncDelegateTaskSuccess = success as AsyncDelegateTaskSuccess;
			if (asyncDelegateTaskSuccess != null)
			{
				lock (this.addToAsyncDelegatePoolLock)
				{
					this.addToAsyncDelegatePool.Add(new TaskExecutor.AsyncWorkItem(t, asyncDelegateTaskSuccess, session));
				}
				TaskExecutor.MarkAsyncWorkersNotDone();
				return;
			}
			bool? success2 = success.GetSuccess();
			if (success2 == false && success.FailureReason != null)
			{
				SprocWrappers.AddAppInstanceErrorById(session, success.FailureReason.ToXml(), t.Task.SiteId, t.Task.AppInstanceId);
			}
			SprocWrappers.FinishTask(session, t, success2.Value);
			this.MarkSyncWorkersNotDone();
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x0021D050 File Offset: 0x0021B250
		private void ExecuteAsyncDelegatePool(object sessionAsObject)
		{
			TaskExecutor.DatabaseSessionThreadStartParameter databaseSessionThreadStartParameter = sessionAsObject as TaskExecutor.DatabaseSessionThreadStartParameter;
			TaskExecutor.thisThreadHaltSuggestionsIndex = databaseSessionThreadStartParameter.HaltSuggestionIndex;
			SqlSession sqlSession = databaseSessionThreadStartParameter.SqlSession;
			SPContentDatabase contentDatabase = databaseSessionThreadStartParameter.ContentDatabase;
			this.ExecuteWorkWithHaltInterlock(new TaskExecutor.WorkItemEnumerator(this.GetAsyncDelegateWorkItemEnumerable), sqlSession, contentDatabase);
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x0021D494 File Offset: 0x0021B694
		private IEnumerable<TaskExecutor.WorkItem> GetAsyncDelegateWorkItemEnumerable(SqlSession session, SPContentDatabase contentDatabase)
		{
			while (this.asyncDelegatePool.Count > 0 || this.addToAsyncDelegatePool.Count > 0)
			{
				lock (this.addToAsyncDelegatePoolLock)
				{
					this.asyncDelegatePool.AddRange(this.addToAsyncDelegatePool);
					this.addToAsyncDelegatePool.Clear();
				}
				using (List<TaskExecutor.AsyncWorkItem>.Enumerator enumerator = this.asyncDelegatePool.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TaskExecutor.AsyncWorkItem workItem = enumerator.Current;
						yield return delegate
						{
							SPAppTask task = workItem.Task;
							if (task.Task.User != null && task.Task.User.UserToken != null && task.Task.User.UserToken.IsSystemAccount)
							{
								using (new SPSecurity.SPAppAllowRunAsSystemAccountScope())
								{
									this.DoAsyncTaskCore(session, workItem);
									return;
								}
							}
							this.DoAsyncTaskCore(session, workItem);
						};
					}
				}
				foreach (TaskExecutor.AsyncWorkItem asyncWorkItem in this.removeFromAsyncDelegatePool)
				{
					this.asyncDelegatePool.Remove(asyncWorkItem);
				}
				this.removeFromAsyncDelegatePool.Clear();
				Thread.Sleep(TaskExecutor.asyncSleepTime);
			}
			yield break;
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x0021D4B8 File Offset: 0x0021B6B8
		private void DoAsyncTaskCore(SqlSession session, TaskExecutor.AsyncWorkItem workItem)
		{
			SPAppTask task = workItem.Task;
			using (new SPAsyncThreadDiagnosticsContext(task.Task.JobId, ULSTraceLevel.Unexpected))
			{
				ULS.SendTraceTag(1115532U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Starting async followup for task {0} in job {1}", new object[]
				{
					task.Task.DatabaseTaskId,
					task.Task.JobId
				});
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
						ULS.SendTraceTag(2167259U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Async followup for task {0} in job {1} threw an exception: {2}", new object[]
						{
							task.Task.DatabaseTaskId,
							task.Task.JobId,
							ex.ToString()
						});
						flag = new bool?(false);
						SPAppInstanceErrorDetails currentError = SPAppInstanceErrorTracker.GetCurrentError(ex);
						SprocWrappers.AddAppInstanceErrorById(session, currentError.ToXml(), task.Task.SiteId, task.Task.AppInstanceId);
					}
				}
				if (flag != null)
				{
					if (flag == false && taskSuccess.FailureReason != null)
					{
						SprocWrappers.AddAppInstanceErrorById(session, taskSuccess.FailureReason.ToXml(), task.Task.SiteId, task.Task.AppInstanceId);
					}
					SprocWrappers.FinishTask(session, task, flag.Value);
					this.MarkSyncWorkersNotDone();
					this.removeFromAsyncDelegatePool.Add(workItem);
				}
			}
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x0021D6B0 File Offset: 0x0021B8B0
		private void ExecuteWorkWithHaltInterlock(TaskExecutor.WorkItemEnumerator getEnumerator, SqlSession session, SPContentDatabase contentDatabase)
		{
			Thread currentThread = Thread.CurrentThread;
			while (!this.haltOrderIssued)
			{
				ULS.SendTraceTag(401868U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Thread {0} does not see a halt order and is checking for a task.", new object[] { currentThread.ManagedThreadId });
				try
				{
					IEnumerator<TaskExecutor.WorkItem> enumerator = getEnumerator(session, contentDatabase).GetEnumerator();
					do
					{
						TaskExecutor.WorkItem workItem;
						lock (TaskExecutor.threadTaskPullLocks[TaskExecutor.thisThreadHaltSuggestionsIndex])
						{
							if (!enumerator.MoveNext())
							{
								goto IL_0102;
							}
							workItem = enumerator.Current;
							if (TaskExecutor.haltSuggestions[TaskExecutor.thisThreadHaltSuggestionsIndex])
							{
								ULS.SendTraceTag(401870U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} believed it was finished, but now does not.", new object[] { currentThread.ManagedThreadId });
							}
							this.MarkThisThreadNotDone();
						}
						workItem();
					}
					while (!this.haltOrderIssued);
					ULS.SendTraceTag(401874U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} will not check for another task because a haltOrder was issued.", new object[] { currentThread.ManagedThreadId });
					IL_0102:;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(312970U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while creating MonitoredTaskExecution. {0}", new object[] { ex.ToString() });
				}
				finally
				{
					ULS.SendTraceTag(2487879U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is entering the finally block of ExecuteWorkWithHaltInterlock.", new object[] { currentThread.ManagedThreadId });
					if (!TaskExecutor.haltSuggestions[TaskExecutor.thisThreadHaltSuggestionsIndex])
					{
						ULS.SendTraceTag(401875U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} did not believe it was finished, but now does.", new object[] { currentThread.ManagedThreadId });
					}
					this.MarkThisThreadDone();
					if (this.wakeupWorkerEvents.WaitOne(TaskExecutor.thisThreadHaltSuggestionsIndex, TaskExecutor.taskCheckInterval))
					{
						if (this.haltOrderIssued)
						{
							ULS.SendTraceTag(2409247U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} is responding to the halt order and waking up from its {1} msec sleep. TaskExecutor should terminate immediately following this.", new object[]
							{
								currentThread.ManagedThreadId,
								TaskExecutor.taskCheckInterval
							});
						}
						else
						{
							ULS.SendTraceTag(2409248U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} has been asked to wake up and look for more work.", new object[] { currentThread.ManagedThreadId });
						}
					}
					else
					{
						ULS.SendTraceTag(2409249U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Thread {0} slept for {1} msec and no halt order has been issued so it is waking up to look for more work.", new object[]
						{
							currentThread.ManagedThreadId,
							TaskExecutor.taskCheckInterval
						});
					}
				}
			}
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x0021DC70 File Offset: 0x0021BE70
		private IEnumerable<TaskExecutor.WorkItem> GetSynchronousDelegateWorkItemEnumerable(SqlSession session, SPContentDatabase database)
		{
			TaskExecutor.<>c__DisplayClass1c CS$<>8__locals1 = new TaskExecutor.<>c__DisplayClass1c();
			CS$<>8__locals1.session = session;
			CS$<>8__locals1.database = database;
			CS$<>8__locals1.<>4__this = this;
			SPAppTask t;
			bool foundTask = SprocWrappers.TryPullTask(CS$<>8__locals1.session, out t);
			while (foundTask)
			{
				yield return delegate
				{
					using (new SPAsyncThreadDiagnosticsContext(t.Task.JobId, ULSTraceLevel.Unexpected))
					{
						Thread currentThread = Thread.CurrentThread;
						MonitoredTaskExecution monitoredTaskExecution = new MonitoredTaskExecution(t, CS$<>8__locals1.session, CS$<>8__locals1.database);
						ULS.SendTraceTag(401871U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Thread {0} is starting its task.", new object[] { currentThread.ManagedThreadId });
						TaskSuccess taskSuccess = monitoredTaskExecution.Run();
						ULS.SendTraceTag(401872U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Thread {0} completed its task.", new object[] { currentThread.ManagedThreadId });
						CS$<>8__locals1.<>4__this.FinishTask(CS$<>8__locals1.session, t, taskSuccess);
						ULS.SendTraceTag(401873U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Thread {0} reported success = {1}.", new object[] { currentThread.ManagedThreadId, taskSuccess });
					}
				};
				foundTask = SprocWrappers.TryPullTask(CS$<>8__locals1.session, out t);
			}
			yield break;
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x0021DC9C File Offset: 0x0021BE9C
		private void ExecuteTaskCycle(object parameterObject)
		{
			TaskExecutor.DatabaseSessionThreadStartParameter databaseSessionThreadStartParameter = parameterObject as TaskExecutor.DatabaseSessionThreadStartParameter;
			TaskExecutor.thisThreadHaltSuggestionsIndex = databaseSessionThreadStartParameter.HaltSuggestionIndex;
			SqlSession sqlSession = databaseSessionThreadStartParameter.SqlSession;
			SPContentDatabase contentDatabase = databaseSessionThreadStartParameter.ContentDatabase;
			this.ExecuteWorkWithHaltInterlock(new TaskExecutor.WorkItemEnumerator(this.GetSynchronousDelegateWorkItemEnumerable), sqlSession, contentDatabase);
		}

		// Token: 0x04002B81 RID: 11137
		private const int numberOfSynchronousWorkers = 4;

		// Token: 0x04002B82 RID: 11138
		private const int numberOfAsyncWorkers = 1;

		// Token: 0x04002B83 RID: 11139
		private bool haltOrderIssued;

		// Token: 0x04002B84 RID: 11140
		private AutoResetEvent checkIfShouldIssueHaltOrderEvent;

		// Token: 0x04002B85 RID: 11141
		private TaskExecutor.WakeWorkerThreadEventSet wakeupWorkerEvents;

		// Token: 0x04002B86 RID: 11142
		private static object haltSuggestionsLock = new object();

		// Token: 0x04002B87 RID: 11143
		private static bool[] haltSuggestions;

		// Token: 0x04002B88 RID: 11144
		private static object[] threadTaskPullLocks;

		// Token: 0x04002B89 RID: 11145
		private static Random rand = new Random();

		// Token: 0x04002B8A RID: 11146
		internal static int taskCheckInterval = 5000;

		// Token: 0x04002B8B RID: 11147
		internal static int asyncSleepTime = 20000;

		// Token: 0x04002B8C RID: 11148
		private object runTasksLock = new object();

		// Token: 0x04002B8D RID: 11149
		private List<TaskExecutor.AsyncWorkItem> asyncDelegatePool = new List<TaskExecutor.AsyncWorkItem>();

		// Token: 0x04002B8E RID: 11150
		private object addToAsyncDelegatePoolLock = new object();

		// Token: 0x04002B8F RID: 11151
		private List<TaskExecutor.AsyncWorkItem> addToAsyncDelegatePool = new List<TaskExecutor.AsyncWorkItem>();

		// Token: 0x04002B90 RID: 11152
		private List<TaskExecutor.AsyncWorkItem> removeFromAsyncDelegatePool = new List<TaskExecutor.AsyncWorkItem>();

		// Token: 0x04002B91 RID: 11153
		[ThreadStatic]
		private static int thisThreadHaltSuggestionsIndex;

		// Token: 0x04002B92 RID: 11154
		private static List<SPContentDatabase> priorityDatabases = new List<SPContentDatabase>();

		// Token: 0x04002B93 RID: 11155
		private static object priorityDatabasesLock = new object();

		// Token: 0x04002B94 RID: 11156
		private static List<SPContentDatabase> tempPriorityDatabases = new List<SPContentDatabase>();

		// Token: 0x04002B95 RID: 11157
		private static object tempPriorityDatabasesLock = new object();

		// Token: 0x020006D8 RID: 1752
		private class AsyncWorkItem
		{
			// Token: 0x060044A3 RID: 17571 RVA: 0x0021DD7C File Offset: 0x0021BF7C
			public AsyncWorkItem(SPAppTask task, AsyncDelegateTaskSuccess success, SqlSession session)
			{
				this.task = task;
				this.success = success;
				this.session = session;
			}

			// Token: 0x170012DC RID: 4828
			// (get) Token: 0x060044A4 RID: 17572 RVA: 0x0021DD99 File Offset: 0x0021BF99
			public SPAppTask Task
			{
				get
				{
					return this.task;
				}
			}

			// Token: 0x170012DD RID: 4829
			// (get) Token: 0x060044A5 RID: 17573 RVA: 0x0021DDA1 File Offset: 0x0021BFA1
			public AsyncDelegateTaskSuccess TaskSuccess
			{
				get
				{
					return this.success;
				}
			}

			// Token: 0x170012DE RID: 4830
			// (get) Token: 0x060044A6 RID: 17574 RVA: 0x0021DDA9 File Offset: 0x0021BFA9
			public SqlSession Session
			{
				get
				{
					return this.session;
				}
			}

			// Token: 0x04002B96 RID: 11158
			private SPAppTask task;

			// Token: 0x04002B97 RID: 11159
			private AsyncDelegateTaskSuccess success;

			// Token: 0x04002B98 RID: 11160
			private SqlSession session;
		}

		// Token: 0x020006D9 RID: 1753
		private class DatabaseSessionThreadStartParameter
		{
			// Token: 0x060044A7 RID: 17575 RVA: 0x0021DDB1 File Offset: 0x0021BFB1
			public DatabaseSessionThreadStartParameter(SqlSession session, SPContentDatabase contentDatabase, int haltSuggestionIndex)
			{
				this.session = session;
				this.contentDatabase = contentDatabase;
				this.haltSuggestionIndex = haltSuggestionIndex;
			}

			// Token: 0x170012DF RID: 4831
			// (get) Token: 0x060044A8 RID: 17576 RVA: 0x0021DDCE File Offset: 0x0021BFCE
			public int HaltSuggestionIndex
			{
				get
				{
					return this.haltSuggestionIndex;
				}
			}

			// Token: 0x170012E0 RID: 4832
			// (get) Token: 0x060044A9 RID: 17577 RVA: 0x0021DDD6 File Offset: 0x0021BFD6
			public SqlSession SqlSession
			{
				get
				{
					return this.session;
				}
			}

			// Token: 0x170012E1 RID: 4833
			// (get) Token: 0x060044AA RID: 17578 RVA: 0x0021DDDE File Offset: 0x0021BFDE
			public SPContentDatabase ContentDatabase
			{
				get
				{
					return this.contentDatabase;
				}
			}

			// Token: 0x04002B99 RID: 11161
			private SqlSession session;

			// Token: 0x04002B9A RID: 11162
			private SPContentDatabase contentDatabase;

			// Token: 0x04002B9B RID: 11163
			private int haltSuggestionIndex;
		}

		// Token: 0x020006DA RID: 1754
		// (Invoke) Token: 0x060044AC RID: 17580
		private delegate void WorkItem();

		// Token: 0x020006DB RID: 1755
		// (Invoke) Token: 0x060044B0 RID: 17584
		private delegate void CleanupWork();

		// Token: 0x020006DC RID: 1756
		// (Invoke) Token: 0x060044B4 RID: 17588
		private delegate IEnumerable<TaskExecutor.WorkItem> WorkItemEnumerator(SqlSession session, SPContentDatabase contentDatabase);

		// Token: 0x020006DD RID: 1757
		private class WakeWorkerThreadEventSet : IDisposable
		{
			// Token: 0x060044B7 RID: 17591 RVA: 0x0021DDE8 File Offset: 0x0021BFE8
			public WakeWorkerThreadEventSet(int numberOfEvents)
			{
				this.eventSet = new AutoResetEvent[numberOfEvents];
				for (int i = 0; i < numberOfEvents; i++)
				{
					this.eventSet[i] = new AutoResetEvent(false);
				}
			}

			// Token: 0x060044B8 RID: 17592 RVA: 0x0021DE24 File Offset: 0x0021C024
			public void SetAll()
			{
				foreach (AutoResetEvent autoResetEvent in this.eventSet)
				{
					autoResetEvent.Set();
				}
			}

			// Token: 0x060044B9 RID: 17593 RVA: 0x0021DE51 File Offset: 0x0021C051
			public bool WaitOne(int index, int timeoutInMsec)
			{
				return this.eventSet[index].WaitOne(timeoutInMsec);
			}

			// Token: 0x060044BA RID: 17594 RVA: 0x0021DE64 File Offset: 0x0021C064
			public void Dispose()
			{
				for (int i = 0; i < this.eventSet.Length; i++)
				{
					this.eventSet[i].Dispose();
				}
			}

			// Token: 0x04002B9C RID: 11164
			private AutoResetEvent[] eventSet;
		}
	}
}
