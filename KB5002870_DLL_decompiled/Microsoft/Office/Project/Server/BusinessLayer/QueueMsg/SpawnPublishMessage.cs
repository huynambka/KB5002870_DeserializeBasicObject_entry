using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class SpawnPublishMessage
{
	private Guid _projectUID;

	private bool _fullPublish;

	private string _wssURL;

	private Guid _jobUID;

	public Guid ProjectUID => _projectUID;

	public bool FullPublish => _fullPublish;

	public string WssURL => _wssURL;

	public Guid JobUID => _jobUID;

	public SpawnPublishMessage(Guid projectUID)
		: this(projectUID, fullPublish: false, null, PSUtility.NewSequentialUid())
	{
	}

	public SpawnPublishMessage(Guid projectUID, bool fullPublish, string WssURL, Guid jobUID)
	{
		_projectUID = projectUID;
		_fullPublish = fullPublish;
		_wssURL = WssURL;
		_jobUID = jobUID;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
