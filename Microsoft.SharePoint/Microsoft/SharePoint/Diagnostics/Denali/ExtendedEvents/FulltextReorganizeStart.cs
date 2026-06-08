using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002921 RID: 10529
	internal sealed class FulltextReorganizeStart : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B3B RID: 31547
		// (get) Token: 0x0601916A RID: 102762 RVA: 0x00930B93 File Offset: 0x0092ED93
		// (set) Token: 0x0601916B RID: 102763 RVA: 0x00930B9B File Offset: 0x0092ED9B
		public uint DatabaseId { get; set; }

		// Token: 0x17007B3C RID: 31548
		// (get) Token: 0x0601916C RID: 102764 RVA: 0x00930BA4 File Offset: 0x0092EDA4
		// (set) Token: 0x0601916D RID: 102765 RVA: 0x00930BAC File Offset: 0x0092EDAC
		public uint TableId { get; set; }

		// Token: 0x17007B3D RID: 31549
		// (get) Token: 0x0601916E RID: 102766 RVA: 0x00930BB5 File Offset: 0x0092EDB5
		// (set) Token: 0x0601916F RID: 102767 RVA: 0x00930BBD File Offset: 0x0092EDBD
		public ulong TotalFragmentsSize { get; set; }

		// Token: 0x17007B3E RID: 31550
		// (get) Token: 0x06019170 RID: 102768 RVA: 0x00930BC6 File Offset: 0x0092EDC6
		// (set) Token: 0x06019171 RID: 102769 RVA: 0x00930BCE File Offset: 0x0092EDCE
		public ulong FragmentsCount { get; set; }

		// Token: 0x17007B3F RID: 31551
		// (get) Token: 0x06019172 RID: 102770 RVA: 0x00930BD7 File Offset: 0x0092EDD7
		// (set) Token: 0x06019173 RID: 102771 RVA: 0x00930BDF File Offset: 0x0092EDDF
		public uint DegreeOfParallelism { get; set; }

		// Token: 0x17007B40 RID: 31552
		// (get) Token: 0x06019174 RID: 102772 RVA: 0x00930BE8 File Offset: 0x0092EDE8
		// (set) Token: 0x06019175 RID: 102773 RVA: 0x00930BF0 File Offset: 0x0092EDF0
		public uint DestinationPartitionCount { get; set; }

		// Token: 0x17007B41 RID: 31553
		// (get) Token: 0x06019176 RID: 102774 RVA: 0x00930BF9 File Offset: 0x0092EDF9
		// (set) Token: 0x06019177 RID: 102775 RVA: 0x00930C01 File Offset: 0x0092EE01
		public uint DestinationFragmentId { get; set; }

		// Token: 0x17007B42 RID: 31554
		// (get) Token: 0x06019178 RID: 102776 RVA: 0x00930C0A File Offset: 0x0092EE0A
		public override string EventName
		{
			get
			{
				return "sqlserver.fulltext_reorganize_start";
			}
		}

		// Token: 0x06019179 RID: 102777 RVA: 0x00930C14 File Offset: 0x0092EE14
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TotalFragmentsSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FragmentsCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DegreeOfParallelism = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DestinationPartitionCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DestinationFragmentId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
