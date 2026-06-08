using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200292C RID: 10540
	internal sealed class HadrArCriticalSectionEntryState : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B70 RID: 31600
		// (get) Token: 0x060191DF RID: 102879 RVA: 0x00931337 File Offset: 0x0092F537
		// (set) Token: 0x060191E0 RID: 102880 RVA: 0x0093133F File Offset: 0x0092F53F
		public SqlserverHadrCriticalSectionEntryState EntryState { get; set; }

		// Token: 0x17007B71 RID: 31601
		// (get) Token: 0x060191E1 RID: 102881 RVA: 0x00931348 File Offset: 0x0092F548
		// (set) Token: 0x060191E2 RID: 102882 RVA: 0x00931350 File Offset: 0x0092F550
		public string IdOrName { get; set; }

		// Token: 0x17007B72 RID: 31602
		// (get) Token: 0x060191E3 RID: 102883 RVA: 0x00931359 File Offset: 0x0092F559
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_ar_critical_section_entry_state";
			}
		}

		// Token: 0x060191E4 RID: 102884 RVA: 0x00931360 File Offset: 0x0092F560
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.EntryState = (SqlserverHadrCriticalSectionEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IdOrName = value;
				return;
			default:
				return;
			}
		}
	}
}
