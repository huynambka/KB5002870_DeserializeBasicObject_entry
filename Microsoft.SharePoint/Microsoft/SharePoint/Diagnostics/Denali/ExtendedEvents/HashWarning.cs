using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002976 RID: 10614
	internal sealed class HashWarning : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D2E RID: 32046
		// (get) Token: 0x060195A5 RID: 103845 RVA: 0x00935255 File Offset: 0x00933455
		// (set) Token: 0x060195A6 RID: 103846 RVA: 0x0093525D File Offset: 0x0093345D
		public SqlserverHashWarningType HashWarningType { get; set; }

		// Token: 0x17007D2F RID: 32047
		// (get) Token: 0x060195A7 RID: 103847 RVA: 0x00935266 File Offset: 0x00933466
		// (set) Token: 0x060195A8 RID: 103848 RVA: 0x0093526E File Offset: 0x0093346E
		public uint QueryOperationNodeId { get; set; }

		// Token: 0x17007D30 RID: 32048
		// (get) Token: 0x060195A9 RID: 103849 RVA: 0x00935277 File Offset: 0x00933477
		// (set) Token: 0x060195AA RID: 103850 RVA: 0x0093527F File Offset: 0x0093347F
		public uint RecursionLevel { get; set; }

		// Token: 0x17007D31 RID: 32049
		// (get) Token: 0x060195AB RID: 103851 RVA: 0x00935288 File Offset: 0x00933488
		public override string EventName
		{
			get
			{
				return "sqlserver.hash_warning";
			}
		}

		// Token: 0x060195AC RID: 103852 RVA: 0x00935290 File Offset: 0x00933490
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.HashWarningType = (SqlserverHashWarningType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.QueryOperationNodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.RecursionLevel = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
