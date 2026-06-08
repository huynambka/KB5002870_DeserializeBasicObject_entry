using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class CreateWssSiteMessage
{
	private Guid _projectUID;

	private string _wssURL;

	private Guid _projectSiteModeFeatureUID;

	private bool _isFullPublish;

	private int _lastRevCounter;

	public Guid ProjectUID => _projectUID;

	public string WssURL => _wssURL;

	public Guid ProjectSiteModeFeatureUID => _projectSiteModeFeatureUID;

	public bool IsFullPublish => _isFullPublish;

	public int LastRevCounter => _lastRevCounter;

	public CreateWssSiteMessage(Guid projectUID, string wssURL, Guid projectSiteModeFeatureUID, bool isFullPublish, int lastRevCounter)
	{
		_projectUID = projectUID;
		_wssURL = wssURL;
		_projectSiteModeFeatureUID = projectSiteModeFeatureUID;
		_isFullPublish = isFullPublish;
		_lastRevCounter = lastRevCounter;
	}
}
