using System.Collections.Generic;

namespace Cobalt;

public class DoctorSettings
{
	public RepairStrategy Strategy { get; private set; }

	public bool ForceRepair { get; private set; }

	public bool UseVersionHistoryData { get; private set; }

	public bool UseZeroForMissingData { get; private set; }

	public ISet<BsnVersionToken> ConstrainToVersions { get; private set; }

	public DoctorSettings(RepairStrategy strategy = RepairStrategy.Default, bool forceRepair = false, bool useVersionHistoryData = false, bool useZeroForMissingData = false, ISet<BsnVersionToken> constrainToVersions = null)
	{
		Strategy = strategy;
		ForceRepair = forceRepair;
		UseVersionHistoryData = useVersionHistoryData;
		UseZeroForMissingData = useZeroForMissingData;
		ConstrainToVersions = constrainToVersions;
	}
}
