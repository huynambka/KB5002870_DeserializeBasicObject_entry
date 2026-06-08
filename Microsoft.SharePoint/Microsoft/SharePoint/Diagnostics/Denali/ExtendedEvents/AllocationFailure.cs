using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002830 RID: 10288
	internal sealed class AllocationFailure : SqlDenaliExtendedEvent
	{
		// Token: 0x17007593 RID: 30099
		// (get) Token: 0x06018529 RID: 99625 RVA: 0x00923BAD File Offset: 0x00921DAD
		// (set) Token: 0x0601852A RID: 99626 RVA: 0x00923BB5 File Offset: 0x00921DB5
		public string WorkerAddress { get; set; }

		// Token: 0x17007594 RID: 30100
		// (get) Token: 0x0601852B RID: 99627 RVA: 0x00923BBE File Offset: 0x00921DBE
		// (set) Token: 0x0601852C RID: 99628 RVA: 0x00923BC6 File Offset: 0x00921DC6
		public SqlosAllocationFailureType FailureType { get; set; }

		// Token: 0x17007595 RID: 30101
		// (get) Token: 0x0601852D RID: 99629 RVA: 0x00923BCF File Offset: 0x00921DCF
		// (set) Token: 0x0601852E RID: 99630 RVA: 0x00923BD7 File Offset: 0x00921DD7
		public ulong ResourceSize { get; set; }

		// Token: 0x17007596 RID: 30102
		// (get) Token: 0x0601852F RID: 99631 RVA: 0x00923BE0 File Offset: 0x00921DE0
		// (set) Token: 0x06018530 RID: 99632 RVA: 0x00923BE8 File Offset: 0x00921DE8
		public uint PoolId { get; set; }

		// Token: 0x17007597 RID: 30103
		// (get) Token: 0x06018531 RID: 99633 RVA: 0x00923BF1 File Offset: 0x00921DF1
		// (set) Token: 0x06018532 RID: 99634 RVA: 0x00923BF9 File Offset: 0x00921DF9
		public SqlosOomFactor Factor { get; set; }

		// Token: 0x17007598 RID: 30104
		// (get) Token: 0x06018533 RID: 99635 RVA: 0x00923C02 File Offset: 0x00921E02
		public override string EventName
		{
			get
			{
				return "sqlos.allocation_failure";
			}
		}

		// Token: 0x06018534 RID: 99636 RVA: 0x00923C0C File Offset: 0x00921E0C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WorkerAddress = value;
				return;
			case 1:
				this.FailureType = (SqlosAllocationFailureType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ResourceSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PoolId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Factor = (SqlosOomFactor)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
