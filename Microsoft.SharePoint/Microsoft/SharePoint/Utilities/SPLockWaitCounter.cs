using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020FA RID: 8442
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPLockWaitCounter : SPCallCounter
	{
		// Token: 0x17006352 RID: 25426
		// (get) Token: 0x06014B7B RID: 84859 RVA: 0x007FF997 File Offset: 0x007FDB97
		public override string Name
		{
			get
			{
				return SPLockWaitCounter.s_Name;
			}
		}

		// Token: 0x17006353 RID: 25427
		// (get) Token: 0x06014B7C RID: 84860 RVA: 0x007FF99E File Offset: 0x007FDB9E
		public string ValueFieldName
		{
			get
			{
				return "LockWaitCount";
			}
		}

		// Token: 0x17006354 RID: 25428
		// (get) Token: 0x06014B7D RID: 84861 RVA: 0x007FF9A5 File Offset: 0x007FDBA5
		public override string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPLockWaitCounterDescription", new object[0]);
			}
		}

		// Token: 0x06014B7E RID: 84862 RVA: 0x007FF9BC File Offset: 0x007FDBBC
		public SPLockWaitCounter(int maxValue)
			: base(maxValue)
		{
		}

		// Token: 0x06014B7F RID: 84863 RVA: 0x007FF9C5 File Offset: 0x007FDBC5
		public SPLockWaitCounter()
		{
		}

		// Token: 0x06014B80 RID: 84864 RVA: 0x007FF9D0 File Offset: 0x007FDBD0
		public static void IncrementValue(double duration, string lockName)
		{
			SPCallCounter.IncrementValue<SPLockWaitCounter>(new SPCallCounter.SPCallInfo
			{
				Duration = duration,
				Name = lockName
			}, "LockWait");
		}

		// Token: 0x17006355 RID: 25429
		// (get) Token: 0x06014B81 RID: 84865 RVA: 0x007FF9FC File Offset: 0x007FDBFC
		public override string Namespace
		{
			get
			{
				return "LockWait";
			}
		}

		// Token: 0x17006356 RID: 25430
		// (get) Token: 0x06014B82 RID: 84866 RVA: 0x007FFA04 File Offset: 0x007FDC04
		public override IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.LockWaitTotalDuration, base.TotalDuration),
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.LockWaitCount, base.Calls.Count)
				};
			}
		}

		// Token: 0x0400D7C8 RID: 55240
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPServiceCallCounterName", new object[0]);
	}
}
