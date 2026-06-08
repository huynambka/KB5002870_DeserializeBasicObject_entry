using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BBC RID: 11196
	internal sealed class SecEkmProviderCalled : SqlExtendedEvent
	{
		// Token: 0x170089C2 RID: 35266
		// (get) Token: 0x0601B0D4 RID: 110804 RVA: 0x009525CE File Offset: 0x009507CE
		// (set) Token: 0x0601B0D5 RID: 110805 RVA: 0x009525D6 File Offset: 0x009507D6
		public int CredProvResult { get; set; }

		// Token: 0x170089C3 RID: 35267
		// (get) Token: 0x0601B0D6 RID: 110806 RVA: 0x009525DF File Offset: 0x009507DF
		// (set) Token: 0x0601B0D7 RID: 110807 RVA: 0x009525E7 File Offset: 0x009507E7
		public string CredProvName { get; set; }

		// Token: 0x170089C4 RID: 35268
		// (get) Token: 0x0601B0D8 RID: 110808 RVA: 0x009525F0 File Offset: 0x009507F0
		// (set) Token: 0x0601B0D9 RID: 110809 RVA: 0x009525F8 File Offset: 0x009507F8
		public string CredProvApi { get; set; }

		// Token: 0x170089C5 RID: 35269
		// (get) Token: 0x0601B0DA RID: 110810 RVA: 0x00952601 File Offset: 0x00950801
		public override string EventName
		{
			get
			{
				return "sqlserver.sec_ekm_provider_called";
			}
		}

		// Token: 0x0601B0DB RID: 110811 RVA: 0x00952608 File Offset: 0x00950808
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
