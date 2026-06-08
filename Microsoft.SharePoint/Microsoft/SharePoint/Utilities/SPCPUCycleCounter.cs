using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200201D RID: 8221
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCPUCycleCounter : ISPRTScopedPerformanceMonitor, ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
	{
		// Token: 0x17006162 RID: 24930
		// (get) Token: 0x06014425 RID: 82981 RVA: 0x007D5679 File Offset: 0x007D3879
		internal SPCPUCycleData DefaultData
		{
			get
			{
				return this.m_DefaultData;
			}
		}

		// Token: 0x17006163 RID: 24931
		// (get) Token: 0x06014426 RID: 82982 RVA: 0x007D5681 File Offset: 0x007D3881
		public string Name
		{
			get
			{
				return SPCPUCycleCounter.s_Name;
			}
		}

		// Token: 0x17006164 RID: 24932
		// (get) Token: 0x06014427 RID: 82983 RVA: 0x007D5688 File Offset: 0x007D3888
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPCPUCycleCounterDescription", new object[0]);
			}
		}

		// Token: 0x17006165 RID: 24933
		// (get) Token: 0x06014428 RID: 82984 RVA: 0x007D569F File Offset: 0x007D389F
		public object Value
		{
			get
			{
				return this.m_TotalCycles;
			}
		}

		// Token: 0x17006166 RID: 24934
		// (get) Token: 0x06014429 RID: 82985 RVA: 0x007D56AC File Offset: 0x007D38AC
		public string ValueFieldName
		{
			get
			{
				return "CpuCycles";
			}
		}

		// Token: 0x17006167 RID: 24935
		// (get) Token: 0x0601442A RID: 82986 RVA: 0x007D56B3 File Offset: 0x007D38B3
		public object ValueInMS
		{
			get
			{
				return CpuFrequency.MillisecondsFromCycles(this.m_TotalCycles);
			}
		}

		// Token: 0x17006168 RID: 24936
		// (get) Token: 0x0601442B RID: 82987 RVA: 0x007D56C5 File Offset: 0x007D38C5
		public bool ValueIsExcessive
		{
			get
			{
				return this.m_TotalCycles > this.m_MaxValue;
			}
		}

		// Token: 0x17006169 RID: 24937
		// (get) Token: 0x0601442C RID: 82988 RVA: 0x007D56D5 File Offset: 0x007D38D5
		bool ISPRTScopedPerformanceMonitor.ValueIsEgregious
		{
			get
			{
				return this.m_TotalCycles > Math.Max(250L, this.m_MaxValue * 5L);
			}
		}

		// Token: 0x0601442D RID: 82989 RVA: 0x007D56F3 File Offset: 0x007D38F3
		public string RenderValueForWeb()
		{
			return this.Value.ToString();
		}

		// Token: 0x1700616A RID: 24938
		// (get) Token: 0x0601442E RID: 82990 RVA: 0x007D5700 File Offset: 0x007D3900
		// (set) Token: 0x0601442F RID: 82991 RVA: 0x007D5708 File Offset: 0x007D3908
		internal SPMonitoredScope OwnerScope
		{
			get
			{
				return this.m_Scope;
			}
			set
			{
				if (this.m_Scope == null)
				{
					this.m_Scope = value;
					return;
				}
				if (value == null)
				{
					this.m_Scope = value;
					return;
				}
				ULS.SendTraceTag(594335693U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This CPU counter has already an owner scope : {0}. Owner Scope can only be set once, it is wrong to reuse this counter with other monitored scope: {1}", new object[]
				{
					string.Format("(Name={0}, ScopeId={1})", this.m_Scope.Name, this.m_Scope.ScopeId),
					string.Format("(Name={0}, ScopeId={1})", value.Name, value.ScopeId)
				});
			}
		}

		// Token: 0x06014430 RID: 82992 RVA: 0x007D5794 File Offset: 0x007D3994
		public void IncrementCycles(long cycles)
		{
			Interlocked.Add(ref this.m_TotalCycles, cycles);
		}

		// Token: 0x06014431 RID: 82993 RVA: 0x007D57A3 File Offset: 0x007D39A3
		public static long CyclesFromMilliseconds(long ms)
		{
			return CpuFrequency.CyclesFromMilliseconds(ms);
		}

		// Token: 0x06014432 RID: 82994 RVA: 0x007D57AB File Offset: 0x007D39AB
		public static long MillisecondsFromCycles(long cycles)
		{
			return CpuFrequency.MillisecondsFromCycles(cycles);
		}

		// Token: 0x1700616B RID: 24939
		// (get) Token: 0x06014433 RID: 82995 RVA: 0x007D57B4 File Offset: 0x007D39B4
		public IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>("CPUCycles", this.Value),
					new KeyValuePair<string, object>("CPUDuration", this.ValueInMS)
				};
			}
		}

		// Token: 0x1700616C RID: 24940
		// (get) Token: 0x06014434 RID: 82996 RVA: 0x007D57F4 File Offset: 0x007D39F4
		public string Namespace
		{
			get
			{
				return "CPU";
			}
		}

		// Token: 0x06014435 RID: 82997 RVA: 0x007D57FB File Offset: 0x007D39FB
		public SPCPUCycleCounter()
			: this(long.MaxValue)
		{
		}

		// Token: 0x06014436 RID: 82998 RVA: 0x007D580C File Offset: 0x007D3A0C
		public SPCPUCycleCounter(long maxValue)
		{
			this.m_MaxValue = maxValue;
			this.m_DefaultData = new SPCPUCycleData(this);
		}

		// Token: 0x06014437 RID: 82999 RVA: 0x007D5827 File Offset: 0x007D3A27
		public void Dispose()
		{
			this.m_DefaultData.Dispose(false);
		}

		// Token: 0x0400D418 RID: 54296
		private long m_MaxValue;

		// Token: 0x0400D419 RID: 54297
		private long m_TotalCycles;

		// Token: 0x0400D41A RID: 54298
		private SPCPUCycleData m_DefaultData;

		// Token: 0x0400D41B RID: 54299
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPCPUCycleCounterName", new object[0]);

		// Token: 0x0400D41C RID: 54300
		private SPMonitoredScope m_Scope;
	}
}
