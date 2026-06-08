using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "bc115e20-54ef-46e2-aabc-c67615dc9c93", ValueObject = true)]
public class CostRateCreationInformation
{
	[ClientCallableProperty]
	public DateTime EffectiveDate { get; set; }

	[ClientCallableProperty]
	public double StandardRate { get; set; }

	[ClientCallableProperty]
	public double OvertimeRate { get; set; }

	[ClientCallableProperty]
	public double CostPerUse { get; set; }
}
