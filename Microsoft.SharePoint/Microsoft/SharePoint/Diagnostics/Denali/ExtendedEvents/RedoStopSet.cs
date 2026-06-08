using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A35 RID: 10805
	internal sealed class RedoStopSet : SqlDenaliExtendedEvent
	{
		// Token: 0x1700823C RID: 33340
		// (get) Token: 0x0601A080 RID: 106624 RVA: 0x00940E9D File Offset: 0x0093F09D
		// (set) Token: 0x0601A081 RID: 106625 RVA: 0x00940EA5 File Offset: 0x0093F0A5
		public uint DatabaseId { get; set; }

		// Token: 0x1700823D RID: 33341
		// (get) Token: 0x0601A082 RID: 106626 RVA: 0x00940EAE File Offset: 0x0093F0AE
		// (set) Token: 0x0601A083 RID: 106627 RVA: 0x00940EB6 File Offset: 0x0093F0B6
		public string StopMark { get; set; }

		// Token: 0x1700823E RID: 33342
		// (get) Token: 0x0601A084 RID: 106628 RVA: 0x00940EBF File Offset: 0x0093F0BF
		public override string EventName
		{
			get
			{
				return "sqlserver.redo_stop_set";
			}
		}

		// Token: 0x0601A085 RID: 106629 RVA: 0x00940EC8 File Offset: 0x0093F0C8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StopMark = value;
				return;
			default:
				return;
			}
		}
	}
}
