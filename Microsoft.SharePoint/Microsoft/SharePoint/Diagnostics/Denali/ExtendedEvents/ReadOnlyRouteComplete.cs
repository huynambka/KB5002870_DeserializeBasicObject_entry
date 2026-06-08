using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A29 RID: 10793
	internal sealed class ReadOnlyRouteComplete : SqlDenaliExtendedEvent
	{
		// Token: 0x17008204 RID: 33284
		// (get) Token: 0x0601A004 RID: 106500 RVA: 0x00940655 File Offset: 0x0093E855
		// (set) Token: 0x0601A005 RID: 106501 RVA: 0x0094065D File Offset: 0x0093E85D
		public ushort RoutePort { get; set; }

		// Token: 0x17008205 RID: 33285
		// (get) Token: 0x0601A006 RID: 106502 RVA: 0x00940666 File Offset: 0x0093E866
		// (set) Token: 0x0601A007 RID: 106503 RVA: 0x0094066E File Offset: 0x0093E86E
		public string RouteServerName { get; set; }

		// Token: 0x17008206 RID: 33286
		// (get) Token: 0x0601A008 RID: 106504 RVA: 0x00940677 File Offset: 0x0093E877
		public override string EventName
		{
			get
			{
				return "sqlserver.read_only_route_complete";
			}
		}

		// Token: 0x0601A009 RID: 106505 RVA: 0x00940680 File Offset: 0x0093E880
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RoutePort = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RouteServerName = value;
				return;
			default:
				return;
			}
		}
	}
}
