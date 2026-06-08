using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027E9 RID: 10217
	internal enum SqlserverQpPhysicalOperator
	{
		// Token: 0x0400FEF7 RID: 65271
		Assert = 6,
		// Token: 0x0400FEF8 RID: 65272
		BatchHashTableBuild = 66,
		// Token: 0x0400FEF9 RID: 65273
		Bitmap = 57,
		// Token: 0x0400FEFA RID: 65274
		ClusteredDelete = 53,
		// Token: 0x0400FEFB RID: 65275
		ClusteredIndexScan = 23,
		// Token: 0x0400FEFC RID: 65276
		ClusteredIndexSeek = 25,
		// Token: 0x0400FEFD RID: 65277
		ClusteredInsert = 52,
		// Token: 0x0400FEFE RID: 65278
		ClusteredMerge = 54,
		// Token: 0x0400FEFF RID: 65279
		ClusteredUpdate = 51,
		// Token: 0x0400FF00 RID: 65280
		Collapse = 1,
		// Token: 0x0400FF01 RID: 65281
		Concat,
		// Token: 0x0400FF02 RID: 65282
		ConstScan,
		// Token: 0x0400FF03 RID: 65283
		CrsFetch = 73,
		// Token: 0x0400FF04 RID: 65284
		CrsPopulate = 72,
		// Token: 0x0400FF05 RID: 65285
		CrsRefresh = 74,
		// Token: 0x0400FF06 RID: 65286
		DeletedScan = 26,
		// Token: 0x0400FF07 RID: 65287
		Dynamic = 69,
		// Token: 0x0400FF08 RID: 65288
		Exchange = 4,
		// Token: 0x0400FF09 RID: 65289
		Fetch = 0,
		// Token: 0x0400FF0A RID: 65290
		Filter = 5,
		// Token: 0x0400FF0B RID: 65291
		ForwardOnlyNoRefresh = 71,
		// Token: 0x0400FF0C RID: 65292
		HashMatch = 7,
		// Token: 0x0400FF0D RID: 65293
		HashMatchRoot = 9,
		// Token: 0x0400FF0E RID: 65294
		HashMatchTeam = 8,
		// Token: 0x0400FF0F RID: 65295
		IndexDelete = 50,
		// Token: 0x0400FF10 RID: 65296
		IndexInsert = 49,
		// Token: 0x0400FF11 RID: 65297
		IndexSpool = 43,
		// Token: 0x0400FF12 RID: 65298
		IndexUpdate = 48,
		// Token: 0x0400FF13 RID: 65299
		InsertedScan = 27,
		// Token: 0x0400FF14 RID: 65300
		Invalid = 75,
		// Token: 0x0400FF15 RID: 65301
		Keyset = 68,
		// Token: 0x0400FF16 RID: 65302
		Locate = 28,
		// Token: 0x0400FF17 RID: 65303
		LogRowScan = 10,
		// Token: 0x0400FF18 RID: 65304
		MergeInterval = 15,
		// Token: 0x0400FF19 RID: 65305
		MergeJoin = 11,
		// Token: 0x0400FF1A RID: 65306
		NLJoin,
		// Token: 0x0400FF1B RID: 65307
		OnlineIndexInsert = 65,
		// Token: 0x0400FF1C RID: 65308
		ParameterTableScan = 29,
		// Token: 0x0400FF1D RID: 65309
		Print = 13,
		// Token: 0x0400FF1E RID: 65310
		PrjEl = 58,
		// Token: 0x0400FF1F RID: 65311
		PrjElVector,
		// Token: 0x0400FF20 RID: 65312
		PrjList,
		// Token: 0x0400FF21 RID: 65313
		Project = 14,
		// Token: 0x0400FF22 RID: 65314
		RangeScan = 30,
		// Token: 0x0400FF23 RID: 65315
		RangeSeek,
		// Token: 0x0400FF24 RID: 65316
		RidLookup = 24,
		// Token: 0x0400FF25 RID: 65317
		RmtDelete = 39,
		// Token: 0x0400FF26 RID: 65318
		RmtFetch = 32,
		// Token: 0x0400FF27 RID: 65319
		RmtInsert = 37,
		// Token: 0x0400FF28 RID: 65320
		RmtQuery = 36,
		// Token: 0x0400FF29 RID: 65321
		RmtRangeScan = 33,
		// Token: 0x0400FF2A RID: 65322
		RmtRangeSeek,
		// Token: 0x0400FF2B RID: 65323
		RmtScan,
		// Token: 0x0400FF2C RID: 65324
		RmtUpdate = 38,
		// Token: 0x0400FF2D RID: 65325
		RowCountSpool = 16,
		// Token: 0x0400FF2E RID: 65326
		Scalar = 61,
		// Token: 0x0400FF2F RID: 65327
		Segment = 17,
		// Token: 0x0400FF30 RID: 65328
		SeqProject = 19,
		// Token: 0x0400FF31 RID: 65329
		Sequence = 18,
		// Token: 0x0400FF32 RID: 65330
		SimpleUpdate = 40,
		// Token: 0x0400FF33 RID: 65331
		Snapshot = 70,
		// Token: 0x0400FF34 RID: 65332
		Sort = 41,
		// Token: 0x0400FF35 RID: 65333
		Split = 20,
		// Token: 0x0400FF36 RID: 65334
		Spool = 42,
		// Token: 0x0400FF37 RID: 65335
		StreamAggregate = 21,
		// Token: 0x0400FF38 RID: 65336
		Switch = 63,
		// Token: 0x0400FF39 RID: 65337
		TableDelete = 46,
		// Token: 0x0400FF3A RID: 65338
		TableInsert = 45,
		// Token: 0x0400FF3B RID: 65339
		TableMerge = 47,
		// Token: 0x0400FF3C RID: 65340
		TableScan = 22,
		// Token: 0x0400FF3D RID: 65341
		TableUpdate = 44,
		// Token: 0x0400FF3E RID: 65342
		Top = 56,
		// Token: 0x0400FF3F RID: 65343
		TVF = 64,
		// Token: 0x0400FF40 RID: 65344
		Udx = 62,
		// Token: 0x0400FF41 RID: 65345
		Window = 67,
		// Token: 0x0400FF42 RID: 65346
		WorkfileScan = 55
	}
}
