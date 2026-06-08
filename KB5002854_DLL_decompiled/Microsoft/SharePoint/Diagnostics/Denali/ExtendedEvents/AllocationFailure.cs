using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AllocationFailure : SqlDenaliExtendedEvent
{
	public string WorkerAddress { get; set; }

	public SqlosAllocationFailureType FailureType { get; set; }

	public ulong ResourceSize { get; set; }

	public uint PoolId { get; set; }

	public SqlosOomFactor Factor { get; set; }

	public override string EventName => "sqlos.allocation_failure";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			WorkerAddress = value;
			break;
		case 1:
			FailureType = (SqlosAllocationFailureType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ResourceSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PoolId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Factor = (SqlosOomFactor)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
