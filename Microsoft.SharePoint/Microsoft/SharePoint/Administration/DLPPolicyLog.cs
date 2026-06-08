using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200008A RID: 138
	internal class DLPPolicyLog : SPSimpleUsageEvent
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x0007D958 File Offset: 0x0007BB58
		public DLPPolicyLog(Guid pIncidentId, string pCategoryIdentifiers, string pCustomData, string pInternalData, string pOperation)
		{
			this.IncidentId = pIncidentId;
			this.CategoryIdentifiers = pCategoryIdentifiers;
			this.CustomData = pCustomData;
			this.InternalData = pInternalData;
			this.Operation = pOperation;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0007D985 File Offset: 0x0007BB85
		internal DLPPolicyLog()
		{
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0007D990 File Offset: 0x0007BB90
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "IncidentId", this.IncidentId },
					{ "CategoryIdentifiers", this.CategoryIdentifiers },
					{ "CustomData", this.CustomData },
					{ "InternalData", this.InternalData },
					{ "Operation", this.Operation }
				};
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0007D9FE File Offset: 0x0007BBFE
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("DLPPolicyLog", this.PropertyDictionary);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0007DA10 File Offset: 0x0007BC10
		public static void WriteLog(Guid pIncidentId, string pCategoryIdentifiers, string pCustomData, string pInternalData, string pOperation)
		{
			SPSimpleUsageEventLog.WriteLog("DLPPolicyLog", new Dictionary<string, object>
			{
				{ "IncidentId", pIncidentId },
				{ "CategoryIdentifiers", pCategoryIdentifiers },
				{ "CustomData", pCustomData },
				{ "InternalData", pInternalData },
				{ "Operation", pOperation }
			});
		}

		// Token: 0x04000382 RID: 898
		internal Guid IncidentId;

		// Token: 0x04000383 RID: 899
		internal string CategoryIdentifiers;

		// Token: 0x04000384 RID: 900
		internal string CustomData;

		// Token: 0x04000385 RID: 901
		internal string InternalData;

		// Token: 0x04000386 RID: 902
		internal string Operation;
	}
}
