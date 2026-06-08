using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027E8 RID: 10216
	internal enum SqlserverQpLogicalOperator
	{
		// Token: 0x0400FEA1 RID: 65185
		Aggregation = 24,
		// Token: 0x0400FEA2 RID: 65186
		Assert = 15,
		// Token: 0x0400FEA3 RID: 65187
		AsyncConcat = 3,
		// Token: 0x0400FEA4 RID: 65188
		AsyncPop = 82,
		// Token: 0x0400FEA5 RID: 65189
		BatchHashTableBuild = 75,
		// Token: 0x0400FEA6 RID: 65190
		Bitmap = 65,
		// Token: 0x0400FEA7 RID: 65191
		ClusteredIndexScan = 26,
		// Token: 0x0400FEA8 RID: 65192
		ClusteredIndexSeek = 28,
		// Token: 0x0400FEA9 RID: 65193
		Collapse = 1,
		// Token: 0x0400FEAA RID: 65194
		Concat,
		// Token: 0x0400FEAB RID: 65195
		ConstScan = 4,
		// Token: 0x0400FEAC RID: 65196
		CrossJoin = 64,
		// Token: 0x0400FEAD RID: 65197
		Delete = 49,
		// Token: 0x0400FEAE RID: 65198
		DeletedScan = 29,
		// Token: 0x0400FEAF RID: 65199
		Distinct = 52,
		// Token: 0x0400FEB0 RID: 65200
		DistinctSort = 42,
		// Token: 0x0400FEB1 RID: 65201
		EagerSpool = 45,
		// Token: 0x0400FEB2 RID: 65202
		ExchangePartitionBranch = 12,
		// Token: 0x0400FEB3 RID: 65203
		ExchangePartitionRoot = 6,
		// Token: 0x0400FEB4 RID: 65204
		ExchangePartitionSegment = 9,
		// Token: 0x0400FEB5 RID: 65205
		ExchangeStartBranch = 11,
		// Token: 0x0400FEB6 RID: 65206
		ExchangeStartRoot = 5,
		// Token: 0x0400FEB7 RID: 65207
		ExchangeStartSegment = 8,
		// Token: 0x0400FEB8 RID: 65208
		ExchangeStopBranch = 13,
		// Token: 0x0400FEB9 RID: 65209
		ExchangeStopRoot = 7,
		// Token: 0x0400FEBA RID: 65210
		ExchangeStopSegment = 10,
		// Token: 0x0400FEBB RID: 65211
		Fetch = 0,
		// Token: 0x0400FEBC RID: 65212
		FetchQuery = 80,
		// Token: 0x0400FEBD RID: 65213
		Filter = 14,
		// Token: 0x0400FEBE RID: 65214
		FlowDistinct = 53,
		// Token: 0x0400FEBF RID: 65215
		FullOuterJoin = 58,
		// Token: 0x0400FEC0 RID: 65216
		InnerJoin = 55,
		// Token: 0x0400FEC1 RID: 65217
		Insert = 48,
		// Token: 0x0400FEC2 RID: 65218
		InsertedScan = 30,
		// Token: 0x0400FEC3 RID: 65219
		Invalid = 84,
		// Token: 0x0400FEC4 RID: 65220
		LazySpool = 46,
		// Token: 0x0400FEC5 RID: 65221
		LeftAntiSemiJoin = 60,
		// Token: 0x0400FEC6 RID: 65222
		LeftOuterJoin = 56,
		// Token: 0x0400FEC7 RID: 65223
		LeftSemiJoin = 59,
		// Token: 0x0400FEC8 RID: 65224
		LockCC = 78,
		// Token: 0x0400FEC9 RID: 65225
		LogRowScan = 16,
		// Token: 0x0400FECA RID: 65226
		Merge = 50,
		// Token: 0x0400FECB RID: 65227
		MergeInterval = 19,
		// Token: 0x0400FECC RID: 65228
		MergeStat = 74,
		// Token: 0x0400FECD RID: 65229
		NonDistinctSort = 43,
		// Token: 0x0400FECE RID: 65230
		OptCC = 79,
		// Token: 0x0400FECF RID: 65231
		ParameterTableScan = 31,
		// Token: 0x0400FED0 RID: 65232
		PartAgg = 54,
		// Token: 0x0400FED1 RID: 65233
		Print = 17,
		// Token: 0x0400FED2 RID: 65234
		PrjEl = 66,
		// Token: 0x0400FED3 RID: 65235
		PrjElVector,
		// Token: 0x0400FED4 RID: 65236
		PrjList,
		// Token: 0x0400FED5 RID: 65237
		Project = 18,
		// Token: 0x0400FED6 RID: 65238
		RangeScan = 32,
		// Token: 0x0400FED7 RID: 65239
		RangeSeek,
		// Token: 0x0400FED8 RID: 65240
		ReadOnly = 77,
		// Token: 0x0400FED9 RID: 65241
		RefreshQuery = 81,
		// Token: 0x0400FEDA RID: 65242
		RidLookup = 27,
		// Token: 0x0400FEDB RID: 65243
		RightAntiSemiJoin = 62,
		// Token: 0x0400FEDC RID: 65244
		RightOuterJoin = 57,
		// Token: 0x0400FEDD RID: 65245
		RightSemiJoin = 61,
		// Token: 0x0400FEDE RID: 65246
		RmtDelete = 38,
		// Token: 0x0400FEDF RID: 65247
		RmtInsert = 36,
		// Token: 0x0400FEE0 RID: 65248
		RmtQuery = 35,
		// Token: 0x0400FEE1 RID: 65249
		RmtRangeScan = 39,
		// Token: 0x0400FEE2 RID: 65250
		RmtRangeSeek,
		// Token: 0x0400FEE3 RID: 65251
		RmtScan = 34,
		// Token: 0x0400FEE4 RID: 65252
		RmtUpdate = 37,
		// Token: 0x0400FEE5 RID: 65253
		Scalar = 69,
		// Token: 0x0400FEE6 RID: 65254
		Segment = 20,
		// Token: 0x0400FEE7 RID: 65255
		SeqProject = 22,
		// Token: 0x0400FEE8 RID: 65256
		Sequence = 21,
		// Token: 0x0400FEE9 RID: 65257
		SimpleUpdate = 41,
		// Token: 0x0400FEEA RID: 65258
		Split = 23,
		// Token: 0x0400FEEB RID: 65259
		StatAgg = 73,
		// Token: 0x0400FEEC RID: 65260
		Switch = 71,
		// Token: 0x0400FEED RID: 65261
		SyncPop = 83,
		// Token: 0x0400FEEE RID: 65262
		TableScan = 25,
		// Token: 0x0400FEEF RID: 65263
		Top = 51,
		// Token: 0x0400FEF0 RID: 65264
		TopNSort = 44,
		// Token: 0x0400FEF1 RID: 65265
		TVF = 72,
		// Token: 0x0400FEF2 RID: 65266
		Udx = 70,
		// Token: 0x0400FEF3 RID: 65267
		Union = 63,
		// Token: 0x0400FEF4 RID: 65268
		Update = 47,
		// Token: 0x0400FEF5 RID: 65269
		Window = 76
	}
}
