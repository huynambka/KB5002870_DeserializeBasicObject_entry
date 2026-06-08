using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014EF RID: 5359
	[ClientCallableType(Name = "ListBloomFilter", ServerTypeId = "987C1FDF-B1CE-4E29-893F-16727D0D154C")]
	[SubsetCallableType]
	public sealed class SPListBloomFilter
	{
		// Token: 0x170042EB RID: 17131
		// (get) Token: 0x0600D98D RID: 55693 RVA: 0x00553958 File Offset: 0x00551B58
		[ClientCallableProperty(SetProperty = false)]
		public int K
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x170042EC RID: 17132
		// (get) Token: 0x0600D98E RID: 55694 RVA: 0x0055395B File Offset: 0x00551B5B
		// (set) Token: 0x0600D98F RID: 55695 RVA: 0x00553963 File Offset: 0x00551B63
		[ClientCallableProperty(SetProperty = false)]
		public int MaxItemCount { get; internal set; }

		// Token: 0x170042ED RID: 17133
		// (get) Token: 0x0600D990 RID: 55696 RVA: 0x0055396C File Offset: 0x00551B6C
		[ClientCallableProperty(SetProperty = false)]
		public int BloomFilterSize
		{
			get
			{
				return 10000000;
			}
		}

		// Token: 0x170042EE RID: 17134
		// (get) Token: 0x0600D991 RID: 55697 RVA: 0x00553973 File Offset: 0x00551B73
		// (set) Token: 0x0600D992 RID: 55698 RVA: 0x0055397B File Offset: 0x00551B7B
		[ClientCallableProperty(SetProperty = false)]
		public List<int> IndexMap { get; internal set; }

		// Token: 0x170042EF RID: 17135
		// (get) Token: 0x0600D993 RID: 55699 RVA: 0x00553984 File Offset: 0x00551B84
		// (set) Token: 0x0600D994 RID: 55700 RVA: 0x0055398C File Offset: 0x00551B8C
		[ClientCallableProperty(SetProperty = false)]
		public List<string> HashedValueSet { get; internal set; }

		// Token: 0x170042F0 RID: 17136
		// (get) Token: 0x0600D995 RID: 55701 RVA: 0x00553995 File Offset: 0x00551B95
		// (set) Token: 0x0600D996 RID: 55702 RVA: 0x0055399D File Offset: 0x00551B9D
		[ClientCallableProperty(SetProperty = false)]
		public int LastListItemIdProcessed { get; internal set; }

		// Token: 0x170042F1 RID: 17137
		// (get) Token: 0x0600D997 RID: 55703 RVA: 0x005539A6 File Offset: 0x00551BA6
		// (set) Token: 0x0600D998 RID: 55704 RVA: 0x005539AE File Offset: 0x00551BAE
		[ClientCallableProperty(SetProperty = false)]
		public int ItemProcessedCount { get; internal set; }

		// Token: 0x170042F2 RID: 17138
		// (get) Token: 0x0600D999 RID: 55705 RVA: 0x005539B7 File Offset: 0x00551BB7
		// (set) Token: 0x0600D99A RID: 55706 RVA: 0x005539BF File Offset: 0x00551BBF
		[ClientCallableProperty(SetProperty = false)]
		public double FalsePositiveRate { get; internal set; }
	}
}
