using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B89 RID: 11145
	internal sealed class FailedHresult : SqlExtendedEvent
	{
		// Token: 0x17008854 RID: 34900
		// (get) Token: 0x0601ADC5 RID: 110021 RVA: 0x0094F0AF File Offset: 0x0094D2AF
		// (set) Token: 0x0601ADC6 RID: 110022 RVA: 0x0094F0B7 File Offset: 0x0094D2B7
		public int Hresult { get; set; }

		// Token: 0x17008855 RID: 34901
		// (get) Token: 0x0601ADC7 RID: 110023 RVA: 0x0094F0C0 File Offset: 0x0094D2C0
		public override string EventName
		{
			get
			{
				return "sqlserver.failed_hresult";
			}
		}

		// Token: 0x0601ADC8 RID: 110024 RVA: 0x0094F0C8 File Offset: 0x0094D2C8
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
