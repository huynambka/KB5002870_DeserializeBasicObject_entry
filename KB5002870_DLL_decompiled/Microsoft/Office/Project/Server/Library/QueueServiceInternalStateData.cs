using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public sealed class QueueServiceInternalStateData
{
	public string Name { get; set; }

	public int Count { get; set; }

	public Guid SiteId { get; set; }

	public string SiteUrl { get; set; }

	public string ProjectDbName { get; set; }

	public string ServerName { get; set; }
}
