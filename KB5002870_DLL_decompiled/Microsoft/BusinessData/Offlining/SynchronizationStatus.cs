namespace Microsoft.BusinessData.Offlining;

public enum SynchronizationStatus
{
	Unchanged,
	PendingUpdate,
	PendingCreate,
	PendingDelete,
	InError,
	InConflict,
	RefreshNeeded
}
