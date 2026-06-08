using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class PcsManagerWeb : BusinessObject
{
	public PcsManagerWeb(IPlatformContext context)
		: base(context)
	{
	}

	public PcsWorkerData[] GetAllActiveWorkers()
	{
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, (Guid?)null);
		return calcServiceProxy.GetAllActiveWorkers();
	}

	public void SetWorkerInRecoveryMode(Guid projectUid)
	{
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, (Guid?)null);
		calcServiceProxy.SetWorkerInRecoveryMode(projectUid);
	}

	public PcsWorkerData GetWorkerInfo(Guid workerGuid)
	{
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, (Guid?)null);
		return calcServiceProxy.GetWorkerActiveSession(workerGuid);
	}

	public bool IsWorkerAlive(Guid pcsServerId, Guid workerGuid)
	{
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, pcsServerId);
		return calcServiceProxy.GetWorkerActiveSession(workerGuid) != null;
	}

	public void DeleteWorkerCache(Guid projGuid)
	{
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, (Guid?)null);
		calcServiceProxy.DeleteWorkerCache(projGuid);
	}

	public PcsWorkerStatusData[] GetPcsWorkerData(SPServer pcsServer)
	{
		List<PcsWorkerStatusData> list = new List<PcsWorkerStatusData>();
		using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, ((SPPersistedObject)pcsServer).Id))
		{
			list.AddRange(from data in calcServiceProxy.GetAssignedWorkersData()
				select new PcsWorkerStatusData
				{
					Pid = data.ProcessId,
					WorkerId = data.WorkerGuid,
					ProjectId = data.ProjGuid,
					SiteId = data.SiteGuid,
					Status = PcsWorkerStatus.Active,
					ServerName = pcsServer.Address
				});
			list.AddRange(from data in calcServiceProxy.GetTimedOutWorkers()
				select new PcsWorkerStatusData
				{
					Pid = data.ProcessId,
					WorkerId = data.WorkerGuid,
					ProjectId = data.ProjGuid,
					SiteId = data.SiteGuid,
					Status = PcsWorkerStatus.TimedOut,
					ServerName = pcsServer.Address
				});
		}
		return list.ToArray();
	}
}
