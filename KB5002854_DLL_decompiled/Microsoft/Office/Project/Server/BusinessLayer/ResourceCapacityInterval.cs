using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceCapacityInterval : IResourceCapacityInterval
{
	public double Capacity { get; set; }

	public DateTime IntervalEnd { get; set; }

	public DateTime IntervalStart { get; set; }
}
