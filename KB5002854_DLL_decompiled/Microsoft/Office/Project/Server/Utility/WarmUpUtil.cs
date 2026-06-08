using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Services;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CilHelper;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Utility;

internal static class WarmUpUtil
{
	internal static void WarmUpAll(IPsiServiceApplication psi = null, bool warmUpAccessingList = false)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		WarmUpFlight();
		WarmUpStaticViewFieldsCache();
		Guid guid = new Guid("cb5de0f1-f6f9-4ce8-a07b-cb7a5d997ee0");
		if (!SPKillSwitch.IsActivated(guid, "11/21/2017", "ProjectServer_SwitchToWarmupReliabilityMonitor"))
		{
			WarmUpReliabilityMonitor();
		}
		WarmUpLoadBalancer();
		Guid guid2 = new Guid("7831F4B8-20E4-4FFD-B7B8-B9580D576EA7");
		if (psi == null || SPKillSwitch.IsActivated(guid2, "04/19/2018", "ProjectServer_WarmContextDependentCodePath"))
		{
			return;
		}
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("Warm up code for getting an instance", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				ProjectInstance firstValidInstance = ProjectInstanceManager.GetFirstValidInstance(psi, 2, 10);
				if (firstValidInstance == null)
				{
					return;
				}
				using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(firstValidInstance.SiteId, (SPUrlZone)0);
				if (warmUpAccessingList)
				{
					WarmUpAccessingList(context);
				}
				WarmUpWorkflowStart(context);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25809232u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Exception while trying to get first project instance for warm-up. Exception:{0}", ex);
		}
	}

	private static void WarmUpReliabilityMonitor()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("Warm up ReliabilityMonitor", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				new SPTagToCilHelper();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25809230u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Exception thrown while initializing SPTagToCilHelper: {0}", ex);
		}
	}

	internal static void WarmUpFlight()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("Warm up flight", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				VariantConfiguration.GetGlobalSnapshot();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25809231u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Exception while warming up the  flight. Exception:{0}", ex);
		}
	}

	internal static void WarmUpStaticViewFieldsCache()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Warm up static view fields cache", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			StaticViewFieldsCache.WarmUp();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void WarmUpGetInstance(IPsiServiceApplication psi)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("Warm up code for getting an instance", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				ProjectInstance firstValidInstance = ProjectInstanceManager.GetFirstValidInstance(psi, 2, 10);
				if (firstValidInstance != null)
				{
					using (ContextFactory.CreatePlatformContextAsSystemAccount(firstValidInstance.SiteId, (SPUrlZone)0))
					{
						return;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(38137987u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Exception while warm up for getting an instance. Exception:{0}", ex);
		}
	}

	internal static void WarmUpQueueService(IPsiServiceApplication psi)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("Warm up queue service", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				ProjectInstance firstValidInstance = ProjectInstanceManager.GetFirstValidInstance(psi, 2, 10);
				if (firstValidInstance != null)
				{
					using (IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(firstValidInstance.SiteId, (SPUrlZone)0))
					{
						WarmUpAccessingList(context);
						return;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(38137988u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Exception while trying to warm-up queue service. Exception:{0}", ex);
		}
	}

	internal static void WarmUpLoadBalancer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Warm up load balancer", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ServiceWCFUtility.WarmUp();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void WarmUpWorkflowStart(IPlatformContext context)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Warm up workflow start", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			Workflow.WarmUp(context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(38137989u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Exception thrown while trying to warm up workflow start: {0}", ex);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void WarmUpAccessingList(IPlatformContext context)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		Guid guid = new Guid("60C75BAC-6ADD-44B1-887E-3A672F28D92F");
		if (SPKillSwitch.IsActivated(guid, "06/04/2018", "ProjectServer_WarmUpAccessingList"))
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("Warm up STS OM for accesing list", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SPList val2 = context.Site.RootWeb.Lists[0];
			int count = ((SPBaseCollection)val2.Items).Count;
			ULS.SendTraceTag(38137990u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "WarmUp: Got number of items from first list on rootweb - {0}", count);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(38137991u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Exception thrown while trying to warm up accessing list item: {0}", ex);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
