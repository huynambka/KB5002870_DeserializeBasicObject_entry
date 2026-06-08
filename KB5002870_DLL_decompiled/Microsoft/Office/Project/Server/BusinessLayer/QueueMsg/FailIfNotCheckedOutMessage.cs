using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class FailIfNotCheckedOutMessage
{
	private Guid _projectUID;

	private Guid _resourceUID;

	private Guid _sessionUID;

	private bool _ignoreUser;

	private bool _ignoreSession;

	internal Guid ProjectUID => _projectUID;

	internal Guid ResourceUID => _resourceUID;

	internal Guid SessionUID => _sessionUID;

	internal bool IgnoreUser => _ignoreUser;

	internal bool IgnoreSession => _ignoreSession;

	internal FailIfNotCheckedOutMessage(Guid projectUID, Guid resourceUID, Guid sessionUID, bool ignoreUser, bool ignoreSession)
	{
		_projectUID = projectUID;
		_resourceUID = resourceUID;
		_sessionUID = sessionUID;
		_ignoreUser = ignoreUser;
		_ignoreSession = ignoreSession;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + ", resourceUid = " + _resourceUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
