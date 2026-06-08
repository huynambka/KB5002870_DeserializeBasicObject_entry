using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002840 RID: 10304
	internal sealed class LargeCacheMemoryPressure : SqlDenaliExtendedEvent
	{
		// Token: 0x170075EA RID: 30186
		// (get) Token: 0x060185E7 RID: 99815 RVA: 0x009247FD File Offset: 0x009229FD
		// (set) Token: 0x060185E8 RID: 99816 RVA: 0x00924805 File Offset: 0x00922A05
		public string CacheAddress { get; set; }

		// Token: 0x170075EB RID: 30187
		// (get) Token: 0x060185E9 RID: 99817 RVA: 0x0092480E File Offset: 0x00922A0E
		// (set) Token: 0x060185EA RID: 99818 RVA: 0x00924816 File Offset: 0x00922A16
		public string DescriptorAddress { get; set; }

		// Token: 0x170075EC RID: 30188
		// (get) Token: 0x060185EB RID: 99819 RVA: 0x0092481F File Offset: 0x00922A1F
		// (set) Token: 0x060185EC RID: 99820 RVA: 0x00924827 File Offset: 0x00922A27
		public string UserDataAddress { get; set; }

		// Token: 0x170075ED RID: 30189
		// (get) Token: 0x060185ED RID: 99821 RVA: 0x00924830 File Offset: 0x00922A30
		// (set) Token: 0x060185EE RID: 99822 RVA: 0x00924838 File Offset: 0x00922A38
		public ulong SizeInPages { get; set; }

		// Token: 0x170075EE RID: 30190
		// (get) Token: 0x060185EF RID: 99823 RVA: 0x00924841 File Offset: 0x00922A41
		// (set) Token: 0x060185F0 RID: 99824 RVA: 0x00924849 File Offset: 0x00922A49
		public double TimeToGenerate { get; set; }

		// Token: 0x170075EF RID: 30191
		// (get) Token: 0x060185F1 RID: 99825 RVA: 0x00924852 File Offset: 0x00922A52
		// (set) Token: 0x060185F2 RID: 99826 RVA: 0x0092485A File Offset: 0x00922A5A
		public ulong UseCount { get; set; }

		// Token: 0x170075F0 RID: 30192
		// (get) Token: 0x060185F3 RID: 99827 RVA: 0x00924863 File Offset: 0x00922A63
		// (set) Token: 0x060185F4 RID: 99828 RVA: 0x0092486B File Offset: 0x00922A6B
		public double AverageInterval { get; set; }

		// Token: 0x170075F1 RID: 30193
		// (get) Token: 0x060185F5 RID: 99829 RVA: 0x00924874 File Offset: 0x00922A74
		// (set) Token: 0x060185F6 RID: 99830 RVA: 0x0092487C File Offset: 0x00922A7C
		public double ProbabilityOfReuse { get; set; }

		// Token: 0x170075F2 RID: 30194
		// (get) Token: 0x060185F7 RID: 99831 RVA: 0x00924885 File Offset: 0x00922A85
		// (set) Token: 0x060185F8 RID: 99832 RVA: 0x0092488D File Offset: 0x00922A8D
		public double Value { get; set; }

		// Token: 0x170075F3 RID: 30195
		// (get) Token: 0x060185F9 RID: 99833 RVA: 0x00924896 File Offset: 0x00922A96
		// (set) Token: 0x060185FA RID: 99834 RVA: 0x0092489E File Offset: 0x00922A9E
		public ulong CutoffIndex { get; set; }

		// Token: 0x170075F4 RID: 30196
		// (get) Token: 0x060185FB RID: 99835 RVA: 0x009248A7 File Offset: 0x00922AA7
		// (set) Token: 0x060185FC RID: 99836 RVA: 0x009248AF File Offset: 0x00922AAF
		public double BenefitCutoff { get; set; }

		// Token: 0x170075F5 RID: 30197
		// (get) Token: 0x060185FD RID: 99837 RVA: 0x009248B8 File Offset: 0x00922AB8
		// (set) Token: 0x060185FE RID: 99838 RVA: 0x009248C0 File Offset: 0x00922AC0
		public bool WasRemoved { get; set; }

		// Token: 0x170075F6 RID: 30198
		// (get) Token: 0x060185FF RID: 99839 RVA: 0x009248C9 File Offset: 0x00922AC9
		public override string EventName
		{
			get
			{
				return "sqlos.large_cache_memory_pressure";
			}
		}

		// Token: 0x06018600 RID: 99840 RVA: 0x009248D0 File Offset: 0x00922AD0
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
				this.SizeInPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TimeToGenerate = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.UseCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.AverageInterval = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ProbabilityOfReuse = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Value = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.CutoffIndex = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.BenefitCutoff = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.WasRemoved = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
