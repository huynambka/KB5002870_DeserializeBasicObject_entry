using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IResourceCapacityInterval
{
	DateTime IntervalStart { get; set; }

	DateTime IntervalEnd { get; set; }

	double Capacity { get; set; }
}
