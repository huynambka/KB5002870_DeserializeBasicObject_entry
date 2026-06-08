using System;
using System.Web;
using Microsoft.O365.ResourceCatalog;
using Microsoft.O365.ResourceDiscovery;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI.Pulse;

internal class ResourceCatalogUtils
{
	internal static ResourceCatalogPackage GetResourceCatalogPackage(HttpRequest request)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Fetching Resource Catalog resources", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ResourceCatalogPackage val2 = null;
			SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveMeAspx-GetResourceCatalogPackage", TaggingUtilities.ReserveTag(8394258u), TaggingUtilities.ReserveTag(8394259u), TaggingUtilities.ReserveTag(8394260u), (SPLogType)0);
			try
			{
				try
				{
					val2 = ResourceCatalog.GetPackage(GetResourceCatalogConfiguration(request), (Action<Exception>)delegate(Exception e)
					{
						ULS.SendTraceTag(8394261u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Fell back to embedded resources: {0}", e.GetType());
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394262u), "Fell back to embedded resources: " + e.ToString());
					}, (Action<Exception>)delegate(Exception e)
					{
						ULS.SendTraceTag(8394263u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Lazy initialization failed {0}", e.GetType());
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394264u), "Lazy initialization failed" + e.ToString());
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8394265u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex.GetType().ToString());
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394266u), ex);
					throw;
				}
				if (val2 == null)
				{
					ULS.SendTraceTag(8394267u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ResourceCatalogPackage is null");
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394268u), "ResourceCatalogPackage is null");
				}
				monitor.Success();
			}
			finally
			{
				if (monitor != null)
				{
					((IDisposable)monitor).Dispose();
				}
			}
			return val2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static IResourceCatalogConfiguration GetResourceCatalogConfiguration(HttpRequest request)
	{
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		ResourceCatalogCdnType val = (ResourceCatalogCdnType)(VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebUseExperimentalCdn) ? 3 : 2);
		if (SPRequestParameterUtility.HasParameter(request, "rc_cb"))
		{
			string text = SPRequestParameterUtility.GetValue<string>(request, "rc_cb");
			if (text.Length == 3)
			{
				text = "16.00.0" + text + ".latest";
			}
			return (IResourceCatalogConfiguration)new ResourceCatalogConfiguration((ResourceCatalogWorkload)2, text, val, (Type)null);
		}
		if (SPRequestParameterUtility.HasParameter(request, "rc_adc") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebResourceCatalogAllowAzure))
		{
			string text2 = "https://spowexdevrc.azurewebsites.net/rc//PulseResourceCatalog._" + SPRequestParameterUtility.GetValue<string>(request, "rc_adc") + ".xml";
			return (IResourceCatalogConfiguration)new ResourceCatalogConfiguration(text2, "https://spowexdevrc.azurewebsites.net/rc/");
		}
		if (!SPRequestParameterUtility.HasParameter(request, "rc_lb"))
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebForceFallback) && !SPRequestParameterUtility.HasParameter(request, "rc_er"))
			{
				if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebResourceCatalogUseLatest))
				{
					try
					{
						SPFarm farm = ((SPPersistedObject)SPContext.Current.Site.WebApplication).Farm;
						if (((SPPersistedObject)farm).Properties.Contains("DelveWebVersion"))
						{
							string text3 = ((SPPersistedObject)farm).Properties["DelveWebVersion"].ToString();
							if (text3.Length == 3)
							{
								text3 = "16.00.0" + text3 + ".latest";
							}
							return (IResourceCatalogConfiguration)new ResourceCatalogConfiguration((ResourceCatalogWorkload)2, text3, val, typeof(PulsePackage));
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(8394269u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unable to get delve version from farm: {0}", ex.GetType());
					}
					return (IResourceCatalogConfiguration)new ResourceCatalogConfiguration((ResourceCatalogWorkload)2, typeof(PulsePackage));
				}
				return (IResourceCatalogConfiguration)new ResourceCatalogConfiguration((ResourceCatalogWorkload)2, "16.00.latest", val, (Type)null);
			}
			return (IResourceCatalogConfiguration)new ResourceCatalogConfiguration((ResourceCatalogWorkload)2, typeof(PulsePackage));
		}
		return (IResourceCatalogConfiguration)new ResourceCatalogConfiguration((ResourceCatalogWorkload)2, "16.00.latest", val, (Type)null);
	}
}
