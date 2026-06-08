using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200295E RID: 10590
	internal sealed class HadrFilestreamProcessedBlock : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CCB RID: 31947
		// (get) Token: 0x060194C7 RID: 103623 RVA: 0x0093444B File Offset: 0x0093264B
		// (set) Token: 0x060194C8 RID: 103624 RVA: 0x00934453 File Offset: 0x00932653
		public uint DatabaseId { get; set; }

		// Token: 0x17007CCC RID: 31948
		// (get) Token: 0x060194C9 RID: 103625 RVA: 0x0093445C File Offset: 0x0093265C
		// (set) Token: 0x060194CA RID: 103626 RVA: 0x00934464 File Offset: 0x00932664
		public string LogBlockId { get; set; }

		// Token: 0x17007CCD RID: 31949
		// (get) Token: 0x060194CB RID: 103627 RVA: 0x0093446D File Offset: 0x0093266D
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_processed_block";
			}
		}

		// Token: 0x060194CC RID: 103628 RVA: 0x00934474 File Offset: 0x00932674
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockId = value;
				return;
			default:
				return;
			}
		}
	}
}
