using System;
using System.Collections.Generic;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.SearchAndProcess;

internal static class SearchAndProcessUtilities
{
	internal static string SearchEngineRegistrationProperty = "_Registed_Search_Engine";

	internal static string SearchEngineName = "_Search_Engine_Name";

	internal static string SearchEngineAssembly = "_Search_Engine_Assembly";

	internal static string SearchEngineClass = "_Search_Engine_Class";

	internal static void RegisterSearchEngine(string strName, string strAssembly, string strClass, SPWebApplication webApplication)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(strName, "strName");
		CommonUtilities.ConfirmNotNullOrEmptyString(strAssembly, "strAssembly");
		CommonUtilities.ConfirmNotNullOrEmptyString(strClass, "strClass");
		CommonUtilities.ConfirmNotNull((object)webApplication, "webApplication");
		ISearchProvider searchProvider = Utility.CreateInstanceOfType<ISearchProvider>(strAssembly, strClass, fThrowOnError: true, fCacheInstances: true);
		if (searchProvider == null)
		{
			throw new ArgumentNullException("ISearchProvider");
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(3);
		dictionary.Add(SearchEngineName, strName);
		dictionary.Add(SearchEngineAssembly, strAssembly);
		dictionary.Add(SearchEngineClass, strClass);
		((SPPersistedObject)webApplication).Properties[SearchEngineRegistrationProperty] = dictionary;
		((SPPersistedObject)webApplication).Update();
	}

	internal static void UnregisterSearchEngine(SPWebApplication webApplication)
	{
		CommonUtilities.ConfirmNotNull((object)webApplication, "webApplication");
		((SPPersistedObject)webApplication).Properties[SearchEngineRegistrationProperty] = null;
		((SPPersistedObject)webApplication).Update();
	}

	internal static ISearchProvider GetCustomSearchEngine(SPSite site)
	{
		ISearchProvider result = null;
		Dictionary<string, string> dictionary = null;
		try
		{
			dictionary = GetCustomSearchEngineProperties(site);
			ULS.SendTraceTag(24159262u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, string.Format("Search engine registration properties found: {0}", (dictionary != null) ? string.Join("; ", dictionary) : "null"));
			if (dictionary != null)
			{
				string value = dictionary[SearchEngineName];
				string text = dictionary[SearchEngineAssembly];
				string text2 = dictionary[SearchEngineClass];
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(value))
				{
					result = Utility.CreateInstanceOfType<ISearchProvider>(text, text2, fThrowOnError: true, fCacheInstances: true);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946745705u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "'Search and Process' Error while getting custom search engine. Error : " + ex.Message, null);
		}
		return result;
	}

	internal static ISearchProvider GetSearchEngine(SPSite site)
	{
		ISearchProvider searchProvider = GetCustomSearchEngine(site);
		if (searchProvider == null)
		{
			searchProvider = new MOSSSearchProvider();
		}
		ULS.SendTraceTag(24159263u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"Returning search provider of type: {searchProvider.GetType()}");
		return searchProvider;
	}

	internal static Dictionary<string, string> GetCustomSearchEngineProperties(SPSite site)
	{
		return (Dictionary<string, string>)((SPPersistedObject)site.WebApplication).Properties[SearchEngineRegistrationProperty];
	}
}
