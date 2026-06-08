using System;
using System.Collections.Concurrent;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200080C RID: 2060
	internal class SPContentDatabaseSchemaCache
	{
		// Token: 0x060054BD RID: 21693 RVA: 0x0028F05C File Offset: 0x0028D25C
		internal SPSqlSchema GetSchemaForVersion(Version schemaVersion)
		{
			if (schemaVersion == null)
			{
				throw new ArgumentNullException("schemaVersion");
			}
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableSqlSchemaCaching))
			{
				string text = schemaVersion.ToString();
				if (!this.m_SqlSchemaCache.ContainsKey(text))
				{
					this.m_SqlSchemaCache[text] = SPSqlSchema.GetSchemaForVersion(schemaVersion, null, null);
				}
				return this.m_SqlSchemaCache[text];
			}
			return SPSqlSchema.GetSchemaForVersion(schemaVersion, null, null);
		}

		// Token: 0x04003416 RID: 13334
		private ConcurrentDictionary<string, SPSqlSchema> m_SqlSchemaCache = new ConcurrentDictionary<string, SPSqlSchema>();
	}
}
