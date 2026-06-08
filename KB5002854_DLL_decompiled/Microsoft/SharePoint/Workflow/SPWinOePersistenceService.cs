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

namespace Microsoft.SharePoint.Workflow;

internal class SPWinOePersistenceService : WorkflowPersistenceService, IPendingWork
{
	private SPWinOeHostServices m_host;

	private bool _noRecurseLoading;

	private bool _noRecurseLoadingFallbackAssembly;

	internal SPWinOeHostServices Host
	{
		get
		{
			return m_host;
		}
		set
		{
			m_host = value;
		}
	}

	protected override void SaveWorkflowInstanceState(Activity instanceState, bool unlock)
	{
		DateTime dateTime = CheckForNextTimer(instanceState);
		object[] array = new object[7];
		MemoryStream memoryStream = null;
		MemoryStream memoryStream2 = null;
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
			else if (Host.CurrentWorkflow.ParentAssociation.CompressInstanceData)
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
			ULS.SendTraceTag(1731684712u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Unable to serialize workflow, exception: " + ex.Message);
			Host.CurrentWorkflowInstance.TerminateProcessing();
			Host.CurrentWorkflowInstance.DoneProcessingEvents();
			throw;
		}
		string text = string.Empty;
		if (Host.CurrentWorkflow.ParentAssociation.BaseTemplate["ShowPreview"] != null && bool.TryParse((string)Host.CurrentWorkflow.ParentAssociation.BaseTemplate["ShowPreview"], out var result) && result)
		{
			ActivityDetailsSerializationManager activityDetailsSerializationManager = new ActivityDetailsSerializationManager();
			text = activityDetailsSerializationManager.GetActivityDetails(instanceState);
		}
		if (string.IsNullOrEmpty(text))
		{
			memoryStream2 = new MemoryStream();
		}
		else
		{
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			MemoryStream memoryStream3 = new MemoryStream();
			GZipStream gZipStream = new GZipStream(memoryStream3, CompressionMode.Compress, leaveOpen: true);
			byte[] bytes = unicodeEncoding.GetBytes(text);
			gZipStream.Write(bytes, 0, bytes.Length);
			gZipStream.Close();
			memoryStream2 = memoryStream3;
		}
		Host.CurrentWorkflow.Variables.Clear();
		FieldInfo[] fields = instanceState.GetType().GetFields();
		FieldInfo[] array2 = fields;
		foreach (FieldInfo fieldInfo in array2)
		{
			object value = fieldInfo.GetValue(instanceState);
			if (value != null && !fieldInfo.Name.StartsWith("__", StringComparison.Ordinal) && value.GetType().FullName.StartsWith("System.", StringComparison.Ordinal))
			{
				Host.CurrentWorkflow.Variables.Add(fieldInfo.Name, value);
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

	protected override void UnlockWorkflowInstanceState(Activity instanceState)
	{
	}

	protected override Activity LoadWorkflowInstanceState(Guid instanceId)
	{
		bool compressedData = false;
		byte[] array = Host.LoadInstanceData(instanceId, ref compressedData);
		Activity activity = null;
		int num = 0;
		Activity activity2 = null;
		bool flag = false;
		Exception ex = null;
		try
		{
			AppDomain.CurrentDomain.AssemblyResolve += ResolveWorkflowAssembly;
			AppDomain.CurrentDomain.AssemblyResolve += ResolveNoCodeAssembly;
			while (activity2 == null && num < 2)
			{
				num++;
				if (flag)
				{
					Assembly assembly = LoadFallbackDeclarativeAssemblyForCurrentWorkflowInstance();
					if (null != assembly)
					{
						activity = Host.GetWorkflowDefinition(assembly.GetType("Microsoft.SharePoint.Workflow.ROOT"));
					}
					if (activity == null && ex != null)
					{
						throw ex;
					}
				}
				try
				{
					if (compressedData)
					{
						activity2 = WorkflowPersistenceService.RestoreFromDefaultSerializedForm(array, activity);
						continue;
					}
					using MemoryStream memoryStream = new MemoryStream(array);
					memoryStream.Position = 0L;
					activity2 = Activity.Load(memoryStream, activity);
				}
				catch (SerializationException ex2)
				{
					if (flag)
					{
						throw;
					}
					flag = true;
					ex = ex2;
				}
			}
		}
		finally
		{
			AppDomain.CurrentDomain.AssemblyResolve -= ResolveNoCodeAssembly;
			AppDomain.CurrentDomain.AssemblyResolve -= ResolveWorkflowAssembly;
		}
		return activity2;
	}

	protected override void SaveCompletedContextActivity(Activity activity)
	{
	}

	protected override Activity LoadCompletedContextActivity(Guid scopeId, Activity outerActivity)
	{
		return null;
	}

	public void Commit(Transaction transaction, ICollection items)
	{
		try
		{
			TransactionScope transactionScope;
			using (transactionScope = new TransactionScope(TransactionScopeOption.Required))
			{
				foreach (object[] item in items)
				{
					Stream stream = (Stream)item[0];
					bool unlockInstance = (bool)item[1];
					Guid instanceId = (Guid)item[2];
					WorkflowStatus workflowStatus = (WorkflowStatus)item[3];
					bool bWorkflowFaulting = (bool)item[4];
					DateTime wakeupTime = (DateTime)item[5];
					Stream activityDetails = null;
					if (item.Length > 6)
					{
						activityDetails = (Stream)item[6];
					}
					stream.Position = 0L;
					Host.SaveInstanceData(instanceId, stream, activityDetails, wakeupTime, workflowStatus == WorkflowStatus.Completed, workflowStatus == WorkflowStatus.Suspended, bWorkflowFaulting, workflowStatus == WorkflowStatus.Terminated, bWorkflowCanceled: false, unlockInstance);
				}
				transactionScope.Complete();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926049895u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Error in persisting workflow: {0}", ex.ToString());
			transaction.Rollback();
			throw;
		}
	}

	public void Complete(bool succeeded, ICollection items)
	{
	}

	public bool MustCommit(ICollection items)
	{
		return true;
	}

	protected override bool UnloadOnIdle(Activity activity)
	{
		return true;
	}

	private Assembly ResolveWorkflowAssembly(object sender, ResolveEventArgs args)
	{
		if (_noRecurseLoading)
		{
			return null;
		}
		_noRecurseLoading = true;
		Assembly assembly = null;
		try
		{
			return SPWinOeHostServices.LoadWorkflowAssembly(Host.Manager, args.Name);
		}
		finally
		{
			_noRecurseLoading = false;
		}
	}

	private Assembly ResolveNoCodeAssembly(object sender, ResolveEventArgs args)
	{
		Assembly assembly = (Assembly)SPWinOeHostServices.AssemblyNameTable[args.Name];
		if (assembly == null && args.Name.StartsWith("Xoml", StringComparison.Ordinal) && args.Name.Contains(".fallback, ") && !_noRecurseLoadingFallbackAssembly)
		{
			_noRecurseLoadingFallbackAssembly = true;
			try
			{
				Assembly assembly2 = LoadFallbackDeclarativeAssemblyForCurrentWorkflowInstance();
				if (null != assembly2 && assembly2.FullName.StartsWith(args.Name, StringComparison.Ordinal))
				{
					assembly = assembly2;
				}
			}
			finally
			{
				_noRecurseLoadingFallbackAssembly = false;
			}
		}
		return assembly;
	}

	private Assembly LoadFallbackDeclarativeAssemblyForCurrentWorkflowInstance()
	{
		Assembly result = null;
		SPWinOeWorkflow currentWorkflowInstance = Host.CurrentWorkflowInstance;
		if (currentWorkflowInstance != null)
		{
			SPWorkflowAssociation parentAssociation = Host.CurrentWorkflowInstance.ParentAssociation;
			if (parentAssociation != null)
			{
				result = SPWinOeHostServices.LoadDeclarativeAssembly(parentAssociation, fallback: true);
			}
		}
		return result;
	}

	private DateTime CheckForNextTimer(Activity instanceState)
	{
		TimerEventSubscriptionCollection timerEventSubscriptionCollection = (TimerEventSubscriptionCollection)instanceState.GetValue(TimerEventSubscriptionCollection.TimerCollectionProperty);
		DateTime dateTime = timerEventSubscriptionCollection.Peek()?.ExpiresAt ?? DateTime.MaxValue;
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
}
