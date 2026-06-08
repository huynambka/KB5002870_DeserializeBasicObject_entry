using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

namespace Microsoft.Office.Server.Search.SearchSettings;

internal static class SearchSettingsConfigurationFactory
{
	internal static T CreateSearchSettingsConfiguration<T>(ISearchServiceApplicationAccessor searchAccessor, Microsoft.Office.Server.Search.SearchSettings.DatabaseSession.IDbSession dbSession) where T : class
	{
		if (searchAccessor == null)
		{
			throw new ArgumentNullException("searchAccessor");
		}
		if (dbSession == null)
		{
			throw new ArgumentNullException("dbSession");
		}
		Type typeFromHandle = typeof(T);
		return Activator.CreateInstance(typeFromHandle, searchAccessor, dbSession) as T;
	}
}
