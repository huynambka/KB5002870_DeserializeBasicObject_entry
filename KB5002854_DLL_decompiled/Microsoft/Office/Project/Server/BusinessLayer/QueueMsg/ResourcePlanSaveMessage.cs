using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourcePlanSaveMessage
{
	private Guid _projectUid;

	private ResourcePlanDataSet _resourcePlanDataSet;

	private bool _timephasedFTE;

	private bool _autoCheckIn;

	public Guid projectUid => _projectUid;

	public ResourcePlanDataSet resourcePlanDataSet => _resourcePlanDataSet;

	public bool timephasedFTE => _timephasedFTE;

	public bool autoCheckin => _autoCheckIn;

	public ResourcePlanSaveMessage(Guid projectUid, ResourcePlanDataSet resourcePlanDataSet, bool timephasedFTE, bool autoCheckIn)
	{
		_projectUid = projectUid;
		_resourcePlanDataSet = resourcePlanDataSet;
		_timephasedFTE = timephasedFTE;
		_autoCheckIn = autoCheckIn;
	}
}
