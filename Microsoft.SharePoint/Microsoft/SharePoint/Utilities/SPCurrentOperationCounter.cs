using System;
using System.Threading;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020F1 RID: 8433
	internal sealed class SPCurrentOperationCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, IFlexibleMonitor
	{
		// Token: 0x17006306 RID: 25350
		// (get) Token: 0x06014AE5 RID: 84709 RVA: 0x007FE2B4 File Offset: 0x007FC4B4
		public string Name
		{
			get
			{
				return SPCurrentOperationCounter.s_Name;
			}
		}

		// Token: 0x17006307 RID: 25351
		// (get) Token: 0x06014AE6 RID: 84710 RVA: 0x007FE2BB File Offset: 0x007FC4BB
		public string ValueFieldName
		{
			get
			{
				return "CurrentOperationCount";
			}
		}

		// Token: 0x17006308 RID: 25352
		// (get) Token: 0x06014AE7 RID: 84711 RVA: 0x007FE2C2 File Offset: 0x007FC4C2
		public object Value
		{
			get
			{
				return SPCurrentOperationCounter.s_CurrentOperations;
			}
		}

		// Token: 0x17006309 RID: 25353
		// (get) Token: 0x06014AE8 RID: 84712 RVA: 0x007FE2CE File Offset: 0x007FC4CE
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPCurrentOperationCounterDescription", new object[0]);
			}
		}

		// Token: 0x1700630A RID: 25354
		// (get) Token: 0x06014AE9 RID: 84713 RVA: 0x007FE2E5 File Offset: 0x007FC4E5
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014AEA RID: 84714 RVA: 0x007FE2E8 File Offset: 0x007FC4E8
		public SPCurrentOperationCounter()
		{
			Interlocked.Increment(ref SPCurrentOperationCounter.s_CurrentOperations);
		}

		// Token: 0x06014AEB RID: 84715 RVA: 0x007FE2FB File Offset: 0x007FC4FB
		public void Dispose()
		{
			if (!this.m_Disposed)
			{
				Interlocked.Decrement(ref SPCurrentOperationCounter.s_CurrentOperations);
				this.m_Disposed = true;
			}
		}

		// Token: 0x06014AEC RID: 84716 RVA: 0x007FE317 File Offset: 0x007FC517
		public string RenderValueForWeb()
		{
			return SPEncode.ScriptEncode(SPEncode.HtmlEncode(this.Value.ToString()));
		}

		// Token: 0x0400D78D RID: 55181
		internal static int s_CurrentOperations;

		// Token: 0x0400D78E RID: 55182
		private bool m_Disposed;

		// Token: 0x0400D78F RID: 55183
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPCurrentOperationCounterName", new object[0]);
	}
}
