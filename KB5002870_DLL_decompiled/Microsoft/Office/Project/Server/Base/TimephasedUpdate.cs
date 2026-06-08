using System;

namespace Microsoft.Office.Project.Server.Base;

[Serializable]
public class TimephasedUpdate<TValueType> : TrackedUpdate
{
	public DateTime Start { get; set; }

	public DateTime End { get; set; }

	public TValueType Value { get; set; }
}
