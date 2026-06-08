using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities;

internal interface ISPActivity
{
	string ActivityId { get; }

	IEnumerable<SPActivityType> ActivityTypes { get; }

	DateTime RecordedTime { get; }

	DateTime? ObservedTime { get; }

	bool IsCoalesced { get; }

	DateTime? LastRecordedTime { get; }

	int? UIVersion { get; }

	string UIVersionLabel { get; }

	ISPActivityUser ActorUser { get; }

	bool IsInDoc { get; }

	string InDocContentId { get; }

	string InDocNavigationId { get; }

	OutputProperties GetOutputProperties(SPActivityType type);
}
