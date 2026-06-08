using System;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Search.Administration.Security;

internal class CredentialManager
{
	private SearchServiceApplication searchApplication;

	private CredentialManager(SearchServiceApplication searchApplication)
	{
		this.searchApplication = searchApplication;
	}

	internal static void Refresh(SearchServiceApplication searchApplication)
	{
		CredentialManager credentialManager = new CredentialManager(searchApplication);
		credentialManager.Refresh();
	}

	private void Refresh()
	{
		//IL_0124: Expected O, but got Unknown
		if (string.IsNullOrEmpty(searchApplication.CrawlAccountMasterKey))
		{
			if (searchApplication.AdminComponent == null)
			{
				ULS.SendTraceTag(1684878700u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updating crawl account master key for application {0} failed - admin component is null", searchApplication.ApplicationName);
				return;
			}
			if (!searchApplication.AdminComponent.Initialized || (SPPersistedObject)(object)((SPServiceInstance)searchApplication.AdminComponent.Server).Server != (SPPersistedObject)(object)SPServer.Local)
			{
				return;
			}
			if (!SPAdvApi32.GenerateProtectedKey(out var rgbProtectedKey, out var sec))
			{
				ULS.SendTraceTag(1684878701u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updating crawl account master key for application {0} failed - failed generate Master Key - error {1}", searchApplication.ApplicationName, sec);
				return;
			}
			char[] array = new char[rgbProtectedKey.Length];
			for (int i = 0; i < rgbProtectedKey.Length; i++)
			{
				array[i] = (char)rgbProtectedKey[i];
			}
			string crawlAccountMasterKey = new string(array);
			int num = 3;
			for (int j = 0; j < num; j++)
			{
				if (j > 0)
				{
					searchApplication = ((SPPersistedObject)searchApplication).Clone() as SearchServiceApplication;
				}
				try
				{
					searchApplication.CrawlAccountMasterKey = crawlAccountMasterKey;
				}
				catch (SPUpdatedConcurrencyException ex)
				{
					SPUpdatedConcurrencyException ex2 = ex;
					ULS.SendTraceTag(1684878702u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CredentialManager.Refresh Refreshing the search application '{0}' and ignoring this exception. {1}", ((SPPersistedObject)searchApplication).Name, Logs.ExceptionInfo((Exception)(object)ex2));
					continue;
				}
				break;
			}
		}
		if (!SearchApiFactory.CreateSearchApi(SPServer.Local, searchApplication).SetCrawlAccountMasterKey(searchApplication.CrawlAccountMasterKey))
		{
			ULS.SendTraceTag(1684878703u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updating crawl account master key for application {0} failed", searchApplication.ApplicationName);
		}
	}
}
