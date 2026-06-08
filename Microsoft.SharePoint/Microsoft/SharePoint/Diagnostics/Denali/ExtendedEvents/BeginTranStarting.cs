using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002880 RID: 10368
	internal sealed class BeginTranStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x170077BA RID: 30650
		// (get) Token: 0x060189C7 RID: 100807 RVA: 0x00928AFD File Offset: 0x00926CFD
		// (set) Token: 0x060189C8 RID: 100808 RVA: 0x00928B05 File Offset: 0x00926D05
		public string Statement { get; set; }

		// Token: 0x170077BB RID: 30651
		// (get) Token: 0x060189C9 RID: 100809 RVA: 0x00928B0E File Offset: 0x00926D0E
		public override string EventName
		{
			get
			{
				return "sqlserver.begin_tran_starting";
			}
		}

		// Token: 0x060189CA RID: 100810 RVA: 0x00928B18 File Offset: 0x00926D18
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Statement = value;
		}
	}
}
