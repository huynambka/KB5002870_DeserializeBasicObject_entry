using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200291D RID: 10525
	internal sealed class FulltextReorganizePhase1DestinationFragment : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B2B RID: 31531
		// (get) Token: 0x06019146 RID: 102726 RVA: 0x00930925 File Offset: 0x0092EB25
		// (set) Token: 0x06019147 RID: 102727 RVA: 0x0093092D File Offset: 0x0092EB2D
		public uint DatabaseId { get; set; }

		// Token: 0x17007B2C RID: 31532
		// (get) Token: 0x06019148 RID: 102728 RVA: 0x00930936 File Offset: 0x0092EB36
		// (set) Token: 0x06019149 RID: 102729 RVA: 0x0093093E File Offset: 0x0092EB3E
		public uint TableId { get; set; }

		// Token: 0x17007B2D RID: 31533
		// (get) Token: 0x0601914A RID: 102730 RVA: 0x00930947 File Offset: 0x0092EB47
		// (set) Token: 0x0601914B RID: 102731 RVA: 0x0093094F File Offset: 0x0092EB4F
		public uint FragmentId { get; set; }

		// Token: 0x17007B2E RID: 31534
		// (get) Token: 0x0601914C RID: 102732 RVA: 0x00930958 File Offset: 0x0092EB58
		public override string EventName
		{
			get
			{
				return "sqlserver.fulltext_reorganize_phase1_destination_fragment";
			}
		}

		// Token: 0x0601914D RID: 102733 RVA: 0x00930960 File Offset: 0x0092EB60
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FragmentId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
