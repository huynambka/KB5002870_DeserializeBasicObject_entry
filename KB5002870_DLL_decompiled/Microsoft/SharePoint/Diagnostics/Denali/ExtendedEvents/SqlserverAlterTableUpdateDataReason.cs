namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverAlterTableUpdateDataReason
{
	CheckConstraint = 3,
	ClrColumn = 16,
	DatabaseUpgrade = 5,
	EngineEdition = 12,
	ForeignKeyConstraint = 2,
	IdentityColumn = 14,
	InternalException = 13,
	LOB = 6,
	NoDefaultConstraint = 1,
	None = 0,
	NotRuntimeConstant = 7,
	NullMismatch = 9,
	PersistedComputed = 10,
	RowSize = 11,
	TimestampColumn = 15,
	TraceFlag = 4,
	TypeConversion = 8
}
