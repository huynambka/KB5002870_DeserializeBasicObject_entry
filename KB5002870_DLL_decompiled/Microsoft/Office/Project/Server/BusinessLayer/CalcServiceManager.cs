using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Caching;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Services;
using Microsoft.Project.Server.Capabilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true)]
internal sealed class CalcServiceManager : ICalcService, IDisposable
{
	private PcsAppPool m_appPool;

	private PcsPerfCounter m_perfCounter;

	private PsiServiceApplication _psiServiceApplication;

	private PcsOptions m_pcsOptions;

	private ServiceWarmUpHelper _warmUpHelper;

	private bool _disposed;

	internal PcsAppPool AppPool
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
			return m_appPool;
		}
	}

	internal PcsPerfCounter PcsPerfCounter
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
			return m_perfCounter;
		}
	}

	internal PcsOptions PcsOptions
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
			return m_pcsOptions;
		}
	}

	internal Guid ServerUid { get; private set; }

	internal Guid CorrelationGuid { get; private set; }

	internal CalcServiceManager(PsiServiceApplication serviceApplication)
	{
		try
		{
			_psiServiceApplication = serviceApplication;
			m_pcsOptions = new PcsOptions(ProjectCalcService.Local);
			ULS.SendTraceTag(2212611u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "===PcsManager:Starting PcsManager===");
			CorrelationGuid = PSUtility.NewSequentialUid();
			InitializeLocalDirectory();
			InitializeDiagnosticReplayDirectory();
			ServerUid = ((SPPersistedObject)SPServer.Local).Id;
			m_appPool = new PcsAppPool(this);
			m_perfCounter = new PcsPerfCounter(this);
			m_appPool.StartProcessWatcher();
			_warmUpHelper = new ServiceWarmUpHelper(_psiServiceApplication);
			_warmUpHelper.WarmUpService(delegate
			{
				m_appPool.WarmUpWorker();
			});
			ULS.SendTraceTag(2212612u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "===PcsManager created successfully===");
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendExceptionTag(4039133u, ULSCat.msoulscat_PS_ProjectCalcService, ex, "CalcServiceManager : Insufficient Permissions");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(4039134u, ULSCat.msoulscat_PS_ProjectCalcService, ex2);
			throw;
		}
	}

	public static CustomBinding CreateCalcServiceChannelCustomBinding(int responseSizeLimits, int requestTimeLimits, SecurityMode securityMode)
	{
		NetTcpBinding binding = new NetTcpBinding(securityMode);
		CustomBinding customBinding = new CustomBinding(binding);
		BinaryMessageEncodingBindingElement binaryMessageEncodingBindingElement = customBinding.Elements.Find<BinaryMessageEncodingBindingElement>();
		binaryMessageEncodingBindingElement.MaxReadPoolSize = 64;
		binaryMessageEncodingBindingElement.MaxSessionSize = 2048;
		binaryMessageEncodingBindingElement.MaxWritePoolSize = 16;
		binaryMessageEncodingBindingElement.ReaderQuotas.MaxArrayLength = int.MaxValue;
		binaryMessageEncodingBindingElement.ReaderQuotas.MaxBytesPerRead = int.MaxValue;
		binaryMessageEncodingBindingElement.ReaderQuotas.MaxDepth = int.MaxValue;
		binaryMessageEncodingBindingElement.ReaderQuotas.MaxNameTableCharCount = int.MaxValue;
		binaryMessageEncodingBindingElement.ReaderQuotas.MaxStringContentLength = int.MaxValue;
		TcpTransportBindingElement tcpTransportBindingElement = customBinding.Elements.Find<TcpTransportBindingElement>();
		tcpTransportBindingElement.MaxBufferPoolSize = responseSizeLimits * PCSSettings.BufferPoolSizeScalingFactor;
		tcpTransportBindingElement.MaxBufferSize = responseSizeLimits * PCSSettings.MaxReceivedMessageMaxBufferSizeScalingFactor;
		tcpTransportBindingElement.MaxReceivedMessageSize = responseSizeLimits * PCSSettings.MaxReceivedMessageMaxBufferSizeScalingFactor;
		tcpTransportBindingElement.TransferMode = TransferMode.Buffered;
		tcpTransportBindingElement.ChannelInitializationTimeout = TimeSpan.FromSeconds(30.0);
		tcpTransportBindingElement.ConnectionBufferSize = 8192;
		tcpTransportBindingElement.ConnectionPoolSettings.IdleTimeout = TimeSpan.FromMinutes(2.0);
		tcpTransportBindingElement.ConnectionPoolSettings.LeaseTimeout = TimeSpan.FromMinutes(5.0);
		tcpTransportBindingElement.ConnectionPoolSettings.MaxOutboundConnectionsPerEndpoint = new PcsOptions(ProjectCalcService.Local).MaximumWorkersCount;
		tcpTransportBindingElement.MaxOutputDelay = TimeSpan.FromSeconds(2.0);
		customBinding.OpenTimeout = TimeSpan.FromMilliseconds((double)requestTimeLimits * PCSSettings.OpenCloseTimeoutScalingFactor);
		customBinding.CloseTimeout = TimeSpan.FromMilliseconds((double)requestTimeLimits * PCSSettings.OpenCloseTimeoutScalingFactor);
		customBinding.SendTimeout = TimeSpan.FromMilliseconds(requestTimeLimits * PCSSettings.SendReceiveTimeoutScalingFactor);
		customBinding.ReceiveTimeout = TimeSpan.FromMilliseconds(requestTimeLimits * PCSSettings.SendReceiveTimeoutScalingFactor);
		return customBinding;
	}

	private string GetWorkerBuildNumber(PcsWorkerInfo activeWorker)
	{
		WorkerProcess process = activeWorker.WorkerProcess.Process;
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(process.FileName);
		return versionInfo.FileVersion;
	}

	public string GetProjectActiveSession(CalcServiceCallState callState, Guid projectGuid, ref PSError psError)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		Guid siteUid = callState.SiteUid;
		AuthorizeCaller();
		using (IPlatformContext platformContext = PcsUtility.GetPlatformContextFromOperationContext())
		{
			PcsWorkersDataSet pcsWorkerForProject = platformContext.Dal.Operational.Project.GetPcsWorkerForProject(projectGuid);
			if (pcsWorkerForProject.PcsWorkers.Count > 0 && pcsWorkerForProject.PcsWorkers[0].RES_UID == callingUserUid)
			{
				PcsWorkersDataSet.PcsWorkersRow pcsWorkersRow = pcsWorkerForProject.PcsWorkers[0];
				PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(new PcsSessionData(siteUid, projectGuid, callingUserUid, Guid.Empty), pcsWorkersRow.SERVER_UID);
				string text = pcsSessionInfo.Serialize();
				psError.SendTraceTag(2212613u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Session for project {0} in site {1} is {2}", projectGuid, siteUid, text);
				return text;
			}
		}
		psError.SendTraceTag(2212614u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Project {0} in site {1} doesn't have a worker", projectGuid, siteUid);
		return null;
	}

	public bool IsPCSSessionValid(CalcServiceCallState callState, string sessionIdToken, ref PSError psError)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(sessionIdToken);
		PcsWorkerInfo worker = GetWorker(callState.CallingUserUid, pcsSessionInfo);
		if (worker != null)
		{
			return worker.TrackingGuid == pcsSessionInfo.SessionData.TrackingUid;
		}
		return false;
	}

	public bool ClearSessionIfInactive(CalcServiceCallState callState, string sessionIdToken, ref PSError psError)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(sessionIdToken);
		if (pcsSessionInfo.ServerUid != ServerUid)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "ClearInactiveSession: called wrong server. Current server:{0}, expected server:{1}", new object[2] { ServerUid, pcsSessionInfo.ServerUid });
			psError.SendTraceTag(17077081u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, text);
			throw new InvalidOperationException(text);
		}
		Guid projectUid = pcsSessionInfo.SessionData.ProjectUid;
		Guid siteUid = pcsSessionInfo.SessionData.SiteUid;
		if (callState.SiteUid != siteUid)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "Invalid sessionIdToken - expected SiteUid:{0} SiteUid from SessionIdToken:{1}", new object[2] { callState.SiteUid, siteUid });
			psError.SendTraceTag(17077082u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, text2);
			throw new InvalidOperationException(text2);
		}
		PcsWorkerInfo workerForProject = m_appPool.GetWorkerForProject(siteUid, projectUid);
		if (workerForProject == null)
		{
			psError.SendTraceTag(17077083u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ClearSessionIfInactive: no worker found for project {0} from server {1}. Clearing the session.", projectUid, ServerUid);
			using (IPlatformContext platformContext = PcsUtility.GetPlatformContextFromOperationContext())
			{
				platformContext.Dal.Operational.Project.RemovePcsWorker(projectUid);
			}
			return true;
		}
		psError.SendTraceTag(17077084u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ClearSessionIfInactive: worker found for project {0} from server {1}. ", projectUid, ServerUid);
		return false;
	}

	public string OpenProjectRemappedProject(CalcServiceCallState callState, Guid realProjectGuid, Guid remappedProjectGuid, ref EngineSessionState sessionState, EngineSessionType sessionType, ref PSError psError, bool clearUndoStack)
	{
		return OpenProjectInternal(callState, realProjectGuid, remappedProjectGuid, null, ref sessionState, sessionType, ref psError, clearUndoStack);
	}

	public string OpenProjectRemappedProjectWithViewSelection(CalcServiceCallState callState, Guid realProjectGuid, Guid remappedProjectGuid, GetProjectDataInfo getProjectInfo, ref EngineSessionState sessionState, EngineSessionType sessionType, ref PSError psError, bool clearUndoStack)
	{
		return OpenProjectInternal(callState, realProjectGuid, remappedProjectGuid, getProjectInfo, ref sessionState, sessionType, ref psError, clearUndoStack);
	}

	public string OpenProjectForUpdate(CalcServiceCallState callState, Guid projectUid, EngineSessionType sessionType, ref EngineSessionState sessionState, ref PSError psError)
	{
		ProjectOptions projectOptions = new ProjectOptions();
		return OpenProjectInternal(callState, projectUid, projectUid, null, ref sessionState, sessionType, ref psError, clearUndoStackOnOpen: true, noAsync: true, projectOptions);
	}

	private string OpenProjectInternal(CalcServiceCallState callState, Guid realProjectGuid, Guid remappedProjectGuid, GetProjectDataInfo getProjectInfo, ref EngineSessionState sessionState, EngineSessionType sessionType, ref PSError psError, bool clearUndoStackOnOpen, bool noAsync = false, ProjectOptions projectOptions = null)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		Guid siteUid = callState.SiteUid;
		bool projectOpenedInAnotherServer = false;
		AuthorizeCaller();
		ULS.SendTraceTag(2212615u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Opening project {0}. Remapped ProjectGuid = {1}", realProjectGuid, remappedProjectGuid);
		sessionState &= ~(EngineSessionState.OpenedProject | EngineSessionState.Reconnected);
		string sessionIdToken = string.Empty;
		IPlatformContext siteContext = null;
		bool flag = false;
		Action action = null;
		try
		{
			siteContext = PcsUtility.GetPlatformContextFromOperationContext();
			try
			{
				siteContext.Error = psError;
				SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - OpenProject", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					PcsWorkerInfo activeWorker = m_appPool.GetWorkerForProject(siteUid, remappedProjectGuid);
					if (IsActiveWorkerNotRunningForOpenProject(siteContext, callingUserUid, remappedProjectGuid, ref sessionIdToken, activeWorker, ref projectOpenedInAnotherServer))
					{
						sessionIdToken = AssignWorker(siteContext, callingUserUid, remappedProjectGuid, psError, ref activeWorker, ref projectOpenedInAnotherServer);
						if (string.IsNullOrEmpty(sessionIdToken) || psError.HasErrors || activeWorker == null)
						{
							return string.Empty;
						}
						if (m_appPool.HasProjectRecoveryData(siteUid, remappedProjectGuid))
						{
							sessionState |= EngineSessionState.Reconnected;
							sessionState |= EngineSessionState.DocumentIsDirty;
						}
						activeWorker.InitialViewSelectionGetProjectInfo = getProjectInfo;
						if (noAsync)
						{
							if (!InitializeWorker(realProjectGuid, remappedProjectGuid, sessionState, sessionType, callingUserUid, siteUid, sessionIdToken, siteContext, projectOptions))
							{
								return string.Empty;
							}
						}
						else
						{
							flag = true;
							Guid currentUlsCorrelation = ULS.CorrelationGetVisibleID();
							Guid newUlsCorrelation = PSUtility.NewSequentialUid();
							EngineSessionState localSessionState = sessionState;
							ULS.SendTraceTag(7743308u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Project will be loaded from a new task thread with new correlation id:{0}.", newUlsCorrelation);
							action = delegate
							{
								try
								{
									ULS.CorrelationStart(newUlsCorrelation);
									ULS.SendTraceTag(7743309u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Continuing project load. Previous correlation id:{0}.", currentUlsCorrelation);
									activeWorker.RunWithLoadLock(delegate
									{
										InitializeWorkerAsync(realProjectGuid, remappedProjectGuid, localSessionState, sessionType, callingUserUid, siteUid, sessionIdToken, siteContext, ref activeWorker, projectOptions);
									});
								}
								finally
								{
									ULS.CorrelationEnd();
								}
							};
						}
					}
					else if (!psError.HasErrors && !string.IsNullOrEmpty(sessionIdToken))
					{
						sessionState |= EngineSessionState.Reconnected;
						IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
						if (pcsPipe.IsDocumentDirty(ULS.CorrelationGet(), clearUndoStackOnOpen))
						{
							sessionState |= EngineSessionState.DocumentIsDirty;
						}
					}
					sessionState |= EngineSessionState.OpenedProject;
					CheckExecutionTime();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (CommunicationException exception)
			{
				psError.SendExceptionTag(2212624u, ULSCat.msoulscat_PS_ProjectCalcService, exception, "CalcServiceManager : Communication with the worker failed while opening project guid: {0}", remappedProjectGuid);
			}
			catch (TimeoutException exception2)
			{
				psError.SendExceptionTag(2212625u, ULSCat.msoulscat_PS_ProjectCalcService, exception2, "CalcServiceManager : Timeout when communicating with the worker while opening project guid: {0}", remappedProjectGuid);
			}
			catch (NoAvailableWorkersException ex)
			{
				psError.AddGeneralErrorTag(2212626u, ULSCat.msoulscat_PS_ProjectCalcService, ex.Message, PSErrorID.ProjectDetailPagesUnavailableWorker);
			}
			catch (SqlException exception3)
			{
				if (!exception3.IsReadOnlyException())
				{
					psError.SendExceptionTag(2212628u, ULSCat.msoulscat_PS_ProjectCalcService, exception3, "CalcServiceManager : Processing Error while opening project guid: {0}", remappedProjectGuid);
					throw;
				}
			}
			catch (Exception exception4)
			{
				psError.SendExceptionTag(2212629u, ULSCat.msoulscat_PS_ProjectCalcService, exception4, "CalcServiceManager : Processing Error while opening project guid: {0}", remappedProjectGuid);
				throw;
			}
			finally
			{
				ULS.SendTraceTag(2212630u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Open Project returning session Token {0} -- Reconnected {1} -- Is Doc Dirty {2}", sessionIdToken, sessionState.HasFlag(EngineSessionState.Reconnected), sessionState.HasFlag(EngineSessionState.DocumentIsDirty));
				if (!sessionState.HasFlag(EngineSessionState.OpenedProject))
				{
					string text = string.Concat("Failed to open project: ", realProjectGuid, ", in site: ", siteUid);
					psError.SendTraceTag(2212631u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, text);
					psError.AddGeneralErrorTag(2212632u, ULSCat.msoulscat_PS_ProjectCalcService, text, PSErrorID.ProjectDetailPagesFailedToLoadProjectInWorker);
					if (!string.IsNullOrEmpty(sessionIdToken))
					{
						CloseWorker(siteContext, callingUserUid, siteUid, sessionIdToken, forceClose: false, psError);
						siteContext.Dal.Operational.Project.RemovePcsWorker(remappedProjectGuid);
						PcsWorker.DeleteWorkerCache(PcsAppPool.WorkerCache(PcsOptions.LocalCacheStoreDirectory, siteUid, remappedProjectGuid));
					}
					else if (!projectOpenedInAnotherServer)
					{
						ForceCloseProjectActiveSession(callState, remappedProjectGuid, ref psError);
					}
					sessionIdToken = string.Empty;
				}
			}
		}
		finally
		{
			if (!flag)
			{
				siteContext.Dispose();
			}
		}
		if (flag)
		{
			System.Threading.Tasks.Task task = new System.Threading.Tasks.Task(action);
			task.Start();
		}
		return sessionIdToken;
	}

	private bool InitializeWorker(Guid realProjectGuid, Guid remappedProjectGuid, EngineSessionState sessionState, EngineSessionType sessionType, Guid callingUserUid, Guid siteUid, string sessionIdToken, IPlatformContext siteContext, ProjectOptions projectOptions)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Expected O, but got Unknown
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Expected O, but got Unknown
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - InitializeWorker", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			int lcid = 1033;
			WinProj winprojActiveCache = new WinProj(siteContext);
			ISqlBatchRequest sqlBatchRequest = siteContext.Dal.GetSqlBatchRequest("Read data for PCS Load");
			using PCSLoadData pCSLoadData = new PCSLoadData(siteContext, realProjectGuid, lcid, projectOptions, sqlBatchRequest);
			sqlBatchRequest.ProcessRequests();
			ProjectDataSet.ProjectRow projectRow = pCSLoadData.projectInfo.Project[0];
			if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(siteContext, (short)projectRow.PROJ_WINPROJ_VERSION_NUMBER))
			{
				siteContext.Error.AddGeneralErrorTag(2212618u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, (short)projectRow.PROJ_WINPROJ_VERSION_NUMBER);
				return false;
			}
			Guid pROJ_UID = pCSLoadData.eglobalProjectInfo.Project[0].PROJ_UID;
			PcsWorkerInfo workerEntry;
			IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken, out workerEntry);
			Guid workerGuid = workerEntry.WorkerGuid;
			string workerBuildNumber = GetWorkerBuildNumber(workerEntry);
			pCSLoadData.AcquireLocks(workerGuid, sessionState.HasFlag(EngineSessionState.WriteLocked));
			ULSTraceLevel ulsLogWatchLevel = (ULSTraceLevel)0;
			if (!KillSwitch.UsePCSWorkerInitializeKillSwitch_IsActivated)
			{
				ProjectServerCapabilityCollection projectServerCapabilityCollection = new ProjectServerCapabilityCollection(siteContext);
				List<ProjectServerCapability> source = projectServerCapabilityCollection.GetEnabledCapabilities().ToList();
				Guid[] second = new Guid[2]
				{
					Compat.GetFeatureGuid(Compat.featureId.Compat_DiagnosticSchedulingReplay),
					Compat.GetFeatureGuid(Compat.featureId.Compat_CustomFieldLossMitigation)
				};
				string enabledCompatFeatures = string.Join(",", from capabilityGuid in source.Select((ProjectServerCapability capability) => capability.Id).Intersect(second)
					select capabilityGuid.ToString());
				string ownerName = string.Empty;
				Guid ownerId = Guid.Empty;
				if (GetProjectOwnerNameAndGuidDatabaseUpgrade.IsInstalled(siteContext.Dal) && !KillSwitch.GetProjectOwnerNameAndGuidKillSwitch_IsActivated && pCSLoadData.projectInfo.Project.HasColumn("PROJ_OWNER_NAME") && pCSLoadData.projectInfo.Project.HasColumn("WRES_UID"))
				{
					ownerName = (projectRow["PROJ_OWNER_NAME"] as string) ?? string.Empty;
					ownerId = ((projectRow["WRES_UID"] is DBNull) ? Guid.Empty : ((Guid)projectRow["WRES_UID"]));
				}
				SessionSettings sessionSettings = new SessionSettings();
				sessionSettings.sessionGuid = workerGuid;
				sessionSettings.cacheLocation = workerEntry.LocalCacheFolder;
				sessionSettings.replayLocation = PcsOptions.DiagnosticReplayDirectory;
				sessionSettings.timeoutPeriodInMilliseconds = (uint)PcsOptions.EditingSessionTimeout;
				sessionSettings.globalGuid = pROJ_UID;
				sessionSettings.username = siteContext.UserName;
				sessionSettings.userId = callingUserUid;
				sessionSettings.ulsLogWatchLevel = (int)ulsLogWatchLevel;
				sessionSettings.enabledCompatFeatures = enabledCompatFeatures;
				sessionSettings.ownerName = ownerName;
				sessionSettings.ownerId = ownerId;
				pcsPipe.Initialize(ULS.CorrelationGetVisibleID(), sessionSettings);
			}
			else if (Flighting.IsFlightEnabled(siteContext, ExpFeatureId.ProjectServer_ProjectCustomFieldLossMitigation))
			{
				SessionSettings sessionSettings2 = new SessionSettings();
				sessionSettings2.sessionGuid = workerGuid;
				sessionSettings2.cacheLocation = workerEntry.LocalCacheFolder;
				sessionSettings2.replayLocation = string.Empty;
				sessionSettings2.globalGuid = pROJ_UID;
				sessionSettings2.timeoutPeriodInMilliseconds = (uint)PcsOptions.EditingSessionTimeout;
				sessionSettings2.username = siteContext.UserName;
				sessionSettings2.userId = callingUserUid;
				sessionSettings2.ulsLogWatchLevel = (int)ulsLogWatchLevel;
				sessionSettings2.enabledCompatFeatures = Compat.GetFeatureGuid(Compat.featureId.Compat_CustomFieldLossMitigation).ToString();
				pcsPipe.Initialize(ULS.CorrelationGetVisibleID(), sessionSettings2);
			}
			else
			{
				pcsPipe.Init(ULS.CorrelationGetVisibleID(), workerGuid, fBCM: false, workerEntry.LocalCacheFolder, (uint)PcsOptions.EditingSessionTimeout, pROJ_UID, siteContext.UserName, callingUserUid, (int)ulsLogWatchLevel);
			}
			string oldVersion = null;
			if (m_appPool.HasProjectRecoveryData(siteUid, remappedProjectGuid))
			{
				siteContext.Error.SendTraceTag(2212619u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Open Project: found recovery information for project: {0}", remappedProjectGuid);
				oldVersion = pcsPipe.GetProjectVersion(ULS.CorrelationGetVisibleID(), remappedProjectGuid);
				m_appPool.ClearRecoveryInfo(siteContext, siteUid, remappedProjectGuid, clearFromDb: true, clearCache: false);
			}
			int num = LoadProjectData(siteContext, realProjectGuid, winprojActiveCache, pROJ_UID, lcid, pcsPipe, workerGuid, oldVersion, null, sessionState.HasFlag(EngineSessionState.WriteLocked), siteContext.Error, pCSLoadData, workerBuildNumber);
			if (num > PcsOptions.MaximumProjectSize)
			{
				siteContext.Error.SendTraceTag(2212621u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "CalcServiceManager : OpenProject : The project size limit has been met while trying to open project id: {0} by user {1}", remappedProjectGuid, callingUserUid);
				siteContext.Error.AddGeneralErrorTag(2212622u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ProjectTooLarge.ToString(), PSErrorID.ProjectTooLarge);
				return false;
			}
			EntResourceRequest entResourceRequest = null;
			SPMonitoredScope val2 = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Worker Load Project", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				ProjectAdminSettings projectAdminSettings = new ProjectAdminSettings();
				projectAdminSettings.canSaveUnprotectedBaseline = pCSLoadData.canSaveUnprotectedBaseline;
				projectAdminSettings.inVisibilityModeSync = sessionType == EngineSessionType.VisibilityModeSync;
				projectAdminSettings.inStatusApprovalsOrPreview = sessionType == EngineSessionType.StatusApprovalsOrPreview;
				projectAdminSettings.protectedActuals = siteContext.Dal.Operational.Project.IsProtectedActuals() && !projectAdminSettings.inVisibilityModeSync && !projectAdminSettings.inStatusApprovalsOrPreview;
				entResourceRequest = pcsPipe.LoadProject(ULS.CorrelationGetVisibleID(), realProjectGuid, projectRow.PROJ_NAME, isOldVersion: false, projectAdminSettings);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (entResourceRequest != null)
			{
				SPMonitoredScope val3 = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Setting enterprise resource data", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					SetEnterpriseResourceData(winprojActiveCache, pcsPipe, workerGuid, entResourceRequest, GetWorkerBuildNumber(workerEntry));
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			SPMonitoredScope val4 = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Setting custom field data", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				SetFormulaCustomFieldData(siteContext, sessionIdToken, realProjectGuid, pcsPipe, siteContext.Error);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
			siteContext.Error.SendTraceTag(2212623u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "CalcServiceManager : OpenProject : Successfully loaded project: {0} inside a Worker -- Tracked as {1}", realProjectGuid, remappedProjectGuid);
			if (workerEntry.InitialViewSelectionGetProjectInfo != null)
			{
				SelectInitialView(pcsPipe, workerEntry.InitialViewSelectionGetProjectInfo);
			}
			workerEntry.ProjectOptions = projectOptions;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return true;
	}

	private static void SelectInitialView(IPCSPipe pipe, GetProjectDataInfo projectInfo)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Setting view fields on worker", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			pipe.GetProjectData(ULS.CorrelationGetVisibleID(), projectInfo);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8433827u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Exception while selecting initial view : {0}", ex);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool InitializeWorkerAsync(Guid realProjectGuid, Guid remappedProjectGuid, EngineSessionState sessionState, EngineSessionType sessionType, Guid callingUserUid, Guid siteUid, string sessionIdToken, IPlatformContext siteContext, ref PcsWorkerInfo activeWorker, ProjectOptions projectOptions)
	{
		try
		{
			if (!InitializeWorker(realProjectGuid, remappedProjectGuid, sessionState, sessionType, callingUserUid, siteUid, sessionIdToken, siteContext, projectOptions))
			{
				activeWorker.LoadFailed = true;
				activeWorker.LoadFailedError = siteContext.Error.LastError;
			}
		}
		catch (Exception ex)
		{
			if (ex is CommunicationException)
			{
				siteContext.Error.SendExceptionTag(7743310u, ULSCat.msoulscat_PS_ProjectCalcService, ex, "CalcServiceManager : Communication with the worker failed while opening project guid: {0}", remappedProjectGuid);
			}
			else if (ex is TimeoutException)
			{
				siteContext.Error.SendExceptionTag(7743311u, ULSCat.msoulscat_PS_ProjectCalcService, ex, "CalcServiceManager : Timeout when communicating with the worker while opening project guid: {0}", remappedProjectGuid);
			}
			else
			{
				siteContext.Error.SendExceptionTag(7743312u, ULSCat.msoulscat_PS_ProjectCalcService, ex, "CalcServiceManager : Exception while opening project guid: {0}", remappedProjectGuid);
			}
			activeWorker.LoadFailed = true;
			activeWorker.LoadFailedError = PSErrorID.ProjectPCSWorkerLoadFailed;
		}
		finally
		{
			try
			{
				if (activeWorker.LoadFailed)
				{
					SetWorkerLoadError(sessionIdToken, activeWorker.LoadFailedError);
					string formatStr = string.Concat("Failed to open project: ", realProjectGuid, ", in site: ", siteUid);
					siteContext.Error.SendTraceTag(7743313u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, formatStr);
					CloseWorker(siteContext, callingUserUid, siteUid, sessionIdToken, forceClose: false, siteContext.Error);
					siteContext.Dal.Operational.Project.RemovePcsWorker(remappedProjectGuid);
					PcsWorker.DeleteWorkerCache(PcsAppPool.WorkerCache(PcsOptions.LocalCacheStoreDirectory, siteUid, remappedProjectGuid));
				}
				else
				{
					SetWorkerLoadError(sessionIdToken, PSErrorID.NoError);
				}
				siteContext.Dispose();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(7743314u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, string.Concat("Unexpected exception while loading project from worker, project:", realProjectGuid, ", exception:", ex2.ToString()));
			}
		}
		return false;
	}

	private string WorkerLoadErrorCacheKey(string sessionIdToken)
	{
		return "WLERR:" + sessionIdToken;
	}

	private void SetWorkerLoadError(string sessionIdToken, PSErrorID errorId)
	{
		MemoryCache memoryCache = PSMemoryCache.Default;
		if (errorId == PSErrorID.NoError)
		{
			memoryCache.Remove(WorkerLoadErrorCacheKey(sessionIdToken));
			return;
		}
		CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
		cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(5.0);
		memoryCache.Set(WorkerLoadErrorCacheKey(sessionIdToken), errorId, cacheItemPolicy);
	}

	private PSErrorID GetWorkerLoadError(string sessionIdToken)
	{
		MemoryCache memoryCache = PSMemoryCache.Default;
		object obj = memoryCache.Get(WorkerLoadErrorCacheKey(sessionIdToken));
		if (obj != null)
		{
			return (PSErrorID)obj;
		}
		return PSErrorID.NoError;
	}

	private void SetFormulaCustomFieldData(IPlatformContext siteContext, string sessionToken, Guid projectGuid, IPCSPipe pipe, IPSError psError)
	{
		CustomFieldDataSet customFieldDataSet = FormulaDataProvider.ReadFormulasForProject(siteContext, projectGuid);
		ConvertToFormula convertToFormula = new ConvertToFormula();
		BasicParseInfoProvider parseInfo = new BasicParseInfoProvider(CultureInfo.InvariantCulture);
		TextConverter textConverter = new TextConverter(new TranslationFormulaDataProvider.HardwiredEnglishCultureProvider());
		textConverter.SetCurrency("USD");
		ExpressionParser parser = new ExpressionParser(new BasicParserFormulaDataProvider(), parseInfo, textConverter);
		FormulaCustomFieldData formulaCustomFieldData = new FormulaCustomFieldData();
		formulaCustomFieldData.cfDescriptions = new List<CustomFieldDescription>();
		formulaCustomFieldData.dependencies = new List<CustomFieldDependency>();
		foreach (CustomFieldDataSet.CustomFieldsRow customField in customFieldDataSet.CustomFields)
		{
			int num = CustomFields.EntityLookup.IndexOf(customField.MD_ENT_TYPE_UID);
			if (num == -1)
			{
				psError.SendTraceTag(2212633u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Unknown Entity for Custom Field {0}", customField.MD_ENT_TYPE_UID);
				continue;
			}
			string text = string.Empty;
			string text2 = string.Empty;
			try
			{
				if (!customField.IsMD_PROP_FORMULANull())
				{
					text2 = "MD_PROP_FORMULA";
					AddDependenciesForFormula(siteContext, formulaCustomFieldData, parser, customField.MD_PROP_FORMULA, (uint)customField.MD_PROP_ID, num, customField, psError);
				}
				else
				{
					formulaCustomFieldData.cfDescriptions.Add(new CustomFieldDescription
					{
						customFieldUid = customField.MD_PROP_UID,
						customFieldPid = (uint)customField.MD_PROP_ID,
						formula = null,
						rollupType = EngineUtil.GetPcsRollUpType((Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType)customField.MD_AGGREGATION_TYPE_ENUM),
						fieldType = customField.MD_PROP_TYPE_ENUM,
						entityType = EngineUtil.GetEntityTypeFromEntityGuid(customField.MD_ENT_TYPE_UID),
						lookupTableUid = (customField.IsMD_LOOKUP_TABLE_UIDNull() ? Guid.Empty : customField.MD_LOOKUP_TABLE_UID),
						isMultiValued = (!customField.IsMD_PROP_MAX_VALUESNull() && customField.MD_PROP_MAX_VALUES > 1),
						usesCalendars = false,
						modRevCounter = (customField.IsNull("PROJ_UID") ? customField.GetValue<int>("MOD_REV_COUNTER") : (-1)),
						computeOnLoad = false
					});
				}
				if (!customField.IsMD_PROP_GRAPHICAL_INDICATORNull())
				{
					text2 = "MD_PROP_GRAPHICAL_INDICATOR";
					text = customField.MD_PROP_GRAPHICAL_INDICATOR;
					text = convertToFormula.ToFormula(customField.MD_PROP_ID, customField.MD_PROP_GRAPHICAL_INDICATOR, customField.MD_PROP_TYPE_ENUM);
					AddDependenciesForFormula(siteContext, formulaCustomFieldData, parser, text, (uint)(customField.MD_PROP_ID | int.MinValue), num, customField, psError);
				}
				if (!customField.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull())
				{
					text2 = "MD_PROP_SUMM_GRAPHICAL_INDICATOR";
					text = customField.MD_PROP_SUMM_GRAPHICAL_INDICATOR;
					text = convertToFormula.ToFormula(customField.MD_PROP_ID, customField.MD_PROP_SUMM_GRAPHICAL_INDICATOR, customField.MD_PROP_TYPE_ENUM);
					AddDependenciesForFormula(siteContext, formulaCustomFieldData, parser, text, (uint)(customField.MD_PROP_ID | 0x40000000), num, customField, psError);
				}
				if (!customField.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull())
				{
					text2 = "MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR";
					text = customField.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR;
					text = convertToFormula.ToFormula(customField.MD_PROP_ID, customField.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR, customField.MD_PROP_TYPE_ENUM);
					AddDependenciesForFormula(siteContext, formulaCustomFieldData, parser, text, (uint)(customField.MD_PROP_ID | 0x20000000), num, customField, psError);
				}
			}
			catch (Exception ex)
			{
				psError.SendTraceTag(17340243u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Unexpected exception while loading formula for custom field {0}, entityId {1}, formula {2}, while adding dependencies for {3} - exception: {4}, will continue loading project.", customField.MD_PROP_UID, num, text ?? string.Empty, text2, ex);
			}
		}
		SetFormulaDataAndRecalc(siteContext, sessionToken, pipe, formulaCustomFieldData);
	}

	private static void SetFormulaDataAndRecalc(IPlatformContext siteContext, string sessionToken, IPCSPipe pipe, FormulaCustomFieldData cfData)
	{
		FormulaRecalcRequest formulaRecalcRequest = pipe.SetCustomFieldFormulaDependencies(ULS.CorrelationGetVisibleID(), cfData);
		Action<List<SingleDataChange>> resultsSetter = delegate(List<SingleDataChange> listOfChanges)
		{
			FormulaRecalcResult formulaResults = new FormulaRecalcResult
			{
				formulaResults = listOfChanges
			};
			pipe.SetCustomFieldFormulaResults(ULS.CorrelationGetVisibleID(), formulaResults, 0);
		};
		new Project(siteContext).HandleFormulaCalcRequest(formulaRecalcRequest, null, null, new Dictionary<string, object>(), resultsSetter);
	}

	private static void AddDependenciesForFormula(IPlatformContext siteContext, FormulaCustomFieldData cfData, ExpressionParser parser, string formula, uint pid, int entityId, CustomFieldDataSet.CustomFieldsRow cfRow, IPSError psError)
	{
		Expression expression;
		try
		{
			expression = parser.Parse(entityId, formula);
		}
		catch (ParseException ex)
		{
			psError.SendTraceTag(2212634u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, ex.ToString());
			psError.SendTraceTag(2212635u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Custom field {0} has an invalid formula: {1}", cfRow.MD_PROP_UID, formula);
			return;
		}
		catch (Exception ex2)
		{
			psError.SendTraceTag(2212636u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, ex2.ToString());
			psError.SendTraceTag(2212637u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Custom field {0} has an invalid formula: {1}", cfRow.MD_PROP_UID, formula);
			return;
		}
		if (expression == null)
		{
			psError.SendTraceTag(17340244u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Custom field {0} has an invalid formula: {1}", cfRow.MD_PROP_UID, formula ?? "NULL!!");
			return;
		}
		FieldExpression[] dependentFields = expression.GetDependentFields();
		List<uint> list = dependentFields.Select((FieldExpression fieldExp) => (uint)fieldExp.FieldInfo.FieldId).ToList();
		Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType rollupType = Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.None;
		if (!cfRow.IsMD_AGGREGATION_TYPE_ENUMNull() && (pid & 0xE0000000u) == 0)
		{
			rollupType = EngineUtil.GetPcsRollUpType((Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType)cfRow.MD_AGGREGATION_TYPE_ENUM);
		}
		CalendarFunctionCheckVisitor calendarFunctionCheckVisitor = new CalendarFunctionCheckVisitor();
		ComputeOnLoadVisitor computeOnLoadVisitor = new ComputeOnLoadVisitor();
		cfData.cfDescriptions.Add(new CustomFieldDescription
		{
			customFieldUid = cfRow.MD_PROP_UID,
			customFieldPid = pid,
			formula = formula,
			rollupType = rollupType,
			fieldType = cfRow.MD_PROP_TYPE_ENUM,
			entityType = EngineUtil.GetEntityTypeFromEntityGuid(cfRow.MD_ENT_TYPE_UID),
			lookupTableUid = Guid.Empty,
			isMultiValued = (!cfRow.IsMD_PROP_MAX_VALUESNull() && cfRow.MD_PROP_MAX_VALUES > 1),
			usesCalendars = calendarFunctionCheckVisitor.CheckForCalendarFunction(expression),
			modRevCounter = (cfRow.IsNull("PROJ_UID") ? cfRow.GetValue<int>("MOD_REV_COUNTER") : (-1)),
			computeOnLoad = computeOnLoadVisitor.CheckForComputeOnLoadFunction(expression)
		});
		if (list.Count != 0)
		{
			CustomFieldDependency customFieldDependency = new CustomFieldDependency();
			customFieldDependency.customFieldPid = pid;
			customFieldDependency.dependencies = list;
			CustomFieldDependency item = customFieldDependency;
			cfData.dependencies.Add(item);
		}
	}

	private static void SetEnterpriseResourceData(WinProj winprojActiveCache, IPCSPipe pipe, Guid sessionGuid, EntResourceRequest resRequest, string workerBuildNumber)
	{
		ResourceRevCountersDataSet resCounters = new ResourceRevCountersDataSet();
		resCounters.ReadXml(new StringReader(resRequest.revisionsDataset), XmlReadMode.DiffGram);
		EntResourceData entResourceData = new EntResourceData();
		entResourceData.data = winprojActiveCache.ReadEnterpriseResourceAndSRADataInternal(resRequest.projGuid, 14, sessionGuid, "", resRequest.isDataCompressed, resRequest.flags, workerBuildNumber, ref resCounters, out var projGuidsNoPermission, out var resGuidsRolledOver, isCallingFromPCS: true);
		entResourceData.projGuidsNoPermission = projGuidsNoPermission;
		entResourceData.resGuidsRolledOver = resGuidsRolledOver;
		StringWriter stringWriter = new StringWriter();
		resCounters.WriteXml(stringWriter, XmlWriteMode.DiffGram);
		string text = stringWriter.GetStringBuilder().ToString();
		entResourceData.revDataset = "<DummyParent><DummySchema/>" + text + "</DummyParent>";
		pipe.SetEntResourceInformation(ULS.CorrelationGetVisibleID(), entResourceData);
	}

	private int LoadProjectData(IPlatformContext siteContext, Guid projectGuid, WinProj winprojActiveCache, Guid globalGuid, int lcid, IPCSPipe pipe, Guid sessionGuid, string oldVersion, string globalOldVersion, bool keepWriteLock, IPSError psError, PCSLoadData pcsLoadData, string workerBuildNumber)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		uint flags = 0u;
		int num = 0;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Loading the EGlobal", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		byte[] coreData;
		byte[] noncoreData;
		try
		{
			string serverVersionStamp = ReadProjectData(siteContext, winprojActiveCache, globalGuid, sessionGuid, flags, lcid, globalOldVersion, fNonCoreData: false, fEglobal: true, keepWriteLock: false, out coreData, out noncoreData, psError, pcsLoadData, workerBuildNumber);
			num += ((coreData != null) ? coreData.Length : 0) + ((noncoreData != null) ? noncoreData.Length : 0);
			SendProjectChunkedData(globalGuid, pipe, coreData, noncoreData, serverVersionStamp, pcsLoadData.canSaveProtectedBaseline);
			CheckExecutionTime();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope val2 = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Loading the Project Data", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			string serverVersionStamp = ReadProjectData(siteContext, winprojActiveCache, projectGuid, sessionGuid, flags, lcid, oldVersion, fNonCoreData: true, fEglobal: false, keepWriteLock, out coreData, out noncoreData, psError, pcsLoadData, workerBuildNumber);
			num += ((coreData != null) ? coreData.Length : 0) + ((noncoreData != null) ? noncoreData.Length : 0);
			SendProjectChunkedData(projectGuid, pipe, coreData, noncoreData, serverVersionStamp, pcsLoadData.canSaveProtectedBaseline);
			CheckExecutionTime();
			return num;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private static void SendProjectChunkedData(Guid projectUid, IPCSPipe pipe, byte[] coreData, byte[] noncoreData, string serverVersionStamp, bool canSaveProtectedBaseline)
	{
		int num = Math.Max((coreData != null) ? coreData.Length : 0, (noncoreData != null) ? noncoreData.Length : 0);
		for (int i = 0; i < num; i += 1048576)
		{
			byte[] array = null;
			byte[] array2 = null;
			if (coreData != null && i < coreData.Length)
			{
				int num2 = Math.Min(1048576, coreData.Length - i);
				array = new byte[num2];
				Array.Copy(coreData, i, array, 0, num2);
			}
			if (noncoreData != null && i < noncoreData.Length)
			{
				int num3 = Math.Min(1048576, noncoreData.Length - i);
				array2 = new byte[num3];
				Array.Copy(noncoreData, i, array2, 0, num3);
			}
			pipe.SetProjectData(ULS.CorrelationGetVisibleID(), projectUid, 2, array, array2, serverVersionStamp, canSaveProtectedBaseline);
		}
	}

	private static ProjectDataSet.ProjectRow GetProjectInfo(IPlatformContext siteContext, Guid projectGuid)
	{
		ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(siteContext, DataStoreEnum.WorkingStore);
		ProjectDataSet projectDataSet = new ProjectDataSet();
		projectDataSet = ((!UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(siteContext.Dal) || KillSwitch.ProjectNeedsTaskSyncKillSwitch_IsActivated) ? projectDal.GetBasicProjectInfo_Obsolete(projectGuid, null, null) : projectDal.GetBasicProjectInfo(projectGuid, null, null));
		if (projectDataSet == null || projectDataSet.Project == null || projectDataSet.Project.Rows == null || projectDataSet.Project.Rows.Count == 0 || projectDataSet.Project.Rows[0] == null)
		{
			siteContext.Error.AddGeneralErrorTag(2212638u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ProjectNotFound.ToString(), PSErrorID.ProjectNotFound);
			throw new PcsManagerException("Project doesn't exist on the server");
		}
		return projectDataSet.Project[0];
	}

	private static Guid[] GetSubProjectsList(IPlatformContext siteContext, Guid projectGuid)
	{
		DataSet childProjects = siteContext.Dal.Working.WinProj.GetChildProjects(projectGuid);
		DataTable source = childProjects.Tables[0];
		IEnumerable<Guid> source2 = from hierarchies in source.AsEnumerable()
			select hierarchies.Field<Guid>("CHILD_PROJ_UID");
		return source2.ToArray();
	}

	private bool IsActiveWorkerNotRunningForOpenProject(IPlatformContext siteContext, Guid callingUserUid, Guid projectGuid, ref string sessionIdToken, PcsWorkerInfo activeWorker, ref bool projectOpenedInAnotherServer)
	{
		bool result = true;
		if (activeWorker != null)
		{
			if (activeWorker.ServerUid != ServerUid)
			{
				siteContext.Error.SendTraceTag(2212639u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "CalcServiceManager receiving OpenProject in a different AppServer where AppServer for worker is {0} and current is{1}", activeWorker.ServerUid, ServerUid);
				throw new PcsManagerException("Wrong server selected in OpenProject");
			}
			if (activeWorker.UserGuid != callingUserUid)
			{
				siteContext.Error.SendTraceTag(2212640u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "CalcServiceManager receiving OpenProject for Active Project for a different user {0} where it is already opened by {1}", callingUserUid, activeWorker.UserGuid);
				throw new PcsManagerException("Wrong user selected in OpenProject");
			}
			PcsWorkersDataSet pcsWorkerForProject = siteContext.Dal.Operational.Project.GetPcsWorkerForProject(projectGuid);
			if (pcsWorkerForProject != null && pcsWorkerForProject.PcsWorkers != null)
			{
				if (pcsWorkerForProject.PcsWorkers.Count > 0 && pcsWorkerForProject.PcsWorkers[0].SERVER_UID != ServerUid)
				{
					siteContext.Error.SendTraceTag(2745354u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Worker for project {0} of site {1} is opened in server {2} when it should only be on server {3}", projectGuid, siteContext.Site.ID, ServerUid, pcsWorkerForProject.PcsWorkers[0].SERVER_UID);
					siteContext.Error.AddGeneralErrorTag(2745355u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ProjectDetailPagesWorkerOpenedInAnotherServer.ToString(), PSErrorID.ProjectDetailPagesWorkerOpenedInAnotherServer, pcsWorkerForProject.PcsWorkers[0].SERVER_UID);
					activeWorker.EnsureCloseWorker();
					projectOpenedInAnotherServer = true;
					return false;
				}
				if (pcsWorkerForProject.PcsWorkers.Count == 0)
				{
					siteContext.Error.SendTraceTag(5306051u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "No worker found in the DB for project {0} of site {1}", projectGuid, siteContext.Site.ID);
					activeWorker.EnsureCloseWorker();
					return true;
				}
			}
			if (m_appPool.IsProjectAssignedToAWorker(siteContext.Site.ID, projectGuid, out var workerStatus))
			{
				if (workerStatus == WorkerStatus.Alive)
				{
					siteContext.Error.SendTraceTag(2212641u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Project with UID:{0} is already open for same user session, reusing same worker", projectGuid);
					sessionIdToken = ReAssignWorker(siteContext, callingUserUid, projectGuid);
					if (!string.IsNullOrEmpty(sessionIdToken))
					{
						result = false;
					}
				}
				else
				{
					siteContext.Error.SendTraceTag(2212643u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Project with UID:{0} is opened, but being saved for recovery. There is nothing we can do about it now");
					siteContext.Error.AddGeneralErrorTag(2212672u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ProjectDetailPagesWorkerBusy.ToString(), PSErrorID.ProjectDetailPagesWorkerBusy);
					result = false;
				}
			}
		}
		return result;
	}

	public void SaveProject(CalcServiceCallState callState, string sessionIdToken, Guid jobGuid, Guid sessionUid, bool saveSync, ref EngineSessionState sessionState, ref PSError psError)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected O, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected O, but got Unknown
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected O, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		Guid siteUid = callState.SiteUid;
		AuthorizeCaller();
		Guid guid = Guid.Empty;
		using IPlatformContext platformContext = PcsUtility.GetPlatformContextFromOperationContext();
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Saving the Project Data", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			guid = new PcsSessionInfo(sessionIdToken).SessionData.ProjectUid;
			platformContext.Error = psError;
			PcsWorkerInfo workerEntry;
			IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken, out workerEntry);
			SPMonitoredScope val2 = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Calling Save in the Worker");
			try
			{
				string empty = string.Empty;
				Guid empty2 = Guid.Empty;
				pcsPipe.Save(ULS.CorrelationGetVisibleID(), empty2, empty, 1048576);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SaveInfo saveInfo = pcsPipe.GetSaveInfo2(ULS.CorrelationGetVisibleID());
			guid = saveInfo.projectGuid;
			WinProj winProj = new WinProj(platformContext);
			ProjectDataSet.ProjectRow projectInfo = GetProjectInfo(platformContext, guid);
			if (projectInfo.IsPROJ_CHECKOUTBYNull())
			{
				psError.AddGeneralErrorTag(2212674u, ULSCat.msoulscat_PS_ProjectCalcService, "Project is not checked out anymore", PSErrorID.CICONotCheckedOut);
				return;
			}
			bool isNewProj = saveInfo.isNewProject;
			bool overwriteProject = saveInfo.isOverwrite;
			bool isResubmit = false;
			if (!saveInfo.lastSaveSucceeded)
			{
				isNewProj = true;
				overwriteProject = true;
				isResubmit = true;
			}
			Guid projGuid = guid;
			int projFlags = 0;
			Guid[] insertedProjects = new Guid[0];
			string pROJ_NAME = projectInfo.PROJ_NAME;
			int projType = 0;
			if (projectInfo.PROJ_TYPE == 1)
			{
				projType = projectInfo.PROJ_TYPE;
			}
			short dataFormatVersion = 14;
			string workerBuildNumber = GetWorkerBuildNumber(workerEntry);
			Guid checkOutByResUid = platformContext.ResId;
			Guid jobGuid2;
			string newVersionStampStr;
			int chunkSize;
			try
			{
				if (saveSync)
				{
					sessionUid = projectInfo.PROJ_SESSION_UID;
					checkOutByResUid = projectInfo.PROJ_CHECKOUTBY;
				}
				SPMonitoredScope val3 = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Pre Saving the Project Data", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					winProj.PreSaveProjectInternal(ref projGuid, pROJ_NAME, projType, isNewProj, sessionUid, checkOutByResUid, "", saveInfo.version, overwriteProject, isResubmit, jobGuid, dataFormatVersion, workerBuildNumber, out jobGuid2, out newVersionStampStr, out chunkSize, isPcs: true, saveSync);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			catch (WinProjException)
			{
				PSErrorInfo[] allErrors = psError.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					if (allErrors[i].ErrId == PSErrorID.CICOCheckedOutToOtherUser)
					{
						ULSEvent.eventPcsManagerProjectCheckedOut.Send(guid.ToString("D", CultureInfo.InvariantCulture));
						break;
					}
				}
				throw;
			}
			if (psError.HasErrors)
			{
				psError.SendTraceTag(2212675u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Failed to save project {0} in site {1}, because of error {2}", guid, siteUid, psError.LastError);
				return;
			}
			SaveArgs saveArgs = new SaveArgs();
			saveArgs.jobGuid = jobGuid2;
			saveArgs.version = newVersionStampStr;
			saveArgs.chunkSize = chunkSize;
			pcsPipe.SetSaveArgs(ULS.CorrelationGetVisibleID(), saveArgs);
			bool isFirstPacket = true;
			bool fMoreChunks = true;
			while (fMoreChunks)
			{
				SPMonitoredScope val4 = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Getting a save chunk", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				byte[] data;
				try
				{
					pcsPipe.GetSaveChunk(ULS.CorrelationGetVisibleID(), out data, out fMoreChunks);
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
				if (data == null)
				{
					break;
				}
				SPMonitoredScope val5 = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Saving a chunk", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					winProj.SaveProjectInternal(projGuid, pROJ_NAME, projType, isNewProj, jobGuid2, sessionUid, checkOutByResUid, "", isFirstPacket, !fMoreChunks, newVersionStampStr, dataFormatVersion, isDataCompressed: true, data, workerBuildNumber, isPcs: true, saveSync);
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
				isFirstPacket = false;
			}
			if (!KillSwitch.SubProjListPopulateCalcServiceKillSwitch_IsActivated && GetSubProjectsForMasterProjectSprocDatabaseUpgrade.IsInstalled(platformContext.Dal))
			{
				insertedProjects = GetSubProjectsList(platformContext, projGuid);
			}
			SPMonitoredScope val6 = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Finishing the save", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				winProj.PostSaveProjectInternal(projGuid, projectInfo.PROJ_NAME, projType, isNewProj, jobGuid2, sessionUid, checkOutByResUid, "", newVersionStampStr, projFlags, insertedProjects, overwriteProject, dataFormatVersion, workerBuildNumber, isPcs: true, saveSync, sessionState.HasFlag(EngineSessionState.WriteLocked));
			}
			finally
			{
				((IDisposable)val6)?.Dispose();
			}
		}
		catch (CommunicationException exception)
		{
			psError.SendExceptionTag(2212676u, ULSCat.msoulscat_PS_ProjectCalcService, exception, "CalcServiceManager : Communication with the worker failed while saving project guid: {0}", guid);
		}
		catch (TimeoutException ex2)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "CalcServiceManager : Timeout when communicating with the worker while saving project guid: {0}", new object[1] { guid });
			psError.SendExceptionTag(2212677u, ULSCat.msoulscat_PS_ProjectCalcService, ex2, text);
			throw new FaultException<CalcServiceFault>(new CalcServiceFault(CalcServiceFaultType.Timeout, text + ex2.ToString()), text);
		}
		catch (SqlException exception2)
		{
			if (!exception2.IsReadOnlyException())
			{
				psError.SendExceptionTag(2212679u, ULSCat.msoulscat_PS_ProjectCalcService, exception2, "CalcServiceManager : Processing Error while saving project guid: {0}", guid);
				throw;
			}
		}
		catch (InvalidSessionException ex3)
		{
			string text2 = "CalcServiceManager : Invalid Sessions: Project is no longer in edit mode for sessionID: " + sessionIdToken.ToString(CultureInfo.InvariantCulture);
			psError.SendTraceTag(2212680u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, text2);
			throw new FaultException<CalcServiceFault>(new CalcServiceFault(CalcServiceFaultType.InvalidSession, text2 + ex3.ToString()), text2);
		}
		catch (Exception exception3)
		{
			psError.SendExceptionTag(2212681u, ULSCat.msoulscat_PS_ProjectCalcService, exception3, "CalcServiceManager : Processing Error while saving project guid: {0}", guid);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void CloseProject(CalcServiceCallState callState, string sessionIdToken, Guid projectUid, ref EngineSessionState sessionState, ref PSError psError)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		Guid siteUid = callState.SiteUid;
		AuthorizeCaller();
		sessionState &= ~(EngineSessionState.OpenedProject | EngineSessionState.Reconnected);
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - CloseProject", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				using (IPlatformContext siteContext = PcsUtility.GetPlatformContextFromOperationContext())
				{
					CloseWorker(siteContext, callingUserUid, siteUid, sessionIdToken, forceClose: false, psError);
				}
				CheckExecutionTime();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (CommunicationException exception)
		{
			psError.SendExceptionTag(2212683u, ULSCat.msoulscat_PS_ProjectCalcService, exception, "CalcServiceManager : Communication failed with the worker with projectUid {0} in sessionId {1}", projectUid, sessionIdToken);
		}
		catch (TimeoutException exception2)
		{
			psError.SendExceptionTag(2212684u, ULSCat.msoulscat_PS_ProjectCalcService, exception2, "CalcServiceManager : Timeout when communicating with the worker with projectUid {0} in sessionID {1}", projectUid, sessionIdToken);
		}
		catch (Exception exception3)
		{
			psError.SendExceptionTag(2212685u, ULSCat.msoulscat_PS_ProjectCalcService, exception3, "CalcServiceManager : Processing Error with projectUid {0} in sessionId {1}", projectUid, sessionIdToken);
			throw;
		}
	}

	private string ReadProjectData(IPlatformContext siteContext, WinProj winprojActiveCache, Guid ProjectGuid, Guid sessionGuid, uint flags, int lcid, string versionStamp, bool fNonCoreData, bool fEglobal, bool keepWriteLock, out byte[] coreData, out byte[] noncoreData, IPSError psError, PCSLoadData pcsLoadData, string workerBuildNumber)
	{
		string text = null;
		Microsoft.Office.Project.Server.Library.Project.ProjectType projType = (fEglobal ? Microsoft.Office.Project.Server.Library.Project.ProjectType.Global : Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue);
		if (!fEglobal && pcsLoadData.projectInfo.Project[0].PROJ_TYPE == 1)
		{
			projType = (Microsoft.Office.Project.Server.Library.Project.ProjectType)pcsLoadData.projectInfo.Project[0].PROJ_TYPE;
		}
		int datastore = (fEglobal ? 1 : 0);
		ushort[] containerIds = new ushort[23]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			10, 11, 12, 13, 14, 15, 16, 17, 18, 19,
			20, 21, 22
		};
		PreReadProjectDataSet preReadProjectDataSet = winprojActiveCache.PreReadProjectInternal(ProjectGuid, (int)projType, datastore, checkout: false, isCheckedOutEglobal: false, sessionGuid, "", flags, lcid, 14, workerBuildNumber, keepWriteLock, isCallingFromPCS: true, pcsLoadData);
		if (preReadProjectDataSet != null)
		{
			text = preReadProjectDataSet.PreReadTable[0].ServerVersionStamp;
		}
		if (psError.HasErrors)
		{
			psError.SendTraceTag(2212686u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "CalcServiceManager can't read PreReadProject2 for projectGuid {0}.", ProjectGuid);
			throw new PcsManagerException("CalcServiceManager : ReadProjectData : CalcServiceManager can't read PreReadProject2");
		}
		if (versionStamp != null && text != versionStamp)
		{
			psError.SendTraceTag(34079558u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "version stamp in PCS different than server. PCS = {0}, server = {1}", versionStamp, text);
			versionStamp = null;
		}
		coreData = winprojActiveCache.ReadProjectCoreDataInternal(ProjectGuid, (int)projType, datastore, versionStamp, 14, containerIds, lcid, sessionGuid, "", isDataCompressed: true, workerBuildNumber, forceSendAll: false, isCallingFromPCS: true, pcsLoadData).ToArray();
		if (coreData == null || psError.HasErrors)
		{
			psError.SendTraceTag(2212687u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "CalcServiceManager can't read Project coreData for projectGuid {0}.", ProjectGuid);
			throw new PcsManagerException("CalcServiceManager : ReadProjectData : CalcServiceManager can't read Project coreData");
		}
		noncoreData = null;
		if (fNonCoreData)
		{
			noncoreData = winprojActiveCache.ReadProjectNonCoreDataInternal(ProjectGuid, (int)projType, datastore, versionStamp, 14, containerIds, lcid, sessionGuid, "", isDataCompressed: true, workerBuildNumber, forceSendAll: false, isCallingFromPCS: true, pcsLoadData).ToArray();
			if (noncoreData == null || psError.HasErrors)
			{
				psError.SendTraceTag(2212688u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "CalcServiceManager can't read Project noncoreData for projectGuid {0}.", ProjectGuid);
				throw new PcsManagerException("CalcServiceManager : ReadProjectData : CalcServiceManager can't read Project noncoreData");
			}
		}
		winprojActiveCache.PostReadProjectInternal(ProjectGuid, (int)projType, datastore, sessionGuid, "", 14, workerBuildNumber, keepWriteLock, isCallingFromPCS: true, pcsLoadData);
		if (psError.HasErrors)
		{
			psError.SendTraceTag(2212689u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "CalcServiceManager can't read PostReadProject2 for projectGuid {0}.", ProjectGuid);
			throw new PcsManagerException("CalcServiceManager : ReadProjectData : CalcServiceManager can't read PostReadProject2");
		}
		return text;
	}

	public void LoadEnterpriseResources(CalcServiceCallState callState, string sessionIdToken, Guid[] resourceGuids, int changeNumber, ref PSError psError)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		if (resourceGuids == null || resourceGuids.Length == 0)
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - CreateEnterpriseResource", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ExecutePcsWorkerOperation(delegate
			{
				PcsWorkerInfo workerEntry;
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken, out workerEntry);
				bool[] array = pcsPipe.HasEnterpriseResources(ULS.CorrelationGetVisibleID(), resourceGuids);
				ResourceRevCountersDataSet resCounters = new ResourceRevCountersDataSet();
				List<Guid> list = new List<Guid>();
				for (int i = 0; i < resourceGuids.Length; i++)
				{
					if (!array[i])
					{
						ResourceRevCountersDataSet.ResourceRevCountersRow resourceRevCountersRow = resCounters.ResourceRevCounters.NewResourceRevCountersRow();
						resourceRevCountersRow.RES_UID = resourceGuids[i];
						resCounters.ResourceRevCounters.AddResourceRevCountersRow(resourceRevCountersRow);
						list.Add(resourceGuids[i]);
						localPsError.SendTraceTag(2212693u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : CreateEnterpriseResource : Trying to load resource {0} in a worker", resourceGuids[i]);
					}
				}
				resCounters.AcceptChanges();
				if (resCounters.ResourceRevCounters.Rows.Count > 0)
				{
					string workerBuildNumber = GetWorkerBuildNumber(workerEntry);
					using IPlatformContext platformContext = PcsUtility.GetPlatformContextFromOperationContext();
					platformContext.Error = localPsError;
					Guid[] projGuidsNoPermission;
					Guid[] resGuidsRolledOver;
					byte[] data = new WinProj(platformContext).ReadEnterpriseResourceAndSRADataInternal(SRADoc.serverSRAProjGuid, 14, Guid.Empty, "CalcServiceManager -- Creating Enterprise Resource", isDataCompressed: true, 17, workerBuildNumber, ref resCounters, out projGuidsNoPermission, out resGuidsRolledOver, isCallingFromPCS: true);
					using StringWriter stringWriter = new StringWriter();
					resCounters.WriteXml(stringWriter, XmlWriteMode.DiffGram);
					string text = stringWriter.GetStringBuilder().ToString();
					EntResourceData resData = new EntResourceData
					{
						projGuidsNoPermission = projGuidsNoPermission,
						resGuidsRolledOver = resGuidsRolledOver,
						revDataset = "<DummyParent><DummySchema/>" + text + "</DummyParent>",
						data = data
					};
					pcsPipe.CreateEnterpriseResource(ULS.CorrelationGetVisibleID(), list.ToArray(), resData, changeNumber);
					localPsError.SendTraceTag(2212694u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : CreateEnterpriseResource : Successfully loaded resources in a Worker");
					return 0;
				}
				localPsError.SendTraceTag(2212695u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : CreateEnterpriseResource : All resources were already loaded");
				return 0;
			}, sessionIdToken);
			psError = localPsError;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void Undo(CalcServiceCallState callState, string sessionIdToken, int changeNumber, ref PSError psError)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Undo", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				pcsPipe.Undo(ULS.CorrelationGetVisibleID(), changeNumber);
				localPsError.SendTraceTag(2212699u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : Undo : Successfully ran undo on the project in a Worker for SessionId=", sessionIdToken);
				return 0;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void Redo(CalcServiceCallState callState, string sessionIdToken, int changeNumber, ref PSError psError)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - Redo", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				pcsPipe.Redo(ULS.CorrelationGetVisibleID(), changeNumber);
				localPsError.SendTraceTag(2212700u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : Redo : Successfully ran redo on the project in a Worker for SessionId=", sessionIdToken);
				return 0;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public UpdateResult SetBaseline(CalcServiceCallState callState, string sessionIdToken, int baselineNum, int changeNumber, ref PSError psError)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - SetBaseline", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			UpdateResult result = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				UpdateResult result2 = pcsPipe.SetOrClearBaseline(ULS.CorrelationGetVisibleID(), baselineNum, fClear: false, changeNumber);
				localPsError.SendTraceTag(2212703u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : SetBaseline : Successfully set baseline # {0} in a Worker with SessionID {1}", baselineNum, sessionIdToken);
				return result2;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public UpdateResult ClearBaseline(CalcServiceCallState callState, string sessionIdToken, int baselineNum, int changeNumber, ref PSError psError)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - ClearBaseline", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			UpdateResult result = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				UpdateResult result2 = pcsPipe.SetOrClearBaseline(ULS.CorrelationGetVisibleID(), baselineNum, fClear: true, changeNumber);
				localPsError.SendTraceTag(2212704u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : SetBaseline : Successfully set baseline # {0} in a Worker with SessionID {1}", baselineNum, sessionIdToken);
				return result2;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public UpdateResult ApplyChange(CalcServiceCallState callState, string sessionIdToken, EntityType entityType, Guid entityGuid, BaseChange dataChange, int changeNumber, ref PSError psError)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		Guid callingUserUid = callState.CallingUserUid;
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - UpdateData", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			UpdateResult result = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				return ApplyChange(pcsPipe, entityType, entityGuid, dataChange, changeNumber, localPsError);
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static UpdateResult ApplyChange(IPCSPipe pipe, EntityType entityType, Guid entityGuid, BaseChange dataChange, int changeNumber, PSError psError)
	{
		BatchDataChange batchDataChange = new BatchDataChange();
		OperationChange operationChange = new OperationChange();
		if (dataChange is BatchDataChange)
		{
			batchDataChange = dataChange as BatchDataChange;
			if (batchDataChange == null || batchDataChange.pids == null || batchDataChange.dataValues == null || batchDataChange.pids.Count != batchDataChange.dataValues.Count)
			{
				throw new ArgumentException("winProjPid and workerData must be non-null and have the same length");
			}
		}
		else
		{
			if (!(dataChange is OperationChange))
			{
				throw new ArgumentException("we do not expect any other type of change here");
			}
			if (!(dataChange is OperationChange { baseValue: not null }))
			{
				throw new ArgumentException("operation change must be non-null and must have a base value specified");
			}
		}
		dataChange.entityType = entityType;
		dataChange.row = entityGuid;
		UpdateResult result = pipe.ApplyChange(ULS.CorrelationGetVisibleID(), dataChange, changeNumber);
		if (dataChange is BatchDataChange)
		{
			for (int i = 0; i < batchDataChange.pids.Count; i++)
			{
				psError.SendTraceTag(2212705u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, string.Concat("CalcServiceManager : ApplyChange : Successfully updated property ", batchDataChange.pids.ElementAt(i), " of entity ", entityGuid, " of entity type ", entityType.ToString(), " with new data in a Worker"));
			}
		}
		else if (dataChange is OperationChange)
		{
			psError.SendTraceTag(2408770u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, string.Concat("CalcServiceManager : ApplyChange : Successfully ran operation on entity ", entityGuid, " of entity type ", entityType.ToString(), " in a Worker"));
		}
		return result;
	}

	public void StartBatchOperation(CalcServiceCallState callState, string sessionIdToken, int changeNumber, ref PSError psError)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - StartBatchOperation", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				pcsPipe.StartBatchOperation(ULS.CorrelationGetVisibleID(), changeNumber);
				localPsError.SendTraceTag(2212706u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : StartBatchOperation : Successfully started batch operation!");
				return 0;
			}, sessionIdToken);
			psError = localPsError;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public UpdateResult EndBatchOperation(CalcServiceCallState callState, string sessionIdToken, ref PSError psError)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - EndBatchOperation", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			UpdateResult result = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				UpdateResult result2 = pcsPipe.EndBatchOperation(ULS.CorrelationGetVisibleID());
				localPsError.SendTraceTag(2212707u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : EndBatchOperation : Successfully ended batch operation!");
				return result2;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SetFormulaCustomFieldResults(CalcServiceCallState callState, string sessionIdToken, List<SingleDataChange> listOfChanges, int changeNumber, ref PSError psError)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		Guid callingUserUid = callState.CallingUserUid;
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - SetFormulaCustomFieldResults", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				SetFormulaCustomFieldResults(pcsPipe, listOfChanges, changeNumber, localPsError);
				return 0;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void SetFormulaCustomFieldResults(IPCSPipe pipe, List<SingleDataChange> listOfChanges, int changeNumber, PSError psError)
	{
		FormulaRecalcResult formulaRecalcResult = new FormulaRecalcResult();
		formulaRecalcResult.formulaResults = listOfChanges;
		pipe.SetCustomFieldFormulaResults(ULS.CorrelationGetVisibleID(), formulaRecalcResult, changeNumber);
		psError.SendTraceTag(2212736u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : SetFormulaCustomFieldResults : Successfully set formula results in the worker");
	}

	public UpdateResult DelegateAssignment(CalcServiceCallState callState, string sessionIdToken, Guid assignmentUid, uint dtFrom, Guid newResourceUid, Guid newAssignmenUid, Guid submitterUid, int changeNumber, ref PSError psError)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - DelegateAssignment", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			UpdateResult result = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				UpdateResult result2 = pcsPipe.DelegateAssignment(ULS.CorrelationGetVisibleID(), assignmentUid, dtFrom, newResourceUid, newAssignmenUid, submitterUid, changeNumber);
				localPsError.SendTraceTag(2212737u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : DelegateAssignment : Succesfully delegated assignment {0} to resource {1}!", assignmentUid, newResourceUid);
				return result2;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SyncTaskHierarchy(CalcServiceCallState callState, string sessionIdToken, TaskHierarchyInfo hierarchyInfo, int changeNumber, ref PSError psError)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - SyncTaskHierarchy", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				SyncTaskHierarchy(pcsPipe, hierarchyInfo, changeNumber, localPsError);
				return 0;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void SyncTaskHierarchy(IPCSPipe pipe, TaskHierarchyInfo hierarchyInfo, int changeNumber, PSError psError)
	{
		pipe.SyncTaskHierarchy(ULS.CorrelationGetVisibleID(), hierarchyInfo, changeNumber);
		psError.SendTraceTag(2409476u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : SyncTaskHierarchy : Succesfully sync hierarchy");
	}

	public void UpdateProject(CalcServiceCallState callState, string sessionIdToken, ProjectDataSet dataset, Guid sessionUid, bool inVisibilitySyncMode, bool skipEventHandlers, bool skipPostSSPUpdate, ref ProjectDataSet sspChanges, ref PSError psError)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		ProjectDataSet localSspChanges = sspChanges;
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - UpdateProject", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ExecutePcsWorkerOperation(delegate
			{
				using (IPlatformContext platformContext = PcsUtility.GetPlatformContextFromOperationContext())
				{
					platformContext.Error = localPsError;
					PcsWorkerInfo workerEntry;
					IPCSPipe pcsPipe = GetPcsPipe(callState.CallingUserUid, sessionIdToken, out workerEntry);
					ProjectEngineUpdate projectEngineUpdate = new ProjectEngineUpdate(platformContext, sessionIdToken, pcsPipe, workerEntry, dataset, sessionUid, inVisibilitySyncMode, skipEventHandlers, skipPostSSPUpdate, localPsError);
					projectEngineUpdate.HandleUpdate(ref localSspChanges);
				}
				return 0;
			}, string.Empty);
			sspChanges = localSspChanges;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public ProjectData ReadProjectData(CalcServiceCallState callState, string sessionIdToken, GetProjectDataInfo projectInfo, ref PSError psError)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - ReadProjectData", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ProjectData result = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				return ReadProjectData(pcsPipe, projectInfo, localPsError);
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static ProjectData ReadProjectData(IPCSPipe pipe, GetProjectDataInfo projectInfo, PSError psError)
	{
		ProjectData projectData = pipe.GetProjectData(ULS.CorrelationGetVisibleID(), projectInfo);
		foreach (GetProjectTableDataInfo datum in projectInfo.data)
		{
			StringBuilder sb = new StringBuilder();
			datum.PIDs.Apply(delegate(uint field)
			{
				sb.AppendFormat("{0} ", field);
			});
			psError.SendTraceTag(2212738u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : ReadProjectData : Successfully read the fields {0}of a project in a Worker", sb.ToString());
		}
		return projectData;
	}

	public ProjectData ReadProjectCustomFieldData(CalcServiceCallState callState, string sessionIdToken, Guid[] keys, int[] pids, EntityType viewType, ref PSError psError)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - ReadProjectCustomFieldData", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ProjectData result = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				List<uint> list = new List<uint>();
				int[] array = pids;
				foreach (int item in array)
				{
					list.Add((uint)item);
				}
				ProjectData projectCustomFieldData = pcsPipe.GetProjectCustomFieldData(ULS.CorrelationGetVisibleID(), keys, list.ToArray());
				StringBuilder sb = new StringBuilder();
				pids.Apply(delegate(int field)
				{
					sb.AppendFormat("{0} ", field);
				});
				localPsError.SendTraceTag(2212739u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : ReadProjectCustomFieldData : Successfully read the fields {0} of a project in a Worker with session id {1}", sb, sessionIdToken);
				return projectCustomFieldData;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void CaptureViewState(CalcServiceCallState callState, string sessionIdToken, ref PSError psError)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - CaptureViewState", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				pcsPipe.CaptureViewState(ULS.CorrelationGetVisibleID());
				localPsError.SendTraceTag(2471443u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : CaptureViewState : Successfully captured the view state!");
				return 0;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void RestoreViewState(CalcServiceCallState callState, string sessionIdToken, ref PSError psError)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - RestoreViewState", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				pcsPipe.RestoreViewState(ULS.CorrelationGetVisibleID());
				localPsError.SendTraceTag(2471444u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : RestoreViewState : Successfully restored the view state!");
				return 0;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public BaselineData GetBaselineData(CalcServiceCallState callState, string sessionIdToken, ref PSError psError)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - GetBaselineData", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			BaselineData result = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				BaselineData baselineData = pcsPipe.GetBaselineData(ULS.CorrelationGetVisibleID());
				localPsError.SendTraceTag(2212740u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : GetBaselineData : Successfully retrieved data from Worker");
				return baselineData;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public IEnumerable<TaskAssignmentInfo> GetAssignmentInfo(CalcServiceCallState callState, string sessionIdToken, ref PSError psError)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - GetAssignmentInfo", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			IEnumerable<TaskAssignmentInfo> result = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				ICollection<TaskAssignmentInfo> assignmentInfo = pcsPipe.GetAssignmentInfo(ULS.CorrelationGetVisibleID());
				localPsError.SendTraceTag(2212742u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : GetAssignmentInfo : Successfully read the assignment information of the project in a Worker");
				return assignmentInfo;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public Guid[] CheckMissingRequiredCustomFields(CalcServiceCallState callState, string sessionIdToken, ref PSError psError)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid callingUserUid = callState.CallingUserUid;
		AuthorizeCaller();
		PSError localPsError = psError;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - CheckMissingRequiredCustomFields", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			IEnumerable<Guid> enumerable = ExecutePcsWorkerOperation(delegate
			{
				IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
				IEnumerable<Guid> result = pcsPipe.CheckMissingRequiredCustomFields(ULS.CorrelationGetVisibleID());
				localPsError.SendTraceTag(2212743u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CalcServiceManager : CheckMissingRequiredCustomFields : Successfully got the list of missing custom fields");
				return result;
			}, sessionIdToken);
			psError = localPsError;
			CheckExecutionTime();
			return enumerable?.ToArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private T ExecutePcsWorkerOperation<T>(Func<T> operation, string sessionIdToken)
	{
		CalcServiceFaultType calcServiceFaultType = CalcServiceFaultType.NoFault;
		bool flag = false;
		string text;
		Exception ex2;
		try
		{
			return operation();
		}
		catch (CommunicationException ex)
		{
			text = "CalcServiceManager : Communication with the worker failed in sessionId: " + sessionIdToken;
			calcServiceFaultType = CalcServiceFaultType.Communication;
			ex2 = ex;
			flag = true;
		}
		catch (TimeoutException ex3)
		{
			text = "CalcServiceManager : Timeout when communicating with the worker in sessionId: " + sessionIdToken;
			calcServiceFaultType = CalcServiceFaultType.Timeout;
			ex2 = ex3;
			flag = true;
		}
		catch (InvalidSessionException ex4)
		{
			text = "CalcServiceManager : Invalid Sessions: Project is no longer in edit mode for sessionID: " + sessionIdToken;
			calcServiceFaultType = CalcServiceFaultType.InvalidSession;
			ex2 = ex4;
		}
		catch (WorkerLoadFailedException ex5)
		{
			text = "CalcServiceManager : Worker Load Failed: Failed to load project for sessionID: " + sessionIdToken;
			calcServiceFaultType = ex5.ErrorID switch
			{
				PSErrorID.ActiveCacheUnsupportedDataFormatVersion => CalcServiceFaultType.UnsupportedDataFormatVersion, 
				PSErrorID.ProjectTooLarge => CalcServiceFaultType.ProjectTooLarge, 
				_ => CalcServiceFaultType.WorkerLoadFailed, 
			};
			ex2 = ex5;
		}
		catch (DeniedByEventHandlerException ex6)
		{
			text = "CalcServiceManager: requested changes are denied by the event handler";
			calcServiceFaultType = CalcServiceFaultType.DeniedByEventHandler;
			ex2 = ex6;
		}
		catch (SessionAlreadyExistsException ex7)
		{
			text = "CalcServiceManager: editing session already exists for the project, cannot update the project.";
			calcServiceFaultType = CalcServiceFaultType.SessionAlreadyExists;
			ex2 = ex7;
		}
		catch (NoAvailableWorkersException ex8)
		{
			text = "CalcServiceManager: all available worker sessions are in use";
			calcServiceFaultType = CalcServiceFaultType.NoAvailableWorkers;
			ex2 = ex8;
		}
		catch (ProjectEngineUpdateException ex9)
		{
			text = "CalcServiceManager: failed to update project";
			calcServiceFaultType = CalcServiceFaultType.ProjectEngineUpdateFailed;
			ex2 = ex9;
		}
		if (flag)
		{
			ULS.SendExceptionTag(2212744u, ULSCat.msoulscat_PS_ProjectCalcService, ex2, text);
		}
		else
		{
			ULS.SendTraceTag(2212745u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, text);
		}
		throw new FaultException<CalcServiceFault>(new CalcServiceFault(calcServiceFaultType, text + ex2.ToString()), text);
	}

	private void InitializeLocalDirectory()
	{
		string localCacheStoreDirectory = PcsOptions.LocalCacheStoreDirectory;
		if (Directory.Exists(localCacheStoreDirectory))
		{
			Directory.Delete(localCacheStoreDirectory, recursive: true);
		}
		Directory.CreateDirectory(localCacheStoreDirectory);
		if (!Directory.Exists(localCacheStoreDirectory))
		{
			ULS.SendTraceTag(2212746u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Local Cache Directory doesn't exist! {0}", localCacheStoreDirectory);
			throw new PcsManagerException("Local cache folder doesn't exists!");
		}
	}

	private void InitializeDiagnosticReplayDirectory()
	{
		string diagnosticReplayDirectory = PcsOptions.DiagnosticReplayDirectory;
		if (!Directory.Exists(diagnosticReplayDirectory))
		{
			Directory.CreateDirectory(diagnosticReplayDirectory);
		}
		if (!Directory.Exists(diagnosticReplayDirectory))
		{
			ULS.SendTraceTag(23086227u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Diagnostic Replay Directory doesn't exist! {0}", diagnosticReplayDirectory);
			throw new PcsManagerException("Diagnostic Replay Directory couldn't be created!");
		}
	}

	internal string AssignWorker(IPlatformContext siteContext, Guid callingUserUid, Guid projectUid, IPSError psError, ref PcsWorkerInfo pcsWorker, ref bool projectOpenedInAnotherServer)
	{
		return m_appPool.AssignWorker(siteContext, projectUid, callingUserUid, psError, ref pcsWorker, ref projectOpenedInAnotherServer)?.Serialize();
	}

	private string ReAssignWorker(IPlatformContext siteContext, Guid callingUserUid, Guid projectUid)
	{
		return m_appPool.ReAssignWorker(siteContext, callingUserUid, projectUid)?.Serialize();
	}

	private void CheckExecutionTime()
	{
		SPExecutionTimeCounter val = null;
		if (SPMonitoredScope.Current != null)
		{
			val = SPMonitoredScope.Current.GetMonitor<SPExecutionTimeCounter>();
			TimeSpan elapsedTime = val.ElapsedTime;
			if (elapsedTime.TotalMilliseconds > (double)PcsOptions.RequestTimeLimits)
			{
				ULSEvent.eventPcsManagerLongCallThreshold.Send(SPMonitoredScope.Current.Name, (int)elapsedTime.TotalMilliseconds);
			}
		}
	}

	internal IPCSPipe GetPcsPipe(Guid callingUserUid, string sessionIdToken)
	{
		PcsWorkerInfo workerEntry;
		return GetPcsPipe(callingUserUid, sessionIdToken, out workerEntry);
	}

	internal IPCSPipe GetPcsPipe(Guid callingUserUid, string sessionIdToken, out PcsWorkerInfo workerEntry)
	{
		ULS.SendTraceTag(35992282u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Getting a PCS Pipe for calling user {0}, session id token {1}", callingUserUid, sessionIdToken);
		if (string.IsNullOrEmpty(sessionIdToken))
		{
			throw new PcsManagerException("Session is null or empty for current request, Can't proceed with this request...");
		}
		PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(sessionIdToken);
		ULS.SendTraceTag(35992283u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Getting a worker for calling user {0}, session id token {1}", callingUserUid, sessionIdToken);
		workerEntry = GetWorker(callingUserUid, pcsSessionInfo);
		if (workerEntry != null)
		{
			if (workerEntry.TrackingGuid != pcsSessionInfo.SessionData.TrackingUid)
			{
				throw new InvalidSessionException("Project is not edited in this session anymore", workerEntry.WorkerGuid, workerEntry.TrackingGuid);
			}
			ULS.SendTraceTag(5306052u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Successfully found the worker for SessionId = {0}", pcsSessionInfo);
			PcsWorkerInfo localWorkerEntry = workerEntry;
			ULS.SendTraceTag(35992284u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Loading a worker with load lock", callingUserUid, sessionIdToken);
			localWorkerEntry.RunWithLoadLock(delegate
			{
				if (localWorkerEntry.LoadFailed)
				{
					ThrowWorkerLoadFailedException(localWorkerEntry.LoadFailedError);
				}
			});
			return workerEntry.WorkerProcess.Pipe;
		}
		ULS.SendTraceTag(2212749u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Failed to find Worker for SessionId = {0}", pcsSessionInfo);
		PSErrorID workerLoadError = GetWorkerLoadError(sessionIdToken);
		if (workerLoadError != PSErrorID.NoError)
		{
			ThrowWorkerLoadFailedException(workerLoadError);
		}
		throw new InvalidSessionException($"Failed to find Worker for SessionId={pcsSessionInfo}");
	}

	private void ThrowWorkerLoadFailedException(PSErrorID errorId)
	{
		string empty = string.Empty;
		switch (errorId)
		{
		case PSErrorID.ProjectTooLarge:
			empty = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_PROJECT_TOO_LARGE");
			string.Format(empty, 1024);
			break;
		case PSErrorID.ActiveCacheUnsupportedDataFormatVersion:
			empty = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNSUPPORTED_VERSION");
			break;
		default:
			empty = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNKNOWN_ERROR");
			break;
		}
		throw new WorkerLoadFailedException(empty, errorId);
	}

	private PcsWorkerInfo GetWorker(Guid callingResourceUid, PcsSessionInfo sessionInfo)
	{
		PcsWorkerInfo pcsWorkerInfo = m_appPool.GetWorkerForProject(sessionInfo.SessionData.SiteUid, sessionInfo.SessionData.ProjectUid);
		if (pcsWorkerInfo != null && callingResourceUid != pcsWorkerInfo.UserGuid)
		{
			ULS.SendTraceTag(2212750u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "User {0} is trying to get access to the session of user {1}", callingResourceUid, pcsWorkerInfo.UserGuid);
			pcsWorkerInfo = null;
		}
		return pcsWorkerInfo;
	}

	private static bool IsProjectServerInstanceInReadOnlyMode(IPlatformContext siteContext)
	{
		bool result = true;
		try
		{
			result = siteContext?.IsReadOnly ?? false;
		}
		catch (EndpointNotFoundException ex)
		{
			ULS.SendTraceTag(3285155u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "encountered an exception while checking for project server readonly state. ex: {0}", ex);
		}
		return result;
	}

	internal void CloseWorker(IPlatformContext siteContext, Guid callingUserUid, Guid siteUid, string sessionIdToken, bool forceClose, IPSError psError)
	{
		if (string.IsNullOrEmpty(sessionIdToken))
		{
			return;
		}
		PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(sessionIdToken);
		PcsWorkerInfo worker = GetWorker(callingUserUid, pcsSessionInfo);
		if (worker != null && (worker.TrackingGuid == pcsSessionInfo.SessionData.TrackingUid || pcsSessionInfo.SessionData.TrackingUid == Guid.Empty))
		{
			psError.SendTraceTag(2212751u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsManager.CloseWorker: Received Close command for worker {0}", worker.WorkerProcess);
			worker.EnsureCloseWorker();
			if (!IsProjectServerInstanceInReadOnlyMode(siteContext))
			{
				siteContext.Dal.Operational.Project.RemovePcsWorker(pcsSessionInfo.SessionData.ProjectUid);
			}
			return;
		}
		if (pcsSessionInfo.SessionData.TrackingUid != Guid.Empty)
		{
			if (m_appPool.HasProjectRecoveryData(pcsSessionInfo.SessionData))
			{
				psError.SendTraceTag(2212752u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsManager.CloseWorker: Received Close command for worker that has timed out. Site {0} Project {1}", pcsSessionInfo.SessionData.SiteUid, pcsSessionInfo.SessionData.ProjectUid);
				ClearRecoveryInfoAndRemoveWorker(siteContext, pcsSessionInfo);
			}
			else
			{
				psError.SendTraceTag(2212753u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsManager.CloseWorker: Failed to find Worker for SessionId={0}", pcsSessionInfo.SessionData.ProjectUid);
			}
			return;
		}
		PcsSessionData timedoutWorker = m_appPool.GetTimedoutWorker(pcsSessionInfo.SessionData.SiteUid, pcsSessionInfo.SessionData.ProjectUid, forceClose ? Guid.Empty : pcsSessionInfo.SessionData.UserUid);
		if (timedoutWorker != null)
		{
			psError.SendTraceTag(2212754u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsManager.CloseWorker: Received Close command for worker that has timed out. Site {0} Project {1}", pcsSessionInfo.SessionData.SiteUid, pcsSessionInfo.SessionData.ProjectUid);
			ClearRecoveryInfoAndRemoveWorker(siteContext, pcsSessionInfo);
		}
		else
		{
			psError.SendTraceTag(2212755u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsManager.CloseWorker: Failed to find Worker for SessionId={0}", pcsSessionInfo.SessionData.ProjectUid);
		}
	}

	private void ClearRecoveryInfoAndRemoveWorker(IPlatformContext siteContext, PcsSessionInfo sessionInfo)
	{
		bool clearFromDb = false;
		bool clearCache = true;
		m_appPool.ClearRecoveryInfo(siteContext, sessionInfo.SessionData.SiteUid, sessionInfo.SessionData.ProjectUid, clearFromDb, clearCache);
		if (!IsProjectServerInstanceInReadOnlyMode(siteContext))
		{
			siteContext.Dal.Operational.Project.RemovePcsWorker(sessionInfo.SessionData.ProjectUid);
		}
	}

	public void ForceCloseProjectActiveSession(CalcServiceCallState callState, Guid projectUid, ref PSError psError)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		Guid siteUid = callState.SiteUid;
		using IPlatformContext platformContext = PcsUtility.GetPlatformContextFromOperationContext();
		platformContext.Error.SendTraceTag(2212756u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsManager.ForceCloseProjectActiveSession: Received ForceClose command for projectUid {0}", projectUid);
		if (!IsProjectServerInstanceInReadOnlyMode(platformContext))
		{
			platformContext.Dal.Operational.Project.RemovePcsWorker(projectUid);
		}
		PcsWorkerInfo workerForProject = m_appPool.GetWorkerForProject(siteUid, projectUid);
		if (workerForProject != null)
		{
			psError.SendTraceTag(2212757u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsManager.CloseWorker: Received Force Close command for worker {0}", workerForProject.WorkerProcess);
			workerForProject.EnsureCloseWorker();
		}
		else
		{
			PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(new PcsSessionData(siteUid, projectUid, callState.CallingUserUid, Guid.Empty), Guid.Empty);
			CloseWorker(platformContext, callState.CallingUserUid, siteUid, pcsSessionInfo.Serialize(), forceClose: true, psError);
		}
	}

	private void AuthorizeCaller()
	{
		if (!PJSecurity.IsServiceSecurityIdentityATrustedAccount(_psiServiceApplication))
		{
			throw new SecurityException("calling identity is not a trusted account");
		}
	}

	internal void Stop()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		m_appPool.StopProcessWatcher();
		m_appPool.Stop();
	}

	public PcsWorkerData[] GetAllActiveWorkers()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		return m_appPool.GetAllActiveWorkersData();
	}

	public PcsWorkerData GetWorkerActiveSession(Guid workerGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		return m_appPool.GetWorkerActiveSession(workerGuid);
	}

	public PcsWorkerData GetWorkerActiveSessionForProject(Guid siteUid, Guid projGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		return m_appPool.GetWorkerActiveSessionForProject(siteUid, projGuid);
	}

	public void SetWorkerInRecoveryMode(Guid siteUid, Guid projectUid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		PcsWorkerData workerActiveSessionForProject = GetWorkerActiveSessionForProject(siteUid, projectUid);
		if (workerActiveSessionForProject != null)
		{
			GetWorker(workerActiveSessionForProject.UserGuid, new PcsSessionInfo(new PcsSessionData(workerActiveSessionForProject.SiteGuid, workerActiveSessionForProject.ProjGuid, workerActiveSessionForProject.UserGuid, workerActiveSessionForProject.TrackingGuid), workerActiveSessionForProject.ServerUid))?.WorkerProcess.Pipe.SetWorkerInRecoveryMode(ULS.CorrelationGet());
		}
	}

	public void DeleteWorkerCache(Guid siteUid, Guid projectUid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		PcsWorkerInfo workerForProject = m_appPool.GetWorkerForProject(siteUid, projectUid);
		if (workerForProject == null)
		{
			throw new PcsManagerException("Worker for project={0} doesn't exist, Can't proceed with this request...");
		}
		PcsWorker.DeleteWorkerCache(workerForProject.LocalCacheFolder);
	}

	public PcsWorkerData[] GetTimedOutWorkers()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		return m_appPool.GetTimedOutWorkersData();
	}

	public PcsWorkerData[] GetAssignedWorkersData()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		return m_appPool.GetAssignedWorkersData();
	}

	public void SetWorkerGeneratesChangeNumbers(CalcServiceCallState callState, string sessionIdToken)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		Guid callingUserUid = callState.CallingUserUid;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - SetWorkerGeneratesChangeNumbers", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
			pcsPipe.WorkerGeneratesChangeNumbers(ULS.CorrelationGetVisibleID());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public ChangesResult GetChanges(CalcServiceCallState callState, string sessionIdToken, uint revision)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "CalcServiceManager");
		AuthorizeCaller();
		Guid callingUserUid = callState.CallingUserUid;
		SPMonitoredScope val = new SPMonitoredScope("Project Calculation Service - CalcServiceManager - GetChanges", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			IPCSPipe pcsPipe = GetPcsPipe(callingUserUid, sessionIdToken);
			return pcsPipe.GetChanges(ULS.CorrelationGetVisibleID(), revision);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SetViewColumns(CalcServiceCallState callState, string sessionIdToken, uint[] columns)
	{
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		if (disposing)
		{
			if (_warmUpHelper != null)
			{
				_warmUpHelper.ForceShutdown();
			}
			PSUtility.SafeDispose(ref m_appPool);
			PSUtility.SafeDispose(ref m_perfCounter);
			PSUtility.SafeDispose(ref m_pcsOptions);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
