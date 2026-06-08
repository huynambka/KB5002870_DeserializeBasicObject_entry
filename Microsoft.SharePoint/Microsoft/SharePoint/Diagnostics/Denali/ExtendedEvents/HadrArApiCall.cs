using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200292B RID: 10539
	internal sealed class HadrArApiCall : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B6C RID: 31596
		// (get) Token: 0x060191D6 RID: 102870 RVA: 0x009312B2 File Offset: 0x0092F4B2
		// (set) Token: 0x060191D7 RID: 102871 RVA: 0x009312BA File Offset: 0x0092F4BA
		public bool IsEntering { get; set; }

		// Token: 0x17007B6D RID: 31597
		// (get) Token: 0x060191D8 RID: 102872 RVA: 0x009312C3 File Offset: 0x0092F4C3
		// (set) Token: 0x060191D9 RID: 102873 RVA: 0x009312CB File Offset: 0x0092F4CB
		public string ApiName { get; set; }

		// Token: 0x17007B6E RID: 31598
		// (get) Token: 0x060191DA RID: 102874 RVA: 0x009312D4 File Offset: 0x0092F4D4
		// (set) Token: 0x060191DB RID: 102875 RVA: 0x009312DC File Offset: 0x0092F4DC
		public string IdOrName { get; set; }

		// Token: 0x17007B6F RID: 31599
		// (get) Token: 0x060191DC RID: 102876 RVA: 0x009312E5 File Offset: 0x0092F4E5
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_ar_api_call";
			}
		}

		// Token: 0x060191DD RID: 102877 RVA: 0x009312EC File Offset: 0x0092F4EC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.IsEntering = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ApiName = value;
				return;
			case 2:
				this.IdOrName = value;
				return;
			default:
				return;
			}
		}
	}
}
