using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002952 RID: 10578
	internal sealed class HadrEvaluateReadonlyRoutingInfo : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C88 RID: 31880
		// (get) Token: 0x06019435 RID: 103477 RVA: 0x00933ABF File Offset: 0x00931CBF
		// (set) Token: 0x06019436 RID: 103478 RVA: 0x00933AC7 File Offset: 0x00931CC7
		public bool IsEmpty { get; set; }

		// Token: 0x17007C89 RID: 31881
		// (get) Token: 0x06019437 RID: 103479 RVA: 0x00933AD0 File Offset: 0x00931CD0
		// (set) Token: 0x06019438 RID: 103480 RVA: 0x00933AD8 File Offset: 0x00931CD8
		public bool IsPrimary { get; set; }

		// Token: 0x17007C8A RID: 31882
		// (get) Token: 0x06019439 RID: 103481 RVA: 0x00933AE1 File Offset: 0x00931CE1
		// (set) Token: 0x0601943A RID: 103482 RVA: 0x00933AE9 File Offset: 0x00931CE9
		public bool IsRoutingReplicaNotFound { get; set; }

		// Token: 0x17007C8B RID: 31883
		// (get) Token: 0x0601943B RID: 103483 RVA: 0x00933AF2 File Offset: 0x00931CF2
		// (set) Token: 0x0601943C RID: 103484 RVA: 0x00933AFA File Offset: 0x00931CFA
		public ushort Port { get; set; }

		// Token: 0x17007C8C RID: 31884
		// (get) Token: 0x0601943D RID: 103485 RVA: 0x00933B03 File Offset: 0x00931D03
		// (set) Token: 0x0601943E RID: 103486 RVA: 0x00933B0B File Offset: 0x00931D0B
		public string HostName { get; set; }

		// Token: 0x17007C8D RID: 31885
		// (get) Token: 0x0601943F RID: 103487 RVA: 0x00933B14 File Offset: 0x00931D14
		// (set) Token: 0x06019440 RID: 103488 RVA: 0x00933B1C File Offset: 0x00931D1C
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C8E RID: 31886
		// (get) Token: 0x06019441 RID: 103489 RVA: 0x00933B25 File Offset: 0x00931D25
		// (set) Token: 0x06019442 RID: 103490 RVA: 0x00933B2D File Offset: 0x00931D2D
		public Guid AgPrimaryReplicaId { get; set; }

		// Token: 0x17007C8F RID: 31887
		// (get) Token: 0x06019443 RID: 103491 RVA: 0x00933B36 File Offset: 0x00931D36
		// (set) Token: 0x06019444 RID: 103492 RVA: 0x00933B3E File Offset: 0x00931D3E
		public Guid AgId { get; set; }

		// Token: 0x17007C90 RID: 31888
		// (get) Token: 0x06019445 RID: 103493 RVA: 0x00933B47 File Offset: 0x00931D47
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_evaluate_readonly_routing_info";
			}
		}

		// Token: 0x06019446 RID: 103494 RVA: 0x00933B50 File Offset: 0x00931D50
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.IsEmpty = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsPrimary = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IsRoutingReplicaNotFound = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Port = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.HostName = value;
				return;
			case 5:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			case 6:
				this.AgPrimaryReplicaId = Guid.Parse(value);
				return;
			case 7:
				this.AgId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
