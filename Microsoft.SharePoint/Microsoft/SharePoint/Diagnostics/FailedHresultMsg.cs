using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B8A RID: 11146
	internal sealed class FailedHresultMsg : SqlExtendedEvent
	{
		// Token: 0x17008856 RID: 34902
		// (get) Token: 0x0601ADCA RID: 110026 RVA: 0x0094F0F5 File Offset: 0x0094D2F5
		// (set) Token: 0x0601ADCB RID: 110027 RVA: 0x0094F0FD File Offset: 0x0094D2FD
		public int Hresult { get; set; }

		// Token: 0x17008857 RID: 34903
		// (get) Token: 0x0601ADCC RID: 110028 RVA: 0x0094F106 File Offset: 0x0094D306
		// (set) Token: 0x0601ADCD RID: 110029 RVA: 0x0094F10E File Offset: 0x0094D30E
		public string Description { get; set; }

		// Token: 0x17008858 RID: 34904
		// (get) Token: 0x0601ADCE RID: 110030 RVA: 0x0094F117 File Offset: 0x0094D317
		public override string EventName
		{
			get
			{
				return "sqlserver.failed_hresult_msg";
			}
		}

		// Token: 0x0601ADCF RID: 110031 RVA: 0x0094F120 File Offset: 0x0094D320
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Description = value;
				return;
			default:
				return;
			}
		}
	}
}
