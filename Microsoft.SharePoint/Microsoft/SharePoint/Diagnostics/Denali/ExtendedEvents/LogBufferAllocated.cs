using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200299D RID: 10653
	internal sealed class LogBufferAllocated : SqlDenaliExtendedEvent
	{
		// Token: 0x17007EEF RID: 32495
		// (get) Token: 0x0601994E RID: 104782 RVA: 0x00939483 File Offset: 0x00937683
		// (set) Token: 0x0601994F RID: 104783 RVA: 0x0093948B File Offset: 0x0093768B
		public string Address { get; set; }

		// Token: 0x17007EF0 RID: 32496
		// (get) Token: 0x06019950 RID: 104784 RVA: 0x00939494 File Offset: 0x00937694
		// (set) Token: 0x06019951 RID: 104785 RVA: 0x0093949C File Offset: 0x0093769C
		public uint Size { get; set; }

		// Token: 0x17007EF1 RID: 32497
		// (get) Token: 0x06019952 RID: 104786 RVA: 0x009394A5 File Offset: 0x009376A5
		// (set) Token: 0x06019953 RID: 104787 RVA: 0x009394AD File Offset: 0x009376AD
		public SqlserverLogBlockAllocationType Type { get; set; }

		// Token: 0x17007EF2 RID: 32498
		// (get) Token: 0x06019954 RID: 104788 RVA: 0x009394B6 File Offset: 0x009376B6
		// (set) Token: 0x06019955 RID: 104789 RVA: 0x009394BE File Offset: 0x009376BE
		public uint CurrentCount { get; set; }

		// Token: 0x17007EF3 RID: 32499
		// (get) Token: 0x06019956 RID: 104790 RVA: 0x009394C7 File Offset: 0x009376C7
		public override string EventName
		{
			get
			{
				return "sqlserver.log_buffer_allocated";
			}
		}

		// Token: 0x06019957 RID: 104791 RVA: 0x009394D0 File Offset: 0x009376D0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
				return;
			case 1:
				this.Size = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Type = (SqlserverLogBlockAllocationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CurrentCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
