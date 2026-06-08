using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;

namespace Microsoft.Office.Server.Search.Portability.Helpers;

internal sealed class SearchConfigurationPortabilityContext : ISearchConfigurationPortabilityContext
{
	internal static readonly SearchConfigurationPortabilityContext DummyConfigurationPortabilityContext = new SearchConfigurationPortabilityContext();

	private readonly SearchConfigurationWarnings searchConfigurationWarnings = new SearchConfigurationWarnings();

	public ISchemaOperations SchemaOperations { get; private set; }

	public IQueryClientTypeOperations QueryClientTpeClientTypeOperations { get; private set; }

	public ExportImportManager ExportImportManager { get; private set; }

	public ISearchSiteAdministrationServiceApplication SearchSiteAdministrationServiceApplication { get; private set; }

	public ISearchAdminServiceApplication SearchAdminServiceApplication { get; private set; }

	public ISearchSubscriptionSettingsOperations SearchSubscriptionSettingsOperations { get; private set; }

	public RankingManagerFactory RankingManagerFactory { get; private set; }

	public SearchConfigurationWarnings SearchConfigurationWarnings => searchConfigurationWarnings;

	public bool ApplySpoRestrictions { get; private set; }

	public bool IsRemote { get; private set; }

	public bool IsFullTenantImport { get; private set; }

	private SearchConfigurationPortabilityContext()
	{
	}

	public SearchConfigurationPortabilityContext(SearchServiceApplication searchServiceApplication, bool applySpoRestrictions)
		: this(searchServiceApplication, applySpoRestrictions, isFullTenantImport: true)
	{
	}

	public SearchConfigurationPortabilityContext(SearchServiceApplicationProxy searchServiceApplicationProxy, bool applySpoRestrictions)
		: this(searchServiceApplicationProxy, applySpoRestrictions, isFullTenantImport: true)
	{
	}

	public SearchConfigurationPortabilityContext(SearchServiceApplication searchServiceApplication, bool applySpoRestrictions, bool isFullTenantImport)
	{
		SchemaOperations = searchServiceApplication;
		QueryClientTpeClientTypeOperations = searchServiceApplication;
		RankingManagerFactory = new RankingManagerFactory(searchServiceApplication);
		ExportImportManager = new ExportImportManager(searchServiceApplication);
		SearchSiteAdministrationServiceApplication = searchServiceApplication;
		SearchAdminServiceApplication = searchServiceApplication;
		SearchSubscriptionSettingsOperations = searchServiceApplication;
		ApplySpoRestrictions = applySpoRestrictions;
		IsRemote = false;
		IsFullTenantImport = isFullTenantImport;
	}

	public SearchConfigurationPortabilityContext(SearchServiceApplicationProxy searchServiceApplicationProxy, bool applySpoRestrictions, bool isFullTenantImport)
	{
		SchemaOperations = searchServiceApplicationProxy;
		QueryClientTpeClientTypeOperations = searchServiceApplicationProxy;
		RankingManagerFactory = new RankingManagerFactory(searchServiceApplicationProxy);
		ExportImportManager = new ExportImportManager(searchServiceApplicationProxy);
		SearchSiteAdministrationServiceApplication = searchServiceApplicationProxy;
		SearchAdminServiceApplication = searchServiceApplicationProxy;
		SearchAdminServiceApplication = searchServiceApplicationProxy;
		ApplySpoRestrictions = applySpoRestrictions;
		IsRemote = true;
		IsFullTenantImport = isFullTenantImport;
	}
}
