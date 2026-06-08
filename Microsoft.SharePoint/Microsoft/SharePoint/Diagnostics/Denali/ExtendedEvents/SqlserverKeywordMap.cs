using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027BE RID: 10174
	internal enum SqlserverKeywordMap
	{
		// Token: 0x0400FAF2 RID: 64242
		Broker = 1,
		// Token: 0x0400FAF3 RID: 64243
		Server,
		// Token: 0x0400FAF4 RID: 64244
		Database = 4,
		// Token: 0x0400FAF5 RID: 64245
		Cursor = 8,
		// Token: 0x0400FAF6 RID: 64246
		Transactions = 16,
		// Token: 0x0400FAF7 RID: 64247
		Io = 32,
		// Token: 0x0400FAF8 RID: 64248
		Execution = 64,
		// Token: 0x0400FAF9 RID: 64249
		Exception = 128,
		// Token: 0x0400FAFA RID: 64250
		Clr = 256,
		// Token: 0x0400FAFB RID: 64251
		Errors = 512,
		// Token: 0x0400FAFC RID: 64252
		Security = 1024,
		// Token: 0x0400FAFD RID: 64253
		Index = 2048,
		// Token: 0x0400FAFE RID: 64254
		Oledb = 4096,
		// Token: 0x0400FAFF RID: 64255
		Session = 8192,
		// Token: 0x0400FB00 RID: 64256
		Optimization = 16384,
		// Token: 0x0400FB01 RID: 64257
		Fulltext = 32768,
		// Token: 0x0400FB02 RID: 64258
		Hadr = 65536,
		// Token: 0x0400FB03 RID: 64259
		Warnings = 131072
	}
}
