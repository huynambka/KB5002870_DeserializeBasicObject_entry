using Cobalt.ProgressReporting;

namespace Cobalt;

public static class RepairDoctor
{
	public static DataElementsDump TryRepair(DataElementsDump dataElementsDump, bool useZeroForMissingData, Progress progress)
	{
		DataElementsDump dataElementsDump2 = GenericFdaDoctor.TryRepair(dataElementsDump.StoreAsDataElements, useZeroForMissingData, progress);
		if (dataElementsDump2 == null)
		{
			dataElementsDump2 = CellDoctor.Repair(dataElementsDump.StoreAsDataElements, progress);
		}
		if (dataElementsDump2 != null)
		{
			DumpAnalysis dumpAnalysis = DumpAnalysis.Create(dataElementsDump2, progress);
			if (!dumpAnalysis.IsHealthy)
			{
				progress.ErrorOutput.WriteLine("Repair failed to generate a healthy file");
				return null;
			}
		}
		progress.NormalOutput.WriteLine("Success! Repaired file passed health checks");
		return dataElementsDump2;
	}
}
