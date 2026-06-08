using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000FB RID: 251
	internal class ABSConciseLog : BaseSlapiEvent
	{
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0008A850 File Offset: 0x00088A50
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x0008A858 File Offset: 0x00088A58
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PartitionKey { get; private set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0008A861 File Offset: 0x00088A61
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x0008A869 File Offset: 0x00088A69
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long GetBlobsElapsedTime { get; private set; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0008A872 File Offset: 0x00088A72
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x0008A87A File Offset: 0x00088A7A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long WriteBlobsElapsedTime { get; private set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x0008A883 File Offset: 0x00088A83
		// (set) Token: 0x0600094D RID: 2381 RVA: 0x0008A88B File Offset: 0x00088A8B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long GetBlobsExecutionTime { get; private set; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x0008A894 File Offset: 0x00088A94
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x0008A89C File Offset: 0x00088A9C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long WriteBlobsExecutionTime { get; private set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x0008A8A5 File Offset: 0x00088AA5
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x0008A8AD File Offset: 0x00088AAD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long GetBlobsCPUCycles { get; private set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x0008A8B6 File Offset: 0x00088AB6
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x0008A8BE File Offset: 0x00088ABE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long WriteBlobsCPUCycles { get; private set; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0008A8C7 File Offset: 0x00088AC7
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x0008A8CF File Offset: 0x00088ACF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long EncryptionTime { get; private set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0008A8D8 File Offset: 0x00088AD8
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x0008A8E0 File Offset: 0x00088AE0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long EncryptionCycles { get; private set; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0008A8E9 File Offset: 0x00088AE9
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x0008A8F1 File Offset: 0x00088AF1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DecryptionTime { get; private set; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x0008A8FA File Offset: 0x00088AFA
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x0008A902 File Offset: 0x00088B02
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DecryptionCycles { get; private set; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x0008A90B File Offset: 0x00088B0B
		// (set) Token: 0x0600095D RID: 2397 RVA: 0x0008A913 File Offset: 0x00088B13
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int GetBlobsCount { get; private set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x0008A91C File Offset: 0x00088B1C
		// (set) Token: 0x0600095F RID: 2399 RVA: 0x0008A924 File Offset: 0x00088B24
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int GetBlobsSuccessCount { get; private set; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x0008A92D File Offset: 0x00088B2D
		// (set) Token: 0x06000961 RID: 2401 RVA: 0x0008A935 File Offset: 0x00088B35
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WriteBlobsCount { get; private set; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0008A93E File Offset: 0x00088B3E
		// (set) Token: 0x06000963 RID: 2403 RVA: 0x0008A946 File Offset: 0x00088B46
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WriteBlobsSuccessCount { get; private set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x0008A94F File Offset: 0x00088B4F
		// (set) Token: 0x06000965 RID: 2405 RVA: 0x0008A957 File Offset: 0x00088B57
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long GetBlobsBytesSuccess { get; private set; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x0008A960 File Offset: 0x00088B60
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x0008A968 File Offset: 0x00088B68
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long WriteBlobsBytesSuccess { get; private set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x0008A971 File Offset: 0x00088B71
		// (set) Token: 0x06000969 RID: 2409 RVA: 0x0008A979 File Offset: 0x00088B79
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalCancelledReadCount { get; private set; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x0008A982 File Offset: 0x00088B82
		// (set) Token: 0x0600096B RID: 2411 RVA: 0x0008A98A File Offset: 0x00088B8A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CancelledNearReadCount { get; private set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x0008A993 File Offset: 0x00088B93
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x0008A99B File Offset: 0x00088B9B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DeleteBlobsElapsedTime { get; private set; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x0008A9A4 File Offset: 0x00088BA4
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x0008A9AC File Offset: 0x00088BAC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DeleteBlobsCount { get; private set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x0008A9B5 File Offset: 0x00088BB5
		// (set) Token: 0x06000971 RID: 2417 RVA: 0x0008A9BD File Offset: 0x00088BBD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DeleteBlobsSuccessCount { get; private set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0008A9C6 File Offset: 0x00088BC6
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x0008A9CE File Offset: 0x00088BCE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long GetDeletedBlobsCount { get; private set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0008A9D7 File Offset: 0x00088BD7
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x0008A9DF File Offset: 0x00088BDF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int GetBlobGroupsCount { get; private set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x0008A9E8 File Offset: 0x00088BE8
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0008A9F0 File Offset: 0x00088BF0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int GetBlobGroupsSuccessCount { get; private set; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0008A9F9 File Offset: 0x00088BF9
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x0008AA01 File Offset: 0x00088C01
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WriteBlobGroupsCount { get; private set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0008AA0A File Offset: 0x00088C0A
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0008AA12 File Offset: 0x00088C12
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WriteBlobGroupsSuccessCount { get; private set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x0008AA1B File Offset: 0x00088C1B
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x0008AA23 File Offset: 0x00088C23
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ApplySiteKeyForGetBlobExecutionTime { get; private set; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x0008AA2C File Offset: 0x00088C2C
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x0008AA34 File Offset: 0x00088C34
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ApplySiteKeyForWriteBlobExecutionTime { get; private set; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x0008AA3D File Offset: 0x00088C3D
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x0008AA45 File Offset: 0x00088C45
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long SiteKeyConfigLoadTimeForGetBlob { get; private set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x0008AA4E File Offset: 0x00088C4E
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x0008AA56 File Offset: 0x00088C56
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long SiteKeyConfigLoadTimeForWriteBlob { get; private set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x0008AA5F File Offset: 0x00088C5F
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x0008AA67 File Offset: 0x00088C67
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long WriteFarBlobsExecutionTime { get; private set; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0008AA70 File Offset: 0x00088C70
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x0008AA78 File Offset: 0x00088C78
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long GetBlobsAwaitTime { get; private set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0008AA81 File Offset: 0x00088C81
		// (set) Token: 0x06000989 RID: 2441 RVA: 0x0008AA89 File Offset: 0x00088C89
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long WriteBlobsAwaitTime { get; private set; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0008AA92 File Offset: 0x00088C92
		// (set) Token: 0x0600098B RID: 2443 RVA: 0x0008AA9A File Offset: 0x00088C9A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long GetBlobsFirstByteTime { get; private set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0008AAA3 File Offset: 0x00088CA3
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x0008AAAB File Offset: 0x00088CAB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long WriteBlobsFirstByteTime { get; private set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x0008AAB4 File Offset: 0x00088CB4
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x0008AABC File Offset: 0x00088CBC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ValidateBlobGroupsCount { get; private set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0008AAC5 File Offset: 0x00088CC5
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x0008AACD File Offset: 0x00088CCD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ValidateBlobGroupsSuccessCount { get; private set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0008AAD6 File Offset: 0x00088CD6
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x0008AADE File Offset: 0x00088CDE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ValidateBlobsElapsedTime { get; private set; }

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0008AAE7 File Offset: 0x00088CE7
		// (set) Token: 0x06000995 RID: 2453 RVA: 0x0008AAEF File Offset: 0x00088CEF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DeleteBlobScheduledCount { get; private set; }

		// Token: 0x06000996 RID: 2454 RVA: 0x0008AAF8 File Offset: 0x00088CF8
		public ABSConciseLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PartitionKey", out obj))
			{
				this.PartitionKey = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobsElapsedTime", out obj) && obj is long)
			{
				this.GetBlobsElapsedTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobsElapsedTime", out obj) && obj is long)
			{
				this.WriteBlobsElapsedTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobsExecutionTime", out obj) && obj is long)
			{
				this.GetBlobsExecutionTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobsExecutionTime", out obj) && obj is long)
			{
				this.WriteBlobsExecutionTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobsCPUCycles", out obj) && obj is long)
			{
				this.GetBlobsCPUCycles = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobsCPUCycles", out obj) && obj is long)
			{
				this.WriteBlobsCPUCycles = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("EncryptionTime", out obj) && obj is long)
			{
				this.EncryptionTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("EncryptionCycles", out obj) && obj is long)
			{
				this.EncryptionCycles = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DecryptionTime", out obj) && obj is long)
			{
				this.DecryptionTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DecryptionCycles", out obj) && obj is long)
			{
				this.DecryptionCycles = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobsCount", out obj) && obj is int)
			{
				this.GetBlobsCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobsSuccessCount", out obj) && obj is int)
			{
				this.GetBlobsSuccessCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobsCount", out obj) && obj is int)
			{
				this.WriteBlobsCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobsSuccessCount", out obj) && obj is int)
			{
				this.WriteBlobsSuccessCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobsBytesSuccess", out obj) && obj is long)
			{
				this.GetBlobsBytesSuccess = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobsBytesSuccess", out obj) && obj is long)
			{
				this.WriteBlobsBytesSuccess = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalCancelledReadCount", out obj) && obj is long)
			{
				this.TotalCancelledReadCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CancelledNearReadCount", out obj) && obj is long)
			{
				this.CancelledNearReadCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DeleteBlobsElapsedTime", out obj) && obj is long)
			{
				this.DeleteBlobsElapsedTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DeleteBlobsCount", out obj) && obj is long)
			{
				this.DeleteBlobsCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DeleteBlobsSuccessCount", out obj) && obj is long)
			{
				this.DeleteBlobsSuccessCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetDeletedBlobsCount", out obj) && obj is long)
			{
				this.GetDeletedBlobsCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobGroupsCount", out obj) && obj is int)
			{
				this.GetBlobGroupsCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobGroupsSuccessCount", out obj) && obj is int)
			{
				this.GetBlobGroupsSuccessCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobGroupsCount", out obj) && obj is int)
			{
				this.WriteBlobGroupsCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobGroupsSuccessCount", out obj) && obj is int)
			{
				this.WriteBlobGroupsSuccessCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ApplySiteKeyForGetBlobExecutionTime", out obj) && obj is long)
			{
				this.ApplySiteKeyForGetBlobExecutionTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ApplySiteKeyForWriteBlobExecutionTime", out obj) && obj is long)
			{
				this.ApplySiteKeyForWriteBlobExecutionTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteKeyConfigLoadTimeForGetBlob", out obj) && obj is long)
			{
				this.SiteKeyConfigLoadTimeForGetBlob = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteKeyConfigLoadTimeForWriteBlob", out obj) && obj is long)
			{
				this.SiteKeyConfigLoadTimeForWriteBlob = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteFarBlobsExecutionTime", out obj) && obj is long)
			{
				this.WriteFarBlobsExecutionTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobsAwaitTime", out obj) && obj is long)
			{
				this.GetBlobsAwaitTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobsAwaitTime", out obj) && obj is long)
			{
				this.WriteBlobsAwaitTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("GetBlobsFirstByteTime", out obj) && obj is long)
			{
				this.GetBlobsFirstByteTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("WriteBlobsFirstByteTime", out obj) && obj is long)
			{
				this.WriteBlobsFirstByteTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ValidateBlobGroupsCount", out obj) && obj is int)
			{
				this.ValidateBlobGroupsCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ValidateBlobGroupsSuccessCount", out obj) && obj is int)
			{
				this.ValidateBlobGroupsSuccessCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ValidateBlobsElapsedTime", out obj) && obj is long)
			{
				this.ValidateBlobsElapsedTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DeleteBlobScheduledCount", out obj) && obj is long)
			{
				this.DeleteBlobScheduledCount = (long)obj;
			}
		}
	}
}
