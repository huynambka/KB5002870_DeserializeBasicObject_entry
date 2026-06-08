using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class GetPublishRevCounterResourcePlanMessage
{
	private Guid _projectUID;

	public Guid ProjectUID => _projectUID;

	public GetPublishRevCounterResourcePlanMessage(Guid projectUID)
	{
		_projectUID = projectUID;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
