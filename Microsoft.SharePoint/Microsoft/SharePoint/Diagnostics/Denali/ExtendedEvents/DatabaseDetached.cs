using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028DC RID: 10460
	internal sealed class DatabaseDetached : SqlDenaliExtendedEvent
	{
		// Token: 0x170079CF RID: 31183
		// (get) Token: 0x06018E4D RID: 101965 RVA: 0x0092D7BB File Offset: 0x0092B9BB
		// (set) Token: 0x06018E4E RID: 101966 RVA: 0x0092D7C3 File Offset: 0x0092B9C3
		public uint DatabaseId { get; set; }

		// Token: 0x170079D0 RID: 31184
		// (get) Token: 0x06018E4F RID: 101967 RVA: 0x0092D7CC File Offset: 0x0092B9CC
		public override string EventName
		{
			get
			{
				return "sqlserver.database_detached";
			}
		}

		// Token: 0x06018E50 RID: 101968 RVA: 0x0092D7D4 File Offset: 0x0092B9D4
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
