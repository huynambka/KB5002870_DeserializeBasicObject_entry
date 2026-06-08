namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal interface IJournalShipperWorkerManager
{
	void RemoveStaleShippers();

	bool TryGetShipper(int streamerId, out IJournalShipperWorker shipperWorker);

	void RemoveJournalShipperWorker(IJournalShipperWorker journalShipperWorker);

	int AddJournalShipperWorker(string cellName);

	void StopAndClose();
}
