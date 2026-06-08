using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class SPMonitoredScopeFactory
{
	internal static IDisposable Create(uint tagId, ULSCatBase category, ULSTraceLevel level, string name)
	{
		return Create(tagId, category, level, name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS);
	}

	internal static IDisposable Create(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, params ISPScopedPerformanceMonitor[] monitors)
	{
		return Create(tagId, category, level, name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, monitors);
	}

	internal static IDisposable Create(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags flags, params ISPScopedPerformanceMonitor[] monitors)
	{
		return CreateWithSpecificParent(tagId, category, level, name, flags, null, monitors);
	}

	internal static IDisposable CreateWithSpecificParent(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags flags, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
	{
		return new SPFlexibleMonitoredScope(tagId, category, level, name, EnsureSimpleUsageFlag(flags), autoAddMonitors: true, shouldTraceStart: true, disposeChildren: false, parentScope, monitors);
	}

	internal static IClose CreateAsIClose(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags flags, bool autoAddCounters, params ISPScopedPerformanceMonitor[] monitors)
	{
		return (IClose)(object)new SPFlexibleMonitoredScope(tagId, category, level, name, EnsureSimpleUsageFlag(flags), autoAddCounters, shouldTraceStart: true, disposeChildren: false, null, monitors);
	}

	private static SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags EnsureSimpleUsageFlag(SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags flags)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)107))
		{
			return flags | SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.SimpleUsage;
		}
		return flags;
	}
}
