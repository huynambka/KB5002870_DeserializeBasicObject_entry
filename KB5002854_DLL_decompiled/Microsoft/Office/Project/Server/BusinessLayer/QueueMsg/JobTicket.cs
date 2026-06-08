using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class JobTicket
{
	private Guid _jobUid;

	private Guid _trackingID;

	private Guid _jobInfoUid;

	private QueueBlobObject _queueBlobObj;

	public Guid JobUID => _jobUid;

	public Guid TrackingId => _trackingID;

	public Guid JobInfoUID => _jobInfoUid;

	public JobInfoData JobInfo => _queueBlobObj.QueueBlob as JobInfoData;

	public byte[] JobInfoBytes => _queueBlobObj.QueueBlobBytes;

	public JobTicket(JobTicket other)
		: this(PSUtility.NewSequentialUid(), other.TrackingId, other.JobInfoUID, other.JobInfo)
	{
	}

	public JobTicket(Guid jobUID, Guid trackingID, Guid jobInfoUID)
		: this(jobUID, trackingID, jobInfoUID, (JobInfoData)null)
	{
	}

	public JobTicket(Guid jobUID, Guid trackingID, Guid jobInfoUID, JobInfoData jobInfo)
	{
		_jobUid = jobUID;
		_trackingID = trackingID;
		_jobInfoUid = jobInfoUID;
		_queueBlobObj = new QueueBlobObject(jobInfo);
	}

	public JobTicket(Guid jobUID, Guid trackingID, Guid jobInfoUID, byte[] jobInfoBytes)
	{
		_jobUid = jobUID;
		_trackingID = trackingID;
		_jobInfoUid = jobInfoUID;
		_queueBlobObj = new QueueBlobObject(jobInfoBytes);
	}
}
