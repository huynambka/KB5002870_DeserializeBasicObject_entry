using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A0 RID: 160
	internal class SiteSubscriptionPropertyUsageLog : SPSimpleUsageEvent
	{
		// Token: 0x060004D5 RID: 1237 RVA: 0x000808BC File Offset: 0x0007EABC
		public SiteSubscriptionPropertyUsageLog(long pUserId, string pPropertyName, string pPropertyOldValue, string pPropertyNewValue, string pProcessName, long pProcessId, int pOperationType, int pTargetStore)
		{
			this.UserId = pUserId;
			this.PropertyName = pPropertyName;
			this.PropertyOldValue = pPropertyOldValue;
			this.PropertyNewValue = pPropertyNewValue;
			this.ProcessName = pProcessName;
			this.ProcessId = pProcessId;
			this.OperationType = pOperationType;
			this.TargetStore = pTargetStore;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0008090C File Offset: 0x0007EB0C
		internal SiteSubscriptionPropertyUsageLog()
		{
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00080914 File Offset: 0x0007EB14
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "UserId", this.UserId },
					{ "PropertyName", this.PropertyName },
					{ "PropertyOldValue", this.PropertyOldValue },
					{ "PropertyNewValue", this.PropertyNewValue },
					{ "ProcessName", this.ProcessName },
					{ "ProcessId", this.ProcessId },
					{ "OperationType", this.OperationType },
					{ "TargetStore", this.TargetStore }
				};
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000809C4 File Offset: 0x0007EBC4
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SiteSubscriptionPropertyUsageLog", this.PropertyDictionary);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000809D8 File Offset: 0x0007EBD8
		public static void WriteLog(long pUserId, string pPropertyName, string pPropertyOldValue, string pPropertyNewValue, string pProcessName, long pProcessId, int pOperationType, int pTargetStore)
		{
			SPSimpleUsageEventLog.WriteLog("SiteSubscriptionPropertyUsageLog", new Dictionary<string, object>
			{
				{ "UserId", pUserId },
				{ "PropertyName", pPropertyName },
				{ "PropertyOldValue", pPropertyOldValue },
				{ "PropertyNewValue", pPropertyNewValue },
				{ "ProcessName", pProcessName },
				{ "ProcessId", pProcessId },
				{ "OperationType", pOperationType },
				{ "TargetStore", pTargetStore }
			});
		}

		// Token: 0x04000464 RID: 1124
		internal long UserId;

		// Token: 0x04000465 RID: 1125
		internal string PropertyName;

		// Token: 0x04000466 RID: 1126
		internal string PropertyOldValue;

		// Token: 0x04000467 RID: 1127
		internal string PropertyNewValue;

		// Token: 0x04000468 RID: 1128
		internal string ProcessName;

		// Token: 0x04000469 RID: 1129
		internal long ProcessId;

		// Token: 0x0400046A RID: 1130
		internal int OperationType;

		// Token: 0x0400046B RID: 1131
		internal int TargetStore;
	}
}
