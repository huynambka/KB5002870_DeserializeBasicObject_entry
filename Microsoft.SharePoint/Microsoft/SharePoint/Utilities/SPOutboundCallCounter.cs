using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200208A RID: 8330
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPOutboundCallCounter : SPCallCounter
	{
		// Token: 0x060147A7 RID: 83879 RVA: 0x007ED8DD File Offset: 0x007EBADD
		public SPOutboundCallCounter(int maxValue)
			: base(maxValue)
		{
		}

		// Token: 0x060147A8 RID: 83880 RVA: 0x007ED8E6 File Offset: 0x007EBAE6
		public SPOutboundCallCounter()
			: base(15)
		{
		}

		// Token: 0x17006237 RID: 25143
		// (get) Token: 0x060147A9 RID: 83881 RVA: 0x007ED8F0 File Offset: 0x007EBAF0
		public override string Name
		{
			get
			{
				return SPOutboundCallCounter.s_Name;
			}
		}

		// Token: 0x17006238 RID: 25144
		// (get) Token: 0x060147AA RID: 83882 RVA: 0x007ED8F7 File Offset: 0x007EBAF7
		public string ValueFieldName
		{
			get
			{
				return "OutboundCallCount";
			}
		}

		// Token: 0x17006239 RID: 25145
		// (get) Token: 0x060147AB RID: 83883 RVA: 0x007ED8FE File Offset: 0x007EBAFE
		public override string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPOutboundCallCounterDescription", new object[0]);
			}
		}

		// Token: 0x1700623A RID: 25146
		// (get) Token: 0x060147AC RID: 83884 RVA: 0x007ED915 File Offset: 0x007EBB15
		internal bool Enabled
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableOutboundCallCounter);
			}
		}

		// Token: 0x060147AD RID: 83885 RVA: 0x007ED924 File Offset: 0x007EBB24
		public static void IncrementValue(string name, long duration, bool excludeFromTotal)
		{
			SPCallCounter.SPCallInfo spcallInfo = new SPCallCounter.SPCallInfo
			{
				Name = name,
				Duration = (double)duration,
				ExcludeFromTotal = excludeFromTotal
			};
			SPCallCounter.IncrementValue<SPOutboundCallCounter>(spcallInfo, "OutboundCall");
		}

		// Token: 0x1700623B RID: 25147
		// (get) Token: 0x060147AE RID: 83886 RVA: 0x007ED95A File Offset: 0x007EBB5A
		public override string Namespace
		{
			get
			{
				return "OutboundCall";
			}
		}

		// Token: 0x1700623C RID: 25148
		// (get) Token: 0x060147AF RID: 83887 RVA: 0x007ED964 File Offset: 0x007EBB64
		public override IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.OutboundCallTotalCount, base.TotalDuration),
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.OutboundCallTotalDuration, base.Calls.Count)
				};
			}
		}

		// Token: 0x0400D61F RID: 54815
		private const int MaxCallsThreshold = 15;

		// Token: 0x0400D620 RID: 54816
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPOutboundCallCounterName", new object[0]);
	}
}
