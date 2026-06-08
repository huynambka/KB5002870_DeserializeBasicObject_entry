using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020D7 RID: 8407
	internal static class DMVSTOREPROCEDURES
	{
		// Token: 0x06014A14 RID: 84500 RVA: 0x007FC3BF File Offset: 0x007FA5BF
		public static string GetStoreProcedureName(DMVSTOREPROCEDURES.DMVQUERYENUM query)
		{
			return DMVSTOREPROCEDURES.STOREPROCEDURES[(int)query];
		}

		// Token: 0x0400D74D RID: 55117
		private static string[] STOREPROCEDURES = new string[] { "dbo.proc_GetIntensiveIOQuery" };

		// Token: 0x020020D8 RID: 8408
		public enum DMVQUERYENUM
		{
			// Token: 0x0400D74F RID: 55119
			GETTOPIOQUERY
		}
	}
}
