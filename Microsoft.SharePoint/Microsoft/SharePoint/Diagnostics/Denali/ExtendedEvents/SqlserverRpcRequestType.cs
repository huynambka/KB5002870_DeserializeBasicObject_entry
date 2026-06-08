using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027F5 RID: 10229
	internal enum SqlserverRpcRequestType
	{
		// Token: 0x0400FFC8 RID: 65480
		Delete = 12,
		// Token: 0x0400FFC9 RID: 65481
		FetchNextRow = 1,
		// Token: 0x0400FFCA RID: 65482
		FetchNextRowWithSetRange,
		// Token: 0x0400FFCB RID: 65483
		FetchRowByKeyValue,
		// Token: 0x0400FFCC RID: 65484
		InsertRow,
		// Token: 0x0400FFCD RID: 65485
		InsertRowMarker = 6,
		// Token: 0x0400FFCE RID: 65486
		InsertRowSpecial = 5,
		// Token: 0x0400FFCF RID: 65487
		InsertRowSpecialMarker = 7,
		// Token: 0x0400FFD0 RID: 65488
		LobAction = 16,
		// Token: 0x0400FFD1 RID: 65489
		LobActionByKey = 18,
		// Token: 0x0400FFD2 RID: 65490
		LobActionByMarker = 17,
		// Token: 0x0400FFD3 RID: 65491
		LobFetchSpecial = 19,
		// Token: 0x0400FFD4 RID: 65492
		LobFetchSpecialByKey,
		// Token: 0x0400FFD5 RID: 65493
		LocateAndDeleteRow = 13,
		// Token: 0x0400FFD6 RID: 65494
		LocateAndUpdateRow,
		// Token: 0x0400FFD7 RID: 65495
		LocateOrInsertRow,
		// Token: 0x0400FFD8 RID: 65496
		Max = 21,
		// Token: 0x0400FFD9 RID: 65497
		Nil = 0,
		// Token: 0x0400FFDA RID: 65498
		PrepareToDelete = 10,
		// Token: 0x0400FFDB RID: 65499
		PrepareToDeleteOpt,
		// Token: 0x0400FFDC RID: 65500
		SetData = 8,
		// Token: 0x0400FFDD RID: 65501
		SetDataSpecial
	}
}
