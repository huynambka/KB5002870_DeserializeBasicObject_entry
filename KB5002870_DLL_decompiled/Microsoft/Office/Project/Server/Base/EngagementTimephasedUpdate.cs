using System;

namespace Microsoft.Office.Project.Server.Base;

[Serializable]
public class EngagementTimephasedUpdate : TimephasedUpdate<double>
{
	public EngagementTimephasedUpdateType UpdateType { get; set; }
}
