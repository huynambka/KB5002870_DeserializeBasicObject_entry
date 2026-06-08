using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02000765 RID: 1893
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPResourceBudget : SPMonitoredScope
	{
		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x060049C2 RID: 18882 RVA: 0x002410CC File Offset: 0x0023F2CC
		private static SPVolatileCache<string, bool> PreviouslyEnteredScopes
		{
			get
			{
				SPVolatileCache<string, bool> spvolatileCache = SPResourceBudget.s_PreviouslyEnteredScopes;
				if (spvolatileCache == null)
				{
					spvolatileCache = (SPResourceBudget.s_PreviouslyEnteredScopes = new SPVolatileCache<string, bool>("SPResourceBudget First Use Cache"));
				}
				return spvolatileCache;
			}
		}

		// Token: 0x060049C3 RID: 18883 RVA: 0x002410F4 File Offset: 0x0023F2F4
		public SPResourceBudget(string name, TraceSeverity severity, params ISPScopedPerformanceMonitor[] monitors)
			: base(name, severity, monitors)
		{
		}

		// Token: 0x060049C4 RID: 18884 RVA: 0x002410FF File Offset: 0x0023F2FF
		public SPResourceBudget(bool ensureRootScope, string name, TraceSeverity severity, params ISPScopedPerformanceMonitor[] monitors)
			: base(ensureRootScope, name, severity, monitors)
		{
		}

		// Token: 0x060049C5 RID: 18885 RVA: 0x0024110C File Offset: 0x0023F30C
		protected virtual bool PreviouslyEnteredScope(string scopeName)
		{
			return SPResourceBudget.PreviouslyEnteredScopes.ContainsKey(scopeName);
		}

		// Token: 0x060049C6 RID: 18886 RVA: 0x0024111C File Offset: 0x0023F31C
		protected override void OnDisposing()
		{
			if (this.PreviouslyEnteredScope(base.Name))
			{
				using (IEnumerator<ISPPerformanceMonitor> enumerator = base.Monitors.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ISPPerformanceMonitor ispperformanceMonitor = enumerator.Current;
						ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
						bool valueIsExcessive = ispscopedPerformanceMonitor.ValueIsExcessive;
					}
					goto IL_0054;
				}
			}
			SPResourceBudget.PreviouslyEnteredScopes[base.Name] = true;
			IL_0054:
			base.OnDisposing();
		}

		// Token: 0x04002E03 RID: 11779
		private static SPVolatileCache<string, bool> s_PreviouslyEnteredScopes;
	}
}
