using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020F0 RID: 8432
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRequestUsageCounter : SPCallCounter
	{
		// Token: 0x17006301 RID: 25345
		// (get) Token: 0x06014ADC RID: 84700 RVA: 0x007FE179 File Offset: 0x007FC379
		public override string Name
		{
			get
			{
				return SPRequestUsageCounter.s_Name;
			}
		}

		// Token: 0x17006302 RID: 25346
		// (get) Token: 0x06014ADD RID: 84701 RVA: 0x007FE180 File Offset: 0x007FC380
		internal string ValueFieldName
		{
			get
			{
				return "SPRequestCount";
			}
		}

		// Token: 0x17006303 RID: 25347
		// (get) Token: 0x06014ADE RID: 84702 RVA: 0x007FE187 File Offset: 0x007FC387
		public override string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPRequestUsageCounterDescription", new object[0]);
			}
		}

		// Token: 0x06014ADF RID: 84703 RVA: 0x007FE19E File Offset: 0x007FC39E
		public SPRequestUsageCounter(int maxValue)
			: base(maxValue)
		{
		}

		// Token: 0x06014AE0 RID: 84704 RVA: 0x007FE1A7 File Offset: 0x007FC3A7
		public SPRequestUsageCounter()
		{
		}

		// Token: 0x06014AE1 RID: 84705 RVA: 0x007FE1B0 File Offset: 0x007FC3B0
		internal static void IncrementValue(SPRequest request)
		{
			if (request == null)
			{
				return;
			}
			SPCallCounter.SPCallInfo spcallInfo = new SPCallCounter.SPCallInfo();
			if (!string.IsNullOrEmpty(request.m_Name))
			{
				spcallInfo.Name = request.m_Name;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("Name: {0}", request.m_Name);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("AllocationId: {0}", request.m_AllocationId);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("AllowCleanupWhenThreadEnds: {0}", request.m_AllowCleanupWhenThreadEnds);
			stringBuilder.AppendLine();
			spcallInfo.Details = stringBuilder.ToString();
			spcallInfo.Value = string.Empty;
			SPCallCounter.IncrementValue<SPRequestUsageCounter>(spcallInfo, "SPRequest");
		}

		// Token: 0x17006304 RID: 25348
		// (get) Token: 0x06014AE2 RID: 84706 RVA: 0x007FE25D File Offset: 0x007FC45D
		public override string Namespace
		{
			get
			{
				return "SPRequest";
			}
		}

		// Token: 0x17006305 RID: 25349
		// (get) Token: 0x06014AE3 RID: 84707 RVA: 0x007FE264 File Offset: 0x007FC464
		public override IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPRequestCount, base.Calls.Count)
				};
			}
		}

		// Token: 0x0400D78C RID: 55180
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPRequestUsageCounterName", new object[0]);
	}
}
