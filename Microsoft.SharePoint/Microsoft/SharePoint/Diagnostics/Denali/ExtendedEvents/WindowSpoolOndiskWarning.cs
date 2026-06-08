using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A6F RID: 10863
	internal sealed class WindowSpoolOndiskWarning : SqlDenaliExtendedEvent
	{
		// Token: 0x1700837D RID: 33661
		// (get) Token: 0x0601A33C RID: 107324 RVA: 0x00943CD3 File Offset: 0x00941ED3
		// (set) Token: 0x0601A33D RID: 107325 RVA: 0x00943CDB File Offset: 0x00941EDB
		public int QueryOperationNodeId { get; set; }

		// Token: 0x1700837E RID: 33662
		// (get) Token: 0x0601A33E RID: 107326 RVA: 0x00943CE4 File Offset: 0x00941EE4
		public override string EventName
		{
			get
			{
				return "sqlserver.window_spool_ondisk_warning";
			}
		}

		// Token: 0x0601A33F RID: 107327 RVA: 0x00943CEC File Offset: 0x00941EEC
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.QueryOperationNodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
