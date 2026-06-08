using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002078 RID: 8312
	internal class SPMonitoredScopeFactory
	{
		// Token: 0x0601470E RID: 83726 RVA: 0x007EAB40 File Offset: 0x007E8D40
		internal static IDisposable Create(uint tagId, ULSCatBase category, ULSTraceLevel level, string name)
		{
			return SPMonitoredScopeFactory.Create(tagId, category, level, name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[0]);
		}

		// Token: 0x0601470F RID: 83727 RVA: 0x007EAB52 File Offset: 0x007E8D52
		internal static IDisposable Create(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, params ISPScopedPerformanceMonitor[] monitors)
		{
			return SPMonitoredScopeFactory.Create(tagId, category, level, name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, monitors);
		}

		// Token: 0x06014710 RID: 83728 RVA: 0x007EAB60 File Offset: 0x007E8D60
		internal static IDisposable Create(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags flags, params ISPScopedPerformanceMonitor[] monitors)
		{
			return SPMonitoredScopeFactory.CreateWithSpecificParent(tagId, category, level, name, flags, null, monitors);
		}

		// Token: 0x06014711 RID: 83729 RVA: 0x007EAB70 File Offset: 0x007E8D70
		internal static IDisposable CreateWithSpecificParent(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags flags, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
		{
			return new SPFlexibleMonitoredScope(tagId, category, level, name, SPMonitoredScopeFactory.EnsureSimpleUsageFlag(flags), true, true, false, parentScope, monitors);
		}

		// Token: 0x06014712 RID: 83730 RVA: 0x007EAB94 File Offset: 0x007E8D94
		internal static IClose CreateAsIClose(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags flags, bool autoAddCounters, params ISPScopedPerformanceMonitor[] monitors)
		{
			return new SPFlexibleMonitoredScope(tagId, category, level, name, SPMonitoredScopeFactory.EnsureSimpleUsageFlag(flags), autoAddCounters, true, false, null, monitors);
		}

		// Token: 0x06014713 RID: 83731 RVA: 0x007EABB8 File Offset: 0x007E8DB8
		private static SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags EnsureSimpleUsageFlag(SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags flags)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableLogToSlapiFromAllFactoryScopes))
			{
				return flags | SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.SimpleUsage;
			}
			return flags;
		}
	}
}
