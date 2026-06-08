using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A70 RID: 10864
	internal sealed class XmlDeadlockReport : SqlDenaliExtendedEvent
	{
		// Token: 0x1700837F RID: 33663
		// (get) Token: 0x0601A341 RID: 107329 RVA: 0x00943D19 File Offset: 0x00941F19
		// (set) Token: 0x0601A342 RID: 107330 RVA: 0x00943D21 File Offset: 0x00941F21
		public string XmlReport { get; set; }

		// Token: 0x17008380 RID: 33664
		// (get) Token: 0x0601A343 RID: 107331 RVA: 0x00943D2A File Offset: 0x00941F2A
		public override string EventName
		{
			get
			{
				return "sqlserver.xml_deadlock_report";
			}
		}

		// Token: 0x0601A344 RID: 107332 RVA: 0x00943D34 File Offset: 0x00941F34
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.XmlReport = value;
		}
	}
}
