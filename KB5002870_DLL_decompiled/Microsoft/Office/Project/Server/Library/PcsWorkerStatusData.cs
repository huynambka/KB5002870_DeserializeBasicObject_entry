using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public sealed class PcsWorkerStatusData
{
	public int Pid { get; set; }

	public Guid WorkerId { get; set; }

	public Guid ProjectId { get; set; }

	public Guid SiteId { get; set; }

	public string SiteUrl { get; set; }

	public PcsWorkerStatus Status { get; set; }

	public string ServerName { get; set; }
}
