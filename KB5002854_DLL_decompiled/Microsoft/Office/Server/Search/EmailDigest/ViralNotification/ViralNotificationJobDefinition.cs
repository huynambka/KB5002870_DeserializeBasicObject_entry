using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.EmailDigest.ViralNotification;

public class ViralNotificationJobDefinition : SPJobDefinition
{
	private const string ULSPrefix = "ViralNotificationJobDefinition::";

	private const string Jobname = "ViralNotification";

	internal bool IsTimerJobFeatureEnabled => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DelveViralNotificationTimerJob);

	public ViralNotificationJobDefinition()
	{
	}

	public ViralNotificationJobDefinition(SPWebApplication webApp)
		: base("ViralNotification", webApp, (SPServer)null, (SPJobLockType)1)
	{
		((SPJobDefinition)this).Title = "ViralNotification";
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		try
		{
			if (!IsTimerJobFeatureEnabled)
			{
				ULS.SendTraceTag(7644253u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationJobDefinition::Viral notification Timer Job feature is not enabled, aborting.");
				return;
			}
			SPContentDatabase val = ((SPJobDefinition)this).WebApplication.ContentDatabases[targetInstanceId];
			ULS.SendTraceTag(7644254u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationJobDefinition::Viral notification Timerjob on content database: {0}", ((SPPersistedObject)val).Name);
			SPSiteQuery val2 = new SPSiteQuery(val);
			val2.TemplateId = 10043;
			SPSiteQuery val3 = val2;
			SPSiteInfoCollection val4 = val3.Execute();
			ULS.SendTraceTag(7644255u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationJobDefinition::Executed sitequery.");
			if (val4 == null)
			{
				ULS.SendTraceTag(7644256u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ViralNotificationJobDefinition::sitecollectioninfo null, looking up fun sites failed.");
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (SPSiteInfo item in val4)
			{
				num++;
				ULS.SendTraceTag(7644257u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationJobDefinition::Found fun site: {0}", "<PII spSiteInfo.Path>");
				SPSite val5 = new SPSite(item.Path);
				try
				{
					SPWeb rootWeb = val5.RootWeb;
					SPContext context = SPContext.GetContext(rootWeb);
					if (val5.IsSiteMaster)
					{
						ULS.SendTraceTag(7644258u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationJobDefinition::SpSite is master. skipping.");
						continue;
					}
					string title = context.Web.Title;
					if (title == null)
					{
						ULS.SendTraceTag(7644259u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "spContext.web.title is null, but thats ok.");
					}
					if (!IsFeatureEnabled(context))
					{
						ULS.SendTraceTag(7644288u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationJobDefinition::Viral notification is not flighted for tenant: {0}. Skipping", item.SiteSubscriptionId);
						SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
						{
							{ "EventType", "Usage" },
							{
								"Message",
								$"ViralNotification#{{\"Flighted\":false}}"
							}
						});
						continue;
					}
					ULS.SendTraceTag(7644289u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationJobDefinition::Viral notification  is flighted for tenant: {0}", item.SiteSubscriptionId);
					SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
					{
						{ "EventType", "Usage" },
						{
							"Message",
							$"ViralNotification#{{\"Flighted\":true}}"
						}
					});
					num2++;
					if (!string.IsNullOrEmpty(item.Path))
					{
						ULS.SendTraceTag(7644290u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationJobDefinition::Site found: {0}", "<PII spSiteInfo.Path>");
						bool flag = ExecuteJob(item);
						ULS.SendTraceTag(7644291u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationJobDefinition::Job executed: {0}", flag);
						SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
						{
							{ "EventType", "Usage" },
							{
								"Message",
								$"ViralNotification#{{\"JobExecuted\":{flag}}}"
							}
						});
					}
					else
					{
						ULS.SendTraceTag(7644292u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationJobDefinition::Site not found");
					}
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			ULS.SendTraceTag(7644293u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationJobDefinition::number of tenants processed:{0}, of which {1} flight enabled", num, num2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644294u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ViralNotificationJobDefinition::Top level exception: {0}", ex.GetType());
		}
	}

	private bool ExecuteJob(SPSiteInfo site)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		string path = site.Path;
		SPSite val = new SPSite(path);
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(val);
			if (context == (SPServiceContext)null)
			{
				ULS.SendTraceTag(7644295u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ViralNotificationJobDefinition::Could not get service context");
				return false;
			}
			ULS.SendTraceTag(7644296u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationJobDefinition::Number of users in sitecollection: {0}", ((SPBaseCollection)val.RootWeb.Users).Count);
			SearchServiceApplicationProxy proxy = GetProxy(context);
			if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(7644297u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ViralNotificationJobDefinition::Could not get search service application proxy");
				return false;
			}
			SPSiteSubscriptionIdentifier id = val.SiteSubscription.Id;
			Guid guid = ((id != null) ? SPSiteSubscriptionIdentifier.op_Implicit(id) : default(Guid));
			ULS.SendTraceTag(7644298u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationJobDefinition::SiteSubscriptionID: {0}", guid);
			DoProcessingOnSite(proxy, context, guid, val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return true;
	}

	internal bool IsFeatureEnabled(SPContext context)
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.DelveViralNotification);
	}

	private static SearchServiceApplicationProxy GetProxy(SPServiceContext context)
	{
		return SearchServiceApplicationProxy.GetProxy(context) as SearchServiceApplicationProxy;
	}

	public static void Register(SPWebApplication webApp)
	{
		UnRegister(webApp);
		ScheduleNewJob(webApp);
	}

	public static void UnRegister(SPWebApplication webApp)
	{
		if ((SPPersistedObject)(object)webApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("webApp");
		}
		foreach (SPJobDefinition item in ((IEnumerable<SPJobDefinition>)webApp.JobDefinitions).Where((SPJobDefinition job) => ((SPPersistedObject)job).Name.Equals("ViralNotification", StringComparison.OrdinalIgnoreCase)))
		{
			((SPPersistedObject)item).Delete();
		}
	}

	private static void ScheduleNewJob(SPWebApplication webApp)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		ViralNotificationJobDefinition viralNotificationJobDefinition = new ViralNotificationJobDefinition(webApp);
		SPWeeklySchedule val = new SPWeeklySchedule();
		val.BeginDayOfWeek = DayOfWeek.Sunday;
		val.EndDayOfWeek = val.BeginDayOfWeek;
		((SPDailySchedule)val).BeginHour = 16;
		((SPDailySchedule)val).EndHour = ((SPDailySchedule)val).BeginHour;
		((SPJobDefinition)viralNotificationJobDefinition).Schedule = (SPSchedule)(object)val;
		((SPPersistedObject)viralNotificationJobDefinition).Update();
	}

	private void DoProcessingOnSite(SearchServiceApplicationProxy ssaProxy, SPServiceContext serviceContext, Guid subscriptionGuid, SPSite spSite)
	{
		using ViralNotificationTenantCache viralNotificationTenantCache = new ViralNotificationTenantCache();
		CommonUtils.SetLayoutFolder(SPUtility.GetLayoutsFolder(spSite));
		ViralNotificationSmtpExecutor viralNotificationSmtpExecutor = new ViralNotificationSmtpExecutor(spSite);
		ViralNotificationRecipientSource viralNotificationRecipientSource = new ViralNotificationRecipientSource(ssaProxy, subscriptionGuid, serviceContext);
		ViralNotificationManager viralNotificationManager = new ViralNotificationManager(viralNotificationRecipientSource, viralNotificationSmtpExecutor, viralNotificationTenantCache, serviceContext);
		viralNotificationManager.ProcessViralNotificationRecipientsOnSite(spSite);
	}
}
