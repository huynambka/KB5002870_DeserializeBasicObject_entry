using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class UpdateProjectSitePathMessage
{
	private Guid _projectUID;

	private Guid _newWebAppUid;

	private string _newWebName;

	private bool _updateContentTypes;

	private bool _synchronizeSitePermissions;

	private Guid _jobUid;

	public Guid ProjectUID => _projectUID;

	public Guid NewWebAppUid => _newWebAppUid;

	public string NewWebName => _newWebName;

	public bool UpdateContentTypes => _updateContentTypes;

	public bool SynchronizeSitePermissions => _synchronizeSitePermissions;

	public Guid JobUid => _jobUid;

	public UpdateProjectSitePathMessage(Guid projectUID, Guid newWebAppUid, string newWebName, bool updateContentTypes, bool synchronizeSitePermissions, Guid jobUid)
	{
		_projectUID = projectUID;
		_newWebAppUid = newWebAppUid;
		_newWebName = newWebName;
		_updateContentTypes = updateContentTypes;
		_synchronizeSitePermissions = synchronizeSitePermissions;
		_jobUid = jobUid;
	}
}
