using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200291E RID: 10526
	internal sealed class FulltextReorganizePhase1SourceFragment : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B2F RID: 31535
		// (get) Token: 0x0601914F RID: 102735 RVA: 0x009309BF File Offset: 0x0092EBBF
		// (set) Token: 0x06019150 RID: 102736 RVA: 0x009309C7 File Offset: 0x0092EBC7
		public uint DatabaseId { get; set; }

		// Token: 0x17007B30 RID: 31536
		// (get) Token: 0x06019151 RID: 102737 RVA: 0x009309D0 File Offset: 0x0092EBD0
		// (set) Token: 0x06019152 RID: 102738 RVA: 0x009309D8 File Offset: 0x0092EBD8
		public uint TableId { get; set; }

		// Token: 0x17007B31 RID: 31537
		// (get) Token: 0x06019153 RID: 102739 RVA: 0x009309E1 File Offset: 0x0092EBE1
		// (set) Token: 0x06019154 RID: 102740 RVA: 0x009309E9 File Offset: 0x0092EBE9
		public uint FragmentId { get; set; }

		// Token: 0x17007B32 RID: 31538
		// (get) Token: 0x06019155 RID: 102741 RVA: 0x009309F2 File Offset: 0x0092EBF2
		public override string EventName
		{
			get
			{
				return "sqlserver.fulltext_reorganize_phase1_source_fragment";
			}
		}

		// Token: 0x06019156 RID: 102742 RVA: 0x009309FC File Offset: 0x0092EBFC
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
