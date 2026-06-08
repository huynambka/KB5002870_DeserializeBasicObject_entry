using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B1 RID: 10417
	internal sealed class BufferNodePageLifeExpectancy : SqlDenaliExtendedEvent
	{
		// Token: 0x17007905 RID: 30981
		// (get) Token: 0x06018C8E RID: 101518 RVA: 0x0092BA35 File Offset: 0x00929C35
		// (set) Token: 0x06018C8F RID: 101519 RVA: 0x0092BA3D File Offset: 0x00929C3D
		public ulong Count { get; set; }

		// Token: 0x17007906 RID: 30982
		// (get) Token: 0x06018C90 RID: 101520 RVA: 0x0092BA46 File Offset: 0x00929C46
		// (set) Token: 0x06018C91 RID: 101521 RVA: 0x0092BA4E File Offset: 0x00929C4E
		public uint NodeId { get; set; }

		// Token: 0x17007907 RID: 30983
		// (get) Token: 0x06018C92 RID: 101522 RVA: 0x0092BA57 File Offset: 0x00929C57
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_node_page_life_expectancy";
			}
		}

		// Token: 0x06018C93 RID: 101523 RVA: 0x0092BA60 File Offset: 0x00929C60
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
