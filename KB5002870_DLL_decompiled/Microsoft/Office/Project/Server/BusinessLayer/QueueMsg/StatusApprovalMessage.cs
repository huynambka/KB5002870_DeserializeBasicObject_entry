using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class StatusApprovalMessage
{
	private readonly GuidArray accepted;

	private readonly GuidArray rejected;

	private Guid projectID;

	private Guid jobID;

	internal GuidArray Accepted => accepted;

	internal Guid ProjectID => projectID;

	internal GuidArray Rejected => rejected;

	internal Guid JobID
	{
		get
		{
			return jobID;
		}
		set
		{
			jobID = value;
		}
	}

	internal StatusApprovalMessage(Guid projectID, int acceptCount, int rejectCount)
	{
		this.projectID = projectID;
		accepted = new GuidArray(acceptCount);
		rejected = new GuidArray(rejectCount);
	}

	public override string ToString()
	{
		return "[Project = " + projectID.ToString(string.Empty, CultureInfo.InvariantCulture) + ", Job = " + jobID.ToString(string.Empty, CultureInfo.InvariantCulture) + ", Accepted = " + accepted.Length + ", Rejected = " + rejected.Length + "]";
	}
}
