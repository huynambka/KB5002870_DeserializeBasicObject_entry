using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class RestoreProjectParamsMessage
{
	private Guid _versionUID;

	private Guid _projectUID;

	public Guid VersionUID => _versionUID;

	public Guid ProjectUID => _projectUID;

	public RestoreProjectParamsMessage(Guid projectUID, Guid versionUID)
	{
		_projectUID = projectUID;
		_versionUID = versionUID;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
