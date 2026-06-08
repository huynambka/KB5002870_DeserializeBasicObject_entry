using System;
using System.Linq;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class IndexSystemModelFactoryWrapper : IIndexSystemModelFactory
{
	private readonly SearchServiceApplication application;

	private Schema schema;

	public IndexSystemModelFactoryWrapper(SearchServiceApplication application)
	{
		this.application = application;
	}

	private void InitializeSchema()
	{
		if (schema == null)
		{
			schema = new Schema(application.CreateSchemaDatabase, application, includeHiddenProperties: true);
		}
	}

	public IndexSystemSchema CreateSchema()
	{
		InitializeSchema();
		DateTime utcNow = DateTime.UtcNow;
		IndexSystemSchema val = IndexSystemModelGenerator.CreateFastServerSchema(schema, TenantModelGenerator.GetTenantModels);
		TimeSpan timeSpan = DateTime.UtcNow - utcNow;
		ULS.SendTraceTag(6328917u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Created index schema in {0:0.00} seconds. Global fields: {1}, categories: {2}, global crawled properties: {3}, tenants: {4}, tenantized fields: {5}, tenantized crawled properties: {6}", timeSpan.TotalSeconds, val.Fields.Length, val.CrawledPropertyCategories.Length, val.CrawledPropertyCategories.Sum((ICrawledPropertyCategory c) => (c.Properties != null) ? c.Properties.Length : 0), val.Tenants.Length, (val.Tenants != null) ? val.Tenants.Sum((ITenant t) => (((ISchemaOwner)t).Fields != null) ? ((ISchemaOwner)t).Fields.Length : 0) : 0, (val.Tenants != null) ? val.Tenants.Sum((ITenant t) => (((ISchemaOwner)t).CrawledProperties != null) ? ((ISchemaOwner)t).CrawledProperties.Length : 0) : 0);
		return val;
	}

	public IndexSystemModel CreateModel(SearchIndexSystemInfo indexSystemInfo, bool maintainSnapshots, bool pause)
	{
		InitializeSchema();
		DateTime utcNow = DateTime.UtcNow;
		IndexSystemModel result = IndexSystemModelGenerator.CreateModel(indexSystemInfo, application, application.CreateRankingDatabase, maintainSnapshots, pause, schema);
		TimeSpan timeSpan = DateTime.UtcNow - utcNow;
		ULS.SendTraceTag(4248394u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Created index system model for {0} in {1:0.00} seconds", indexSystemInfo.IndexSystemName, timeSpan.TotalSeconds);
		return result;
	}
}
