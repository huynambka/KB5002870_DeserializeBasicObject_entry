using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002841 RID: 10305
	internal sealed class LargeCacheStateChange : SqlDenaliExtendedEvent
	{
		// Token: 0x170075F7 RID: 30199
		// (get) Token: 0x06018602 RID: 99842 RVA: 0x009249DC File Offset: 0x00922BDC
		// (set) Token: 0x06018603 RID: 99843 RVA: 0x009249E4 File Offset: 0x00922BE4
		public string CacheAddress { get; set; }

		// Token: 0x170075F8 RID: 30200
		// (get) Token: 0x06018604 RID: 99844 RVA: 0x009249ED File Offset: 0x00922BED
		// (set) Token: 0x06018605 RID: 99845 RVA: 0x009249F5 File Offset: 0x00922BF5
		public string DescriptorAddress { get; set; }

		// Token: 0x170075F9 RID: 30201
		// (get) Token: 0x06018606 RID: 99846 RVA: 0x009249FE File Offset: 0x00922BFE
		// (set) Token: 0x06018607 RID: 99847 RVA: 0x00924A06 File Offset: 0x00922C06
		public string UserDataAddress { get; set; }

		// Token: 0x170075FA RID: 30202
		// (get) Token: 0x06018608 RID: 99848 RVA: 0x00924A0F File Offset: 0x00922C0F
		// (set) Token: 0x06018609 RID: 99849 RVA: 0x00924A17 File Offset: 0x00922C17
		public SqlosLargeCacheEntryState StartState { get; set; }

		// Token: 0x170075FB RID: 30203
		// (get) Token: 0x0601860A RID: 99850 RVA: 0x00924A20 File Offset: 0x00922C20
		// (set) Token: 0x0601860B RID: 99851 RVA: 0x00924A28 File Offset: 0x00922C28
		public SqlosLargeCacheEntryState EndState { get; set; }

		// Token: 0x170075FC RID: 30204
		// (get) Token: 0x0601860C RID: 99852 RVA: 0x00924A31 File Offset: 0x00922C31
		// (set) Token: 0x0601860D RID: 99853 RVA: 0x00924A39 File Offset: 0x00922C39
		public ulong SizeInPages { get; set; }

		// Token: 0x170075FD RID: 30205
		// (get) Token: 0x0601860E RID: 99854 RVA: 0x00924A42 File Offset: 0x00922C42
		// (set) Token: 0x0601860F RID: 99855 RVA: 0x00924A4A File Offset: 0x00922C4A
		public double TimeToGenerate { get; set; }

		// Token: 0x170075FE RID: 30206
		// (get) Token: 0x06018610 RID: 99856 RVA: 0x00924A53 File Offset: 0x00922C53
		// (set) Token: 0x06018611 RID: 99857 RVA: 0x00924A5B File Offset: 0x00922C5B
		public ulong UseCount { get; set; }

		// Token: 0x170075FF RID: 30207
		// (get) Token: 0x06018612 RID: 99858 RVA: 0x00924A64 File Offset: 0x00922C64
		// (set) Token: 0x06018613 RID: 99859 RVA: 0x00924A6C File Offset: 0x00922C6C
		public double AverageInterval { get; set; }

		// Token: 0x17007600 RID: 30208
		// (get) Token: 0x06018614 RID: 99860 RVA: 0x00924A75 File Offset: 0x00922C75
		// (set) Token: 0x06018615 RID: 99861 RVA: 0x00924A7D File Offset: 0x00922C7D
		public double ProbabilityOfReuse { get; set; }

		// Token: 0x17007601 RID: 30209
		// (get) Token: 0x06018616 RID: 99862 RVA: 0x00924A86 File Offset: 0x00922C86
		// (set) Token: 0x06018617 RID: 99863 RVA: 0x00924A8E File Offset: 0x00922C8E
		public double Value { get; set; }

		// Token: 0x17007602 RID: 30210
		// (get) Token: 0x06018618 RID: 99864 RVA: 0x00924A97 File Offset: 0x00922C97
		public override string EventName
		{
			get
			{
				return "sqlos.large_cache_state_change";
			}
		}

		// Token: 0x06018619 RID: 99865 RVA: 0x00924AA0 File Offset: 0x00922CA0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CacheAddress = value;
				return;
			case 1:
				this.DescriptorAddress = value;
				return;
			case 2:
				this.UserDataAddress = value;
				return;
			case 3:
				this.StartState = (SqlosLargeCacheEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EndState = (SqlosLargeCacheEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.SizeInPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.TimeToGenerate = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.UseCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.AverageInterval = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.ProbabilityOfReuse = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.Value = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
