using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028BD RID: 10429
	internal sealed class CheckpointEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x1700794F RID: 31055
		// (get) Token: 0x06018D2E RID: 101678 RVA: 0x0092C4E1 File Offset: 0x0092A6E1
		// (set) Token: 0x06018D2F RID: 101679 RVA: 0x0092C4E9 File Offset: 0x0092A6E9
		public uint DatabaseId { get; set; }

		// Token: 0x17007950 RID: 31056
		// (get) Token: 0x06018D30 RID: 101680 RVA: 0x0092C4F2 File Offset: 0x0092A6F2
		public override string EventName
		{
			get
			{
				return "sqlserver.checkpoint_end";
			}
		}

		// Token: 0x06018D31 RID: 101681 RVA: 0x0092C4FC File Offset: 0x0092A6FC
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
