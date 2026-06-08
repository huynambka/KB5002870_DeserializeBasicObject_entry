using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectPublishParamsMessage
{
	public Guid ProjectUID { get; private set; }

	public bool FullPublish { get; private set; }

	public string WssURL { get; private set; }

	public Guid ProjectModeFeatureUID { get; private set; }

	public ProjectPublishParamsMessage(Guid projectUID, bool fullPublish, string wssUrl, Guid projectModeFeatureUID)
	{
		ProjectUID = projectUID;
		FullPublish = fullPublish;
		WssURL = wssUrl;
		ProjectModeFeatureUID = projectModeFeatureUID;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + ProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
