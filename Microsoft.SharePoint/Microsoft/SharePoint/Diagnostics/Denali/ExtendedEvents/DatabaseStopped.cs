using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E0 RID: 10464
	internal sealed class DatabaseStopped : SqlDenaliExtendedEvent
	{
		// Token: 0x170079E3 RID: 31203
		// (get) Token: 0x06018E79 RID: 102009 RVA: 0x0092DA8D File Offset: 0x0092BC8D
		// (set) Token: 0x06018E7A RID: 102010 RVA: 0x0092DA95 File Offset: 0x0092BC95
		public uint DatabaseId { get; set; }

		// Token: 0x170079E4 RID: 31204
		// (get) Token: 0x06018E7B RID: 102011 RVA: 0x0092DA9E File Offset: 0x0092BC9E
		public override string EventName
		{
			get
			{
				return "sqlserver.database_stopped";
			}
		}

		// Token: 0x06018E7C RID: 102012 RVA: 0x0092DAA8 File Offset: 0x0092BCA8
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
