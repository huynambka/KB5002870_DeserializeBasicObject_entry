using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200292E RID: 10542
	internal sealed class HadrArManagerStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B75 RID: 31605
		// (get) Token: 0x060191EB RID: 102891 RVA: 0x009313E5 File Offset: 0x0092F5E5
		// (set) Token: 0x060191EC RID: 102892 RVA: 0x009313ED File Offset: 0x0092F5ED
		public bool IsEntering { get; set; }

		// Token: 0x17007B76 RID: 31606
		// (get) Token: 0x060191ED RID: 102893 RVA: 0x009313F6 File Offset: 0x0092F5F6
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_ar_manager_starting";
			}
		}

		// Token: 0x060191EE RID: 102894 RVA: 0x00931400 File Offset: 0x0092F600
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.IsEntering = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
