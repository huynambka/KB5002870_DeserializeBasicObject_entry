using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class UpdateSRAMessage
{
	private Guid _projectUID = Guid.Empty;

	public Guid ProjectUID => _projectUID;

	public UpdateSRAMessage(Guid projectUid)
	{
		_projectUID = projectUid;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
