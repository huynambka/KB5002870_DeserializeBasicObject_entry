using System;
using System.Globalization;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class ChameleonProvisionJobDefinition : SearchJobDefinitionBase
{
	private static string JobName = "Provision Chameleon Endpoint";

	private static string GetJobName(SPPersistedObject application, SPServer server)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} for SSA {1} at {2}.", new object[3]
		{
			JobName,
			application.Id,
			((SPPersistedObject)server).Name
		});
		if (text.Length > 128)
		{
			text = text.Substring(0, 128);
		}
		return text;
	}

	public ChameleonProvisionJobDefinition()
	{
	}

	public ChameleonProvisionJobDefinition(SearchServiceApplication application, SPServer server)
		: base(GetJobName((SPPersistedObject)(object)application, server), GetJobName((SPPersistedObject)(object)application, server), application, server, (SPJobLockType)0)
	{
		SetSchedule();
	}

	protected override void SetSchedule()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		((SPJobDefinition)this).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now.AddMinutes(1.0));
	}

	protected override void ExecuteTimerJob()
	{
		if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(24421252u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}: Search application with ID='{1}' wasn't found.", JobName, applicationId);
			return;
		}
		try
		{
			Flighting.InitializeSharePointFlighting();
			if (Flighting.IsFeatureEnabled("TWSSearchAdminEndpoint", TimeSpan.FromMinutes(10.0)))
			{
				ULS.SendTraceTag(24421253u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: Provisioning Admin HTTP endpoint for {1}", JobName, applicationId);
				ChameleonWebAppProvisioner.Provision(base.SearchApplication);
			}
			else
			{
				ULS.SendTraceTag(24421254u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}: TWSSearchAdminEndpoint not enabled. Unprovisioning Admin HTTP endpoint for {1}", JobName, applicationId);
				ChameleonWebAppProvisioner.UnProvision();
			}
			((SPJobDefinition)this).UpdateProgress(100);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24421255u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}: Failed to provision Chameleon endpoint: {1}", JobName, ex);
			throw;
		}
	}

	public static void EnsureJob(SearchServiceApplication application, SPServer server)
	{
		try
		{
			ChameleonProvisionJobDefinition job = SearchJobDefinitionBase.GetJob<ChameleonProvisionJobDefinition>(GetJobName((SPPersistedObject)(object)application, server));
			if ((SPPersistedObject)(object)job == (SPPersistedObject)null)
			{
				job = new ChameleonProvisionJobDefinition(application, server);
				((SPPersistedObject)job).Update();
			}
			ULS.SendTraceTag(24421256u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Chameleon endpoint job created successfully");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24421257u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to create Chameleon endpoint job: [{0}]", ex);
		}
	}
}
