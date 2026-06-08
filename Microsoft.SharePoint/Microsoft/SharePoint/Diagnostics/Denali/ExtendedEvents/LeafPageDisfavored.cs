using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200298C RID: 10636
	internal sealed class LeafPageDisfavored : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E19 RID: 32281
		// (get) Token: 0x06019791 RID: 104337 RVA: 0x0093753B File Offset: 0x0093573B
		// (set) Token: 0x06019792 RID: 104338 RVA: 0x00937543 File Offset: 0x00935743
		public uint DatabaseId { get; set; }

		// Token: 0x17007E1A RID: 32282
		// (get) Token: 0x06019793 RID: 104339 RVA: 0x0093754C File Offset: 0x0093574C
		// (set) Token: 0x06019794 RID: 104340 RVA: 0x00937554 File Offset: 0x00935754
		public ushort FileId { get; set; }

		// Token: 0x17007E1B RID: 32283
		// (get) Token: 0x06019795 RID: 104341 RVA: 0x0093755D File Offset: 0x0093575D
		// (set) Token: 0x06019796 RID: 104342 RVA: 0x00937565 File Offset: 0x00935765
		public uint PageId { get; set; }

		// Token: 0x17007E1C RID: 32284
		// (get) Token: 0x06019797 RID: 104343 RVA: 0x0093756E File Offset: 0x0093576E
		public override string EventName
		{
			get
			{
				return "sqlserver.leaf_page_disfavored";
			}
		}

		// Token: 0x06019798 RID: 104344 RVA: 0x00937578 File Offset: 0x00935778
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
