using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002973 RID: 10611
	internal sealed class HadrXrfDeleteRecLsnBeforeEntry : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D28 RID: 32040
		// (get) Token: 0x06019596 RID: 103830 RVA: 0x0093517D File Offset: 0x0093337D
		// (set) Token: 0x06019597 RID: 103831 RVA: 0x00935185 File Offset: 0x00933385
		public int DbId { get; set; }

		// Token: 0x17007D29 RID: 32041
		// (get) Token: 0x06019598 RID: 103832 RVA: 0x0093518E File Offset: 0x0093338E
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_xrf_deleteRecLsn_beforeEntry";
			}
		}

		// Token: 0x06019599 RID: 103833 RVA: 0x00935198 File Offset: 0x00933398
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DbId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
