using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.REST;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchServiceApplication : ISearchQueryServiceApplication, ISearchSiteAdministrationServiceApplication, IQuerypipelineManager, IDiscoveryServiceApplication, IAnalyticsServiceApplication, IQueryRuleOperations, ISearchHealthMonitoringServiceApplication, IRankingTunerServiceApplication, ISchemaOperations, ISearchAdminServiceApplication, ISearchQueryConfigurationPortabilityHandler, IQueryClientTypeOperations, IPromotedResultsOperations, ISearchSubscriptionSettingsOperations, ISearchTaxonomyOperations
{
}
