using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectDeleteParamsMessage
{
	private Guid _projectUID;

	private Guid _projectVersionUID;

	public Guid ProjectUID => _projectUID;

	public Guid ProjectVersionUID => _projectVersionUID;

	public ProjectDeleteParamsMessage(Guid projectUID)
		: this(projectUID, projectUID)
	{
	}

	public ProjectDeleteParamsMessage(Guid projectUID, Guid projectVersionUID)
	{
		_projectUID = projectUID;
		_projectVersionUID = projectVersionUID;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
