using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002920 RID: 10528
	internal sealed class FulltextReorganizeSourceFragment : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B37 RID: 31543
		// (get) Token: 0x06019161 RID: 102753 RVA: 0x00930AF7 File Offset: 0x0092ECF7
		// (set) Token: 0x06019162 RID: 102754 RVA: 0x00930AFF File Offset: 0x0092ECFF
		public uint DatabaseId { get; set; }

		// Token: 0x17007B38 RID: 31544
		// (get) Token: 0x06019163 RID: 102755 RVA: 0x00930B08 File Offset: 0x0092ED08
		// (set) Token: 0x06019164 RID: 102756 RVA: 0x00930B10 File Offset: 0x0092ED10
		public uint TableId { get; set; }

		// Token: 0x17007B39 RID: 31545
		// (get) Token: 0x06019165 RID: 102757 RVA: 0x00930B19 File Offset: 0x0092ED19
		// (set) Token: 0x06019166 RID: 102758 RVA: 0x00930B21 File Offset: 0x0092ED21
		public uint FragmentId { get; set; }

		// Token: 0x17007B3A RID: 31546
		// (get) Token: 0x06019167 RID: 102759 RVA: 0x00930B2A File Offset: 0x0092ED2A
		public override string EventName
		{
			get
			{
				return "sqlserver.fulltext_reorganize_source_fragment";
			}
		}

		// Token: 0x06019168 RID: 102760 RVA: 0x00930B34 File Offset: 0x0092ED34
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
