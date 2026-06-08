using System;

namespace Microsoft.Office.Web.Common.Telemetry;

public interface IAvailabilityAnalyser
{
	bool Enabled { get; }

	string Id { get; }

	void AnalyzeAndRecordAvailability(DateTime timestamp);
}
