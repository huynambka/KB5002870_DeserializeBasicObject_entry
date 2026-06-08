using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200287D RID: 10365
	internal sealed class BatchHashJoinSeparateHashColumn : SqlDenaliExtendedEvent
	{
		// Token: 0x170077B1 RID: 30641
		// (get) Token: 0x060189B2 RID: 100786 RVA: 0x009289B1 File Offset: 0x00926BB1
		// (set) Token: 0x060189B3 RID: 100787 RVA: 0x009289B9 File Offset: 0x00926BB9
		public int NodeId { get; set; }

		// Token: 0x170077B2 RID: 30642
		// (get) Token: 0x060189B4 RID: 100788 RVA: 0x009289C2 File Offset: 0x00926BC2
		public override string EventName
		{
			get
			{
				return "sqlserver.batch_hash_join_separate_hash_column";
			}
		}

		// Token: 0x060189B5 RID: 100789 RVA: 0x009289CC File Offset: 0x00926BCC
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.NodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
