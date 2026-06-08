using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028AD RID: 10413
	internal sealed class BufferManagerDatabasePages : SqlDenaliExtendedEvent
	{
		// Token: 0x170078FC RID: 30972
		// (get) Token: 0x06018C78 RID: 101496 RVA: 0x0092B8EA File Offset: 0x00929AEA
		// (set) Token: 0x06018C79 RID: 101497 RVA: 0x0092B8F2 File Offset: 0x00929AF2
		public ulong Count { get; set; }

		// Token: 0x170078FD RID: 30973
		// (get) Token: 0x06018C7A RID: 101498 RVA: 0x0092B8FB File Offset: 0x00929AFB
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_manager_database_pages";
			}
		}

		// Token: 0x06018C7B RID: 101499 RVA: 0x0092B904 File Offset: 0x00929B04
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
