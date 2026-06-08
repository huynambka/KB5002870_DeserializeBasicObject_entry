using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.REST;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Search.Administration;

public interface IInternalSearchServiceApplication : ISearchServiceApplication, ISearchQueryServiceApplication, ISearchSiteAdministrationServiceApplication, IQuerypipelineManager, IDiscoveryServiceApplication, IAnalyticsServiceApplication, IQueryRuleOperations, ISearchHealthMonitoringServiceApplication, IRankingTunerServiceApplication, ISchemaOperations, ISearchAdminServiceApplication, ISearchQueryConfigurationPortabilityHandler, IQueryClientTypeOperations, IPromotedResultsOperations, ISearchSubscriptionSettingsOperations, ISearchTaxonomyOperations, IBackupRestore, ISearchSettingsProvider
{
	ISearchTopology ActiveTopology { get; }

	string ApplicationName { get; }

	void SetAdministrationAccessControl(SPCentralAdministrationSecurity security);

	bool CheckAdministrationAccess(SPCentralAdministrationRights rights);
}
