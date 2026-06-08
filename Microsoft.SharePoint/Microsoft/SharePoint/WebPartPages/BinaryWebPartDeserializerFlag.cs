using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003008 RID: 12296
	[Flags]
	internal enum BinaryWebPartDeserializerFlag
	{
		// Token: 0x04018F17 RID: 102167
		None = 0,
		// Token: 0x04018F18 RID: 102168
		DataNeedsValidation = 1,
		// Token: 0x04018F19 RID: 102169
		TreatPropertyNamesAsCaseSensitive = 2,
		// Token: 0x04018F1A RID: 102170
		IVersioningSupportForPropertySetValueErrors = 4,
		// Token: 0x04018F1B RID: 102171
		IgnoreAttachedProperties = 8,
		// Token: 0x04018F1C RID: 102172
		ValidateDataIsNotVersion1 = 16
	}
}
