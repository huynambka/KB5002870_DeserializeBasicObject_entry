using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Transactions;
using System.Workflow.ComponentModel;
using System.Workflow.Runtime;
using System.Workflow.Runtime.Hosting;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024EB RID: 9451
	internal class SPWinOePersistenceService : WorkflowPersistenceService, IPendingWork
	{
		// Token: 0x17006E90 RID: 28304
		// (get) Token: 0x0601722A RID: 94762 RVA: 0x008D5038 File Offset: 0x008D3238
		// (set) Token: 0x06017229 RID: 94761 RVA: 0x008D502F File Offset: 0x008D322F
		internal SPWinOeHostServices Host
		{
			get
			{
				return this.m_host;
			}
			set
			{
				this.m_host = value;
			}
		}

		// Token: 0x0601722B RID: 94763 RVA: 0x008D5040 File Offset: 0x008D3240
		protected override void SaveWorkflowInstanceState(Activity instanceState, bool unlock)
		{
			DateTime dateTime = this.CheckForNextTimer(instanceState);
			object[] array = new object[7];
			MemoryStream memoryStream = null;
			Guid workflowInstanceId = WorkflowEnvironment.WorkflowInstanceId;
			WorkflowStatus workflowStatus = WorkflowPersistenceService.GetWorkflowStatus(instanceState);
			bool flag = instanceState.ExecutionStatus == ActivityExecutionStatus.Faulting;
			if (workflowStatus == WorkflowStatus.Terminated)
			{
				if (instanceState.ExecutionStatus == ActivityExecutionStatus.Executing)
				{
					workflowStatus = WorkflowStatus.Completed;
				}
				else if (instanceState.ExecutionStatus == ActivityExecutionStatus.Closed)
				{
					flag = true;
				}
			}
			try
			{
				if (workflowStatus == WorkflowStatus.Completed || workflowStatus == WorkflowStatus.Terminated)
				{
					memoryStream = new MemoryStream();
				}
				else if (this.Host.CurrentWorkflow.ParentAssociation.CompressInstanceData)
				{
					memoryStream = new MemoryStream(WorkflowPersistenceService.GetDefaultSerializedForm(instanceState));
				}
				else
				{
					memoryStream = new MemoryStream();
					instanceState.Save(memoryStream);
				}
			}
			catch (SerializationException ex)
			{
				ULS.SendTraceTag(1731684712U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Unable to serialize workflow, exception: " + ex.Message);
				this.Host.CurrentWorkflowInstance.TerminateProcessing();
				this.Host.CurrentWorkflowInstance.DoneProcessingEvents();
				throw;
			}
			string text = string.Empty;
			bool flag2;
			if (this.Host.CurrentWorkflow.ParentAssociation.BaseTemplate["ShowPreview"] != null && bool.TryParse((string)this.Host.CurrentWorkflow.ParentAssociation.BaseTemplate["ShowPreview"], out flag2) && flag2)
			{
				ActivityDetailsSerializationManager activityDetailsSerializationManager = new ActivityDetailsSerializationManager();
				text = activityDetailsSerializationManager.GetActivityDetails(instanceState);
			}
			MemoryStream memoryStream2;
			if (string.IsNullOrEmpty(text))
			{
				memoryStream2 = new MemoryStream();
			}
			else
			{
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
				MemoryStream memoryStream3 = new MemoryStream();
				GZipStream gzipStream = new GZipStream(memoryStream3, CompressionMode.Compress, true);
				byte[] bytes = unicodeEncoding.GetBytes(text);
				gzipStream.Write(bytes, 0, bytes.Length);
				gzipStream.Close();
				memoryStream2 = memoryStream3;
			}
			this.Host.CurrentWorkflow.Variables.Clear();
			FieldInfo[] fields = instanceState.GetType().GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				object value = fieldInfo.GetValue(instanceState);
				if (value != null && !fieldInfo.Name.StartsWith("__", StringComparison.Ordinal) && value.GetType().FullName.StartsWith("System.", StringComparison.Ordinal))
				{
					this.Host.CurrentWorkflow.Variables.Add(fieldInfo.Name, value);
				}
			}
			array[0] = memoryStream;
			array[1] = unlock;
			array[2] = workflowInstanceId;
			array[3] = workflowStatus;
			array[4] = flag;
			array[5] = dateTime;
			array[6] = memoryStream2;
			WorkflowEnvironment.WorkBatch.Add(this, array);
		}

		// Token: 0x0601722C RID: 94764 RVA: 0x008D52CC File Offset: 0x008D34CC
		protected override void UnlockWorkflowInstanceState(Activity instanceState)
		{
		}

		// Token: 0x0601722D RID: 94765 RVA: 0x008D52D0 File Offset: 0x008D34D0
		protected override Activity LoadWorkflowInstanceState(Guid instanceId)
		{
			bool flag = false;
			byte[] array = this.Host.LoadInstanceData(instanceId, ref flag);
			Activity activity = null;
			int num = 0;
			Activity activity2 = null;
			bool flag2 = false;
			Exception ex = null;
			try
			{
				AppDomain.CurrentDomain.AssemblyResolve += this.ResolveWorkflowAssembly;
				AppDomain.CurrentDomain.AssemblyResolve += this.ResolveNoCodeAssembly;
				while (activity2 == null && num < 2)
				{
					num++;
					if (flag2)
					{
						Assembly assembly = this.LoadFallbackDeclarativeAssemblyForCurrentWorkflowInstance();
						if (null != assembly)
						{
							activity = this.Host.GetWorkflowDefinition(assembly.GetType("Microsoft.SharePoint.Workflow.ROOT"));
						}
						if (activity == null && ex != null)
						{
							throw ex;
						}
					}
					try
					{
						if (flag)
						{
							activity2 = WorkflowPersistenceService.RestoreFromDefaultSerializedForm(array, activity);
						}
						else
						{
							using (MemoryStream memoryStream = new MemoryStream(array))
							{
								memoryStream.Position = 0L;
								activity2 = Activity.Load(memoryStream, activity);
							}
						}
					}
					catch (SerializationException ex2)
					{
						if (flag2)
						{
							throw;
						}
						flag2 = true;
						ex = ex2;
					}
				}
			}
			finally
			{
				AppDomain.CurrentDomain.AssemblyResolve -= this.ResolveNoCodeAssembly;
				AppDomain.CurrentDomain.AssemblyResolve -= this.ResolveWorkflowAssembly;
			}
			return activity2;
		}

		// Token: 0x0601722E RID: 94766 RVA: 0x008D5418 File Offset: 0x008D3618
		protected override void SaveCompletedContextActivity(Activity activity)
		{
		}

		// Token: 0x0601722F RID: 94767 RVA: 0x008D541A File Offset: 0x008D361A
		protected override Activity LoadCompletedContextActivity(Guid scopeId, Activity outerActivity)
		{
			return null;
		}

		// Token: 0x06017230 RID: 94768 RVA: 0x008D5420 File Offset: 0x008D3620
		public void Commit(Transaction transaction, ICollection items)
		{
			try
			{
				TransactionScope transactionScope2;
				TransactionScope transactionScope = (transactionScope2 = new TransactionScope(TransactionScopeOption.Required));
				try
				{
					foreach (object obj in items)
					{
						object[] array = (object[])obj;
						Stream stream = (Stream)array[0];
						bool flag = (bool)array[1];
						Guid guid = (Guid)array[2];
						WorkflowStatus workflowStatus = (WorkflowStatus)array[3];
						bool flag2 = (bool)array[4];
						DateTime dateTime = (DateTime)array[5];
						Stream stream2 = null;
						if (array.Length > 6)
						{
							stream2 = (Stream)array[6];
						}
						stream.Position = 0L;
						this.Host.SaveInstanceData(guid, stream, stream2, dateTime, workflowStatus == WorkflowStatus.Completed, workflowStatus == WorkflowStatus.Suspended, flag2, workflowStatus == WorkflowStatus.Terminated, false, flag);
					}
					transactionScope.Complete();
				}
				finally
				{
					if (transactionScope2 != null)
					{
						((IDisposable)transactionScope2).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926049895U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Error in persisting workflow: {0}", new object[] { ex.ToString() });
				transaction.Rollback();
				throw;
			}
		}

		// Token: 0x06017231 RID: 94769 RVA: 0x008D5564 File Offset: 0x008D3764
		public void Complete(bool succeeded, ICollection items)
		{
		}

		// Token: 0x06017232 RID: 94770 RVA: 0x008D5566 File Offset: 0x008D3766
		public bool MustCommit(ICollection items)
		{
			return true;
		}

		// Token: 0x06017233 RID: 94771 RVA: 0x008D5569 File Offset: 0x008D3769
		protected override bool UnloadOnIdle(Activity activity)
		{
			return true;
		}

		// Token: 0x06017234 RID: 94772 RVA: 0x008D556C File Offset: 0x008D376C
		private Assembly ResolveWorkflowAssembly(object sender, ResolveEventArgs args)
		{
			if (this._noRecurseLoading)
			{
				return null;
			}
			this._noRecurseLoading = true;
			Assembly assembly = null;
			try
			{
				assembly = SPWinOeHostServices.LoadWorkflowAssembly(this.Host.Manager, args.Name);
			}
			finally
			{
				this._noRecurseLoading = false;
			}
			return assembly;
		}

		// Token: 0x06017235 RID: 94773 RVA: 0x008D55C0 File Offset: 0x008D37C0
		private Assembly ResolveNoCodeAssembly(object sender, ResolveEventArgs args)
		{
			Assembly assembly = (Assembly)SPWinOeHostServices.AssemblyNameTable[args.Name];
			if (assembly == null && args.Name.StartsWith("Xoml", StringComparison.Ordinal) && args.Name.Contains(".fallback, ") && !this._noRecurseLoadingFallbackAssembly)
			{
				this._noRecurseLoadingFallbackAssembly = true;
				try
				{
					Assembly assembly2 = this.LoadFallbackDeclarativeAssemblyForCurrentWorkflowInstance();
					if (null != assembly2 && assembly2.FullName.StartsWith(args.Name, StringComparison.Ordinal))
					{
						assembly = assembly2;
					}
				}
				finally
				{
					this._noRecurseLoadingFallbackAssembly = false;
				}
			}
			return assembly;
		}

		// Token: 0x06017236 RID: 94774 RVA: 0x008D5664 File Offset: 0x008D3864
		private Assembly LoadFallbackDeclarativeAssemblyForCurrentWorkflowInstance()
		{
			Assembly assembly = null;
			SPWinOeWorkflow currentWorkflowInstance = this.Host.CurrentWorkflowInstance;
			if (currentWorkflowInstance != null)
			{
				SPWorkflowAssociation parentAssociation = this.Host.CurrentWorkflowInstance.ParentAssociation;
				if (parentAssociation != null)
				{
					assembly = SPWinOeHostServices.LoadDeclarativeAssembly(parentAssociation, true);
				}
			}
			return assembly;
		}

		// Token: 0x06017237 RID: 94775 RVA: 0x008D56A0 File Offset: 0x008D38A0
		private DateTime CheckForNextTimer(Activity instanceState)
		{
			TimerEventSubscriptionCollection timerEventSubscriptionCollection = (TimerEventSubscriptionCollection)instanceState.GetValue(TimerEventSubscriptionCollection.TimerCollectionProperty);
			TimerEventSubscription timerEventSubscription = timerEventSubscriptionCollection.Peek();
			DateTime dateTime = ((timerEventSubscription != null) ? timerEventSubscription.ExpiresAt : DateTime.MaxValue);
			DateTime dateTime2 = (DateTime)SqlDateTime.MinValue;
			if (dateTime < dateTime2)
			{
				dateTime = DateTime.MaxValue;
			}
			if (dateTime == DateTime.MaxValue && !WorkflowPersistenceService.GetIsBlocked(instanceState))
			{
				dateTime = DateTime.UtcNow + new TimeSpan(0, 0, 0, 1);
			}
			return dateTime;
		}

		// Token: 0x0400EFC3 RID: 61379
		private SPWinOeHostServices m_host;

		// Token: 0x0400EFC4 RID: 61380
		private bool _noRecurseLoading;

		// Token: 0x0400EFC5 RID: 61381
		private bool _noRecurseLoadingFallbackAssembly;
	}
}
