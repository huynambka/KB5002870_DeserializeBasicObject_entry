using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A2A RID: 10794
	internal sealed class ReadOnlyRouteFail : SqlDenaliExtendedEvent
	{
		// Token: 0x17008207 RID: 33287
		// (get) Token: 0x0601A00B RID: 106507 RVA: 0x009406BF File Offset: 0x0093E8BF
		public override string EventName
		{
			get
			{
				return "sqlserver.read_only_route_fail";
			}
		}

		// Token: 0x0601A00C RID: 106508 RVA: 0x009406C6 File Offset: 0x0093E8C6
		public override void SetData(int id, string value)
		{
		}
	}
}
