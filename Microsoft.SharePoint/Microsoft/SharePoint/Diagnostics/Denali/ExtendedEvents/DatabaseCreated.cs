using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028DB RID: 10459
	internal sealed class DatabaseCreated : SqlDenaliExtendedEvent
	{
		// Token: 0x170079CD RID: 31181
		// (get) Token: 0x06018E48 RID: 101960 RVA: 0x0092D77D File Offset: 0x0092B97D
		// (set) Token: 0x06018E49 RID: 101961 RVA: 0x0092D785 File Offset: 0x0092B985
		public string DatabaseName { get; set; }

		// Token: 0x170079CE RID: 31182
		// (get) Token: 0x06018E4A RID: 101962 RVA: 0x0092D78E File Offset: 0x0092B98E
		public override string EventName
		{
			get
			{
				return "sqlserver.database_created";
			}
		}

		// Token: 0x06018E4B RID: 101963 RVA: 0x0092D798 File Offset: 0x0092B998
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DatabaseName = value;
		}
	}
}
