using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200283E RID: 10302
	internal sealed class LargeCacheCachingDecision : SqlDenaliExtendedEvent
	{
		// Token: 0x170075CF RID: 30159
		// (get) Token: 0x060185AF RID: 99759 RVA: 0x00924413 File Offset: 0x00922613
		// (set) Token: 0x060185B0 RID: 99760 RVA: 0x0092441B File Offset: 0x0092261B
		public string CacheAddress { get; set; }

		// Token: 0x170075D0 RID: 30160
		// (get) Token: 0x060185B1 RID: 99761 RVA: 0x00924424 File Offset: 0x00922624
		// (set) Token: 0x060185B2 RID: 99762 RVA: 0x0092442C File Offset: 0x0092262C
		public string DescriptorAddress { get; set; }

		// Token: 0x170075D1 RID: 30161
		// (get) Token: 0x060185B3 RID: 99763 RVA: 0x00924435 File Offset: 0x00922635
		// (set) Token: 0x060185B4 RID: 99764 RVA: 0x0092443D File Offset: 0x0092263D
		public string UserDataAddress { get; set; }

		// Token: 0x170075D2 RID: 30162
		// (get) Token: 0x060185B5 RID: 99765 RVA: 0x00924446 File Offset: 0x00922646
		// (set) Token: 0x060185B6 RID: 99766 RVA: 0x0092444E File Offset: 0x0092264E
		public bool IsInsertion { get; set; }

		// Token: 0x170075D3 RID: 30163
		// (get) Token: 0x060185B7 RID: 99767 RVA: 0x00924457 File Offset: 0x00922657
		// (set) Token: 0x060185B8 RID: 99768 RVA: 0x0092445F File Offset: 0x0092265F
		public bool Decision { get; set; }

		// Token: 0x170075D4 RID: 30164
		// (get) Token: 0x060185B9 RID: 99769 RVA: 0x00924468 File Offset: 0x00922668
		// (set) Token: 0x060185BA RID: 99770 RVA: 0x00924470 File Offset: 0x00922670
		public SqlosLargeCacheEntryState State { get; set; }

		// Token: 0x170075D5 RID: 30165
		// (get) Token: 0x060185BB RID: 99771 RVA: 0x00924479 File Offset: 0x00922679
		// (set) Token: 0x060185BC RID: 99772 RVA: 0x00924481 File Offset: 0x00922681
		public ulong SizeInPages { get; set; }

		// Token: 0x170075D6 RID: 30166
		// (get) Token: 0x060185BD RID: 99773 RVA: 0x0092448A File Offset: 0x0092268A
		// (set) Token: 0x060185BE RID: 99774 RVA: 0x00924492 File Offset: 0x00922692
		public double TimeToGenerate { get; set; }

		// Token: 0x170075D7 RID: 30167
		// (get) Token: 0x060185BF RID: 99775 RVA: 0x0092449B File Offset: 0x0092269B
		// (set) Token: 0x060185C0 RID: 99776 RVA: 0x009244A3 File Offset: 0x009226A3
		public ulong UseCount { get; set; }

		// Token: 0x170075D8 RID: 30168
		// (get) Token: 0x060185C1 RID: 99777 RVA: 0x009244AC File Offset: 0x009226AC
		// (set) Token: 0x060185C2 RID: 99778 RVA: 0x009244B4 File Offset: 0x009226B4
		public double AverageInterval { get; set; }

		// Token: 0x170075D9 RID: 30169
		// (get) Token: 0x060185C3 RID: 99779 RVA: 0x009244BD File Offset: 0x009226BD
		// (set) Token: 0x060185C4 RID: 99780 RVA: 0x009244C5 File Offset: 0x009226C5
		public double ProbabilityOfReuse { get; set; }

		// Token: 0x170075DA RID: 30170
		// (get) Token: 0x060185C5 RID: 99781 RVA: 0x009244CE File Offset: 0x009226CE
		// (set) Token: 0x060185C6 RID: 99782 RVA: 0x009244D6 File Offset: 0x009226D6
		public double Value { get; set; }

		// Token: 0x170075DB RID: 30171
		// (get) Token: 0x060185C7 RID: 99783 RVA: 0x009244DF File Offset: 0x009226DF
		// (set) Token: 0x060185C8 RID: 99784 RVA: 0x009244E7 File Offset: 0x009226E7
		public double ValueOfMemory { get; set; }

		// Token: 0x170075DC RID: 30172
		// (get) Token: 0x060185C9 RID: 99785 RVA: 0x009244F0 File Offset: 0x009226F0
		public override string EventName
		{
			get
			{
				return "sqlos.large_cache_caching_decision";
			}
		}

		// Token: 0x060185CA RID: 99786 RVA: 0x009244F8 File Offset: 0x009226F8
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
				this.IsInsertion = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Decision = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.State = (SqlosLargeCacheEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.SizeInPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TimeToGenerate = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.UseCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.AverageInterval = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.ProbabilityOfReuse = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.Value = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.ValueOfMemory = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
