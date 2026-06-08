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

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C3 RID: 9411
	internal class SPWinOeHostServices : SPWorkflowHostServiceBase, IDisposable
	{
		// Token: 0x06017001 RID: 94209 RVA: 0x008C5F84 File Offset: 0x008C4184
		public SPWinOeHostServices(SPSite site, SPWeb web, SPWorkflowManager manager, SPWorkflowEngine engine)
			: base("SPWinOeHostServices", site, web, manager, engine)
		{
			if (!(engine is SPWinOeEngine))
			{
				throw new ArgumentNullException();
			}
			this.m_engine = engine;
			this.m_manager = manager;
			WorkflowRuntimeSection workflowRuntimeSection = new WorkflowRuntimeSection();
			workflowRuntimeSection.ValidateOnCreate = true;
			WorkflowRuntimeServiceElement workflowRuntimeServiceElement = new WorkflowRuntimeServiceElement();
			WorkflowRuntimeServiceElement workflowRuntimeServiceElement2 = new WorkflowRuntimeServiceElement();
			workflowRuntimeServiceElement.Type = typeof(DefaultWorkflowCommitWorkBatchService).AssemblyQualifiedName;
			workflowRuntimeServiceElement2.Type = typeof(ManualWorkflowSchedulerService).AssemblyQualifiedName;
			workflowRuntimeSection.Services.Add(workflowRuntimeServiceElement);
			workflowRuntimeSection.Services.Add(workflowRuntimeServiceElement2);
			this.m_WinOeHostServices = new WorkflowRuntime(workflowRuntimeSection);
			this.m_WinOeHostServices.AddService(new SPWinOePersistenceService());
			(this.m_WinOeHostServices.GetService(typeof(SPWinOePersistenceService)) as SPWinOePersistenceService).Host = this;
			this.m_WinOeHostServices.WorkflowCreated += this.TrackInstance;
			this.m_WinOeHostServices.WorkflowLoaded += this.TrackInstance;
			this.m_WinOeHostServices.WorkflowCompleted += new EventHandler<WorkflowCompletedEventArgs>(this.CompleteInstance);
			this.m_WinOeHostServices.WorkflowUnloaded += this.ReleaseInstance;
			this.m_WinOeHostServices.WorkflowTerminated += new EventHandler<WorkflowTerminatedEventArgs>(this.TerminateInstance);
			this.m_WinOeHostServices.WorkflowAborted += this.TerminateInstance;
			this.m_WinOeHostServices.WorkflowSuspended += new EventHandler<WorkflowSuspendedEventArgs>(this.SuspendInstance);
			this.m_WinOeHostServices.ServicesExceptionNotHandled += this.ExceptionNotHandled;
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			try
			{
				Thread.CurrentPrincipal = null;
				this.m_WinOeHostServices.StartRuntime();
			}
			catch
			{
				throw;
			}
			finally
			{
				Thread.CurrentPrincipal = currentPrincipal;
			}
			this.m_WinOeHostServices.AddService(new SPWinOESubscriptionService(this));
			ExternalDataExchangeService externalDataExchangeService = this.m_WinOeHostServices.GetService(typeof(ExternalDataExchangeService)) as ExternalDataExchangeService;
			if (externalDataExchangeService == null)
			{
				externalDataExchangeService = new ExternalDataExchangeService();
				this.m_WinOeHostServices.AddService(externalDataExchangeService);
			}
			lock (this)
			{
				if (this.m_services == null)
				{
					this.m_services = new SPWorkflowExternalDataExchangeServiceCollection();
					SPWinOeHostServices.EnsurePluggableServices(site, this.m_services, externalDataExchangeService);
				}
			}
			foreach (object obj in this.m_services)
			{
				SPWorkflowExternalDataExchangeService spworkflowExternalDataExchangeService = (SPWorkflowExternalDataExchangeService)obj;
				spworkflowExternalDataExchangeService.SetHost(this);
				externalDataExchangeService.AddService(spworkflowExternalDataExchangeService);
			}
			if (externalDataExchangeService.GetService(typeof(ISharePointService)) == null)
			{
				throw new SPException("TODO: write this exception text for missing ISharePointService as plugged service");
			}
			manager.OnStop += this.Stop;
			string text = "Microsoft.SharePoint.WorkflowActions, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			string text2 = "Microsoft.SharePoint.WorkflowActions, Culture=neutral, PublicKeyToken=null";
			AssemblyName assemblyName = new AssemblyName(text);
			Version version = typeof(SPWinOeHostServices).Assembly.GetName().Version;
			assemblyName.Version = version;
			Assembly assembly = Assembly.Load(assemblyName.FullName);
			AssemblyName assemblyName2 = new AssemblyName(text2);
			assemblyName2.Version = version;
			SPWinOeHostServices._assemblyNameTable = Hashtable.Synchronized(new Hashtable());
			SPWinOeHostServices._assemblyNameTable.Add(assemblyName2.ToString(), assembly);
			Version version2 = new Version("12.0.0.0");
			while (version2.Major < version.Major)
			{
				assemblyName2.Version = version2;
				SPWinOeHostServices._assemblyNameTable.Add(assemblyName2.ToString(), assembly);
				version2 = new Version(version2.Major + 1, 0, 0, 0);
			}
		}

		// Token: 0x06017002 RID: 94210 RVA: 0x008C6338 File Offset: 0x008C4538
		public void Dispose()
		{
			if (SPWinOeHostServices.s_currentInstance != null)
			{
				SPWinOeHostServices.s_currentInstance.Dispose();
				SPWinOeHostServices.s_currentInstance = null;
			}
			if (this.m_WinOeHostServices != null)
			{
				this.m_WinOeHostServices.Dispose();
				this.m_WinOeHostServices = null;
			}
		}

		// Token: 0x06017003 RID: 94211 RVA: 0x008C636C File Offset: 0x008C456C
		public SPWorkflowInstance AcquireInstanceLock(SPWorkflowInstance instance)
		{
			SPWorkflowInstance spworkflowInstance;
			try
			{
				if (SPWinOeHostServices._inWFOnThread)
				{
					ULS.SendTraceTag(1718837814U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Workflow ID={0} attempting to run on a thread currently executing workflow ID={1}.  This workflow will be run at a later time.", new object[]
					{
						instance.InstanceId.ToString(),
						(SPWinOeHostServices.s_currentInstance != null) ? SPWinOeHostServices.s_currentInstance.InstanceId.ToString() : string.Empty
					});
					spworkflowInstance = null;
				}
				else
				{
					SPWinOeHostServices._inWFOnThread = true;
					lock (base.SyncRoot)
					{
						SPWinOeHostServices.s_currentInstance = instance as SPWinOeWorkflow;
					}
					SPWorkflow spworkflow = base.FetchRunningInstance(instance.InstanceId);
					foreach (object obj in this.m_services)
					{
						SPWorkflowExternalDataExchangeService spworkflowExternalDataExchangeService = (SPWorkflowExternalDataExchangeService)obj;
						spworkflowExternalDataExchangeService.TriggerBeforeWorkflowRun(spworkflow, this.CurrentWorkflowInstance.PendingWorkBatch);
					}
					spworkflowInstance = instance;
				}
			}
			catch
			{
				spworkflowInstance = null;
			}
			return spworkflowInstance;
		}

		// Token: 0x06017004 RID: 94212 RVA: 0x008C64CC File Offset: 0x008C46CC
		public void ReleaseInstanceLock(SPWorkflowInstance instance)
		{
			lock (base.SyncRoot)
			{
				if (SPWinOeHostServices.s_currentInstance == null || SPWinOeHostServices.s_currentInstance.InstanceId != instance.InstanceId)
				{
					return;
				}
			}
			try
			{
				foreach (object obj in this.m_services)
				{
					SPWorkflowExternalDataExchangeService spworkflowExternalDataExchangeService = (SPWorkflowExternalDataExchangeService)obj;
					spworkflowExternalDataExchangeService.TriggerAfterWorkflowRun(instance.InstanceId);
				}
				lock (base.SyncRoot)
				{
					SPWinOeHostServices.s_currentInstance = null;
				}
			}
			finally
			{
				SPWinOeHostServices._inWFOnThread = false;
			}
		}

		// Token: 0x17006E20 RID: 28192
		// (get) Token: 0x06017005 RID: 94213 RVA: 0x008C65C4 File Offset: 0x008C47C4
		public new SPWorkflowEngine Engine
		{
			get
			{
				return this.m_engine;
			}
		}

		// Token: 0x17006E21 RID: 28193
		// (get) Token: 0x06017006 RID: 94214 RVA: 0x008C65CC File Offset: 0x008C47CC
		public new SPWorkflowManager Manager
		{
			get
			{
				return this.m_manager;
			}
		}

		// Token: 0x17006E22 RID: 28194
		// (get) Token: 0x06017007 RID: 94215 RVA: 0x008C65D4 File Offset: 0x008C47D4
		public override bool IsReentrant
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006E23 RID: 28195
		// (get) Token: 0x06017008 RID: 94216 RVA: 0x008C65D7 File Offset: 0x008C47D7
		public override bool IsGlobal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006E24 RID: 28196
		// (get) Token: 0x06017009 RID: 94217 RVA: 0x008C65DC File Offset: 0x008C47DC
		public SPPendingWorkBatch PendingWorkBatch
		{
			get
			{
				SPWinOeWorkflow currentWorkflowInstance = this.CurrentWorkflowInstance;
				if (currentWorkflowInstance != null)
				{
					return currentWorkflowInstance.PendingWorkBatch;
				}
				return null;
			}
		}

		// Token: 0x17006E25 RID: 28197
		// (get) Token: 0x0601700A RID: 94218 RVA: 0x008C65FC File Offset: 0x008C47FC
		private static Hashtable AssemblyTable
		{
			get
			{
				if (SPWinOeHostServices._assemblyTable == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPWinOeHostServices._assemblyTable == null)
						{
							SPWinOeHostServices._assemblyTable = Hashtable.Synchronized(new Hashtable());
						}
					}
				}
				return SPWinOeHostServices._assemblyTable;
			}
		}

		// Token: 0x17006E26 RID: 28198
		// (get) Token: 0x0601700B RID: 94219 RVA: 0x008C6650 File Offset: 0x008C4850
		private static Hashtable WorkflowDefinitionTable
		{
			get
			{
				if (SPWinOeHostServices._workflowDefinitionTable == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPWinOeHostServices._workflowDefinitionTable == null)
						{
							SPWinOeHostServices._workflowDefinitionTable = Hashtable.Synchronized(new Hashtable());
						}
					}
				}
				return SPWinOeHostServices._workflowDefinitionTable;
			}
		}

		// Token: 0x17006E27 RID: 28199
		// (get) Token: 0x0601700C RID: 94220 RVA: 0x008C66A4 File Offset: 0x008C48A4
		internal static Hashtable AssemblyNameTable
		{
			get
			{
				return SPWinOeHostServices._assemblyNameTable;
			}
		}

		// Token: 0x17006E28 RID: 28200
		// (get) Token: 0x0601700D RID: 94221 RVA: 0x008C66AC File Offset: 0x008C48AC
		private static Hashtable WorkflowAssemblyTable
		{
			get
			{
				if (SPWinOeHostServices._workflowAssemblyTable == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPWinOeHostServices._workflowAssemblyTable == null)
						{
							SPWinOeHostServices._workflowAssemblyTable = Hashtable.Synchronized(new Hashtable());
						}
					}
				}
				return SPWinOeHostServices._workflowAssemblyTable;
			}
		}

		// Token: 0x17006E29 RID: 28201
		// (get) Token: 0x0601700E RID: 94222 RVA: 0x008C6700 File Offset: 0x008C4900
		public static IWorkBatch CurrentBatch
		{
			get
			{
				return WorkflowEnvironment.WorkBatch;
			}
		}

		// Token: 0x17006E2A RID: 28202
		// (get) Token: 0x0601700F RID: 94223 RVA: 0x008C6707 File Offset: 0x008C4907
		public static Guid CurrentWorkflowId
		{
			get
			{
				return WorkflowEnvironment.WorkflowInstanceId;
			}
		}

		// Token: 0x17006E2B RID: 28203
		// (get) Token: 0x06017010 RID: 94224 RVA: 0x008C670E File Offset: 0x008C490E
		public SPWorkflow CurrentWorkflow
		{
			get
			{
				return base.FetchRunningInstance(SPWinOeHostServices.CurrentWorkflowId);
			}
		}

		// Token: 0x17006E2C RID: 28204
		// (get) Token: 0x06017011 RID: 94225 RVA: 0x008C671C File Offset: 0x008C491C
		public SPWinOeWorkflow CurrentWorkflowInstance
		{
			get
			{
				SPWinOeWorkflow spwinOeWorkflow;
				lock (base.SyncRoot)
				{
					spwinOeWorkflow = SPWinOeHostServices.s_currentInstance;
				}
				return spwinOeWorkflow;
			}
		}

		// Token: 0x06017012 RID: 94226 RVA: 0x008C6760 File Offset: 0x008C4960
		internal static void EnsurePluggableServices(SPSite site, SPWorkflowExternalDataExchangeServiceCollection services, ExternalDataExchangeService existingServices)
		{
			ServiceConfigurationSection serviceConfigurationSection = (ServiceConfigurationSection)SPWorkflowManager.GetWorkflowConfurationSection(site, "SharePoint/WorkflowServices");
			foreach (object obj in serviceConfigurationSection.PluggedServices)
			{
				ServiceConfigurationElement serviceConfigurationElement = (ServiceConfigurationElement)obj;
				services.Add(serviceConfigurationElement);
			}
		}

		// Token: 0x06017013 RID: 94227 RVA: 0x008C67CC File Offset: 0x008C49CC
		internal static Assembly LoadDeclarativeAssembly(SPWorkflowAssociation association)
		{
			return SPWinOeHostServices.LoadDeclarativeAssembly(association, false);
		}

		// Token: 0x06017014 RID: 94228 RVA: 0x008C67D8 File Offset: 0x008C49D8
		internal static Assembly LoadDeclarativeAssembly(SPWorkflowAssociation association, bool fallback)
		{
			Assembly assembly = null;
			AssemblyLockPair assemblyLockPair = (AssemblyLockPair)SPWinOeHostServices.AssemblyTable[association.TemplateIdSet.CodeBesideAssm];
			if (assemblyLockPair == null)
			{
				lock (SPWinOeHostServices._assemblyTable.SyncRoot)
				{
					assemblyLockPair = (AssemblyLockPair)SPWinOeHostServices.AssemblyTable[association.TemplateIdSet.CodeBesideAssm];
					if (assemblyLockPair == null)
					{
						assemblyLockPair = new AssemblyLockPair();
						SPWinOeHostServices.AssemblyTable[association.TemplateIdSet.CodeBesideAssm] = assemblyLockPair;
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
								SPWinOeHostServices.AssemblyNameTable[assemblyLockPair.CompiledFallbackAssembly.FullName] = assemblyLockPair.CompiledFallbackAssembly;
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
							SPWinOeHostServices.AssemblyNameTable[assemblyLockPair.CompiledAssembly.FullName] = assemblyLockPair.CompiledAssembly;
						}
						assembly = assemblyLockPair.CompiledAssembly;
					}
				}
			}
			return assembly;
		}

		// Token: 0x06017015 RID: 94229 RVA: 0x008C69B0 File Offset: 0x008C4BB0
		internal static Assembly LoadWorkflowAssembly(SPWorkflowManager manager, string name)
		{
			Assembly assembly = (Assembly)SPWinOeHostServices.WorkflowAssemblyTable[name];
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
				ULS.SendTraceTag(926251374U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Load Workflow Assembly: {0}", new object[] { ex.ToString() });
				throw;
			}
			SPWinOeHostServices.WorkflowAssemblyTable[name] = assembly;
			return assembly;
		}

		// Token: 0x06017016 RID: 94230 RVA: 0x008C6A48 File Offset: 0x008C4C48
		public override SPWorkflowInstance CreateInstance(SPWorkflow workflow)
		{
			SPWorkflowAssociation parentAssociation = workflow.ParentAssociation;
			if (parentAssociation == null)
			{
				return null;
			}
			lock (base.SyncRoot)
			{
				if (SPWinOeHostServices.s_currentInstance != null && SPWinOeHostServices.s_currentInstance.InstanceId == workflow.InstanceId)
				{
					return SPWinOeHostServices.s_currentInstance;
				}
			}
			if (parentAssociation.TemplateIdSet.CodeBesideAssm == null || parentAssociation.TemplateIdSet.CodeBesideClass == null)
			{
				throw new ArgumentNullException("workflow");
			}
			Assembly assembly;
			if (SPNoCodeXomlCompiler.AssemblyNameCouldBeNoCodeXoml(parentAssociation.TemplateIdSet.CodeBesideAssm))
			{
				assembly = SPWinOeHostServices.LoadDeclarativeAssembly(parentAssociation);
			}
			else
			{
				assembly = SPWinOeHostServices.LoadWorkflowAssembly(this.Manager, parentAssociation.TemplateIdSet.CodeBesideAssm);
			}
			workflow.ShowWorkflowStatusField();
			base.CreateInstance(workflow);
			return new SPWinOeWorkflow(assembly.GetType(parentAssociation.TemplateIdSet.CodeBesideClass, true, false), assembly, this, this.Engine, workflow);
		}

		// Token: 0x06017017 RID: 94231 RVA: 0x008C6B44 File Offset: 0x008C4D44
		public void TrackInstance(object sender, WorkflowEventArgs instance)
		{
			if (instance != null && instance.WorkflowInstance != null)
			{
				this.VerifyCurrentInstance(instance.WorkflowInstance.InstanceId, "TrackInstance");
				if (this.CurrentWorkflowInstance != null)
				{
					this.CurrentWorkflowInstance.Hydrate();
				}
			}
		}

		// Token: 0x06017018 RID: 94232 RVA: 0x008C6B7C File Offset: 0x008C4D7C
		public void CompleteInstance(object sender, WorkflowEventArgs instance)
		{
			try
			{
				SPWorkflow spworkflow = base.FetchRunningInstance(instance.WorkflowInstance.InstanceId);
				this.ReleaseInstance(sender, instance);
				if (spworkflow != null)
				{
					SPWeb parentWeb = spworkflow.ParentWeb;
					int num = ((parentWeb != null) ? parentWeb.CurrentUser.ID : SPWorkflowEventProperties.defaultTerminatedById);
					SPWorkflowEventCompletionType spworkflowEventCompletionType = SPWorkflowEventCompletionType.Completed;
					SPWorkflowEventManager.FireWorkflowCompletedEvent(spworkflow, spworkflowEventCompletionType, num, null);
					SQM.AddToAvgDp(SQMDP.DATAID_WFLOWRUNDURATION, (uint)DateTime.UtcNow.Subtract(spworkflow.Created).TotalSeconds);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06017019 RID: 94233 RVA: 0x008C6C10 File Offset: 0x008C4E10
		public void TerminateInstance(object sender, WorkflowEventArgs instance)
		{
			Exception ex = null;
			SPWorkflow spworkflow = null;
			try
			{
				ULS.SendTraceTag(943224946U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "WinWF Internal Error, terminating workflow Id# {0}", new object[] { instance.WorkflowInstance.InstanceId.ToString() });
				spworkflow = base.FetchRunningInstance(instance.WorkflowInstance.InstanceId);
				if (spworkflow != null)
				{
					ex = spworkflow.LastRuntimeError;
				}
				if (instance is WorkflowTerminatedEventArgs && spworkflow != null && spworkflow.HistoryList != null)
				{
					ex = ((WorkflowTerminatedEventArgs)instance).Exception;
					SPWorkflowHistoryEventType spworkflowHistoryEventType = SPWorkflowHistoryEventType.WorkflowError;
					string text = null;
					string text2 = null;
					if (ex is WorkflowTerminatedException)
					{
						ULS.SendTraceTag(8741658U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow instance \"{0}\" was terminated due the stop workflow action. The workflow state will be completed and might contain a user defined message in the workflow history list.", new object[] { instance.WorkflowInstance.InstanceId.ToString() });
						text = ex.Message;
						spworkflowHistoryEventType = SPWorkflowHistoryEventType.WorkflowCompleted;
					}
					else if (ex is SPUserCodeSolutionExecutionFailedException || ex is SPUserCodeExecutionPipelineFailedException || ex is SPUserCodeNoAvailableServersFoundException)
					{
						ULS.SendTraceTag(4284738U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Sandbox workflow error: {0}", new object[] { ex });
						if (ex is SPUserCodeSolutionExecutionFailedException)
						{
							if (ex.InnerException != null)
							{
								if (ex.InnerException is SPUserCodeSolutionProxiedException && ex.InnerException.InnerException != null)
								{
									text = SPResource.GetString("WorkflowSandboxCodeHitException", new object[0]);
								}
								else
								{
									text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowSandboxExecutionFailed", new object[0]), new object[] { ex.InnerException.Message });
								}
							}
						}
						else if (ex is SPUserCodeExecutionPipelineFailedException || ex is SPUserCodeNoAvailableServersFoundException)
						{
							text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowSandboxFailure", new object[0]), new object[] { ex.Message });
						}
						text2 = string.Empty;
					}
					else
					{
						text = SPUtility.FormatStringForTextField(SPResource.GetString("WFHistWorkflowErrorDesc", new object[0]), spworkflow.ParentAssociation.Name);
						text2 = string.Empty;
						ULS.SendTraceTag(959996980U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", new object[] { ex.ToString() });
					}
					spworkflow.CreateHistoryEvent((int)spworkflowHistoryEventType, null, null, DateTime.UtcNow.Subtract(spworkflow.Created), "", text, text2);
					spworkflow.CreateHistoryEvent((int)spworkflowHistoryEventType, null, null, DateTime.UtcNow.Subtract(spworkflow.Created), "", string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowErrorMoreInfoLink", new object[0]), new object[] { "https://go.microsoft.com/fwlink/?LinkID=323543&clcid=0x409" }), string.Empty);
				}
				this.TerminateInstance(instance.WorkflowInstance.InstanceId);
				this.ReleaseInstance(sender, instance);
			}
			catch
			{
			}
			if (spworkflow != null)
			{
				try
				{
					SPWorkflowState spworkflowState = SPWorkflowState.Completed | SPWorkflowState.Cancelled | SPWorkflowState.Terminated;
					if ((spworkflow.InternalState & spworkflowState) != SPWorkflowState.None)
					{
						SPWorkflowEventCompletionType spworkflowEventCompletionType = (((spworkflow.InternalState & SPWorkflowState.NotStarted) == SPWorkflowState.NotStarted) ? SPWorkflowEventCompletionType.FailedOnStart : (((spworkflow.InternalState & SPWorkflowState.Completed) == SPWorkflowState.Completed) ? SPWorkflowEventCompletionType.InternallyTerminated : SPWorkflowEventCompletionType.Errored));
						Exception ex2 = ex;
						SPWeb parentWeb = spworkflow.ParentWeb;
						int num = ((parentWeb != null) ? parentWeb.CurrentUser.ID : SPWorkflowEventProperties.defaultTerminatedById);
						SPWorkflowEventManager.FireWorkflowCompletedEvent(spworkflow, spworkflowEventCompletionType, num, ex2);
						SQM.AddToAvgDp(SQMDP.DATAID_WFLOWRUNDURATION, (uint)DateTime.UtcNow.Subtract(spworkflow.Created).TotalSeconds);
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0601701A RID: 94234 RVA: 0x008C6FBC File Offset: 0x008C51BC
		public void SuspendInstance(object sender, WorkflowEventArgs instance)
		{
			if (instance.WorkflowInstance != null)
			{
				instance.WorkflowInstance.Resume();
				return;
			}
			this.TerminateInstance(sender, instance);
		}

		// Token: 0x0601701B RID: 94235 RVA: 0x008C6FDC File Offset: 0x008C51DC
		public void ExceptionNotHandled(object sender, ServicesExceptionNotHandledEventArgs args)
		{
			try
			{
				SPWorkflow spworkflow = base.FetchRunningInstance(args.WorkflowInstanceId);
				Exception ex = null;
				if (spworkflow != null)
				{
					ex = args.Exception;
					string text = SPUtility.FormatStringForTextField(SPResource.GetString("WFHistWorkflowErrorDesc", new object[0]), spworkflow.ParentAssociation.Name);
					string empty = string.Empty;
					ULS.SendTraceTag(959996981U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", new object[] { ex.ToString() });
					spworkflow.CreateHistoryEvent(10, null, null, spworkflow.Created - DateTime.Now, "", text, empty);
				}
				this.TerminateInstance(args.WorkflowInstanceId);
				this.ReleaseInstance(args.WorkflowInstanceId);
				if (spworkflow != null)
				{
					SPWorkflowState spworkflowState = SPWorkflowState.Completed | SPWorkflowState.Cancelled | SPWorkflowState.Terminated;
					if ((spworkflow.InternalState & spworkflowState) != SPWorkflowState.None)
					{
						SPWorkflowEventCompletionType spworkflowEventCompletionType = (((spworkflow.InternalState & SPWorkflowState.NotStarted) == SPWorkflowState.NotStarted) ? SPWorkflowEventCompletionType.FailedOnStart : SPWorkflowEventCompletionType.Errored);
						Exception ex2 = ex;
						SPWeb parentWeb = spworkflow.ParentWeb;
						int num = ((parentWeb != null) ? parentWeb.CurrentUser.ID : SPWorkflowEventProperties.defaultTerminatedById);
						SPWorkflowEventManager.FireWorkflowCompletedEvent(spworkflow, spworkflowEventCompletionType, num, ex2);
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(3540889U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", new object[] { ex3 });
			}
		}

		// Token: 0x0601701C RID: 94236 RVA: 0x008C7134 File Offset: 0x008C5334
		public void ReleaseInstance(object sender, WorkflowEventArgs instance)
		{
			this.ReleaseInstance(instance.WorkflowInstance.InstanceId);
		}

		// Token: 0x0601701D RID: 94237 RVA: 0x008C7148 File Offset: 0x008C5348
		private void VerifyCurrentInstance(Guid instanceId, string location)
		{
			lock (base.SyncRoot)
			{
				if (SPWinOeHostServices.s_currentInstance != null && SPWinOeHostServices.s_currentInstance.InstanceId != instanceId)
				{
					ULS.SendTraceTag(1698195575U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Mismatched workflow found in {0}: have {1}, given {2}.", new object[]
					{
						location,
						SPWinOeHostServices.s_currentInstance.InstanceId.ToString(),
						instanceId.ToString()
					});
				}
			}
		}

		// Token: 0x0601701E RID: 94238 RVA: 0x008C71E8 File Offset: 0x008C53E8
		public override void ReleaseInstance(Guid instanceId)
		{
			lock (base.SyncRoot)
			{
				base.ReleaseInstance(instanceId);
				if (SPWinOeHostServices.s_currentInstance != null)
				{
					SPWinOeHostServices.s_currentInstance.DoneProcessingEvents();
				}
			}
		}

		// Token: 0x0601701F RID: 94239 RVA: 0x008C723C File Offset: 0x008C543C
		public override void TerminateInstance(Guid instanceId)
		{
			this.VerifyCurrentInstance(instanceId, "TerminateInstance");
			lock (base.SyncRoot)
			{
				if (SPWinOeHostServices.s_currentInstance != null)
				{
					SPWinOeHostServices.s_currentInstance.TerminateProcessing();
				}
			}
		}

		// Token: 0x06017020 RID: 94240 RVA: 0x008C7294 File Offset: 0x008C5494
		private Assembly ResolveWorkflowAssembly(object sender, ResolveEventArgs args)
		{
			if (SPWinOeHostServices._noRecurseLoading)
			{
				return null;
			}
			SPWinOeHostServices._noRecurseLoading = true;
			Assembly assembly = null;
			try
			{
				assembly = SPWinOeHostServices.LoadWorkflowAssembly(this.Manager, args.Name);
			}
			finally
			{
				SPWinOeHostServices._noRecurseLoading = false;
			}
			return assembly;
		}

		// Token: 0x06017021 RID: 94241 RVA: 0x008C72E0 File Offset: 0x008C54E0
		internal void ProcessMoreEvents(SPWinOeWorkflow workflow, Collection<SPWorkflowEvent> events)
		{
			if (workflow.HasNewEvents && !workflow.PendingEvents.EndProcessing() && workflow.ProcessMoreEvents())
			{
				events.Clear();
				workflow.PendingEvents.BeginProcessing();
				foreach (object obj in workflow.PendingEvents)
				{
					SPWorkflowEvent spworkflowEvent = (SPWorkflowEvent)obj;
					events.Add(spworkflowEvent);
				}
			}
		}

		// Token: 0x06017022 RID: 94242 RVA: 0x008C7368 File Offset: 0x008C5568
		public override bool DehydrateInstance(SPWorkflowInstance workflow)
		{
			bool flag = false;
			if (workflow != null && this.m_WinOeHostServices != null)
			{
				lock (base.SyncRoot)
				{
					if (SPWinOeHostServices.s_currentInstance == null || SPWinOeHostServices.s_currentInstance.InstanceId != workflow.InstanceId)
					{
						return false;
					}
				}
				try
				{
					foreach (WorkflowInstance workflowInstance in this.m_WinOeHostServices.GetLoadedWorkflows())
					{
						if (workflowInstance.InstanceId == workflow.InstanceId)
						{
							workflowInstance.Unload();
							break;
						}
					}
					flag = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(926049647U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "DehydrateInstance: {0}", new object[] { ex.ToString() });
				}
				return flag;
			}
			return flag;
		}

		// Token: 0x06017023 RID: 94243 RVA: 0x008C7478 File Offset: 0x008C5678
		public override bool Stop(TimeSpan timeOut)
		{
			if (this.m_WinOeHostServices != null)
			{
				this.Manager.OnStop -= this.Stop;
				TimeSpan timeSpan = new TimeSpan(0, 1, 0);
				this.WaitUntilAllInstancesIdle(timeSpan);
				this.m_WinOeHostServices.StopRuntime();
				return this.WaitUntilAllInstancesIdle(timeOut);
			}
			return true;
		}

		// Token: 0x06017024 RID: 94244 RVA: 0x008C74CC File Offset: 0x008C56CC
		public void Send(SPWorkflow workflow, SPWinOeWorkflow winoeworkflow, SPWorkflowEvent e)
		{
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			HttpContext httpContext = HttpContext.Current;
			try
			{
				if (e.EventType == SPWorkflowGUIDs.WorkflowTimerType)
				{
					WorkflowInstance workflow2 = this.m_WinOeHostServices.GetWorkflow(winoeworkflow.InstanceId);
					ULS.SendTraceTag(1878146U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Running timer event for workflow instance {0}, IsLocked: {1}", new object[] { workflow2.InstanceId, winoeworkflow.IsLocked });
					workflow2.Load();
					if (workflow2.GetWorkflowNextTimerExpiration() > DateTime.UtcNow)
					{
						ULS.SendTraceTag(1878147U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Calling TryUnload() for instance {0}, IsLocked: {1}, after running timer event", new object[] { workflow2.InstanceId, winoeworkflow.IsLocked });
						bool flag = workflow2.TryUnload();
						ULS.SendTraceTag(1878148U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Called TryUnload() for instance {0}, IsLocked: {1}, after running timer event, result: {2}", new object[] { workflow2.InstanceId, winoeworkflow.IsLocked, flag });
					}
				}
				else
				{
					SPPendingWork sppendingWork = null;
					if (e.WorkItem != null)
					{
						object[] array = new object[] { e.WorkItem };
						sppendingWork = new SPPendingWork(new SPWorkflowExternalDataExchangeService.BatchOperation(this.WorkItemDequeue), array);
					}
					AppDomain.CurrentDomain.AssemblyResolve += this.ResolveNoCodeAssembly;
					SPWorkflowExternalDataExchangeService spworkflowExternalDataExchangeService = this.m_services[e.EventType];
					if (spworkflowExternalDataExchangeService != null)
					{
						if (e.IsActivation)
						{
							WorkflowInstance workflowInstance = this.m_WinOeHostServices.CreateWorkflow(winoeworkflow.ScheduleType, null, winoeworkflow.InstanceId);
							try
							{
								spworkflowExternalDataExchangeService.RunEvent(e, workflow, winoeworkflow.PendingWorkBatch, sppendingWork);
							}
							catch (EventDeliveryFailedException)
							{
							}
							workflowInstance.Start();
							SPWorkflowEventManager.FireWorkflowStartedEvent(workflow, (string)e.EventData[0], (string)e.EventData[2]);
						}
						else
						{
							ULS.SendTraceTag(1878149U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Running non-timer event for instance {0}, internal state: {1}, processing id: {2}", new object[] { workflow.InstanceId, workflow.InternalState, workflow.ProcessingId });
							spworkflowExternalDataExchangeService.RunEvent(e, workflow, winoeworkflow.PendingWorkBatch, sppendingWork);
						}
					}
				}
				ManualWorkflowSchedulerService manualWorkflowSchedulerService = this.m_WinOeHostServices.GetService(typeof(ManualWorkflowSchedulerService)) as ManualWorkflowSchedulerService;
				manualWorkflowSchedulerService.RunWorkflow(winoeworkflow.InstanceId);
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				Thread.CurrentPrincipal = currentPrincipal;
				HttpContext.Current = httpContext;
				AppDomain.CurrentDomain.AssemblyResolve -= this.ResolveNoCodeAssembly;
			}
		}

		// Token: 0x06017025 RID: 94245 RVA: 0x008C77BC File Offset: 0x008C59BC
		private Assembly ResolveNoCodeAssembly(object sender, ResolveEventArgs args)
		{
			if (!SPWinOeHostServices.AssemblyNameTable.ContainsKey(args.Name))
			{
				SPWinOeHostServices.AssemblyNameTable[args.Name] = null;
				SPWinOeHostServices.AssemblyNameTable[args.Name] = SPNoCodeXomlCompiler.ResolveWorkflowAssembly(sender, args);
			}
			return (Assembly)SPWinOeHostServices.AssemblyNameTable[args.Name];
		}

		// Token: 0x06017026 RID: 94246 RVA: 0x008C7818 File Offset: 0x008C5A18
		private void WorkItemDequeue(Transaction txn, params object[] transData)
		{
			try
			{
				SPWorkItem spworkItem = transData[0] as SPWorkItem;
				if (spworkItem != null)
				{
					spworkItem.Delete();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926049648U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Workflow WorkItem Dequeue: {0}", new object[] { ex.ToString() });
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x06017027 RID: 94247 RVA: 0x008C787C File Offset: 0x008C5A7C
		internal Activity GetWorkflowDefinition(Type type)
		{
			if (null == type)
			{
				return null;
			}
			Activity activity = (Activity)SPWinOeHostServices.WorkflowDefinitionTable[type.AssemblyQualifiedName];
			if (activity != null)
			{
				return activity;
			}
			lock (SPWinOeHostServices.WorkflowDefinitionTable.SyncRoot)
			{
				activity = (Activity)SPWinOeHostServices.WorkflowDefinitionTable[type.AssemblyQualifiedName];
				if (activity == null)
				{
					WorkflowInstance workflowInstance = this.m_WinOeHostServices.CreateWorkflow(type);
					if (workflowInstance != null)
					{
						activity = workflowInstance.GetWorkflowDefinition();
						SPWinOeHostServices.WorkflowDefinitionTable[type.AssemblyQualifiedName] = activity;
					}
				}
			}
			return activity;
		}

		// Token: 0x0400EF24 RID: 61220
		private WorkflowRuntime m_WinOeHostServices;

		// Token: 0x0400EF25 RID: 61221
		private SPWorkflowEngine m_engine;

		// Token: 0x0400EF26 RID: 61222
		private SPWorkflowManager m_manager;

		// Token: 0x0400EF27 RID: 61223
		internal SPWorkflowExternalDataExchangeServiceCollection m_services;

		// Token: 0x0400EF28 RID: 61224
		private static Hashtable _assemblyTable;

		// Token: 0x0400EF29 RID: 61225
		private static Hashtable _assemblyNameTable;

		// Token: 0x0400EF2A RID: 61226
		private static Hashtable _workflowAssemblyTable;

		// Token: 0x0400EF2B RID: 61227
		private static Hashtable _workflowDefinitionTable;

		// Token: 0x0400EF2C RID: 61228
		[ThreadStatic]
		private static bool _inWFOnThread;

		// Token: 0x0400EF2D RID: 61229
		[ThreadStatic]
		private static bool _noRecurseLoading;

		// Token: 0x0400EF2E RID: 61230
		[ThreadStatic]
		protected static SPWinOeWorkflow s_currentInstance = null;
	}
}
