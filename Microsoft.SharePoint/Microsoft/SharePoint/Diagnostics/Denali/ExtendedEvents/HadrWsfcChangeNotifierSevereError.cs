using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200296E RID: 10606
	internal sealed class HadrWsfcChangeNotifierSevereError : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D1D RID: 32029
		// (get) Token: 0x0601957B RID: 103803 RVA: 0x00934FF5 File Offset: 0x009331F5
		// (set) Token: 0x0601957C RID: 103804 RVA: 0x00934FFD File Offset: 0x009331FD
		public uint ErrorNumber { get; set; }

		// Token: 0x17007D1E RID: 32030
		// (get) Token: 0x0601957D RID: 103805 RVA: 0x00935006 File Offset: 0x00933206
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_wsfc_change_notifier_severe_error";
			}
		}

		// Token: 0x0601957E RID: 103806 RVA: 0x00935010 File Offset: 0x00933210
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
