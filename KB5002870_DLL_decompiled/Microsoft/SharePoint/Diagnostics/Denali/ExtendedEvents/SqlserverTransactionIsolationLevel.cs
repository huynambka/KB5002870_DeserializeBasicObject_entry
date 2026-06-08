namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverTransactionIsolationLevel
{
	ReadUncommitted = 0x100,
	ReadCommitted = 0x1000,
	RepeatableRead = 0x10000,
	Serializable = 0x100000
}
