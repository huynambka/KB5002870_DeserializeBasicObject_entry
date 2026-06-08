using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002848 RID: 10312
	internal sealed class MemoryNodeOomRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007634 RID: 30260
		// (get) Token: 0x06018683 RID: 99971 RVA: 0x0092529A File Offset: 0x0092349A
		// (set) Token: 0x06018684 RID: 99972 RVA: 0x009252A2 File Offset: 0x009234A2
		public uint Id { get; set; }

		// Token: 0x17007635 RID: 30261
		// (get) Token: 0x06018685 RID: 99973 RVA: 0x009252AB File Offset: 0x009234AB
		// (set) Token: 0x06018686 RID: 99974 RVA: 0x009252B3 File Offset: 0x009234B3
		public ulong Timestamp { get; set; }

		// Token: 0x17007636 RID: 30262
		// (get) Token: 0x06018687 RID: 99975 RVA: 0x009252BC File Offset: 0x009234BC
		// (set) Token: 0x06018688 RID: 99976 RVA: 0x009252C4 File Offset: 0x009234C4
		public uint MemoryUtilizationPct { get; set; }

		// Token: 0x17007637 RID: 30263
		// (get) Token: 0x06018689 RID: 99977 RVA: 0x009252CD File Offset: 0x009234CD
		// (set) Token: 0x0601868A RID: 99978 RVA: 0x009252D5 File Offset: 0x009234D5
		public ulong TotalPhysicalMemoryKb { get; set; }

		// Token: 0x17007638 RID: 30264
		// (get) Token: 0x0601868B RID: 99979 RVA: 0x009252DE File Offset: 0x009234DE
		// (set) Token: 0x0601868C RID: 99980 RVA: 0x009252E6 File Offset: 0x009234E6
		public ulong AvailablePhysicalMemoryKb { get; set; }

		// Token: 0x17007639 RID: 30265
		// (get) Token: 0x0601868D RID: 99981 RVA: 0x009252EF File Offset: 0x009234EF
		// (set) Token: 0x0601868E RID: 99982 RVA: 0x009252F7 File Offset: 0x009234F7
		public ulong TotalPageFileKb { get; set; }

		// Token: 0x1700763A RID: 30266
		// (get) Token: 0x0601868F RID: 99983 RVA: 0x00925300 File Offset: 0x00923500
		// (set) Token: 0x06018690 RID: 99984 RVA: 0x00925308 File Offset: 0x00923508
		public ulong AvailablePageFileKb { get; set; }

		// Token: 0x1700763B RID: 30267
		// (get) Token: 0x06018691 RID: 99985 RVA: 0x00925311 File Offset: 0x00923511
		// (set) Token: 0x06018692 RID: 99986 RVA: 0x00925319 File Offset: 0x00923519
		public ulong TotalVirtualAddressSpaceKb { get; set; }

		// Token: 0x1700763C RID: 30268
		// (get) Token: 0x06018693 RID: 99987 RVA: 0x00925322 File Offset: 0x00923522
		// (set) Token: 0x06018694 RID: 99988 RVA: 0x0092532A File Offset: 0x0092352A
		public ulong AvailableVirtualAddressSpaceKb { get; set; }

		// Token: 0x1700763D RID: 30269
		// (get) Token: 0x06018695 RID: 99989 RVA: 0x00925333 File Offset: 0x00923533
		// (set) Token: 0x06018696 RID: 99990 RVA: 0x0092533B File Offset: 0x0092353B
		public ulong AvailableExtendedVirtualAddressSpaceKb { get; set; }

		// Token: 0x1700763E RID: 30270
		// (get) Token: 0x06018697 RID: 99991 RVA: 0x00925344 File Offset: 0x00923544
		// (set) Token: 0x06018698 RID: 99992 RVA: 0x0092534C File Offset: 0x0092354C
		public int MemoryNodeId { get; set; }

		// Token: 0x1700763F RID: 30271
		// (get) Token: 0x06018699 RID: 99993 RVA: 0x00925355 File Offset: 0x00923555
		// (set) Token: 0x0601869A RID: 99994 RVA: 0x0092535D File Offset: 0x0092355D
		public ulong TargetKb { get; set; }

		// Token: 0x17007640 RID: 30272
		// (get) Token: 0x0601869B RID: 99995 RVA: 0x00925366 File Offset: 0x00923566
		// (set) Token: 0x0601869C RID: 99996 RVA: 0x0092536E File Offset: 0x0092356E
		public ulong ReservedKb { get; set; }

		// Token: 0x17007641 RID: 30273
		// (get) Token: 0x0601869D RID: 99997 RVA: 0x00925377 File Offset: 0x00923577
		// (set) Token: 0x0601869E RID: 99998 RVA: 0x0092537F File Offset: 0x0092357F
		public ulong CommittedKb { get; set; }

		// Token: 0x17007642 RID: 30274
		// (get) Token: 0x0601869F RID: 99999 RVA: 0x00925388 File Offset: 0x00923588
		// (set) Token: 0x060186A0 RID: 100000 RVA: 0x00925390 File Offset: 0x00923590
		public ulong SharedCommittedKb { get; set; }

		// Token: 0x17007643 RID: 30275
		// (get) Token: 0x060186A1 RID: 100001 RVA: 0x00925399 File Offset: 0x00923599
		// (set) Token: 0x060186A2 RID: 100002 RVA: 0x009253A1 File Offset: 0x009235A1
		public ulong AweKb { get; set; }

		// Token: 0x17007644 RID: 30276
		// (get) Token: 0x060186A3 RID: 100003 RVA: 0x009253AA File Offset: 0x009235AA
		// (set) Token: 0x060186A4 RID: 100004 RVA: 0x009253B2 File Offset: 0x009235B2
		public ulong PagesKb { get; set; }

		// Token: 0x17007645 RID: 30277
		// (get) Token: 0x060186A5 RID: 100005 RVA: 0x009253BB File Offset: 0x009235BB
		// (set) Token: 0x060186A6 RID: 100006 RVA: 0x009253C3 File Offset: 0x009235C3
		public SqlosMemoryAllocationType Failure { get; set; }

		// Token: 0x17007646 RID: 30278
		// (get) Token: 0x060186A7 RID: 100007 RVA: 0x009253CC File Offset: 0x009235CC
		// (set) Token: 0x060186A8 RID: 100008 RVA: 0x009253D4 File Offset: 0x009235D4
		public ulong Resources { get; set; }

		// Token: 0x17007647 RID: 30279
		// (get) Token: 0x060186A9 RID: 100009 RVA: 0x009253DD File Offset: 0x009235DD
		// (set) Token: 0x060186AA RID: 100010 RVA: 0x009253E5 File Offset: 0x009235E5
		public SqlosOomFactor Factor { get; set; }

		// Token: 0x17007648 RID: 30280
		// (get) Token: 0x060186AB RID: 100011 RVA: 0x009253EE File Offset: 0x009235EE
		// (set) Token: 0x060186AC RID: 100012 RVA: 0x009253F6 File Offset: 0x009235F6
		public uint LastError { get; set; }

		// Token: 0x17007649 RID: 30281
		// (get) Token: 0x060186AD RID: 100013 RVA: 0x009253FF File Offset: 0x009235FF
		// (set) Token: 0x060186AE RID: 100014 RVA: 0x00925407 File Offset: 0x00923607
		public string Task { get; set; }

		// Token: 0x1700764A RID: 30282
		// (get) Token: 0x060186AF RID: 100015 RVA: 0x00925410 File Offset: 0x00923610
		// (set) Token: 0x060186B0 RID: 100016 RVA: 0x00925418 File Offset: 0x00923618
		public uint PoolMetadataId { get; set; }

		// Token: 0x1700764B RID: 30283
		// (get) Token: 0x060186B1 RID: 100017 RVA: 0x00925421 File Offset: 0x00923621
		// (set) Token: 0x060186B2 RID: 100018 RVA: 0x00925429 File Offset: 0x00923629
		public long[] CallStack { get; set; }

		// Token: 0x1700764C RID: 30284
		// (get) Token: 0x060186B3 RID: 100019 RVA: 0x00925432 File Offset: 0x00923632
		public override string EventName
		{
			get
			{
				return "sqlos.memory_node_oom_ring_buffer_recorded";
			}
		}

		// Token: 0x060186B4 RID: 100020 RVA: 0x0092543C File Offset: 0x0092363C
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
				this.MemoryUtilizationPct = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TotalPhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.AvailablePhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TotalPageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.AvailablePageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TotalVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.AvailableVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.AvailableExtendedVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.MemoryNodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.TargetKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.ReservedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.CommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.SharedCommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.AweKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.PagesKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.Failure = (SqlosMemoryAllocationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.Resources = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.Factor = (SqlosOomFactor)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.LastError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 21:
				this.Task = value;
				return;
			case 22:
				this.PoolMetadataId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 23:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
