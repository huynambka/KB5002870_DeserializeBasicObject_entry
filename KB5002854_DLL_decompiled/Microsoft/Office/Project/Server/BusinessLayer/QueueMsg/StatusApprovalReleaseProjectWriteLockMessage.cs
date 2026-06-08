using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class StatusApprovalReleaseProjectWriteLockMessage
{
	private Guid projectID;

	private Guid sessionID;

	private Guid userID;

	private bool ignoreCheckOutSession;

	internal Guid SessionID => sessionID;

	internal Guid ProjectID => projectID;

	internal Guid UserID => userID;

	internal bool IgnoreCheckOutSession => ignoreCheckOutSession;

	internal StatusApprovalReleaseProjectWriteLockMessage(Guid projectID, Guid sessionID, Guid userID, bool ignoreCheckOutSession)
	{
		this.projectID = projectID;
		this.sessionID = sessionID;
		this.userID = userID;
		this.ignoreCheckOutSession = ignoreCheckOutSession;
	}

	public override string ToString()
	{
		return "[Project = " + projectID.ToString(string.Empty, CultureInfo.InvariantCulture) + ", Session = " + sessionID.ToString(string.Empty, CultureInfo.InvariantCulture) + ", User = " + userID.ToString(string.Empty, CultureInfo.InvariantCulture) + ", IgnoreCheckOutSession = " + ignoreCheckOutSession + "]";
	}
}
