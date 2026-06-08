using System;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.TenantMapping.Crawl;
using Microsoft.Ceres.SearchCore.TenantMapping.Move;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.TenantMapping.TenantMove;

namespace Microsoft.Office.Server.Search.TenantMapping;

internal class TenantMappingAdminComponents : IAdminComponents, IDisposable
{
	private readonly ISearchServiceApplicationAccessor accessor;

	private readonly ContentApiDocumentFeeder documentFeeder;

	private readonly AbstractSystemClient systemClient;

	public ITenantDatabaseRepository TenantDatabaseRepository { get; private set; }

	public IIndexSystemRepository IndexSystems { get; private set; }

	public ITopologyConfiguration Configuration { get; private set; }

	public ITenantIndexDeleter TenantIndexDeleter { get; private set; }

	public IIndexDiagnostics IndexController => systemClient.GetManagementAgentClient<IIndexDiagnostics>(systemClient.NodeName, "IndexController");

	public TenantMappingAdminComponents(ISearchServiceApplicationAccessor accessor, ISearchTopology searchTopology, ITenantDatabaseRepository tenants, ITopologyConfiguration config, IIndexSystemRepository indexSystems)
	{
		this.accessor = accessor;
		documentFeeder = new ContentApiDocumentFeeder(accessor);
		TenantIndexDeleter = (ITenantIndexDeleter)(object)new ContentApiTenantIndexDeleter(documentFeeder);
		systemClient = (AbstractSystemClient)(object)searchTopology.GetSystemClient();
		TenantDatabaseRepository = tenants;
		IndexSystems = indexSystems;
		Configuration = config;
	}

	public bool IsPaused()
	{
		return accessor.IsPaused() > 0;
	}

	public ITenantCrawler GetTenantCrawler(IndexSystemIndexType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		return (ITenantCrawler)(object)new SharepointTenantCrawler((IClock)new SystemClock(), accessor.CrawlStatisticsByContentSource, (ITenantCrawlStatisticsGenerator)(object)new SharepointTenantStatisticsGenerator(), Configuration);
	}

	public void Dispose()
	{
		documentFeeder.Dispose();
		systemClient.Dispose();
	}
}
