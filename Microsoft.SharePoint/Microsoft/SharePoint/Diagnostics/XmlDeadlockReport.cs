using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC8 RID: 11208
	internal sealed class XmlDeadlockReport : SqlExtendedEvent
	{
		// Token: 0x17008A1A RID: 35354
		// (get) Token: 0x0601B190 RID: 110992 RVA: 0x00953307 File Offset: 0x00951507
		// (set) Token: 0x0601B191 RID: 110993 RVA: 0x0095330F File Offset: 0x0095150F
		public string XmlReport { get; set; }

		// Token: 0x17008A1B RID: 35355
		// (get) Token: 0x0601B192 RID: 110994 RVA: 0x00953318 File Offset: 0x00951518
		public override string EventName
		{
			get
			{
				return "sqlserver.xml_deadlock_report";
			}
		}

		// Token: 0x0601B193 RID: 110995 RVA: 0x00953320 File Offset: 0x00951520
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
