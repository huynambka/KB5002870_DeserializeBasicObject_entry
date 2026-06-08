using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Utilities;

internal static class DatabaseParameterExtractor
{
	internal static ISearchDatabaseParameters GetSingleDatabaseParameters(string databaseRole, Dictionary<string, Dictionary<string, string>> databaseRoleMap)
	{
		IEnumerable<ISearchDatabaseParameters> databasesParameters = GetDatabasesParameters(databaseRole, databaseRoleMap);
		try
		{
			return databasesParameters.Single();
		}
		catch (InvalidOperationException)
		{
			string text = $"Expected only one DB with role {databaseRole}";
			ULS.SendTraceTag(6616087u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text);
		}
	}

	internal static IEnumerable<ISearchDatabaseParameters> GetDatabasesParameters(string databaseRole, Dictionary<string, Dictionary<string, string>> databaseRoleMap)
	{
		Dictionary<string, string> dictionary = databaseRoleMap[databaseRole];
		VerifyAtLeastOneDatabase(dictionary, databaseRole);
		return dictionary.Select((KeyValuePair<string, string> database) => new SearchDatabaseParameters(database.Key, database.Value)).ToList();
	}

	internal static IEnumerable<ISearchDatabaseParameters> GetDatabasesParameters(string databaseRole, Dictionary<string, Dictionary<string, string>> databaseRoleMap, string databaseUsername, SecureString databasePassword)
	{
		Dictionary<string, string> dictionary = databaseRoleMap[databaseRole];
		VerifyAtLeastOneDatabase(dictionary, databaseRole);
		return dictionary.Select((KeyValuePair<string, string> database) => new SearchDatabaseParameters(database.Key, database.Value, databaseUsername, databasePassword, null)).ToList();
	}

	private static void VerifyAtLeastOneDatabase(Dictionary<string, string> databaseMap, string databaseRole)
	{
		if ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CrawlWCSReady) || !databaseRole.Equals("SearchCrawl", StringComparison.OrdinalIgnoreCase) || !SearchAdminUtils.IsSpo()) && (databaseMap == null || databaseMap.Count == 0))
		{
			string text = $"No preconfigured DB with role {databaseRole} found during static search service application deployment.";
			ULS.SendTraceTag(6616088u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text);
		}
	}
}
