using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Security.Principal;
using System.Threading;
using System.Transactions;
using System.Web;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.Runtime;
using System.Workflow.Runtime.Configuration;
using System.Workflow.Runtime.Hosting;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

internal class SPWinOeHostServices : SPWorkflowHostServiceBase, IDisposable
{
	private WorkflowRuntime m_WinOeHostServices;

	private SPWorkflowEngine m_engine;

	private SPWorkflowManager m_manager;

	internal SPWorkflowExternalDataExchangeServiceCollection m_services;

	private static Hashtable _assemblyTable;

	private static Hashtable _assemblyNameTable;

	private static Hashtable _workflowAssemblyTable;

	private static Hashtable _workflowDefinitionTable;

	[ThreadStatic]
	private static bool _inWFOnThread;

	[ThreadStatic]
	private static bool _noRecurseLoading;

	[ThreadStatic]
	protected static SPWinOeWorkflow s_currentInstance = null;

	public new SPWorkflowEngine Engine => m_engine;

	public new SPWorkflowManager Manager => m_manager;

	public override bool IsReentrant => true;

	public override bool IsGlobal => true;

	public SPPendingWorkBatch PendingWorkBatch => CurrentWorkflowInstance?.PendingWorkBatch;

	private static Hashtable AssemblyTable
	{
		get
		{
			if (_assemblyTable == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_assemblyTable == null)
					{
						_assemblyTable = Hashtable.Synchronized(new Hashtable());
					}
				}
			}
			return _assemblyTable;
		}
	}

	private static Hashtable WorkflowDefinitionTable
	{
		get
		{
			if (_workflowDefinitionTable == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_workflowDefinitionTable == null)
					{
						_workflowDefinitionTable = Hashtable.Synchronized(new Hashtable());
					}
				}
			}
			return _workflowDefinitionTable;
		}
	}

	internal static Hashtable AssemblyNameTable => _assemblyNameTable;

	private static Hashtable WorkflowAssemblyTable
	{
		get
		{
			if (_workflowAssemblyTable == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_workflowAssemblyTable == null)
					{
						_workflowAssemblyTable = Hashtable.Synchronized(new Hashtable());
					}
				}
			}
			return _workflowAssemblyTable;
		}
	}

	public static IWorkBatch CurrentBatch => WorkflowEnvironment.WorkBatch;

	public static Guid CurrentWorkflowId => WorkflowEnvironment.WorkflowInstanceId;

	public SPWorkflow CurrentWorkflow => FetchRunningInstance(CurrentWorkflowId);

	public SPWinOeWorkflow CurrentWorkflowInstance
	{
		get
		{
			lock (base.SyncRoot)
			{
				return s_currentInstance;
			}
		}
	}

	public SPWinOeHostServices(SPSite site, SPWeb web, SPWorkflowManager manager, SPWorkflowEngine engine)
		: base("SPWinOeHostServices", site, web, manager, engine)
	{
		if (!(engine is SPWinOeEngine))
		{
			throw new ArgumentNullException();
		}
		m_engine = engine;
		m_manager = manager;
		WorkflowRuntimeSection workflowRuntimeSection = new WorkflowRuntimeSection
		{
			ValidateOnCreate = true
		};
		WorkflowRuntimeServiceElement workflowRuntimeServiceElement = new WorkflowRuntimeServiceElement();
		WorkflowRuntimeServiceElement workflowRuntimeServiceElement2 = new WorkflowRuntimeServiceElement();
		workflowRuntimeServiceElement.Type = typeof(DefaultWorkflowCommitWorkBatchService).AssemblyQualifiedName;
		workflowRuntimeServiceElement2.Type = typeof(ManualWorkflowSchedulerService).AssemblyQualifiedName;
		workflowRuntimeSection.Services.Add(workflowRuntimeServiceElement);
		workflowRuntimeSection.Services.Add(workflowRuntimeServiceElement2);
		m_WinOeHostServices = new WorkflowRuntime(workflowRuntimeSection);
		m_WinOeHostServices.AddService(new SPWinOePersistenceService());
		(m_WinOeHostServices.GetService(typeof(SPWinOePersistenceService)) as SPWinOePersistenceService).Host = this;
		m_WinOeHostServices.WorkflowCreated += TrackInstance;
		m_WinOeHostServices.WorkflowLoaded += TrackInstance;
		m_WinOeHostServices.WorkflowCompleted += CompleteInstance;
		m_WinOeHostServices.WorkflowUnloaded += ReleaseInstance;
		m_WinOeHostServices.WorkflowTerminated += TerminateInstance;
		m_WinOeHostServices.WorkflowAborted += TerminateInstance;
		m_WinOeHostServices.WorkflowSuspended += SuspendInstance;
		m_WinOeHostServices.ServicesExceptionNotHandled += ExceptionNotHandled;
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		try
		{
			Thread.CurrentPrincipal = null;
			m_WinOeHostServices.StartRuntime();
		}
		catch
		{
			throw;
		}
		finally
		{
			Thread.CurrentPrincipal = currentPrincipal;
		}
		m_WinOeHostServices.AddService(new SPWinOESubscriptionService(this));
		ExternalDataExchangeService externalDataExchangeService = m_WinOeHostServices.GetService(typeof(ExternalDataExchangeService)) as ExternalDataExchangeService;
		if (externalDataExchangeService == null)
		{
			externalDataExchangeService = new ExternalDataExchangeService();
			m_WinOeHostServices.AddService(externalDataExchangeService);
		}
		lock (this)
		{
			if (m_services == null)
			{
				m_services = new SPWorkflowExternalDataExchangeServiceCollection();
				EnsurePluggableServices(site, m_services, externalDataExchangeService);
			}
		}
		foreach (SPWorkflowExternalDataExchangeService service in m_services)
		{
			service.SetHost(this);
			externalDataExchangeService.AddService(service);
		}
		if (externalDataExchangeService.GetService(typeof(ISharePointService)) == null)
		{
			throw new SPException("TODO: write this exception text for missing ISharePointService as plugged service");
		}
		manager.OnStop += Stop;
		string assemblyName = "Microsoft.SharePoint.WorkflowActions, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
		string assemblyName2 = "Microsoft.SharePoint.WorkflowActions, Culture=neutral, PublicKeyToken=null";
		AssemblyName assemblyName3 = new AssemblyName(assemblyName);
		Version version = (assemblyName3.Version = typeof(SPWinOeHostServices).Assembly.GetName().Version);
		Assembly value = Assembly.Load(assemblyName3.FullName);
		AssemblyName assemblyName4 = new AssemblyName(assemblyName2)
		{
			Version = version
		};
		_assemblyNameTable = Hashtable.Synchronized(new Hashtable());
		_assemblyNameTable.Add(assemblyName4.ToString(), value);
		Version version3 = new Version("12.0.0.0");
		while (version3.Major < version.Major)
		{
			assemblyName4.Version = version3;
			_assemblyNameTable.Add(assemblyName4.ToString(), value);
			version3 = new Version(version3.Major + 1, 0, 0, 0);
		}
	}

	public void Dispose()
	{
		if (s_currentInstance != null)
		{
			s_currentInstance.Dispose();
			s_currentInstance = null;
		}
		if (m_WinOeHostServices != null)
		{
			m_WinOeHostServices.Dispose();
			m_WinOeHostServices = null;
		}
	}

	public SPWorkflowInstance AcquireInstanceLock(SPWorkflowInstance instance)
	{
		try
		{
			if (_inWFOnThread)
			{
				ULS.SendTraceTag(1718837814u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Workflow ID={0} attempting to run on a thread currently executing workflow ID={1}.  This workflow will be run at a later time.", instance.InstanceId.ToString(), (s_currentInstance != null) ? s_currentInstance.InstanceId.ToString() : string.Empty);
				return null;
			}
			_inWFOnThread = true;
			lock (base.SyncRoot)
			{
				s_currentInstance = instance as SPWinOeWorkflow;
			}
			SPWorkflow workflow = FetchRunningInstance(instance.InstanceId);
			foreach (SPWorkflowExternalDataExchangeService service in m_services)
			{
				service.TriggerBeforeWorkflowRun(workflow, CurrentWorkflowInstance.PendingWorkBatch);
			}
			return instance;
		}
		catch
		{
			return null;
		}
	}

	public void ReleaseInstanceLock(SPWorkflowInstance instance)
	{
		lock (base.SyncRoot)
		{
			if (s_currentInstance == null || s_currentInstance.InstanceId != instance.InstanceId)
			{
				return;
			}
		}
		try
		{
			foreach (SPWorkflowExternalDataExchangeService service in m_services)
			{
				service.TriggerAfterWorkflowRun(instance.InstanceId);
			}
			lock (base.SyncRoot)
			{
				s_currentInstance = null;
			}
		}
		finally
		{
			_inWFOnThread = false;
		}
	}

	internal static void EnsurePluggableServices(SPSite site, SPWorkflowExternalDataExchangeServiceCollection services, ExternalDataExchangeService existingServices)
	{
		ServiceConfigurationSection serviceConfigurationSection = (ServiceConfigurationSection)SPWorkflowManager.GetWorkflowConfurationSection(site, "SharePoint/WorkflowServices");
		foreach (ServiceConfigurationElement pluggedService in serviceConfigurationSection.PluggedServices)
		{
			services.Add(pluggedService);
		}
	}

	internal static Assembly LoadDeclarativeAssembly(SPWorkflowAssociation association)
	{
		return LoadDeclarativeAssembly(association, fallback: false);
	}

	internal static Assembly LoadDeclarativeAssembly(SPWorkflowAssociation association, bool fallback)
	{
		Assembly assembly = null;
		AssemblyLockPair assemblyLockPair = (AssemblyLockPair)AssemblyTable[association.TemplateIdSet.CodeBesideAssm];
		if (assemblyLockPair == null)
		{
			lock (_assemblyTable.SyncRoot)
			{
				assemblyLockPair = (AssemblyLockPair)AssemblyTable[association.TemplateIdSet.CodeBesideAssm];
				if (assemblyLockPair == null)
				{
					assemblyLockPair = new AssemblyLockPair();
					AssemblyTable[association.TemplateIdSet.CodeBesideAssm] = assemblyLockPair;
				}
			}
		}
		lock (assemblyLockPair.LockObject)
		{
			if (fallback)
			{
				assembly = assemblyLockPair.CompiledFallbackAssembly;
			}
			else
			{
				assembly = assemblyLockPair.CompiledAssembly;
				association.BaseTemplate.OwnerID = assemblyLockPair.OwnerID;
			}
		}
		if (assembly == null)
		{
			lock (assemblyLockPair.LockObject)
			{
				if (fallback)
				{
					if (null == assemblyLockPair.CompiledFallbackAssembly)
					{
						assemblyLockPair.CompiledFallbackAssembly = SPNoCodeXomlCompiler.LoadXomlFallbackAssembly(association.TemplateIdSet.CodeBesideAssm, association.ParentWeb);
						if (null != assemblyLockPair.CompiledFallbackAssembly)
						{
							AssemblyNameTable[assemblyLockPair.CompiledFallbackAssembly.FullName] = assemblyLockPair.CompiledFallbackAssembly;
						}
					}
					assembly = assemblyLockPair.CompiledFallbackAssembly;
				}
				else
				{
					if (assemblyLockPair.CompiledAssembly == null)
					{
						assemblyLockPair.CompiledAssembly = SPNoCodeXomlCompiler.LoadXomlAssembly(association, association.ParentWeb);
						assemblyLockPair.OwnerID = association.BaseTemplate.OwnerID;
						AssemblyNameTable[assemblyLockPair.CompiledAssembly.FullName] = assemblyLockPair.CompiledAssembly;
					}
					assembly = assemblyLockPair.CompiledAssembly;
				}
			}
		}
		return assembly;
	}

	internal static Assembly LoadWorkflowAssembly(SPWorkflowManager manager, string name)
	{
		Assembly assembly = (Assembly)WorkflowAssemblyTable[name];
		if (assembly != null)
		{
			return assembly;
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				assembly = Assembly.Load(name);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926251374u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Load Workflow Assembly: {0}", ex.ToString());
			throw;
		}
		WorkflowAssemblyTable[name] = assembly;
		return assembly;
	}

	public override SPWorkflowInstance CreateInstance(SPWorkflow workflow)
	{
		SPWorkflowAssociation parentAssociation = workflow.ParentAssociation;
		if (parentAssociation == null)
		{
			return null;
		}
		lock (base.SyncRoot)
		{
			if (s_currentInstance != null && s_currentInstance.InstanceId == workflow.InstanceId)
			{
				return s_currentInstance;
			}
		}
		if (parentAssociation.TemplateIdSet.CodeBesideAssm == null || parentAssociation.TemplateIdSet.CodeBesideClass == null)
		{
			throw new ArgumentNullException("workflow");
		}
		Assembly assembly = null;
		assembly = ((!SPNoCodeXomlCompiler.AssemblyNameCouldBeNoCodeXoml(parentAssociation.TemplateIdSet.CodeBesideAssm)) ? LoadWorkflowAssembly(Manager, parentAssociation.TemplateIdSet.CodeBesideAssm) : LoadDeclarativeAssembly(parentAssociation));
		workflow.ShowWorkflowStatusField();
		base.CreateInstance(workflow);
		return new SPWinOeWorkflow(assembly.GetType(parentAssociation.TemplateIdSet.CodeBesideClass, throwOnError: true, ignoreCase: false), assembly, this, Engine, workflow);
	}

	public void TrackInstance(object sender, WorkflowEventArgs instance)
	{
		if (instance != null && instance.WorkflowInstance != null)
		{
			VerifyCurrentInstance(instance.WorkflowInstance.InstanceId, "TrackInstance");
			if (CurrentWorkflowInstance != null)
			{
				CurrentWorkflowInstance.Hydrate();
			}
		}
	}

	public void CompleteInstance(object sender, WorkflowEventArgs instance)
	{
		try
		{
			SPWorkflow sPWorkflow = null;
			sPWorkflow = FetchRunningInstance(instance.WorkflowInstance.InstanceId);
			ReleaseInstance(sender, instance);
			SPWeb sPWeb = null;
			if (sPWorkflow != null)
			{
				int terminatedByUserId = sPWorkflow.ParentWeb?.CurrentUser.ID ?? SPWorkflowEventProperties.defaultTerminatedById;
				SPWorkflowEventCompletionType completionType = SPWorkflowEventCompletionType.Completed;
				SPWorkflowEventManager.FireWorkflowCompletedEvent(sPWorkflow, completionType, terminatedByUserId, null);
				SQM.AddToAvgDp(SQMDP.DATAID_WFLOWRUNDURATION, (uint)DateTime.UtcNow.Subtract(sPWorkflow.Created).TotalSeconds);
			}
		}
		catch (Exception)
		{
		}
	}

	public void TerminateInstance(object sender, WorkflowEventArgs instance)
	{
		Exception ex = null;
		SPWorkflow sPWorkflow = null;
		try
		{
			ULS.SendTraceTag(943224946u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "WinWF Internal Error, terminating workflow Id# {0}", instance.WorkflowInstance.InstanceId.ToString());
			sPWorkflow = FetchRunningInstance(instance.WorkflowInstance.InstanceId);
			if (sPWorkflow != null)
			{
				ex = sPWorkflow.LastRuntimeError;
			}
			if (instance is WorkflowTerminatedEventArgs && sPWorkflow != null && sPWorkflow.HistoryList != null)
			{
				ex = ((WorkflowTerminatedEventArgs)instance).Exception;
				SPWorkflowHistoryEventType eventId = SPWorkflowHistoryEventType.WorkflowError;
				string description = null;
				string otherData = null;
				if (ex is WorkflowTerminatedException)
				{
					ULS.SendTraceTag(8741658u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow instance \"{0}\" was terminated due the stop workflow action. The workflow state will be completed and might contain a user defined message in the workflow history list.", instance.WorkflowInstance.InstanceId.ToString());
					description = ex.Message;
					eventId = SPWorkflowHistoryEventType.WorkflowCompleted;
				}
				else if (ex is SPUserCodeSolutionExecutionFailedException || ex is SPUserCodeExecutionPipelineFailedException || ex is SPUserCodeNoAvailableServersFoundException)
				{
					ULS.SendTraceTag(4284738u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Sandbox workflow error: {0}", ex);
					if (ex is SPUserCodeSolutionExecutionFailedException)
					{
						if (ex.InnerException != null)
						{
							description = ((!(ex.InnerException is SPUserCodeSolutionProxiedException) || ex.InnerException.InnerException == null) ? string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowSandboxExecutionFailed"), new object[1] { ex.InnerException.Message }) : SPResource.GetString("WorkflowSandboxCodeHitException"));
						}
					}
					else if (ex is SPUserCodeExecutionPipelineFailedException || ex is SPUserCodeNoAvailableServersFoundException)
					{
						description = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowSandboxFailure"), new object[1] { ex.Message });
					}
					otherData = string.Empty;
				}
				else
				{
					description = SPUtility.FormatStringForTextField(SPResource.GetString("WFHistWorkflowErrorDesc"), sPWorkflow.ParentAssociation.Name);
					otherData = string.Empty;
					ULS.SendTraceTag(959996980u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", ex.ToString());
				}
				sPWorkflow.CreateHistoryEvent((int)eventId, null, null, DateTime.UtcNow.Subtract(sPWorkflow.Created), "", description, otherData);
				sPWorkflow.CreateHistoryEvent((int)eventId, null, null, DateTime.UtcNow.Subtract(sPWorkflow.Created), "", string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowErrorMoreInfoLink"), new object[1] { "https://go.microsoft.com/fwlink/?LinkID=323543&clcid=0x409" }), string.Empty);
			}
			TerminateInstance(instance.WorkflowInstance.InstanceId);
			ReleaseInstance(sender, instance);
		}
		catch
		{
		}
		if (sPWorkflow == null)
		{
			return;
		}
		try
		{
			SPWorkflowState sPWorkflowState = SPWorkflowState.Completed | SPWorkflowState.Cancelled | SPWorkflowState.Terminated;
			if ((sPWorkflow.InternalState & sPWorkflowState) != SPWorkflowState.None)
			{
				SPWorkflowEventCompletionType completionType = (((sPWorkflow.InternalState & SPWorkflowState.NotStarted) == SPWorkflowState.NotStarted) ? SPWorkflowEventCompletionType.FailedOnStart : (((sPWorkflow.InternalState & SPWorkflowState.Completed) == SPWorkflowState.Completed) ? SPWorkflowEventCompletionType.InternallyTerminated : SPWorkflowEventCompletionType.Errored));
				Exception errorException = ex;
				int terminatedByUserId = sPWorkflow.ParentWeb?.CurrentUser.ID ?? SPWorkflowEventProperties.defaultTerminatedById;
				SPWorkflowEventManager.FireWorkflowCompletedEvent(sPWorkflow, completionType, terminatedByUserId, errorException);
				SQM.AddToAvgDp(SQMDP.DATAID_WFLOWRUNDURATION, (uint)DateTime.UtcNow.Subtract(sPWorkflow.Created).TotalSeconds);
			}
		}
		catch (Exception)
		{
		}
	}

	public void SuspendInstance(object sender, WorkflowEventArgs instance)
	{
		if (instance.WorkflowInstance != null)
		{
			instance.WorkflowInstance.Resume();
		}
		else
		{
			TerminateInstance(sender, instance);
		}
	}

	public void ExceptionNotHandled(object sender, ServicesExceptionNotHandledEventArgs args)
	{
		try
		{
			SPWorkflow sPWorkflow = FetchRunningInstance(args.WorkflowInstanceId);
			Exception ex = null;
			if (sPWorkflow != null)
			{
				ex = args.Exception;
				string description = SPUtility.FormatStringForTextField(SPResource.GetString("WFHistWorkflowErrorDesc"), sPWorkflow.ParentAssociation.Name);
				string empty = string.Empty;
				ULS.SendTraceTag(959996981u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", ex.ToString());
				sPWorkflow.CreateHistoryEvent(10, null, null, sPWorkflow.Created - DateTime.Now, "", description, empty);
			}
			TerminateInstance(args.WorkflowInstanceId);
			ReleaseInstance(args.WorkflowInstanceId);
			if (sPWorkflow != null)
			{
				SPWorkflowState sPWorkflowState = SPWorkflowState.Completed | SPWorkflowState.Cancelled | SPWorkflowState.Terminated;
				if ((sPWorkflow.InternalState & sPWorkflowState) != SPWorkflowState.None)
				{
					SPWorkflowEventCompletionType completionType = (((sPWorkflow.InternalState & SPWorkflowState.NotStarted) == SPWorkflowState.NotStarted) ? SPWorkflowEventCompletionType.FailedOnStart : SPWorkflowEventCompletionType.Errored);
					Exception errorException = ex;
					int terminatedByUserId = sPWorkflow.ParentWeb?.CurrentUser.ID ?? SPWorkflowEventProperties.defaultTerminatedById;
					SPWorkflowEventManager.FireWorkflowCompletedEvent(sPWorkflow, completionType, terminatedByUserId, errorException);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3540889u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", ex2);
		}
	}

	public void ReleaseInstance(object sender, WorkflowEventArgs instance)
	{
		ReleaseInstance(instance.WorkflowInstance.InstanceId);
	}

	private void VerifyCurrentInstance(Guid instanceId, string location)
	{
		lock (base.SyncRoot)
		{
			if (s_currentInstance != null && s_currentInstance.InstanceId != instanceId)
			{
				ULS.SendTraceTag(1698195575u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Mismatched workflow found in {0}: have {1}, given {2}.", location, s_currentInstance.InstanceId.ToString(), instanceId.ToString());
			}
		}
	}

	public override void ReleaseInstance(Guid instanceId)
	{
		lock (base.SyncRoot)
		{
			base.ReleaseInstance(instanceId);
			if (s_currentInstance != null)
			{
				s_currentInstance.DoneProcessingEvents();
			}
		}
	}

	public override void TerminateInstance(Guid instanceId)
	{
		VerifyCurrentInstance(instanceId, "TerminateInstance");
		lock (base.SyncRoot)
		{
			if (s_currentInstance != null)
			{
				s_currentInstance.TerminateProcessing();
			}
		}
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
			return LoadWorkflowAssembly(Manager, args.Name);
		}
		finally
		{
			_noRecurseLoading = false;
		}
	}

	internal void ProcessMoreEvents(SPWinOeWorkflow workflow, Collection<SPWorkflowEvent> events)
	{
		if (!workflow.HasNewEvents || workflow.PendingEvents.EndProcessing() || !workflow.ProcessMoreEvents())
		{
			return;
		}
		events.Clear();
		workflow.PendingEvents.BeginProcessing();
		foreach (SPWorkflowEvent pendingEvent in workflow.PendingEvents)
		{
			events.Add(pendingEvent);
		}
	}

	public override bool DehydrateInstance(SPWorkflowInstance workflow)
	{
		bool result = false;
		if (workflow != null && m_WinOeHostServices != null)
		{
			lock (base.SyncRoot)
			{
				if (s_currentInstance == null || s_currentInstance.InstanceId != workflow.InstanceId)
				{
					return false;
				}
			}
			try
			{
				foreach (WorkflowInstance loadedWorkflow in m_WinOeHostServices.GetLoadedWorkflows())
				{
					if (loadedWorkflow.InstanceId == workflow.InstanceId)
					{
						loadedWorkflow.Unload();
						break;
					}
				}
				result = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926049647u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "DehydrateInstance: {0}", ex.ToString());
			}
		}
		return result;
	}

	public override bool Stop(TimeSpan timeOut)
	{
		if (m_WinOeHostServices != null)
		{
			Manager.OnStop -= Stop;
			TimeSpan timeOut2 = new TimeSpan(0, 1, 0);
			WaitUntilAllInstancesIdle(timeOut2);
			m_WinOeHostServices.StopRuntime();
			return WaitUntilAllInstancesIdle(timeOut);
		}
		return true;
	}

	public void Send(SPWorkflow workflow, SPWinOeWorkflow winoeworkflow, SPWorkflowEvent e)
	{
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		HttpContext current = HttpContext.Current;
		try
		{
			if (e.EventType == SPWorkflowGUIDs.WorkflowTimerType)
			{
				WorkflowInstance workflow2 = m_WinOeHostServices.GetWorkflow(winoeworkflow.InstanceId);
				ULS.SendTraceTag(1878146u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Running timer event for workflow instance {0}, IsLocked: {1}", workflow2.InstanceId, winoeworkflow.IsLocked);
				workflow2.Load();
				if (workflow2.GetWorkflowNextTimerExpiration() > DateTime.UtcNow)
				{
					ULS.SendTraceTag(1878147u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Calling TryUnload() for instance {0}, IsLocked: {1}, after running timer event", workflow2.InstanceId, winoeworkflow.IsLocked);
					bool flag = workflow2.TryUnload();
					ULS.SendTraceTag(1878148u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Called TryUnload() for instance {0}, IsLocked: {1}, after running timer event, result: {2}", workflow2.InstanceId, winoeworkflow.IsLocked, flag);
				}
			}
			else
			{
				SPPendingWork eventDequeue = null;
				if (e.WorkItem != null)
				{
					eventDequeue = new SPPendingWork(args: new object[1] { e.WorkItem }, method: WorkItemDequeue);
				}
				AppDomain.CurrentDomain.AssemblyResolve += ResolveNoCodeAssembly;
				SPWorkflowExternalDataExchangeService sPWorkflowExternalDataExchangeService = m_services[e.EventType];
				if (sPWorkflowExternalDataExchangeService != null)
				{
					if (e.IsActivation)
					{
						WorkflowInstance workflowInstance = m_WinOeHostServices.CreateWorkflow(winoeworkflow.ScheduleType, null, winoeworkflow.InstanceId);
						try
						{
							sPWorkflowExternalDataExchangeService.RunEvent(e, workflow, winoeworkflow.PendingWorkBatch, eventDequeue);
						}
						catch (EventDeliveryFailedException)
						{
						}
						workflowInstance.Start();
						SPWorkflowEventManager.FireWorkflowStartedEvent(workflow, (string)e.EventData[0], (string)e.EventData[2]);
					}
					else
					{
						ULS.SendTraceTag(1878149u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Running non-timer event for instance {0}, internal state: {1}, processing id: {2}", workflow.InstanceId, workflow.InternalState, workflow.ProcessingId);
						sPWorkflowExternalDataExchangeService.RunEvent(e, workflow, winoeworkflow.PendingWorkBatch, eventDequeue);
					}
				}
			}
			ManualWorkflowSchedulerService manualWorkflowSchedulerService = m_WinOeHostServices.GetService(typeof(ManualWorkflowSchedulerService)) as ManualWorkflowSchedulerService;
			manualWorkflowSchedulerService.RunWorkflow(winoeworkflow.InstanceId);
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			Thread.CurrentPrincipal = currentPrincipal;
			HttpContext.Current = current;
			AppDomain.CurrentDomain.AssemblyResolve -= ResolveNoCodeAssembly;
		}
	}

	private Assembly ResolveNoCodeAssembly(object sender, ResolveEventArgs args)
	{
		if (!AssemblyNameTable.ContainsKey(args.Name))
		{
			AssemblyNameTable[args.Name] = null;
			AssemblyNameTable[args.Name] = SPNoCodeXomlCompiler.ResolveWorkflowAssembly(sender, args);
		}
		return (Assembly)AssemblyNameTable[args.Name];
	}

	private void WorkItemDequeue(Transaction txn, params object[] transData)
	{
		try
		{
			if (transData[0] is SPWorkItem sPWorkItem)
			{
				sPWorkItem.Delete();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926049648u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Workflow WorkItem Dequeue: {0}", ex.ToString());
			txn.Rollback();
			throw;
		}
	}

	internal Activity GetWorkflowDefinition(Type type)
	{
		if (null == type)
		{
			return null;
		}
		Activity activity = (Activity)WorkflowDefinitionTable[type.AssemblyQualifiedName];
		if (activity != null)
		{
			return activity;
		}
		lock (WorkflowDefinitionTable.SyncRoot)
		{
			activity = (Activity)WorkflowDefinitionTable[type.AssemblyQualifiedName];
			if (activity == null)
			{
				WorkflowInstance workflowInstance = m_WinOeHostServices.CreateWorkflow(type);
				if (workflowInstance != null)
				{
					activity = workflowInstance.GetWorkflowDefinition();
					WorkflowDefinitionTable[type.AssemblyQualifiedName] = activity;
				}
			}
		}
		return activity;
	}
}
