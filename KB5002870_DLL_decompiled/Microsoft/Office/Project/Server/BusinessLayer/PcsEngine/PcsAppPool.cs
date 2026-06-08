using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal sealed class PcsAppPool : IDisposable
{
	private static readonly Guid sessionExceededProjectUid = new Guid("00000000-0000-0000-0000-000000000001");

	private readonly CalcServiceManager m_calcServiceManager;

	private List<PcsWorkerInfo> m_activeWorkers = new List<PcsWorkerInfo>();

	private ReaderWriterLockSlim m_activeWorkersLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

	private ConcurrentDictionary<Guid, ConcurrentDictionary<Guid, PcsWorkerInfo>> m_activeWorkersDictionary = new ConcurrentDictionary<Guid, ConcurrentDictionary<Guid, PcsWorkerInfo>>();

	private Dictionary<Guid, PcsWorker> m_workersBeingCreated = new Dictionary<Guid, PcsWorker>();

	private ReaderWriterLockSlim m_workersBeingCreatedLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

	private HashSet<PcsSessionData> m_timedOutWorkers = new HashSet<PcsSessionData>();

	private ReaderWriterLockSlim m_timedOutWorkersLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

	private SafeCallbackManager _safeCallbackManager = new SafeCallbackManager();

	private object assignWorkerLock = new object();

	private PcsProcessWatcher m_processWatcher;

	private bool _disposed;

	private CalcServiceManager CalcServiceManager
	{
		get
		{
			if (m_calcServiceManager == null)
			{
				throw new PcsManagerException("PcsManager should be already been set.");
			}
			return m_calcServiceManager;
		}
	}

	private PcsOptions PcsOptions => CalcServiceManager.PcsOptions;

	internal int TotalWorkerCount => AssignedWorkerCount + WorkersBeingCreatedCount;

	internal int AssignedWorkerCount
	{
		get
		{
			using (new ReadLockWith(m_activeWorkersLock))
			{
				return m_activeWorkers.Count;
			}
		}
	}

	internal int WorkersBeingCreatedCount
	{
		get
		{
			using (new ReadLockWith(m_workersBeingCreatedLock))
			{
				return m_workersBeingCreated.Count;
			}
		}
	}

	internal PcsAppPool(ICalcService calcServiceManager)
	{
		if (calcServiceManager == null)
		{
			throw new ArgumentNullException("calcServiceManager");
		}
		m_calcServiceManager = calcServiceManager as CalcServiceManager;
	}

	public PcsWorkerInfo GetWorkerForProject(Guid siteUid, Guid projectUid)
	{
		ULS.SendTraceTag(5306053u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Pcs AppPool: Getting a worker for Site Id: {0} and Project Id: {1}", siteUid, projectUid);
		using (new ReadLockWith(m_activeWorkersLock))
		{
			return m_activeWorkers.FirstOrDefault((PcsWorkerInfo worker) => worker.SiteGuid == siteUid && worker.ProjGuid == projectUid);
		}
	}

	internal void StartProcessWatcher()
	{
		m_processWatcher = new PcsProcessWatcher(this, CalcServiceManager);
		m_processWatcher.StartTimerJobs();
	}

	internal void StopProcessWatcher()
	{
		if (m_processWatcher == null)
		{
			throw new PcsManagerException("PcsProcessWatcher should have already been set.");
		}
		m_processWatcher.StopTimerJobs();
	}

	private void RemoveWorker(PcsWorkerInfo activeWorker)
	{
		Guid siteId = activeWorker.SiteGuid;
		_safeCallbackManager.RunCallbackAction(delegate
		{
			Guid workerGuid = activeWorker.WorkerGuid;
			if (activeWorker.ProjGuid != Guid.Empty)
			{
				bool flag = false;
				activeWorker.SetWorkerTimeoutState();
				if (CalcServiceManager.PcsPerfCounter != null)
				{
					CalcServiceManager.PcsPerfCounter.IncrementUserInactivity();
				}
				DateTime creationTime;
				switch (PcsWorker.DoesRecoveryInfoExists(activeWorker.LocalCacheFolder, activeWorker.ProjGuid, out creationTime))
				{
				case PcsWorker.TimeoutType.TimeoutWithRecovery:
					ULS.SendTraceTag(1644251u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Recovery data exists for project {0} in site {1}, marking the DB with timed out tracking {2}", activeWorker.ProjGuid, activeWorker.SiteGuid, activeWorker.TrackingGuid);
					flag = true;
					break;
				case PcsWorker.TimeoutType.TimeoutWithoutRecovery:
					ULS.SendTraceTag(1716380u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Recovery data was not saved for project {0} in site {1}, because no changes were made, marking the DB with timed out tracking {2}", activeWorker.ProjGuid, activeWorker.SiteGuid, activeWorker.TrackingGuid);
					flag = true;
					break;
				default:
					ULS.SendTraceTag(1644252u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Recovery data is not present for project {0} in site {1}, clearing the DB entry", activeWorker.ProjGuid, activeWorker.SiteGuid);
					break;
				}
				if (flag)
				{
					ULS.SendTraceTag(2421273u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "active worker (id = {0}, project id = {1}) had timed out, adding to the timed out worker session data list", activeWorker.WorkerGuid, activeWorker.ProjGuid);
					using (new WriteLockWith(m_timedOutWorkersLock))
					{
						m_timedOutWorkers.Add(new PcsSessionData(activeWorker.SiteGuid, activeWorker.ProjGuid, activeWorker.UserGuid, activeWorker.TrackingGuid));
					}
				}
				UnregisterActiveWorker(activeWorker.WorkerGuid, flag);
			}
			ULS.SendTraceTag(307424u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Removing Assigned Worker with: Guid: {0}", workerGuid);
		}, () => PcsUtility.GetSiteInactive(siteId));
	}

	public void CheckTimedOutWorkers()
	{
		using (new WriteLockWith(m_timedOutWorkersLock))
		{
			HashSet<PcsSessionData> entriesToDelete = new HashSet<PcsSessionData>();
			foreach (PcsSessionData timedOutWorker in m_timedOutWorkers)
			{
				string cacheStoreDirectory = WorkerCache(PcsOptions.LocalCacheStoreDirectory, timedOutWorker.SiteUid, timedOutWorker.ProjectUid);
				bool flag = false;
				if (PcsWorker.DoesRecoveryInfoExists(cacheStoreDirectory, timedOutWorker.ProjectUid, out var creationTime) != PcsWorker.TimeoutType.TimeoutWithRecovery)
				{
					flag = true;
					ULS.SendTraceTag(1644255u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Recovery file for project {0} in site {1} has disappeared from the folder!", timedOutWorker.ProjectUid, timedOutWorker.SiteUid);
				}
				else if (HasGraceTimeExceeded(creationTime, new TimeSpan((long)PcsOptions.CachePersistence * 10000L)))
				{
					flag = true;
					ULS.SendTraceTag(1644256u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Removing recovery files for project {0} in site {1} since it has been there for too long", timedOutWorker.ProjectUid, timedOutWorker.SiteUid);
				}
				if (!flag)
				{
					continue;
				}
				using (IPlatformContext platformContext = ContextFactory.CreatePlatformContextForPCS(timedOutWorker.SiteUid, (SPUrlZone)0))
				{
					try
					{
						platformContext.Dal.Operational.Project.RemovePcsWorker(timedOutWorker.ProjectUid);
					}
					catch (SqlException exception)
					{
						if (!exception.IsReadOnlyException())
						{
							throw;
						}
						ULS.SendTraceTag(2154498u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Database has become read only and worker for Project {0} in Site {1} could not be removed from DB", timedOutWorker.ProjectUid, timedOutWorker.SiteUid);
					}
				}
				entriesToDelete.Add(timedOutWorker);
			}
			m_timedOutWorkers.RemoveWhere((PcsSessionData entry) => entriesToDelete.Contains(entry));
		}
	}

	private static bool HasGraceTimeExceeded(DateTime timedOut, TimeSpan graceTime)
	{
		return DateTime.Now > timedOut.Add(graceTime);
	}

	public static string GuidToBase64(Guid guid)
	{
		try
		{
			return System.Convert.ToBase64String(guid.ToByteArray()).Replace("/", "-").Replace("+", "_")
				.Replace("=", "");
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendExceptionTag(4060433u, ULSCat.msoulscat_PS_ProjectCalcService, ex, "Passed a null guid");
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(4060434u, ULSCat.msoulscat_PS_ProjectCalcService, ex2);
			throw;
		}
	}

	public static string WorkerCache(string cacheRoot, Guid pwaSiteId, Guid ProjGuid)
	{
		return Path.Combine(cacheRoot, GuidToBase64(pwaSiteId), GuidToBase64(ProjGuid));
	}

	public PcsSessionInfo ReAssignWorker(IPlatformContext siteContext, Guid resUid, Guid projectUid)
	{
		PcsWorkerInfo workerForProject = GetWorkerForProject(siteContext.Site.ID, projectUid);
		if (workerForProject != null)
		{
			if (resUid != workerForProject.UserGuid)
			{
				siteContext.Error.SendTraceTag(1644257u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Cannot reassign a worker from user {0} to user {1}", workerForProject.UserGuid, resUid);
				return null;
			}
			try
			{
				workerForProject.WorkerProcess.Pipe.SetWorkerReAssigned(ULS.CorrelationGet());
			}
			catch (PcsManagerException)
			{
				ULS.SendTraceTag(1422098u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "ignoring current Worker for project UID {0} since it has timed out while Reassigning", projectUid);
				return null;
			}
			PcsSessionData pcsSessionData = new PcsSessionData(siteContext.Site.ID, projectUid, resUid, PSUtility.NewSequentialUid());
			workerForProject.ReassignTrackingId(pcsSessionData.TrackingUid);
			PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(pcsSessionData, CalcServiceManager.ServerUid);
			ULS.SendTraceTag(307459u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Successfully Re-Assigned Worker with Id {0}, Process Id {1} to TrackingId={2} -- New session = {3}", workerForProject.WorkerGuid, workerForProject.ProcessId, pcsSessionData.TrackingUid, pcsSessionInfo.Serialize());
			return pcsSessionInfo;
		}
		ULS.SendTraceTag(307460u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Could not find worker to Reassign for Project {0} in Site {1}", projectUid, siteContext.Site.ID);
		return null;
	}

	public PcsSessionInfo AssignWorker(IPlatformContext siteContext, Guid projectUid, Guid userUid, IPSError psError, ref PcsWorkerInfo pcsWorker, ref bool projectOpenedInAnotherServer)
	{
		ULS.SendTraceTag(1644258u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsPool.AssignWorker is called: user {0} and project {1} ", userUid, projectUid);
		lock (assignWorkerLock)
		{
			PcsWorkersDataSet pcsWorkersDataSet = siteContext.Dal.Operational.Project.AddPcsWorker(projectUid, userUid, CalcServiceManager.ServerUid, PcsOptions.MaximumSessionsPerUser);
			if (pcsWorkersDataSet.PcsWorkers.Count != 0)
			{
				PcsWorkersDataSet.PcsWorkersRow pcsWorkersRow = pcsWorkersDataSet.PcsWorkers[0];
				if (pcsWorkersRow.PROJ_UID == sessionExceededProjectUid)
				{
					psError.SendTraceTag(1644291u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Engine : OpenProject : User {0} cannot open more than {1} sessions", userUid, PcsOptions.MaximumSessionsPerUser);
					psError.AddGeneralErrorTag(1644292u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ProjectDetailPagesMaxUserSessionLimitReached.ToString(), PSErrorID.ProjectDetailPagesMaxUserSessionLimitReached);
					return null;
				}
				if (pcsWorkersRow.RES_UID != userUid)
				{
					psError.SendTraceTag(1644259u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "User {0} cannot open project {1} because it is already opened by user {2}", userUid, projectUid, pcsWorkersRow.RES_UID);
					psError.AddGeneralErrorTag(1644288u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ProjectCheckedoutToOtherUser.ToString(), PSErrorID.ProjectCheckedoutToOtherUser);
					return null;
				}
				if (pcsWorkersRow.SERVER_UID != CalcServiceManager.ServerUid)
				{
					psError.SendTraceTag(1644289u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Cannot open project {0} of site {1} in backend {2} because it is already opened in {3}", projectUid, siteContext.Site.ID, CalcServiceManager.ServerUid, pcsWorkersRow.SERVER_UID);
					psError.AddGeneralErrorTag(1644290u, ULSCat.msoulscat_PS_ProjectCalcService, PSErrorID.ProjectDetailPagesWorkerOpenedInAnotherServer.ToString(), PSErrorID.ProjectDetailPagesWorkerOpenedInAnotherServer, pcsWorkersRow.SERVER_UID);
					projectOpenedInAnotherServer = true;
					return null;
				}
				pcsWorker = GetWorkerForProject(siteContext.Site.ID, projectUid);
				if (pcsWorker != null)
				{
					psError.SendTraceTag(5306056u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "There is already a worker opened for Project Id : {0} Site Id: {1}, we will just return the session info for it", projectUid, siteContext.Site.ID);
					return new PcsSessionInfo(new PcsSessionData(pcsWorker.SiteGuid, pcsWorker.ProjGuid, pcsWorker.UserGuid, pcsWorker.TrackingGuid), pcsWorker.ServerUid);
				}
				psError.SendTraceTag(5306055u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "We had an entry in the DB, but nothing in the worker list for Project Id : {0} Site Id: {1}", projectUid, siteContext.Site.ID);
			}
			pcsWorker = GetWorkerForProject(siteContext.Site.ID, projectUid);
			if (pcsWorker != null)
			{
				ULS.SendTraceTag(307461u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "PcsPool.AssignWorker: Worker for user {0} and project {1} in site {2} is already open. Closing itand re-opening a new worker for same user", userUid, projectUid, siteContext.Site.ID);
				pcsWorker.EnsureCloseWorker();
			}
			PcsSessionData pcsSessionData = null;
			try
			{
				PcsWorkerInfo pcsWorkerInfo = CreateWorker();
				if (pcsWorkerInfo == null)
				{
					ULS.SendTraceTag(307462u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Workers are not available to be assigned, throwing NoAvailableWorkersException.");
					throw new NoAvailableWorkersException("No more free workers to assign");
				}
				Guid trackingUid = PSUtility.NewSequentialUid();
				pcsSessionData = new PcsSessionData(siteContext.Site.ID, projectUid, userUid, trackingUid);
				string text = WorkerCache(PcsOptions.LocalCacheStoreDirectory, siteContext.Site.ID, projectUid);
				pcsWorkerInfo.SetAssignedRole(trackingUid, siteContext.Site.ID, projectUid, userUid, text);
				Guid siteId = siteContext.SiteId;
				ConcurrentDictionary<Guid, PcsWorkerInfo> orAdd = m_activeWorkersDictionary.GetOrAdd(siteId, new ConcurrentDictionary<Guid, PcsWorkerInfo>());
				if (!orAdd.TryAdd(pcsWorkerInfo.WorkerGuid, pcsWorkerInfo))
				{
					throw new InvalidOperationException("unable to add worker entry to dictionary");
				}
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				RegisterActiveWorker(pcsWorkerInfo);
				pcsWorker = pcsWorkerInfo;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17077085u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "PcsPool.AssignWorker: Failed to assign worker to project {0}, removing from database. Exception : {1}", projectUid, ex);
				siteContext.Dal.Operational.Project.RemovePcsWorker(projectUid);
				throw;
			}
			ULS.SendTraceTag(307463u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsPool.AssignWorker: Successfully Assigned Worker with Id {0}, Process Id {1} to project {2}", pcsWorker.WorkerProcess.WorkerId, pcsWorker.WorkerProcess.Process.Id, projectUid);
			PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(pcsSessionData, CalcServiceManager.ServerUid);
			ULS.SendTraceTag(1644293u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Assigned Worker with new Token {0}", pcsSessionInfo.Serialize());
			return pcsSessionInfo;
		}
	}

	private PcsWorkerInfo CreateWorker()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		ULS.SendTraceTag(18634515u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Pcs AppPool: Trying to create an new Worker");
		if (AssignedWorkerCount >= PcsOptions.MaximumWorkersCount)
		{
			ULS.SendTraceTag(18634516u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Unable to create session. All {0} workers assigned", PcsOptions.MaximumWorkersCount);
			return null;
		}
		SPMonitoredScope val = new SPMonitoredScope("PcsAppPool-CreateWorker", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			PcsWorker pcsWorker = PcsWorker.CreateWorker(CalcServiceManager, Guid.Empty);
			using (new WriteLockWith(m_workersBeingCreatedLock))
			{
				m_workersBeingCreated.Add(pcsWorker.WorkerId, pcsWorker);
			}
			pcsWorker.OnClosed += RemoveWorker;
			pcsWorker.Start();
			PcsWorkerInfo pcsWorkerInfo = new PcsWorkerInfo(pcsWorker.WorkerId, Guid.Empty, m_calcServiceManager.ServerUid, Guid.Empty, Guid.Empty, Guid.Empty, pcsWorker.Port.Id, pcsWorker.Process.Id);
			pcsWorkerInfo.AssignWorkerProcess(pcsWorker);
			using (new WriteLockWith(m_workersBeingCreatedLock))
			{
				m_workersBeingCreated.Remove(pcsWorker.WorkerId);
			}
			return pcsWorkerInfo;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void WarmUpWorker()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(21091218u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Pcs AppPool: warming up worker process creation");
			SPMonitoredScope val = new SPMonitoredScope("PcsAppPool-WarmUpWorker", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				PcsWorker pcsWorker = PcsWorker.CreateWorker(CalcServiceManager, Guid.Empty);
				pcsWorker.Start(PcsWorker.EngineVersionOption.Stable);
				PcsWorker pcsWorker2 = PcsWorker.CreateWorker(CalcServiceManager, Guid.Empty);
				pcsWorker2.Start(PcsWorker.EngineVersionOption.Latest);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21091219u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Unexpected exception while warming up worker process creation: {0}", ex);
		}
	}

	internal bool IsProjectAssignedToAWorker(Guid siteUid, Guid projUid, out WorkerStatus workerStatus)
	{
		bool flag = false;
		workerStatus = WorkerStatus.Dead;
		PcsWorkerInfo workerForProject = GetWorkerForProject(siteUid, projUid);
		if (workerForProject != null && workerForProject.WorkerProcess != null)
		{
			workerStatus = workerForProject.WorkerProcess.GetWorkerStatus();
			if (workerStatus != WorkerStatus.Dead)
			{
				flag = true;
				ULS.SendTraceTag(307470u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsPool.IsProjectAssignedToWorker return {0}: Worker {1}", flag, workerForProject.WorkerProcess);
			}
			else
			{
				ULS.SendTraceTag(307471u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsPool.IsProjectAssignedToWorker return {0}: Found worker but not responding, disposing worker: {1}", flag, workerForProject.WorkerProcess);
				workerForProject.EnsureCloseWorker();
				flag = false;
			}
		}
		return flag;
	}

	private static void CloseWorkers(IEnumerable<PcsWorkerInfo> workers)
	{
		foreach (PcsWorkerInfo worker in workers)
		{
			PcsWorkerInfo disposable = worker;
			PSUtility.SafeDispose(ref disposable);
		}
	}

	public void RegisterActiveWorker(PcsWorkerInfo worker)
	{
		try
		{
			EnsureDuplicateWorkersNotPresent(worker);
			using (new WriteLockWith(m_activeWorkersLock))
			{
				ULS.SendTraceTag(2409740u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "registering worker id {0}", worker.WorkerGuid);
				m_activeWorkers.Add(worker);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(5306057u, ULSCat.msoulscat_PS_ProjectCalcService, ex, "Failed to correctly register a new Pcs Worker");
		}
	}

	private void EnsureDuplicateWorkersNotPresent(PcsWorkerInfo newWorker)
	{
		try
		{
			List<PcsWorkerInfo> list = new List<PcsWorkerInfo>();
			using (new ReadLockWith(m_activeWorkersLock))
			{
				List<PcsWorkerInfo> list2 = new List<PcsWorkerInfo>();
				foreach (PcsWorkerInfo activeWorker in m_activeWorkers)
				{
					if (activeWorker.Equals(newWorker))
					{
						ULS.SendTraceTag(5306058u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Duplicate Worker: {0} belonging to SiteGuid: {1} and ProjectGuid: {2} is already present in the active workers list", activeWorker.WorkerGuid, activeWorker.SiteGuid, activeWorker.ProjGuid);
						list2.Add(activeWorker);
					}
				}
				foreach (PcsWorkerInfo item in list2)
				{
					ULS.SendTraceTag(5306059u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Attempting to gracefully remove Duplicate Worker: {0} belonging to SiteGuid: {1} and ProjectGuid: {2}", item.WorkerGuid, item.SiteGuid, item.ProjGuid);
					item.EnsureCloseWorker();
				}
				list = m_activeWorkers.Where((PcsWorkerInfo a) => a.Equals(newWorker)).ToList();
			}
			if (!list.Any())
			{
				return;
			}
			ULS.SendTraceTag(5306060u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Forcibly removing duplicate workers belonging to SiteGuid: {0} and ProjectGuid: {1}", newWorker.SiteGuid, newWorker.ProjGuid);
			foreach (PcsWorkerInfo item2 in list)
			{
				UnregisterActiveWorker(item2.WorkerGuid, assertOnFailure: true);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(5306061u, ULSCat.msoulscat_PS_ProjectCalcService, ex, "Failed to exit gracefully while trying to discover duplicate workers");
		}
	}

	internal void CleanUpWorkersBeingCreated()
	{
		List<PcsWorker> list = new List<PcsWorker>();
		using (new WriteLockWith(m_workersBeingCreatedLock))
		{
			foreach (KeyValuePair<Guid, PcsWorker> item in m_workersBeingCreated)
			{
				if (DateTime.UtcNow > item.Value.CreatedDateTime.AddMilliseconds(15000.0))
				{
					ULS.SendTraceTag(1644313u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Worker {0} took too long to get ready! We are giving up on it", item.Key);
					list.Add(item.Value);
				}
			}
			foreach (PcsWorker item2 in list)
			{
				m_workersBeingCreated.Remove(item2.WorkerId);
				item2.CloseProcess();
			}
		}
	}

	public void UnregisterActiveWorker(Guid workerGuid, bool assertOnFailure)
	{
		using (new WriteLockWith(m_activeWorkersLock))
		{
			IEnumerable<PcsWorkerInfo> source = m_activeWorkers.Where((PcsWorkerInfo a) => a.WorkerGuid == workerGuid);
			if (source.Any())
			{
				PcsWorkerInfo disposable = source.First();
				ULS.SendTraceTag(2409741u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "unregistering active worker with id {0}, project id {1}", workerGuid, disposable.ProjGuid);
				m_activeWorkers.Remove(disposable);
				if (m_activeWorkersDictionary.TryGetValue(disposable.SiteGuid, out var value))
				{
					PcsWorkerInfo value2;
					bool flag = value.TryRemove(disposable.WorkerGuid, out value2);
					ULS.SendTraceTag(2421274u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "removed active worker {0} for project {1} from the set of workers for site id {0}, result = {1}", disposable.WorkerGuid, disposable.ProjGuid, disposable.SiteGuid, flag);
				}
				PSUtility.SafeDispose(ref disposable);
			}
		}
	}

	internal bool HasProjectRecoveryData(Guid siteUid, Guid projUid)
	{
		DateTime creationTime;
		return PcsWorker.DoesRecoveryInfoExists(WorkerCache(PcsOptions.LocalCacheStoreDirectory, siteUid, projUid), projUid, out creationTime) == PcsWorker.TimeoutType.TimeoutWithRecovery;
	}

	internal void ClearRecoveryInfo(IPlatformContext siteContext, Guid siteUid, Guid projUid, bool clearFromDb, bool clearCache)
	{
		if (clearFromDb)
		{
			bool flag = true;
			try
			{
				flag = siteContext?.IsReadOnly ?? false;
			}
			catch (EndpointNotFoundException ex)
			{
				ULS.SendTraceTag(3285184u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "encountered an exception while checking for project server readonly state. ex: {0}", ex);
			}
			if (siteContext != null && !flag)
			{
				siteContext.Dal.Operational.Project.SetWorkerTimeoutState(projUid, Guid.Empty);
			}
			if (CalcServiceManager.PcsPerfCounter != null)
			{
				CalcServiceManager.PcsPerfCounter.IncrementUserInactivityRecovery();
			}
		}
		using (new WriteLockWith(m_timedOutWorkersLock))
		{
			m_timedOutWorkers.RemoveWhere((PcsSessionData entry) => entry.SiteUid == siteUid && entry.ProjectUid == projUid);
		}
		if (clearCache)
		{
			PcsWorker.DeleteWorkerCache(WorkerCache(PcsOptions.LocalCacheStoreDirectory, siteUid, projUid));
		}
	}

	internal bool HasProjectRecoveryData(PcsSessionData pcsSessionData)
	{
		using (new ReadLockWith(m_timedOutWorkersLock))
		{
			return m_timedOutWorkers.Contains(pcsSessionData);
		}
	}

	internal PcsSessionData GetTimedoutWorker(Guid siteUid, Guid projeUid, Guid resUid)
	{
		using (new ReadLockWith(m_timedOutWorkersLock))
		{
			return m_timedOutWorkers.FirstOrDefault((PcsSessionData worker) => worker.SiteUid == siteUid && worker.ProjectUid == projeUid && (resUid == Guid.Empty || resUid == worker.UserUid));
		}
	}

	internal void Stop()
	{
		m_activeWorkersLock.EnterWriteLock();
		KillAllWorkers(ref m_activeWorkers);
		m_workersBeingCreatedLock.EnterWriteLock();
		foreach (PcsWorker value in m_workersBeingCreated.Values)
		{
			try
			{
				value.Process.Kill();
			}
			catch (Exception)
			{
				ULS.SendTraceTag(2212886u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Failed to kill worker with PID {0}", value.Process.Id);
			}
		}
		m_workersBeingCreated = null;
		if (Directory.Exists(PcsOptions.LocalCacheStoreDirectory))
		{
			Directory.Delete(PcsOptions.LocalCacheStoreDirectory, recursive: true);
		}
	}

	private void KillAllWorkers(ref List<PcsWorkerInfo> workerList)
	{
		foreach (PcsWorkerInfo worker in workerList)
		{
			try
			{
				Process.GetProcessById(worker.ProcessId)?.Kill();
			}
			catch (Exception)
			{
				ULS.SendTraceTag(2212887u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Failed to kill worker with PID {0}", worker.ProcessId);
			}
		}
		workerList = null;
	}

	internal PcsWorkerData[] GetAllActiveWorkersData()
	{
		return GetAssignedWorkersData().ToArray();
	}

	internal PcsWorkerData[] GetAssignedWorkersData()
	{
		using (new ReadLockWith(m_activeWorkersLock))
		{
			return m_activeWorkers.Select((PcsWorkerInfo worker) => worker.GetData()).ToArray();
		}
	}

	internal PcsWorkerData GetWorkerActiveSession(Guid workerGuid)
	{
		return GetAllActiveWorkersData().FirstOrDefault((PcsWorkerData worker) => worker.WorkerGuid == workerGuid);
	}

	internal PcsWorkerData GetWorkerActiveSessionForProject(Guid siteUid, Guid projGuid)
	{
		return GetAssignedWorkersData().FirstOrDefault((PcsWorkerData worker) => worker.SiteGuid == siteUid && worker.ProjGuid == projGuid);
	}

	internal PcsWorkerData[] GetTimedOutWorkersData()
	{
		Guid serverId = ((SPPersistedObject)SPServer.Local).Id;
		using (new ReadLockWith(m_timedOutWorkersLock))
		{
			return m_timedOutWorkers.Select((PcsSessionData data) => new PcsWorkerData
			{
				ProjGuid = data.ProjectUid,
				SiteGuid = data.SiteUid,
				UserGuid = data.UserUid,
				ServerUid = serverId
			}).ToArray();
		}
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
			_safeCallbackManager.Dispose();
			if (m_processWatcher != null)
			{
				m_processWatcher.Dispose();
				m_processWatcher = null;
			}
			PSUtility.SafeDispose(ref m_activeWorkersLock);
			PSUtility.SafeDispose(ref m_timedOutWorkersLock);
			PSUtility.SafeDispose(ref m_workersBeingCreatedLock);
			if (m_activeWorkers != null)
			{
				CloseWorkers(m_activeWorkers);
				m_activeWorkers = null;
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
