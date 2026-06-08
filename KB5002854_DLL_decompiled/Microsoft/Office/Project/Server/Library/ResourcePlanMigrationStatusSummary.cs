using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public class ResourcePlanMigrationStatusSummary
{
	public bool IsStatusAvailable { get; set; }

	public int TotalResPlanCount { get; set; }

	public int MigratedResPlanCount { get; set; }

	public bool IsMigrationComplete { get; set; }

	public ResourcePlanMigrationStatusSummary()
	{
	}

	public ResourcePlanMigrationStatusSummary(bool isStatusAvailable, int totalResPlanCount, int migratedResPlanCount)
	{
		IsStatusAvailable = isStatusAvailable;
		TotalResPlanCount = totalResPlanCount;
		MigratedResPlanCount = migratedResPlanCount;
		IsMigrationComplete = isStatusAvailable && migratedResPlanCount == totalResPlanCount;
	}
}
