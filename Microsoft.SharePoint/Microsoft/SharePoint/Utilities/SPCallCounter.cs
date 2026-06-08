using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002088 RID: 8328
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPCallCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
	{
		// Token: 0x17006227 RID: 25127
		// (get) Token: 0x06014787 RID: 83847
		public abstract string Name { get; }

		// Token: 0x17006228 RID: 25128
		// (get) Token: 0x06014788 RID: 83848
		public abstract string Description { get; }

		// Token: 0x17006229 RID: 25129
		// (get) Token: 0x06014789 RID: 83849 RVA: 0x007ED38F File Offset: 0x007EB58F
		public virtual object Value
		{
			get
			{
				return this.m_NumOfCalls;
			}
		}

		// Token: 0x1700622A RID: 25130
		// (get) Token: 0x0601478A RID: 83850 RVA: 0x007ED39C File Offset: 0x007EB59C
		public bool ValueIsExcessive
		{
			get
			{
				return this.m_NumOfCalls > this.m_MaxValue;
			}
		}

		// Token: 0x1700622B RID: 25131
		// (get) Token: 0x0601478B RID: 83851 RVA: 0x007ED3AC File Offset: 0x007EB5AC
		internal IProducerConsumerCollection<SPCallCounter.SPCallInfo> Calls
		{
			get
			{
				if (this.m_CallInfos == null)
				{
					this.m_CallInfos = new ConcurrentQueue<SPCallCounter.SPCallInfo>();
				}
				return this.m_CallInfos;
			}
		}

		// Token: 0x1700622C RID: 25132
		// (get) Token: 0x0601478C RID: 83852 RVA: 0x007ED3C7 File Offset: 0x007EB5C7
		internal long TotalDuration
		{
			get
			{
				return this.m_TotalDuration;
			}
		}

		// Token: 0x1700622D RID: 25133
		// (get) Token: 0x0601478D RID: 83853 RVA: 0x007ED3D0 File Offset: 0x007EB5D0
		internal string SlowestCallName
		{
			get
			{
				SPCallCounter.SPCallInfo slowestCall = this.m_SlowestCall;
				if (slowestCall == null)
				{
					return string.Empty;
				}
				return slowestCall.Name;
			}
		}

		// Token: 0x1700622E RID: 25134
		// (get) Token: 0x0601478E RID: 83854 RVA: 0x007ED3F8 File Offset: 0x007EB5F8
		internal long SlowestCallDuration
		{
			get
			{
				SPCallCounter.SPCallInfo slowestCall = this.m_SlowestCall;
				if (slowestCall == null)
				{
					return 0L;
				}
				return (long)slowestCall.Duration;
			}
		}

		// Token: 0x0601478F RID: 83855 RVA: 0x007ED41B File Offset: 0x007EB61B
		protected SPCallCounter()
			: this(1)
		{
		}

		// Token: 0x06014790 RID: 83856 RVA: 0x007ED424 File Offset: 0x007EB624
		protected SPCallCounter(int maxValue)
		{
			this.m_MaxValue = maxValue;
		}

		// Token: 0x06014791 RID: 83857 RVA: 0x007ED433 File Offset: 0x007EB633
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06014792 RID: 83858 RVA: 0x007ED43C File Offset: 0x007EB63C
		protected virtual void Dispose(bool disposed)
		{
		}

		// Token: 0x06014793 RID: 83859 RVA: 0x007ED440 File Offset: 0x007EB640
		public string RenderValueForWeb()
		{
			if (this.Calls.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<table>");
			foreach (SPCallCounter.SPCallInfo spcallInfo in this.Calls)
			{
				SPCallCounter.RenderPopupLink(ref stringBuilder, spcallInfo.Name, spcallInfo.Value.ToString(), this.Description, SPResource.GetString(SPGlobal.ServerCulture, "DevDashPopupDetailsSectionTitle", new object[0]), spcallInfo.Details, spcallInfo.CallStack, string.Empty, string.Empty);
			}
			stringBuilder.Append("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x1700622F RID: 25135
		// (get) Token: 0x06014794 RID: 83860
		public abstract string Namespace { get; }

		// Token: 0x17006230 RID: 25136
		// (get) Token: 0x06014795 RID: 83861
		public abstract IList<KeyValuePair<string, object>> NameValuePairs { get; }

		// Token: 0x06014796 RID: 83862 RVA: 0x007ED508 File Offset: 0x007EB708
		internal static void RenderPopupLink(ref StringBuilder sb, string linkText, string linkValue, string linkDescription, string popupTextTitle, string popupText, string popupCallstack, string thirdBoxTitle, string thirdBoxText)
		{
			sb.AppendLine("<tr><td>");
			sb.AppendLine("<a href=\"javascript:\"");
			sb.AppendFormat("onclick=\"SetSqlWindowText('{0}','{1}','{2}','{3}','{4}','{5}');", new object[]
			{
				SPEncode.ScriptEncode(SPEncode.HtmlEncode(popupTextTitle)),
				SPEncode.ScriptEncode(popupText),
				SPEncode.ScriptEncode(SPEncode.HtmlEncode(SPResource.GetString(SPGlobal.ServerCulture, "DevDashSqlCallstackTitle", new object[0]))),
				SPEncode.ScriptEncode(popupCallstack),
				SPEncode.ScriptEncode(SPEncode.HtmlEncode(thirdBoxTitle)),
				SPEncode.ScriptEncode(thirdBoxText)
			});
			sb.AppendLine();
			sb.AppendLine("return false;\">");
			sb.AppendFormat("{0}</a>", SPEncode.HtmlEncode(linkText));
			sb.AppendLine("</td><td nowrap>");
			sb.AppendFormat("<span title=\"{0}\">", SPEncode.HtmlEncode(linkDescription));
			sb.Append(SPEncode.HtmlEncode(linkValue));
			sb.AppendLine("</span>");
			sb.AppendLine("</td></tr>");
		}

		// Token: 0x06014797 RID: 83863 RVA: 0x007ED614 File Offset: 0x007EB814
		internal static void IncrementValue<T>(SPCallCounter.SPCallInfo info, string counterNamespace) where T : SPCallCounter
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(5646081U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Allocation recorded from {1} at: ({0})", new object[]
				{
					info.CallStack,
					typeof(T)
				});
			}
			SPCallCounter.RecordAllocation<T>(info, counterNamespace);
			SPCallCounter.IncrementValue<T>(SPMonitoredScope.Current, info);
		}

		// Token: 0x06014798 RID: 83864 RVA: 0x007ED67C File Offset: 0x007EB87C
		private static void IncrementValue<T>(SPMonitoredScope scope, SPCallCounter.SPCallInfo info) where T : SPCallCounter
		{
			while (scope != null)
			{
				T monitor = scope.GetMonitor<T>();
				if (monitor != null)
				{
					monitor.UpdateCallCounter(info);
				}
				scope = scope.Parent;
			}
		}

		// Token: 0x06014799 RID: 83865 RVA: 0x007ED6B4 File Offset: 0x007EB8B4
		private void UpdateCallCounter(SPCallCounter.SPCallInfo info)
		{
			if (this.Calls.Count < 100)
			{
				this.Calls.TryAdd(info);
			}
			Interlocked.Increment(ref this.m_NumOfCalls);
			if (!info.ExcludeFromTotal)
			{
				Interlocked.Add(ref this.m_TotalDuration, (long)info.Duration);
			}
			SPCallCounter.SPCallInfo slowestCall = this.m_SlowestCall;
			if (slowestCall == null || (slowestCall != null && slowestCall.Duration < info.Duration))
			{
				this.m_SlowestCall = info;
			}
		}

		// Token: 0x0601479A RID: 83866 RVA: 0x007ED72C File Offset: 0x007EB92C
		private static void RecordAllocation<T>(SPCallCounter.SPCallInfo info, string counterNamespace)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose) && DeveloperDashboard.IsEnabled)
			{
				info.m_StackTrace = new StackTrace(4);
			}
			string text = info.Name;
			int num = 256 - counterNamespace.Length - "CallStack".Length;
			if (text.Length > num)
			{
				text = text.Substring(0, 256 - num);
			}
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			long num2 = 0L;
			if (spmonitoredScope != null)
			{
				num2 = spmonitoredScope.ScopeId;
			}
			if (typeof(T) != typeof(SPRequestUsageCounter))
			{
				SPDiagnosticsEventProvider.Local.WriteSPDiagnosticData(num2, DiagnosticsDataNamespaceFactory.BuildName(counterNamespace, new string[] { info.Name, "Duration" }), info.Duration);
			}
			if (info.CallStack != null)
			{
				SPDiagnosticsEventProvider.Local.WriteSPDiagnosticData(num2, DiagnosticsDataNamespaceFactory.BuildName(counterNamespace, new string[] { info.Name, "CallStack" }), info.CallStack);
			}
		}

		// Token: 0x0400D613 RID: 54803
		internal const int s_MaxNumOfCallsLogged = 100;

		// Token: 0x0400D614 RID: 54804
		private int m_MaxValue;

		// Token: 0x0400D615 RID: 54805
		private int m_NumOfCalls;

		// Token: 0x0400D616 RID: 54806
		private long m_TotalDuration;

		// Token: 0x0400D617 RID: 54807
		private volatile SPCallCounter.SPCallInfo m_SlowestCall;

		// Token: 0x0400D618 RID: 54808
		private ConcurrentQueue<SPCallCounter.SPCallInfo> m_CallInfos;

		// Token: 0x02002089 RID: 8329
		internal class SPCallInfo
		{
			// Token: 0x17006231 RID: 25137
			// (get) Token: 0x0601479B RID: 83867 RVA: 0x007ED834 File Offset: 0x007EBA34
			public string CallStack
			{
				get
				{
					if (this.m_StackTrace == null)
					{
						return string.Empty;
					}
					return this.m_StackTrace.ToString();
				}
			}

			// Token: 0x17006232 RID: 25138
			// (get) Token: 0x0601479C RID: 83868 RVA: 0x007ED84F File Offset: 0x007EBA4F
			// (set) Token: 0x0601479D RID: 83869 RVA: 0x007ED857 File Offset: 0x007EBA57
			public string Name { get; set; }

			// Token: 0x17006233 RID: 25139
			// (get) Token: 0x0601479E RID: 83870 RVA: 0x007ED860 File Offset: 0x007EBA60
			// (set) Token: 0x0601479F RID: 83871 RVA: 0x007ED868 File Offset: 0x007EBA68
			public object Value { get; set; }

			// Token: 0x17006234 RID: 25140
			// (get) Token: 0x060147A0 RID: 83872 RVA: 0x007ED871 File Offset: 0x007EBA71
			// (set) Token: 0x060147A1 RID: 83873 RVA: 0x007ED879 File Offset: 0x007EBA79
			public string Details { get; set; }

			// Token: 0x17006235 RID: 25141
			// (get) Token: 0x060147A2 RID: 83874 RVA: 0x007ED882 File Offset: 0x007EBA82
			// (set) Token: 0x060147A3 RID: 83875 RVA: 0x007ED88A File Offset: 0x007EBA8A
			public double Duration { get; set; }

			// Token: 0x17006236 RID: 25142
			// (get) Token: 0x060147A4 RID: 83876 RVA: 0x007ED893 File Offset: 0x007EBA93
			// (set) Token: 0x060147A5 RID: 83877 RVA: 0x007ED89B File Offset: 0x007EBA9B
			public bool ExcludeFromTotal { get; set; }

			// Token: 0x060147A6 RID: 83878 RVA: 0x007ED8A4 File Offset: 0x007EBAA4
			public SPCallInfo()
			{
				this.Name = "Call";
				this.Value = (this.Details = string.Empty);
				this.ExcludeFromTotal = false;
			}

			// Token: 0x0400D619 RID: 54809
			public StackTrace m_StackTrace;
		}
	}
}
