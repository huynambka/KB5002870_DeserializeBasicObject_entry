using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200282D RID: 10285
	internal sealed class ClrInitFailure : SqlDenaliExtendedEvent
	{
		// Token: 0x17007589 RID: 30089
		// (get) Token: 0x06018512 RID: 99602 RVA: 0x00923A31 File Offset: 0x00921C31
		// (set) Token: 0x06018513 RID: 99603 RVA: 0x00923A39 File Offset: 0x00921C39
		public SqlclrInitFailureType FailureType { get; set; }

		// Token: 0x1700758A RID: 30090
		// (get) Token: 0x06018514 RID: 99604 RVA: 0x00923A42 File Offset: 0x00921C42
		// (set) Token: 0x06018515 RID: 99605 RVA: 0x00923A4A File Offset: 0x00921C4A
		public uint FailureHresult { get; set; }

		// Token: 0x1700758B RID: 30091
		// (get) Token: 0x06018516 RID: 99606 RVA: 0x00923A53 File Offset: 0x00921C53
		// (set) Token: 0x06018517 RID: 99607 RVA: 0x00923A5B File Offset: 0x00921C5B
		public uint ErrorState { get; set; }

		// Token: 0x1700758C RID: 30092
		// (get) Token: 0x06018518 RID: 99608 RVA: 0x00923A64 File Offset: 0x00921C64
		public override string EventName
		{
			get
			{
				return "sqlclr.clr_init_failure";
			}
		}

		// Token: 0x06018519 RID: 99609 RVA: 0x00923A6C File Offset: 0x00921C6C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FailureType = (SqlclrInitFailureType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FailureHresult = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ErrorState = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
