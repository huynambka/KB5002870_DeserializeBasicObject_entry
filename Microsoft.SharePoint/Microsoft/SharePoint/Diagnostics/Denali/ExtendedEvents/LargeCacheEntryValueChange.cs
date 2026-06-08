using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200283F RID: 10303
	internal sealed class LargeCacheEntryValueChange : SqlDenaliExtendedEvent
	{
		// Token: 0x170075DD RID: 30173
		// (get) Token: 0x060185CC RID: 99788 RVA: 0x0092461A File Offset: 0x0092281A
		// (set) Token: 0x060185CD RID: 99789 RVA: 0x00924622 File Offset: 0x00922822
		public string CacheAddress { get; set; }

		// Token: 0x170075DE RID: 30174
		// (get) Token: 0x060185CE RID: 99790 RVA: 0x0092462B File Offset: 0x0092282B
		// (set) Token: 0x060185CF RID: 99791 RVA: 0x00924633 File Offset: 0x00922833
		public string DescriptorAddress { get; set; }

		// Token: 0x170075DF RID: 30175
		// (get) Token: 0x060185D0 RID: 99792 RVA: 0x0092463C File Offset: 0x0092283C
		// (set) Token: 0x060185D1 RID: 99793 RVA: 0x00924644 File Offset: 0x00922844
		public string UserDataAddress { get; set; }

		// Token: 0x170075E0 RID: 30176
		// (get) Token: 0x060185D2 RID: 99794 RVA: 0x0092464D File Offset: 0x0092284D
		// (set) Token: 0x060185D3 RID: 99795 RVA: 0x00924655 File Offset: 0x00922855
		public SqlosLargeCacheEntryState State { get; set; }

		// Token: 0x170075E1 RID: 30177
		// (get) Token: 0x060185D4 RID: 99796 RVA: 0x0092465E File Offset: 0x0092285E
		// (set) Token: 0x060185D5 RID: 99797 RVA: 0x00924666 File Offset: 0x00922866
		public ulong SizeInPages { get; set; }

		// Token: 0x170075E2 RID: 30178
		// (get) Token: 0x060185D6 RID: 99798 RVA: 0x0092466F File Offset: 0x0092286F
		// (set) Token: 0x060185D7 RID: 99799 RVA: 0x00924677 File Offset: 0x00922877
		public double TimeToGenerate { get; set; }

		// Token: 0x170075E3 RID: 30179
		// (get) Token: 0x060185D8 RID: 99800 RVA: 0x00924680 File Offset: 0x00922880
		// (set) Token: 0x060185D9 RID: 99801 RVA: 0x00924688 File Offset: 0x00922888
		public ulong UseCount { get; set; }

		// Token: 0x170075E4 RID: 30180
		// (get) Token: 0x060185DA RID: 99802 RVA: 0x00924691 File Offset: 0x00922891
		// (set) Token: 0x060185DB RID: 99803 RVA: 0x00924699 File Offset: 0x00922899
		public double AverageInterval { get; set; }

		// Token: 0x170075E5 RID: 30181
		// (get) Token: 0x060185DC RID: 99804 RVA: 0x009246A2 File Offset: 0x009228A2
		// (set) Token: 0x060185DD RID: 99805 RVA: 0x009246AA File Offset: 0x009228AA
		public double TimeSinceLastUse { get; set; }

		// Token: 0x170075E6 RID: 30182
		// (get) Token: 0x060185DE RID: 99806 RVA: 0x009246B3 File Offset: 0x009228B3
		// (set) Token: 0x060185DF RID: 99807 RVA: 0x009246BB File Offset: 0x009228BB
		public double ProbabilityOfReuse { get; set; }

		// Token: 0x170075E7 RID: 30183
		// (get) Token: 0x060185E0 RID: 99808 RVA: 0x009246C4 File Offset: 0x009228C4
		// (set) Token: 0x060185E1 RID: 99809 RVA: 0x009246CC File Offset: 0x009228CC
		public double OldValue { get; set; }

		// Token: 0x170075E8 RID: 30184
		// (get) Token: 0x060185E2 RID: 99810 RVA: 0x009246D5 File Offset: 0x009228D5
		// (set) Token: 0x060185E3 RID: 99811 RVA: 0x009246DD File Offset: 0x009228DD
		public double NewValue { get; set; }

		// Token: 0x170075E9 RID: 30185
		// (get) Token: 0x060185E4 RID: 99812 RVA: 0x009246E6 File Offset: 0x009228E6
		public override string EventName
		{
			get
			{
				return "sqlos.large_cache_entry_value_change";
			}
		}

		// Token: 0x060185E5 RID: 99813 RVA: 0x009246F0 File Offset: 0x009228F0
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
				this.State = (SqlosLargeCacheEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SizeInPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TimeToGenerate = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.UseCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.AverageInterval = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TimeSinceLastUse = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.ProbabilityOfReuse = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.OldValue = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.NewValue = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
