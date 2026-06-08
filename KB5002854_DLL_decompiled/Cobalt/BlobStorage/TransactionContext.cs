namespace Cobalt.BlobStorage;

[AutoRandomEnum]
public enum TransactionContext
{
	Normal,
	MultiSession,
	FinalMultiSession
}
