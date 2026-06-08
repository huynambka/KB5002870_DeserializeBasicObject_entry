using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class AdSyncUser
{
	private Guid _resourceGuid;

	private string _displayName;

	private string _email;

	public Guid ResourceGuid => _resourceGuid;

	public string DisplayName => _displayName;

	public string EMail => _email;

	public AdSyncUser(Guid resourceGuid, string displayName, string email)
	{
		_resourceGuid = resourceGuid;
		_displayName = displayName;
		_email = email;
	}
}
