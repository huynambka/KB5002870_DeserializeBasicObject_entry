using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028DF RID: 10463
	internal sealed class DatabaseStarted : SqlDenaliExtendedEvent
	{
		// Token: 0x170079E1 RID: 31201
		// (get) Token: 0x06018E74 RID: 102004 RVA: 0x0092DA47 File Offset: 0x0092BC47
		// (set) Token: 0x06018E75 RID: 102005 RVA: 0x0092DA4F File Offset: 0x0092BC4F
		public uint DatabaseId { get; set; }

		// Token: 0x170079E2 RID: 31202
		// (get) Token: 0x06018E76 RID: 102006 RVA: 0x0092DA58 File Offset: 0x0092BC58
		public override string EventName
		{
			get
			{
				return "sqlserver.database_started";
			}
		}

		// Token: 0x06018E77 RID: 102007 RVA: 0x0092DA60 File Offset: 0x0092BC60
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
