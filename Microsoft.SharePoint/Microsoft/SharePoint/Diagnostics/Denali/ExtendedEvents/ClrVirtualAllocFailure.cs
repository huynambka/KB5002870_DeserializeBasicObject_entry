using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200282E RID: 10286
	internal sealed class ClrVirtualAllocFailure : SqlDenaliExtendedEvent
	{
		// Token: 0x1700758D RID: 30093
		// (get) Token: 0x0601851B RID: 99611 RVA: 0x00923ACB File Offset: 0x00921CCB
		// (set) Token: 0x0601851C RID: 99612 RVA: 0x00923AD3 File Offset: 0x00921CD3
		public ulong AllocationSize { get; set; }

		// Token: 0x1700758E RID: 30094
		// (get) Token: 0x0601851D RID: 99613 RVA: 0x00923ADC File Offset: 0x00921CDC
		// (set) Token: 0x0601851E RID: 99614 RVA: 0x00923AE4 File Offset: 0x00921CE4
		public SqlclrMemoryAllocationType AllocationType { get; set; }

		// Token: 0x1700758F RID: 30095
		// (get) Token: 0x0601851F RID: 99615 RVA: 0x00923AED File Offset: 0x00921CED
		// (set) Token: 0x06018520 RID: 99616 RVA: 0x00923AF5 File Offset: 0x00921CF5
		public SqlclrCriticalLevelMap CriticalLevel { get; set; }

		// Token: 0x17007590 RID: 30096
		// (get) Token: 0x06018521 RID: 99617 RVA: 0x00923AFE File Offset: 0x00921CFE
		public override string EventName
		{
			get
			{
				return "sqlclr.clr_virtual_alloc_failure";
			}
		}

		// Token: 0x06018522 RID: 99618 RVA: 0x00923B08 File Offset: 0x00921D08
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AllocationSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AllocationType = (SqlclrMemoryAllocationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CriticalLevel = (SqlclrCriticalLevelMap)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
