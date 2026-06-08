using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;

namespace Microsoft.Office.Server.Search.Portability.Helpers;

internal interface ISearchConfigurationPortabilityContext
{
	ISchemaOperations SchemaOperations { get; }

	IQueryClientTypeOperations QueryClientTpeClientTypeOperations { get; }

	ExportImportManager ExportImportManager { get; }

	ISearchSiteAdministrationServiceApplication SearchSiteAdministrationServiceApplication { get; }

	ISearchAdminServiceApplication SearchAdminServiceApplication { get; }

	ISearchSubscriptionSettingsOperations SearchSubscriptionSettingsOperations { get; }

	RankingManagerFactory RankingManagerFactory { get; }

	SearchConfigurationWarnings SearchConfigurationWarnings { get; }

	bool ApplySpoRestrictions { get; }

	bool IsRemote { get; }

	bool IsFullTenantImport { get; }
}
