using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002926 RID: 10534
	internal sealed class HadrAgDatabaseApiCall : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B57 RID: 31575
		// (get) Token: 0x060191A7 RID: 102823 RVA: 0x00930FC7 File Offset: 0x0092F1C7
		// (set) Token: 0x060191A8 RID: 102824 RVA: 0x00930FCF File Offset: 0x0092F1CF
		public bool IsEntering { get; set; }

		// Token: 0x17007B58 RID: 31576
		// (get) Token: 0x060191A9 RID: 102825 RVA: 0x00930FD8 File Offset: 0x0092F1D8
		// (set) Token: 0x060191AA RID: 102826 RVA: 0x00930FE0 File Offset: 0x0092F1E0
		public string ApiName { get; set; }

		// Token: 0x17007B59 RID: 31577
		// (get) Token: 0x060191AB RID: 102827 RVA: 0x00930FE9 File Offset: 0x0092F1E9
		// (set) Token: 0x060191AC RID: 102828 RVA: 0x00930FF1 File Offset: 0x0092F1F1
		public string AgName { get; set; }

		// Token: 0x17007B5A RID: 31578
		// (get) Token: 0x060191AD RID: 102829 RVA: 0x00930FFA File Offset: 0x0092F1FA
		// (set) Token: 0x060191AE RID: 102830 RVA: 0x00931002 File Offset: 0x0092F202
		public string DbName { get; set; }

		// Token: 0x17007B5B RID: 31579
		// (get) Token: 0x060191AF RID: 102831 RVA: 0x0093100B File Offset: 0x0092F20B
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_ag_database_api_call";
			}
		}

		// Token: 0x060191B0 RID: 102832 RVA: 0x00931014 File Offset: 0x0092F214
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
				this.AgName = value;
				return;
			case 3:
				this.DbName = value;
				return;
			default:
				return;
			}
		}
	}
}
