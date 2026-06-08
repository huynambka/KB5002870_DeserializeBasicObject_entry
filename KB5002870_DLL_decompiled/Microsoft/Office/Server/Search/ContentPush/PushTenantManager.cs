using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.FederatedDirectory;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.ContentPush;

[ClientCallableType(Name = "PushTenantManager", ServerTypeId = "{098AD99C-6F30-478B-9EA7-F8C3AB3F0083}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PushTenantManager
{
	internal static TimeSpan CertificatePollInterval = TimeSpan.FromHours(6.0);

	internal static Dictionary<string, object> DefaultServiceProperties = new Dictionary<string, object> { { "CertificatePollIntervalInSeconds", CertificatePollInterval.TotalSeconds } };

	[ClientCallable]
	public PushTenantManager()
	{
	}

	private static string GetStringProperty(SPSiteSubscriptionSettings settings, string propertyName)
	{
		string result = default(string);
		if (settings.TryGetAdminProperty(propertyName, ref result))
		{
			return result;
		}
		return null;
	}

	private static Guid GetGuidProperty(SPSiteSubscriptionSettings settings, string propertyName)
	{
		try
		{
			Guid result = default(Guid);
			if (settings.TryGetAdminProperty(propertyName, ref result))
			{
				return result;
			}
		}
		catch (InvalidCastException)
		{
			string g = default(string);
			if (settings.TryGetAdminProperty(propertyName, ref g))
			{
				return new Guid(g);
			}
		}
		return Guid.Empty;
	}

	private GroupIdState GetGroupIdState(Guid siteSubscriptionId)
	{
		ULS.SendTraceTag(18957440u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Tenant {0} is not yet migrating and still using SID.", new object[1] { siteSubscriptionId });
		return (GroupIdState)0;
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true, Name = "PreparePushTenant", RequiredRight = ResourceRight.None)]
	public void PreparePushTenant_Client()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PushTenantManager.PreparePushTenant_Client");
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CloudHybridSearch-Onboard", TaggingUtilities.ReserveTag(18678476u), TaggingUtilities.ReserveTag(18678477u), TaggingUtilities.ReserveTag(18678478u), (SPLogType)0);
			try
			{
				SPSite site = SPContext.Current.Site;
				SPServiceContext context = SPServiceContext.GetContext(site);
				PreparePushTenant(context, site.PrimaryUri.ToString(), isOmAccess: false);
				sPReliabilityMonitor.Success(new Dictionary<string, object> { { "TenantId", context.SiteSubscriptionId } });
			}
			catch (Exception ex)
			{
				if (ex is UnauthorizedAccessException)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18678479u), ex);
				}
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void PreparePushTenant(Guid siteSubscriptionId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		PreparePushTenant(SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(siteSubscriptionId)), "service", isOmAccess: true);
	}

	public void PreparePushTenant(PushTenantInformation pushTenantInformation)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		PreparePushTenant(SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(pushTenantInformation.IndexPartitionId)), pushTenantInformation, "service", isOmAccess: true);
	}

	internal void PreparePushTenant(SPServiceContext serviceContext, string invokingContext, bool isOmAccess)
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
		PushTenantInformation pushTenantInformation = new PushTenantInformation();
		pushTenantInformation.PushTenantId = GetGuidProperty(settings, "MS.SP.AuthRealm");
		pushTenantInformation.IndexPartitionId = SPSiteSubscriptionIdentifier.op_Implicit(serviceContext.SiteSubscriptionId);
		pushTenantInformation.PortalUrl = GetStringProperty(settings, "PortalUrl");
		pushTenantInformation.AdOU = GetStringProperty(settings, "UserAccountDirectoryPath") ?? "";
		pushTenantInformation.CurrentCertificateThumbprint = null;
		PushTenantInformation pushTenantInformation2 = pushTenantInformation;
		PreparePushTenant(serviceContext, pushTenantInformation2, invokingContext, isOmAccess);
	}

	internal void PreparePushTenant(SPServiceContext serviceContext, PushTenantInformation pushTenantInformation, string invokingContext, bool isOmAccess)
	{
		ULS.SendTraceTag(7692569u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "PreparePushTenant (initiated at {0}): PushTenantId={1}, IndexPartitionId={2}, PortalUrl={3}, AdOU={4}", new object[5] { invokingContext, pushTenantInformation.PushTenantId, pushTenantInformation.IndexPartitionId, pushTenantInformation.PortalUrl, pushTenantInformation.AdOU });
		SPSiteSubscription.Create(pushTenantInformation.IndexPartitionId);
		HybridOnboardingInformation hybridOnboardingInformation = new HybridOnboardingInformation();
		hybridOnboardingInformation.SpSiteSubscription = pushTenantInformation.IndexPartitionId;
		hybridOnboardingInformation.Realm = pushTenantInformation.PushTenantId.ToString().ToLowerInvariant();
		hybridOnboardingInformation.PortalUrl = pushTenantInformation.PortalUrl;
		hybridOnboardingInformation.AdOu = pushTenantInformation.AdOU;
		hybridOnboardingInformation.CertificateThumbprint = pushTenantInformation.CurrentCertificateThumbprint;
		hybridOnboardingInformation.Urn = pushTenantInformation.Urn;
		HybridOnboardingInformation onboardingInfo = hybridOnboardingInformation;
		SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)(object)serviceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
		if (isOmAccess)
		{
			searchServiceApplicationProxy.OnboardCloudHybridSearchTenantInternal(onboardingInfo);
		}
		else
		{
			searchServiceApplicationProxy.OnboardCloudHybridSearchTenant(onboardingInfo);
		}
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true, Name = "GetPushServiceInfo", RequiredRight = ResourceRight.None)]
	public PushTenantServiceInfo GetPushServiceInfo_Client()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("PushTenantManager.GetPushServiceInfo_Client");
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CloudHybridSearch-GetServiceInfo", TaggingUtilities.ReserveTag(18678480u), TaggingUtilities.ReserveTag(18678481u), TaggingUtilities.ReserveTag(18678482u), (SPLogType)0);
			try
			{
				SPSite site = SPContext.Current.Site;
				SPServiceContext context = SPServiceContext.GetContext(site);
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
				SPSiteSubscription.Create(SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId));
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				ISearchServiceApplication proxy = SearchServiceApplicationProxy.GetProxy(context);
				PushTenantServiceInfo pushServiceInfo = proxy.GetPushServiceInfo(SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId));
				stopwatch.Stop();
				pushServiceInfo.AuthenticationRealm = GetStringProperty(settings, "MS.SP.AuthRealm");
				pushServiceInfo.TenantId = ((object)context.SiteSubscriptionId).ToString();
				pushServiceInfo.AddServiceProperties(DefaultServiceProperties);
				pushServiceInfo.ServiceProperties["GroupIdState"] = ((object)GetGroupIdState(SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId))).ToString();
				pushServiceInfo.ValidUntil = DateTime.UtcNow.Add(CertificatePollInterval);
				ULS.SendTraceTag(7692570u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "PushTenantServiceInfo for {0}: AuthenticationRealm={1}, EndpointAddress={2}; backend latency: {3} ms", new object[4] { context.SiteSubscriptionId, pushServiceInfo.AuthenticationRealm, pushServiceInfo.EndpointAddress, stopwatch.ElapsedMilliseconds });
				sPReliabilityMonitor.Success(new Dictionary<string, object> { { "TenantId", context.SiteSubscriptionId } });
				return pushServiceInfo;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true, Name = "GetTenantInfo", RequiredRight = ResourceRight.None)]
	public PushTenantServiceInfo GetTenantInfo_Client()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SPSite site = SPContext.Current.Site;
		SPServiceContext context = SPServiceContext.GetContext(site);
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
		SPSiteSubscription.Create(SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId));
		Dictionary<string, object> defaultServiceProperties = DefaultServiceProperties;
		defaultServiceProperties["GroupIdState"] = ((object)GetGroupIdState(SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId))).ToString();
		return new PushTenantServiceInfo(GetStringProperty(settings, "MS.SP.AuthRealm"), ((object)context.SiteSubscriptionId).ToString(), null, null, defaultServiceProperties, DateTime.UtcNow.Add(CertificatePollInterval));
	}

	[ClientCallableMethod(Name = "DeleteAllCloudHybridSearchContent", ScriptReturnJsonObject = true, RequiredRight = ResourceRight.None)]
	public long DeleteAllCloudHybridSearchContent_Client()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PushTenantManager.DeleteAllCloudHybridSearchContent_Client");
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CloudHybridSearch-StartPurgeTask", TaggingUtilities.ReserveTag(18678483u), TaggingUtilities.ReserveTag(18678484u), TaggingUtilities.ReserveTag(18678485u), (SPLogType)0);
			try
			{
				SPSite site = SPContext.Current.Site;
				SPServiceContext context = SPServiceContext.GetContext(site);
				ISearchServiceApplication proxy = SearchServiceApplicationProxy.GetProxy(context);
				ULS.SendTraceTag(17336399u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "DeleteAllCloudHybridSearchContent for {0}", new object[1] { context.SiteSubscriptionId });
				long result = proxy.DeleteAllHybridContentForTenant(SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId));
				sPReliabilityMonitor.Success(new Dictionary<string, object> { { "TenantId", context.SiteSubscriptionId } });
				return result;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
