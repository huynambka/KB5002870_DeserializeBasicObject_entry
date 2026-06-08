using System;

namespace Microsoft.PerformancePoint.Scorecards;

public interface ICustomizableFCO
{
	string CustomData { get; set; }

	string SubTypeId { get; set; }

	BpmPropertyText Name { get; set; }

	BpmPropertyLongText Description { get; set; }

	Guid Guid { get; set; }

	RepositoryLocation Location { get; }
}
