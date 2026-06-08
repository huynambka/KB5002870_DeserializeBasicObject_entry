using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002972 RID: 10610
	internal sealed class HadrXrfDeleteAllXrfBeforeEntry : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D26 RID: 32038
		// (get) Token: 0x06019591 RID: 103825 RVA: 0x00935135 File Offset: 0x00933335
		// (set) Token: 0x06019592 RID: 103826 RVA: 0x0093513D File Offset: 0x0093333D
		public int DbId { get; set; }

		// Token: 0x17007D27 RID: 32039
		// (get) Token: 0x06019593 RID: 103827 RVA: 0x00935146 File Offset: 0x00933346
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_xrf_deleteAllXrf_beforeEntry";
			}
		}

		// Token: 0x06019594 RID: 103828 RVA: 0x00935150 File Offset: 0x00933350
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
