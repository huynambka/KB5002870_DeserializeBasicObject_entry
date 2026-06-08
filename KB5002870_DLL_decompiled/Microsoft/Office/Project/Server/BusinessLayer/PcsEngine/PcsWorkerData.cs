using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[Serializable]
public class PcsWorkerData
{
	public Guid WorkerGuid { get; set; }

	public Guid SiteGuid { get; set; }

	public Guid ServerUid { get; set; }

	public Guid ProjGuid { get; set; }

	public Guid UserGuid { get; set; }

	public Guid TrackingGuid { get; set; }

	public int Port { get; set; }

	public int ProcessId { get; set; }
}
