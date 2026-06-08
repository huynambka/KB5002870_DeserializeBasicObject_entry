using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002846 RID: 10310
	internal sealed class MemoryBrokerClerksRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007619 RID: 30233
		// (get) Token: 0x0601864B RID: 99915 RVA: 0x00924EA5 File Offset: 0x009230A5
		// (set) Token: 0x0601864C RID: 99916 RVA: 0x00924EAD File Offset: 0x009230AD
		public uint Id { get; set; }

		// Token: 0x1700761A RID: 30234
		// (get) Token: 0x0601864D RID: 99917 RVA: 0x00924EB6 File Offset: 0x009230B6
		// (set) Token: 0x0601864E RID: 99918 RVA: 0x00924EBE File Offset: 0x009230BE
		public ulong Timestamp { get; set; }

		// Token: 0x1700761B RID: 30235
		// (get) Token: 0x0601864F RID: 99919 RVA: 0x00924EC7 File Offset: 0x009230C7
		// (set) Token: 0x06018650 RID: 99920 RVA: 0x00924ECF File Offset: 0x009230CF
		public long TotalPages { get; set; }

		// Token: 0x1700761C RID: 30236
		// (get) Token: 0x06018651 RID: 99921 RVA: 0x00924ED8 File Offset: 0x009230D8
		// (set) Token: 0x06018652 RID: 99922 RVA: 0x00924EE0 File Offset: 0x009230E0
		public long SimulatedPages { get; set; }

		// Token: 0x1700761D RID: 30237
		// (get) Token: 0x06018653 RID: 99923 RVA: 0x00924EE9 File Offset: 0x009230E9
		// (set) Token: 0x06018654 RID: 99924 RVA: 0x00924EF1 File Offset: 0x009230F1
		public double SimulationBenefit { get; set; }

		// Token: 0x1700761E RID: 30238
		// (get) Token: 0x06018655 RID: 99925 RVA: 0x00924EFA File Offset: 0x009230FA
		// (set) Token: 0x06018656 RID: 99926 RVA: 0x00924F02 File Offset: 0x00923102
		public double InternalBenefit { get; set; }

		// Token: 0x1700761F RID: 30239
		// (get) Token: 0x06018657 RID: 99927 RVA: 0x00924F0B File Offset: 0x0092310B
		// (set) Token: 0x06018658 RID: 99928 RVA: 0x00924F13 File Offset: 0x00923113
		public double ExternalBenefit { get; set; }

		// Token: 0x17007620 RID: 30240
		// (get) Token: 0x06018659 RID: 99929 RVA: 0x00924F1C File Offset: 0x0092311C
		// (set) Token: 0x0601865A RID: 99930 RVA: 0x00924F24 File Offset: 0x00923124
		public double ValueOfMemory { get; set; }

		// Token: 0x17007621 RID: 30241
		// (get) Token: 0x0601865B RID: 99931 RVA: 0x00924F2D File Offset: 0x0092312D
		// (set) Token: 0x0601865C RID: 99932 RVA: 0x00924F35 File Offset: 0x00923135
		public long PeriodicFreedPages { get; set; }

		// Token: 0x17007622 RID: 30242
		// (get) Token: 0x0601865D RID: 99933 RVA: 0x00924F3E File Offset: 0x0092313E
		// (set) Token: 0x0601865E RID: 99934 RVA: 0x00924F46 File Offset: 0x00923146
		public long InternalFreedPages { get; set; }

		// Token: 0x17007623 RID: 30243
		// (get) Token: 0x0601865F RID: 99935 RVA: 0x00924F4F File Offset: 0x0092314F
		// (set) Token: 0x06018660 RID: 99936 RVA: 0x00924F57 File Offset: 0x00923157
		public string ClerkName { get; set; }

		// Token: 0x17007624 RID: 30244
		// (get) Token: 0x06018661 RID: 99937 RVA: 0x00924F60 File Offset: 0x00923160
		// (set) Token: 0x06018662 RID: 99938 RVA: 0x00924F68 File Offset: 0x00923168
		public long[] CallStack { get; set; }

		// Token: 0x17007625 RID: 30245
		// (get) Token: 0x06018663 RID: 99939 RVA: 0x00924F71 File Offset: 0x00923171
		public override string EventName
		{
			get
			{
				return "sqlos.memory_broker_clerks_ring_buffer_recorded";
			}
		}

		// Token: 0x06018664 RID: 99940 RVA: 0x00924F78 File Offset: 0x00923178
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TotalPages = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.SimulatedPages = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SimulationBenefit = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.InternalBenefit = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ExternalBenefit = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ValueOfMemory = (double)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.PeriodicFreedPages = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.InternalFreedPages = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.ClerkName = value;
				return;
			case 11:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
