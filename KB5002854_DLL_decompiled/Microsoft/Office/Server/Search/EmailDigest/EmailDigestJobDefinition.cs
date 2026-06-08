using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.EmailDigest;

public class EmailDigestJobDefinition : SPJobDefinition
{
	private const string ULSPrefix = "EmailDigestJobDefinition::";

	private const string Jobname = "EmailDigest";

	internal static bool IsSearchEmailDigestTimerJobFeatureEnabled => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SearchEmailDigestTimerJob);

	public EmailDigestJobDefinition()
	{
	}

	public EmailDigestJobDefinition(SPWebApplication webApp)
		: base("EmailDigest", webApp, (SPServer)null, (SPJobLockType)1)
	{
		((SPJobDefinition)this).Title = "EmailDigest";
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		try
		{
			if (!IsSearchEmailDigestTimerJobFeatureEnabled)
			{
				ULS.SendTraceTag(7644065u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestJobDefinition::Email digest feature is not enabled, aborting.");
				return;
			}
			SPContentDatabase val = ((SPJobDefinition)this).WebApplication.ContentDatabases[targetInstanceId];
			ULS.SendTraceTag(7644066u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestJobDefinition::Executing Email Digest Timerjob on content database: {0}", ((SPPersistedObject)val).Name);
			SPSiteQuery val2 = new SPSiteQuery(val);
			val2.TemplateId = 10043;
			SPSiteQuery val3 = val2;
			SPSiteInfoCollection val4 = val3.Execute();
			ULS.SendTraceTag(7644067u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestJobDefinition::Executed sitequery.");
			if (val4 == null)
			{
				ULS.SendTraceTag(7644096u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestJobDefinition::sitecollectioninfo null, looking up fun sites failed.");
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (SPSiteInfo item in val4)
			{
				num++;
				ULS.SendTraceTag(7644097u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestJobDefinition::Found fun site: {0}", "<PII spSiteInfo.Path>");
				SPSite val5 = new SPSite(item.Path);
				try
				{
					SPWeb rootWeb = val5.RootWeb;
					SPContext context = SPContext.GetContext(rootWeb);
					if (val5.IsSiteMaster)
					{
						ULS.SendTraceTag(7644098u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestJobDefinition::SpSite is master. skipping.");
						continue;
					}
					string title = context.Web.Title;
					if (title == null)
					{
						ULS.SendTraceTag(7644099u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "spContext.web.title is null, but thats ok.");
					}
					if (!IsSearchEmailDigestFeatureEnabled(context))
					{
						ULS.SendTraceTag(7644100u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestJobDefinition::Email digest is not flighted for tenant: {0}. Skipping", item.SiteSubscriptionId);
						continue;
					}
					ULS.SendTraceTag(7644101u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestJobDefinition::Email digest is flighted for tenant: {0}", item.SiteSubscriptionId);
					num2++;
					if (!string.IsNullOrEmpty(item.Path))
					{
						ULS.SendTraceTag(7644102u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestJobDefinition::Site found: {0}", "<PII spSiteInfo.Path>");
						bool flag = ExecuteEmailDigestJob(item);
						ULS.SendTraceTag(7644103u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestJobDefinition::Job executed: {0}", flag);
					}
					else
					{
						ULS.SendTraceTag(7644104u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestJobDefinition::Site not found");
					}
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			ULS.SendTraceTag(7644105u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestJobDefinition::number of tenants processed:{0}, of which {1} flight enabled", num, num2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644106u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestJobDefinition::Top level exception: {0}", ex);
		}
	}

	private static bool ExecuteEmailDigestJob(SPSiteInfo site)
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
				ULS.SendTraceTag(7644107u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestJobDefinition::Could not get service context");
				return false;
			}
			ULS.SendTraceTag(7644108u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestJobDefinition::Number of users in sitecollection: {0}", ((SPBaseCollection)val.RootWeb.Users).Count);
			SearchServiceApplicationProxy proxy = GetProxy(context);
			if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(7644109u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestJobDefinition::Could not get search service application proxy");
				return false;
			}
			SPSiteSubscriptionIdentifier id = val.SiteSubscription.Id;
			Guid guid = ((id != null) ? SPSiteSubscriptionIdentifier.op_Implicit(id) : default(Guid));
			ULS.SendTraceTag(7644110u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestJobDefinition::SiteSubscriptionID: {0}", guid);
			using EmailDigestTenantCache emailDigestTenantCache = new EmailDigestTenantCache();
			EmailDigestUtils.SetLayoutFolder(SPUtility.GetLayoutsFolder(val));
			IDocumentDataSource documentDataSource = new EmailDigestSearchExecutor(proxy, emailDigestTenantCache.PersonsCache, guid);
			IPeopleDataSource peopleDataSource = new PeopleSearchExecutor(proxy, guid, context);
			IDocumentPreviewSource documentPreviewSource = new DocumentPreviewSource();
			IProfilePictureSource profilePictureSource = new EmailDigestProfilePictureSource(context, emailDigestTenantCache);
			SmtpExecutor smtpExecutor = new SmtpExecutor(val);
			EmailDigestManager emailDigestManager = new EmailDigestManager(documentDataSource, peopleDataSource, documentPreviewSource, profilePictureSource, smtpExecutor, emailDigestTenantCache, context);
			emailDigestManager.ProcessEmailDigestRecipientsOnSite(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return true;
	}

	private static SearchServiceApplicationProxy GetProxy(SPServiceContext context)
	{
		return SearchServiceApplicationProxy.GetProxy(context) as SearchServiceApplicationProxy;
	}

	public static void Register(SPWebApplication webApp)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		if ((SPPersistedObject)(object)webApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("webApp");
		}
		foreach (SPJobDefinition item in ((IEnumerable<SPJobDefinition>)webApp.JobDefinitions).Where((SPJobDefinition job) => ((SPPersistedObject)job).Name.Equals("EmailDigest", StringComparison.OrdinalIgnoreCase)))
		{
			((SPPersistedObject)item).Delete();
		}
		EmailDigestJobDefinition emailDigestJobDefinition = new EmailDigestJobDefinition(webApp);
		SPDailySchedule val = new SPDailySchedule();
		val.BeginHour = 0;
		val.EndHour = 23;
		SPDailySchedule schedule = val;
		((SPJobDefinition)emailDigestJobDefinition).Schedule = (SPSchedule)(object)schedule;
		((SPPersistedObject)emailDigestJobDefinition).Update();
	}

	public static void UnRegister(SPWebApplication webApp)
	{
		if ((SPPersistedObject)(object)webApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("webApp");
		}
		foreach (SPJobDefinition item in ((IEnumerable<SPJobDefinition>)webApp.JobDefinitions).Where((SPJobDefinition job) => ((SPPersistedObject)job).Name.Equals("EmailDigest", StringComparison.OrdinalIgnoreCase)))
		{
			((SPPersistedObject)item).Delete();
		}
	}

	internal static bool IsSearchEmailDigestFeatureEnabled(SPContext context)
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(context, ExpFeatureId.SearchEmailDigest);
	}
}
