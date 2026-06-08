using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020ED RID: 8429
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPExecutionTimeCounter : ISPRTScopedPerformanceMonitor, ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
	{
		// Token: 0x170062EA RID: 25322
		// (get) Token: 0x06014AB3 RID: 84659 RVA: 0x007FDDE4 File Offset: 0x007FBFE4
		public string Name
		{
			get
			{
				return SPExecutionTimeCounter.s_Name;
			}
		}

		// Token: 0x170062EB RID: 25323
		// (get) Token: 0x06014AB4 RID: 84660 RVA: 0x007FDDEB File Offset: 0x007FBFEB
		public object Value
		{
			get
			{
				return (double)this.m_Stopwatch.ElapsedTicks / SPExecutionTimeCounter.s_TicksPerMillisecond;
			}
		}

		// Token: 0x170062EC RID: 25324
		// (get) Token: 0x06014AB5 RID: 84661 RVA: 0x007FDE04 File Offset: 0x007FC004
		public TimeSpan ElapsedTime
		{
			get
			{
				return this.m_Stopwatch.Elapsed;
			}
		}

		// Token: 0x170062ED RID: 25325
		// (get) Token: 0x06014AB6 RID: 84662 RVA: 0x007FDE11 File Offset: 0x007FC011
		public DateTime StartTime
		{
			get
			{
				return this.m_StartTime.ToLocalTime();
			}
		}

		// Token: 0x170062EE RID: 25326
		// (get) Token: 0x06014AB7 RID: 84663 RVA: 0x007FDE1E File Offset: 0x007FC01E
		public DateTime EndTime
		{
			get
			{
				return this.m_StartTime + this.ElapsedTime;
			}
		}

		// Token: 0x170062EF RID: 25327
		// (get) Token: 0x06014AB8 RID: 84664 RVA: 0x007FDE31 File Offset: 0x007FC031
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPExecutionTimeCounterDescription", new object[0]);
			}
		}

		// Token: 0x170062F0 RID: 25328
		// (get) Token: 0x06014AB9 RID: 84665 RVA: 0x007FDE48 File Offset: 0x007FC048
		public bool ValueIsExcessive
		{
			get
			{
				return this.m_Stopwatch.ElapsedMilliseconds > (long)((ulong)this.m_MaxValue);
			}
		}

		// Token: 0x170062F1 RID: 25329
		// (get) Token: 0x06014ABA RID: 84666 RVA: 0x007FDE5E File Offset: 0x007FC05E
		bool ISPRTScopedPerformanceMonitor.ValueIsEgregious
		{
			get
			{
				return this.m_Stopwatch.ElapsedMilliseconds > (long)((ulong)Math.Max(250U, this.m_MaxValue * 5U));
			}
		}

		// Token: 0x170062F2 RID: 25330
		// (get) Token: 0x06014ABB RID: 84667 RVA: 0x007FDE80 File Offset: 0x007FC080
		// (set) Token: 0x06014ABC RID: 84668 RVA: 0x007FDE88 File Offset: 0x007FC088
		public uint MaximumValue
		{
			get
			{
				return this.m_MaxValue;
			}
			set
			{
				this.m_MaxValue = value;
			}
		}

		// Token: 0x06014ABD RID: 84669 RVA: 0x007FDE91 File Offset: 0x007FC091
		public SPExecutionTimeCounter()
			: this(50U)
		{
		}

		// Token: 0x06014ABE RID: 84670 RVA: 0x007FDE9B File Offset: 0x007FC09B
		public SPExecutionTimeCounter(uint maxValue)
		{
			this.m_MaxValue = maxValue;
			this.m_StartTime = DateTime.UtcNow;
			this.m_Stopwatch.Start();
		}

		// Token: 0x06014ABF RID: 84671 RVA: 0x007FDECB File Offset: 0x007FC0CB
		public void Dispose()
		{
			this.m_Stopwatch.Stop();
		}

		// Token: 0x06014AC0 RID: 84672 RVA: 0x007FDED8 File Offset: 0x007FC0D8
		public string RenderValueForLog()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0:0.00} ms", new object[] { this.Value });
		}

		// Token: 0x06014AC1 RID: 84673 RVA: 0x007FDF05 File Offset: 0x007FC105
		public string RenderValueForWeb()
		{
			return SPEncode.ScriptEncode(SPEncode.HtmlEncode(this.RenderValueForLog()));
		}

		// Token: 0x170062F3 RID: 25331
		// (get) Token: 0x06014AC2 RID: 84674 RVA: 0x007FDF17 File Offset: 0x007FC117
		public string Namespace
		{
			get
			{
				return "ExecutionTime";
			}
		}

		// Token: 0x170062F4 RID: 25332
		// (get) Token: 0x06014AC3 RID: 84675 RVA: 0x007FDF20 File Offset: 0x007FC120
		public IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>(this.Namespace, this.Value)
				};
			}
		}

		// Token: 0x0400D783 RID: 55171
		private uint m_MaxValue;

		// Token: 0x0400D784 RID: 55172
		private Stopwatch m_Stopwatch = new Stopwatch();

		// Token: 0x0400D785 RID: 55173
		private DateTime m_StartTime;

		// Token: 0x0400D786 RID: 55174
		internal static double s_TicksPerMillisecond = (double)Stopwatch.Frequency / 1000.0;

		// Token: 0x0400D787 RID: 55175
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPExecutionTimeCounterName", new object[0]);
	}
}
