using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A42 RID: 10818
	internal sealed class SecEkmProviderCalled : SqlDenaliExtendedEvent
	{
		// Token: 0x17008278 RID: 33400
		// (get) Token: 0x0601A105 RID: 106757 RVA: 0x0094170D File Offset: 0x0093F90D
		// (set) Token: 0x0601A106 RID: 106758 RVA: 0x00941715 File Offset: 0x0093F915
		public int CredProvResult { get; set; }

		// Token: 0x17008279 RID: 33401
		// (get) Token: 0x0601A107 RID: 106759 RVA: 0x0094171E File Offset: 0x0093F91E
		// (set) Token: 0x0601A108 RID: 106760 RVA: 0x00941726 File Offset: 0x0093F926
		public string CredProvName { get; set; }

		// Token: 0x1700827A RID: 33402
		// (get) Token: 0x0601A109 RID: 106761 RVA: 0x0094172F File Offset: 0x0093F92F
		// (set) Token: 0x0601A10A RID: 106762 RVA: 0x00941737 File Offset: 0x0093F937
		public string CredProvApi { get; set; }

		// Token: 0x1700827B RID: 33403
		// (get) Token: 0x0601A10B RID: 106763 RVA: 0x00941740 File Offset: 0x0093F940
		public override string EventName
		{
			get
			{
				return "sqlserver.sec_ekm_provider_called";
			}
		}

		// Token: 0x0601A10C RID: 106764 RVA: 0x00941748 File Offset: 0x0093F948
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CredProvResult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CredProvName = value;
				return;
			case 2:
				this.CredProvApi = value;
				return;
			default:
				return;
			}
		}
	}
}
