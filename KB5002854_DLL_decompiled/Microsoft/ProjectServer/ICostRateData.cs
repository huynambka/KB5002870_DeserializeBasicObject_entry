using System;

namespace Microsoft.ProjectServer;

public interface ICostRateData
{
	Guid ResUid { get; }

	int TableIdx { get; }

	DateTime EffectiveDate { get; }

	double StandardRate { get; set; }

	double OvertimeRate { get; set; }

	double CostPerUse { get; set; }

	void Delete();
}
