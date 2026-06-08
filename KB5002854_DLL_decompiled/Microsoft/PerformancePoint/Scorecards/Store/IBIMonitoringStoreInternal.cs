namespace Microsoft.PerformancePoint.Scorecards.Store;

public interface IBIMonitoringStoreInternal : IBIMonitoringStore
{
	void CheckTrustedLocationsInOperationContext();
}
