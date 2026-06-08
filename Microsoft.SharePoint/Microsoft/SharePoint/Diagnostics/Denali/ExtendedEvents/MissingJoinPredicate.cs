using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C2 RID: 10690
	internal sealed class MissingJoinPredicate : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FBD RID: 32701
		// (get) Token: 0x06019B0F RID: 105231 RVA: 0x0093B28F File Offset: 0x0093948F
		public override string EventName
		{
			get
			{
				return "sqlserver.missing_join_predicate";
			}
		}

		// Token: 0x06019B10 RID: 105232 RVA: 0x0093B296 File Offset: 0x00939496
		public override void SetData(int id, string value)
		{
		}
	}
}
