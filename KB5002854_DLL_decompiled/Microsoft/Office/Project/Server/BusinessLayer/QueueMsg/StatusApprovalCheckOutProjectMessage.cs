using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class StatusApprovalCheckOutProjectMessage
{
	private Guid projectID;

	private Guid sessionID;

	private Guid userID;

	internal Guid SessionID => sessionID;

	internal Guid ProjectID => projectID;

	internal Guid UserID => userID;

	internal StatusApprovalCheckOutProjectMessage(Guid projectID, Guid sessionID, Guid userID)
	{
		this.projectID = projectID;
		this.sessionID = sessionID;
		this.userID = userID;
	}

	public override string ToString()
	{
		return "[Project = " + projectID.ToString(string.Empty, CultureInfo.InvariantCulture) + ", Session = " + sessionID.ToString(string.Empty, CultureInfo.InvariantCulture) + "]";
	}
}
