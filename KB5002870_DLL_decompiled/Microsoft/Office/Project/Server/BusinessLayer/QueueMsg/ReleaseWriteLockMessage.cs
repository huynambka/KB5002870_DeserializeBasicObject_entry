using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReleaseWriteLockMessage
{
	private Guid _projectUID;

	private Guid _resUID;

	private Guid _sessionUID;

	public Guid ProjectUID => _projectUID;

	public Guid ResUID => _resUID;

	public Guid SessionUID => _sessionUID;

	public ReleaseWriteLockMessage(Guid projectUID, Guid resUID, Guid sessionUID)
	{
		_projectUID = projectUID;
		_resUID = resUID;
		_sessionUID = sessionUID;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + ", resourceUid = " + _resUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
