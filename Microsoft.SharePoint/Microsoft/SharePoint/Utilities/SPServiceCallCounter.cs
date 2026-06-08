using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020EE RID: 8430
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceCallCounter : SPCallCounter
	{
		// Token: 0x170062F5 RID: 25333
		// (get) Token: 0x06014AC5 RID: 84677 RVA: 0x007FDF7C File Offset: 0x007FC17C
		public override string Name
		{
			get
			{
				return SPServiceCallCounter.s_Name;
			}
		}

		// Token: 0x170062F6 RID: 25334
		// (get) Token: 0x06014AC6 RID: 84678 RVA: 0x007FDF83 File Offset: 0x007FC183
		public string ValueFieldName
		{
			get
			{
				return "ServiceCallCount";
			}
		}

		// Token: 0x170062F7 RID: 25335
		// (get) Token: 0x06014AC7 RID: 84679 RVA: 0x007FDF8A File Offset: 0x007FC18A
		public override string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPServiceCallCounterDescription", new object[0]);
			}
		}

		// Token: 0x06014AC8 RID: 84680 RVA: 0x007FDFA1 File Offset: 0x007FC1A1
		public SPServiceCallCounter(int maxValue)
			: base(maxValue)
		{
		}

		// Token: 0x06014AC9 RID: 84681 RVA: 0x007FDFAA File Offset: 0x007FC1AA
		public SPServiceCallCounter()
		{
		}

		// Token: 0x06014ACA RID: 84682 RVA: 0x007FDFB4 File Offset: 0x007FC1B4
		public static void IncrementValue(SPMonitoredScope scope)
		{
			if (scope == null)
			{
				return;
			}
			SPCallCounter.SPCallInfo spcallInfo = new SPCallCounter.SPCallInfo();
			if (!string.IsNullOrEmpty(scope.Name))
			{
				spcallInfo.Name = scope.Name;
			}
			spcallInfo.Duration = (double)scope.m_ExecutionTime.Value;
			spcallInfo.Value = scope.m_ExecutionTime.RenderValueForWeb();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("Name: {0}", scope.Name);
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat("Duration: {0}", spcallInfo.Value);
			stringBuilder.AppendLine();
			spcallInfo.Details = stringBuilder.ToString();
			SPCallCounter.IncrementValue<SPServiceCallCounter>(spcallInfo, "ServiceCall");
		}

		// Token: 0x170062F8 RID: 25336
		// (get) Token: 0x06014ACB RID: 84683 RVA: 0x007FE05A File Offset: 0x007FC25A
		public override string Namespace
		{
			get
			{
				return "ServiceCall";
			}
		}

		// Token: 0x170062F9 RID: 25337
		// (get) Token: 0x06014ACC RID: 84684 RVA: 0x007FE064 File Offset: 0x007FC264
		public override IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.ServiceCallTotalDuration, base.TotalDuration),
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.ServiceCallCount, base.Calls.Count)
				};
			}
		}

		// Token: 0x0400D788 RID: 55176
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPServiceCallCounterName", new object[0]);
	}
}
