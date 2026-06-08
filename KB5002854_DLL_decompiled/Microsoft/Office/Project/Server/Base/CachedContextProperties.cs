using System;
using System.Collections.Concurrent;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Base;

internal class CachedContextProperties
{
	private static ConcurrentDictionary<Guid, CachedContextProperties> _cachedPropertiesSet = new ConcurrentDictionary<Guid, CachedContextProperties>();

	internal int SqlCommandTimeout { get; private set; }

	internal static CachedContextProperties GetCachedProperties(Guid siteId, Lazy<DAL> dal)
	{
		if (_cachedPropertiesSet.TryGetValue(siteId, out var value))
		{
			ULS.SendTraceTag(2152608u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Cache Hit: Context properties for site {0} were obtained from the cache.", siteId);
			return value;
		}
		ULS.SendTraceTag(2152607u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Cache Miss: Context properties for site {0} were not in the cache.", siteId);
		int sqlCommandTimeout = 30;
		try
		{
			sqlCommandTimeout = dal.Value.Operational.Admin.GetDatabaseTimeout(DatabaseTimeoutType.Core);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3003592u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "Cannot read the database timeout. Exception was \"{0}\".", ex);
			return new CachedContextProperties(sqlCommandTimeout);
		}
		return _cachedPropertiesSet.GetOrAdd(siteId, new CachedContextProperties(sqlCommandTimeout));
	}

	private CachedContextProperties(int sqlCommandTimeout)
	{
		SqlCommandTimeout = sqlCommandTimeout;
	}
}
