using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class StatusApprovalAutoPublishProjectMessage
{
	private Guid projectID;

	internal Guid ProjectID => projectID;

	internal StatusApprovalAutoPublishProjectMessage(Guid projectID)
	{
		this.projectID = projectID;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[Project = {0} ]", new object[1] { projectID });
	}
}
