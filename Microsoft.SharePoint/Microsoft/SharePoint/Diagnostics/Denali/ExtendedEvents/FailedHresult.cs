using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002909 RID: 10505
	internal sealed class FailedHresult : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AAE RID: 31406
		// (get) Token: 0x06019038 RID: 102456 RVA: 0x0092F801 File Offset: 0x0092DA01
		// (set) Token: 0x06019039 RID: 102457 RVA: 0x0092F809 File Offset: 0x0092DA09
		public int Hresult { get; set; }

		// Token: 0x17007AAF RID: 31407
		// (get) Token: 0x0601903A RID: 102458 RVA: 0x0092F812 File Offset: 0x0092DA12
		public override string EventName
		{
			get
			{
				return "sqlserver.failed_hresult";
			}
		}

		// Token: 0x0601903B RID: 102459 RVA: 0x0092F81C File Offset: 0x0092DA1C
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
