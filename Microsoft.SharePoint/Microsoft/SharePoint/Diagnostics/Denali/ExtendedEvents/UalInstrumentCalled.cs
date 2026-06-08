using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A6A RID: 10858
	internal sealed class UalInstrumentCalled : SqlDenaliExtendedEvent
	{
		// Token: 0x1700836C RID: 33644
		// (get) Token: 0x0601A315 RID: 107285 RVA: 0x00943A85 File Offset: 0x00941C85
		// (set) Token: 0x0601A316 RID: 107286 RVA: 0x00943A8D File Offset: 0x00941C8D
		public int Hresult { get; set; }

		// Token: 0x1700836D RID: 33645
		// (get) Token: 0x0601A317 RID: 107287 RVA: 0x00943A96 File Offset: 0x00941C96
		// (set) Token: 0x0601A318 RID: 107288 RVA: 0x00943A9E File Offset: 0x00941C9E
		public Guid RoleGuid { get; set; }

		// Token: 0x1700836E RID: 33646
		// (get) Token: 0x0601A319 RID: 107289 RVA: 0x00943AA7 File Offset: 0x00941CA7
		// (set) Token: 0x0601A31A RID: 107290 RVA: 0x00943AAF File Offset: 0x00941CAF
		public string IpAddress { get; set; }

		// Token: 0x1700836F RID: 33647
		// (get) Token: 0x0601A31B RID: 107291 RVA: 0x00943AB8 File Offset: 0x00941CB8
		// (set) Token: 0x0601A31C RID: 107292 RVA: 0x00943AC0 File Offset: 0x00941CC0
		public string UserName { get; set; }

		// Token: 0x17008370 RID: 33648
		// (get) Token: 0x0601A31D RID: 107293 RVA: 0x00943AC9 File Offset: 0x00941CC9
		public override string EventName
		{
			get
			{
				return "sqlserver.ual_instrument_called";
			}
		}

		// Token: 0x0601A31E RID: 107294 RVA: 0x00943AD0 File Offset: 0x00941CD0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RoleGuid = Guid.Parse(value);
				return;
			case 2:
				this.IpAddress = value;
				return;
			case 3:
				this.UserName = value;
				return;
			default:
				return;
			}
		}
	}
}
