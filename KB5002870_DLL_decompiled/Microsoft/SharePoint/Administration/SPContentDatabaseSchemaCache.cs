using System;
using System.Collections.Concurrent;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration;

internal class SPContentDatabaseSchemaCache
{
	private ConcurrentDictionary<string, SPSqlSchema> m_SqlSchemaCache = new ConcurrentDictionary<string, SPSqlSchema>();

	internal SPSqlSchema GetSchemaForVersion(Version schemaVersion)
	{
		if (schemaVersion == null)
		{
			throw new ArgumentNullException("schemaVersion");
		}
		if (!SPFarm.CheckFlag((ServerDebugFlags)25028))
		{
			string key = schemaVersion.ToString();
			if (!m_SqlSchemaCache.ContainsKey(key))
			{
				m_SqlSchemaCache[key] = SPSqlSchema.GetSchemaForVersion(schemaVersion);
			}
			return m_SqlSchemaCache[key];
		}
		return SPSqlSchema.GetSchemaForVersion(schemaVersion);
	}
}
