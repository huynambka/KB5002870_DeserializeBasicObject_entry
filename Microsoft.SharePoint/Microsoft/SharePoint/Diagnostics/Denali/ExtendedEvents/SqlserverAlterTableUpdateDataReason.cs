using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002731 RID: 10033
	internal enum SqlserverAlterTableUpdateDataReason
	{
		// Token: 0x0400F64D RID: 63053
		CheckConstraint = 3,
		// Token: 0x0400F64E RID: 63054
		ClrColumn = 16,
		// Token: 0x0400F64F RID: 63055
		DatabaseUpgrade = 5,
		// Token: 0x0400F650 RID: 63056
		EngineEdition = 12,
		// Token: 0x0400F651 RID: 63057
		ForeignKeyConstraint = 2,
		// Token: 0x0400F652 RID: 63058
		IdentityColumn = 14,
		// Token: 0x0400F653 RID: 63059
		InternalException = 13,
		// Token: 0x0400F654 RID: 63060
		LOB = 6,
		// Token: 0x0400F655 RID: 63061
		NoDefaultConstraint = 1,
		// Token: 0x0400F656 RID: 63062
		None = 0,
		// Token: 0x0400F657 RID: 63063
		NotRuntimeConstant = 7,
		// Token: 0x0400F658 RID: 63064
		NullMismatch = 9,
		// Token: 0x0400F659 RID: 63065
		PersistedComputed,
		// Token: 0x0400F65A RID: 63066
		RowSize,
		// Token: 0x0400F65B RID: 63067
		TimestampColumn = 15,
		// Token: 0x0400F65C RID: 63068
		TraceFlag = 4,
		// Token: 0x0400F65D RID: 63069
		TypeConversion = 8
	}
}
