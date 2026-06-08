using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.ContentPush;

public class SearchContentServicePrincipalManagementJob : SPJobDefinition
{
	[Persisted]
	protected string portalUrl;

	[Persisted]
	protected string appId;

	[Persisted]
	protected List<string> endpointAuthorities;

	public SearchContentServicePrincipalManagementJob()
	{
	}

	private SearchContentServicePrincipalManagementJob(string name, SPSite tenantSite, string appId, List<string> endpointAuthorities)
		: base(name, tenantSite.WebApplication, SPServer.Local, (SPJobLockType)2)
	{
		portalUrl = tenantSite.Url;
		this.appId = appId;
		this.endpointAuthorities = endpointAuthorities;
	}

	public static void Start(SPSite tenantSite, string appId, IEnumerable<string> endpointAuthorities)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Invalid comparison between Unknown and I4
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		SPWebApplication webApplication = tenantSite.WebApplication;
		List<string> list = new List<string>(endpointAuthorities);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string item in list)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(item);
		}
		string authority = new Uri(tenantSite.Url).Authority;
		SearchContentServicePrincipalManagementJob value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApplication.JobDefinitions).GetValue<SearchContentServicePrincipalManagementJob>(authority);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			try
			{
				((SPPersistedObject)value).Delete();
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(9245008u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (Exception)ex, "Ignoring failure to delete prior Search Content Service principal management job for tenant '{0}'", new object[1] { authority });
			}
		}
		ULS.SendTraceTag(9245009u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Create SCS principal management timer job for tenant portal URL {0}, appId {1} and endpointAuthorities {2}", new object[3] { tenantSite.Url, appId, stringBuilder });
		SearchContentServicePrincipalManagementJob searchContentServicePrincipalManagementJob = new SearchContentServicePrincipalManagementJob(tenantSite.Url, tenantSite, appId, list);
		((SPJobDefinition)searchContentServicePrincipalManagementJob).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
		value = searchContentServicePrincipalManagementJob;
		((SPPersistedObject)value).Update(true);
		((SPJobDefinition)(object)value).WaitForSharepointJob();
		bool flag = false;
		string arg = "";
		foreach (SPJobHistory historyEntry in ((SPJobDefinition)value).HistoryEntries)
		{
			if ((int)historyEntry.Status == 3)
			{
				flag = true;
				arg = historyEntry.ErrorMessage;
				ULS.SendTraceTag(9245010u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Job '{0}' failed while running on server {1}. Error: {2}", new object[3]
				{
					((SPPersistedObject)value).Name,
					historyEntry.ServerName,
					historyEntry.ErrorMessage
				});
			}
		}
		if (flag)
		{
			throw new SPException($"SCS principal management job for tenant {authority} failed: {arg}");
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		SearchContentServiceClientHelper.EnsureApplicationPrincipal(portalUrl, appId, endpointAuthorities);
	}
}
