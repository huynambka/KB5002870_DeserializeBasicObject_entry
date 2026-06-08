using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200297F RID: 10623
	internal sealed class InaccurateCardinalityEstimate : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D7C RID: 32124
		// (get) Token: 0x0601964A RID: 104010 RVA: 0x00935DE4 File Offset: 0x00933FE4
		// (set) Token: 0x0601964B RID: 104011 RVA: 0x00935DEC File Offset: 0x00933FEC
		public uint NodeId { get; set; }

		// Token: 0x17007D7D RID: 32125
		// (get) Token: 0x0601964C RID: 104012 RVA: 0x00935DF5 File Offset: 0x00933FF5
		// (set) Token: 0x0601964D RID: 104013 RVA: 0x00935DFD File Offset: 0x00933FFD
		public uint ThreadId { get; set; }

		// Token: 0x17007D7E RID: 32126
		// (get) Token: 0x0601964E RID: 104014 RVA: 0x00935E06 File Offset: 0x00934006
		// (set) Token: 0x0601964F RID: 104015 RVA: 0x00935E0E File Offset: 0x0093400E
		public ulong EstimatedRows { get; set; }

		// Token: 0x17007D7F RID: 32127
		// (get) Token: 0x06019650 RID: 104016 RVA: 0x00935E17 File Offset: 0x00934017
		// (set) Token: 0x06019651 RID: 104017 RVA: 0x00935E1F File Offset: 0x0093401F
		public ulong ActualRows { get; set; }

		// Token: 0x17007D80 RID: 32128
		// (get) Token: 0x06019652 RID: 104018 RVA: 0x00935E28 File Offset: 0x00934028
		// (set) Token: 0x06019653 RID: 104019 RVA: 0x00935E30 File Offset: 0x00934030
		public uint FireCount { get; set; }

		// Token: 0x17007D81 RID: 32129
		// (get) Token: 0x06019654 RID: 104020 RVA: 0x00935E39 File Offset: 0x00934039
		public override string EventName
		{
			get
			{
				return "sqlserver.inaccurate_cardinality_estimate";
			}
		}

		// Token: 0x06019655 RID: 104021 RVA: 0x00935E40 File Offset: 0x00934040
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.EstimatedRows = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ActualRows = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FireCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
