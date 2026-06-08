using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A6C RID: 10860
	internal sealed class UnprepareSql : SqlDenaliExtendedEvent
	{
		// Token: 0x17008373 RID: 33651
		// (get) Token: 0x0601A325 RID: 107301 RVA: 0x00943B67 File Offset: 0x00941D67
		// (set) Token: 0x0601A326 RID: 107302 RVA: 0x00943B6F File Offset: 0x00941D6F
		public int StatementHandle { get; set; }

		// Token: 0x17008374 RID: 33652
		// (get) Token: 0x0601A327 RID: 107303 RVA: 0x00943B78 File Offset: 0x00941D78
		public override string EventName
		{
			get
			{
				return "sqlserver.unprepare_sql";
			}
		}

		// Token: 0x0601A328 RID: 107304 RVA: 0x00943B80 File Offset: 0x00941D80
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.StatementHandle = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
