using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002070 RID: 8304
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPMemoryCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
	{
		// Token: 0x170061E8 RID: 25064
		// (get) Token: 0x060146D1 RID: 83665 RVA: 0x007E9064 File Offset: 0x007E7264
		public string Name
		{
			get
			{
				return SPMemoryCounter.s_Name;
			}
		}

		// Token: 0x170061E9 RID: 25065
		// (get) Token: 0x060146D2 RID: 83666 RVA: 0x007E906B File Offset: 0x007E726B
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPMemoryCounterDescription", new object[0]);
			}
		}

		// Token: 0x170061EA RID: 25066
		// (get) Token: 0x060146D3 RID: 83667 RVA: 0x007E9082 File Offset: 0x007E7282
		public object Value
		{
			get
			{
				return this.TotalBytes;
			}
		}

		// Token: 0x170061EB RID: 25067
		// (get) Token: 0x060146D4 RID: 83668 RVA: 0x007E908F File Offset: 0x007E728F
		public string ValueFieldName
		{
			get
			{
				return "MemoryUsage";
			}
		}

		// Token: 0x170061EC RID: 25068
		// (get) Token: 0x060146D5 RID: 83669 RVA: 0x007E9096 File Offset: 0x007E7296
		public bool ValueIsExcessive
		{
			get
			{
				return this.TotalBytes >= this.m_MaxValue || this.ManagedBytesLOH > 0L;
			}
		}

		// Token: 0x060146D6 RID: 83670 RVA: 0x007E90B2 File Offset: 0x007E72B2
		public string RenderValueForWeb()
		{
			return this.Value.ToString();
		}

		// Token: 0x170061ED RID: 25069
		// (get) Token: 0x060146D7 RID: 83671 RVA: 0x007E90BF File Offset: 0x007E72BF
		internal long TotalBytes
		{
			get
			{
				return this.ManagedBytes + this.NativeBytes;
			}
		}

		// Token: 0x170061EE RID: 25070
		// (get) Token: 0x060146D8 RID: 83672 RVA: 0x007E90CE File Offset: 0x007E72CE
		internal long ManagedBytes
		{
			get
			{
				return this.m_ManagedBytes;
			}
		}

		// Token: 0x170061EF RID: 25071
		// (get) Token: 0x060146D9 RID: 83673 RVA: 0x007E90D6 File Offset: 0x007E72D6
		internal long ManagedBytesLOH
		{
			get
			{
				return this.m_ManagedBytesLOH;
			}
		}

		// Token: 0x170061F0 RID: 25072
		// (get) Token: 0x060146DA RID: 83674 RVA: 0x007E90DE File Offset: 0x007E72DE
		internal long NativeBytes
		{
			get
			{
				return this.m_NativeBytes;
			}
		}

		// Token: 0x170061F1 RID: 25073
		// (get) Token: 0x060146DB RID: 83675 RVA: 0x007E90E6 File Offset: 0x007E72E6
		// (set) Token: 0x060146DC RID: 83676 RVA: 0x007E90F0 File Offset: 0x007E72F0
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
				ULS.SendTraceTag(594335692U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This Memory counter has already an owner scope : {0}. Owner Scope can only be set once, it is wrong to reuse this counter with other monitored scope: {1}", new object[]
				{
					string.Format("(Name={0}, ScopeId={1})", this.m_Scope.Name, this.m_Scope.ScopeId),
					string.Format("(Name={0}, ScopeId={1})", value.Name, value.ScopeId)
				});
			}
		}

		// Token: 0x060146DD RID: 83677 RVA: 0x007E917C File Offset: 0x007E737C
		internal void IncrementManagedBytes(long bytes)
		{
			Interlocked.Add(ref this.m_ManagedBytes, bytes);
		}

		// Token: 0x060146DE RID: 83678 RVA: 0x007E918B File Offset: 0x007E738B
		internal void IncrementManagedBytesLOH(long bytes)
		{
			Interlocked.Add(ref this.m_ManagedBytesLOH, bytes);
		}

		// Token: 0x060146DF RID: 83679 RVA: 0x007E919A File Offset: 0x007E739A
		internal void IncrementNativeBytes(long bytes)
		{
			Interlocked.Add(ref this.m_NativeBytes, bytes);
		}

		// Token: 0x170061F2 RID: 25074
		// (get) Token: 0x060146E0 RID: 83680 RVA: 0x007E91AC File Offset: 0x007E73AC
		public IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>("Memory_ManagedBytes", this.ManagedBytes),
					new KeyValuePair<string, object>("Memory_ManagedBytesLOH", this.ManagedBytesLOH)
				};
			}
		}

		// Token: 0x170061F3 RID: 25075
		// (get) Token: 0x060146E1 RID: 83681 RVA: 0x007E91F6 File Offset: 0x007E73F6
		public string Namespace
		{
			get
			{
				return "Memory";
			}
		}

		// Token: 0x060146E2 RID: 83682 RVA: 0x007E91FD File Offset: 0x007E73FD
		public SPMemoryCounter()
			: this(104857600L)
		{
		}

		// Token: 0x060146E3 RID: 83683 RVA: 0x007E920B File Offset: 0x007E740B
		public SPMemoryCounter(long maxValue)
		{
			this.m_MaxValue = maxValue;
			this.m_Data = new SPMemoryData(this);
		}

		// Token: 0x060146E4 RID: 83684 RVA: 0x007E9226 File Offset: 0x007E7426
		public void Dispose()
		{
			this.m_Data.Dispose();
		}

		// Token: 0x0400D59F RID: 54687
		private long m_MaxValue;

		// Token: 0x0400D5A0 RID: 54688
		private long m_ManagedBytes;

		// Token: 0x0400D5A1 RID: 54689
		private long m_ManagedBytesLOH;

		// Token: 0x0400D5A2 RID: 54690
		private long m_NativeBytes;

		// Token: 0x0400D5A3 RID: 54691
		private SPMemoryData m_Data;

		// Token: 0x0400D5A4 RID: 54692
		private SPMonitoredScope m_Scope;

		// Token: 0x0400D5A5 RID: 54693
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPMemoryCounterName", new object[0]);
	}
}
