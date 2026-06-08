using System;
using System.Diagnostics;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

namespace Microsoft.Office.Server.Search.SearchSettings;

internal class SearchSettingsAccessor
{
	public static T GetSearchSettingsConfiguration<T>(ISearchServiceApplicationAccessor searchServiceApplicationAccessor) where T : class
	{
		DbSessionConfig searchSettingsDbSessionConfig = searchServiceApplicationAccessor.SearchSettingsDbSessionConfig;
		Microsoft.Office.Server.Search.SearchSettings.DatabaseSession.IDbSession dbSession = DbSessionFactory.CreateDbSession(searchSettingsDbSessionConfig);
		if (searchServiceApplicationAccessor.SearchSettingsDebugLogging)
		{
			StackFrame stackFrame = new StackFrame(1);
			MethodBase method = stackFrame.GetMethod();
			Type declaringType = method.DeclaringType;
			string name = method.Name;
			ULS.SendTraceTag(19215386u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "SearchSettingsAccessor: GetSearchSettingsConfiguration, {0} using connection string {1}, Caller : {2}.{3}", typeof(T), dbSession.ConnectionString, declaringType, name);
		}
		return SearchSettingsConfigurationFactory.CreateSearchSettingsConfiguration<T>(searchServiceApplicationAccessor, dbSession);
	}
}
