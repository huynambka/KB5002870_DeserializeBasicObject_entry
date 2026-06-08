using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public sealed class QueueInFlightJobData
{
	public Guid JobId { get; set; }

	public QueueConstants.QueueMsgType MessageType { get; set; }

	public QueueConstants.JobState JobState { get; set; }

	public Guid SiteId { get; set; }

	public string SiteUrl { get; set; }

	public string ServerName { get; set; }

	public DateTime QueueEntryTime { get; set; }

	public DateTime QueuePickupTime { get; set; }

	public double JobWaitTime { get; set; }

	public double JobProcessingDuration { get; set; }
}
