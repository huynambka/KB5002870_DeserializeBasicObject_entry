namespace Microsoft.Web.Hosting.Administration;

public class UriElements
{
	public const string ServiceNamespace = "http://schemas.microsoft.com/windowsazure";

	public const string Plans = "plans";

	public const string Subscriptions = "subscriptions";

	public const string Web = "web";

	public const string WebAdmin = "webadmin";

	public const string MySql = "mysql";

	public const string SqlServer = "sqlserver";

	public const string SqlAzure = "sqlAzure";

	public const string Users = "users";

	public const string ResourceProvider = "resourceprovider";

	public const string MetricDefinitions = "metricdefinitions";

	public const string Authentication = "authentication";

	public const string NameTemplateParameter = "/{name}";

	public const string CommandTemplateParameter = "?comp=command";

	public const string UsersPublishAuthN = "?publishauthenticated&source={source}&protocol={protocol}&userAddress={userAddress}";

	public const string UsersPublishAuthZ = "?publishauthorized&userName={publishingUserName}&authorizedSite={siteName}&repository={isrepository}&source={source}&protocol={protocol}&userAddress={userAddress}";

	public const string DeleteMetricsParameter = "?deleteMetrics={deleteMetrics}";

	public const string ExistsParameter = "?exists";

	public const string Root = "";

	public const string WebSitesRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites";

	public const string SqlDatabasesRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sqldbs";

	public const string MySqlDatabaseRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/mysqldbs";

	public const string SqlAzureDatabasesRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sqlazuredbs";

	public const string WebSpacesRoot = "{subscriptionName}/webspaces";

	public const string WebSpaceUsagesRoot = "{subscriptionName}/webspaces/{webspaceName}/usages";

	public const string WebSiteUsagesRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/usages";

	public const string WebSiteMetricsRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/metrics?names={metrics}&startTime={startTime}&endTime={endTime}";

	public const string WebSiteConfig = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/config";

	public const string WebSiteRepository = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository";

	public const string WebSiteRepositoryDev = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev";

	public const string WebSiteAuditLogs = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/auditlogs?startTime={startTime}&endTime={endTime}";

	public const string WebSiteGetLastAuditLog = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/lastauditlog";

	public const string WebSiteSwap = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?Command={command}&OtherSiteName={otherSiteName}";

	public const string HostNameAvailability = "ishostnameavailable/{subDomain}";

	public const string WebSitesPerSubscription = "subscriptions/{subscriptionName}/sites";

	public const string SqlDatabasesPerSubscription = "subscriptions/{subscriptionName}/sqldbs";

	public const string MySqlDatabasesPerSubscription = "subscriptions/{subscriptionName}/mysqldbs";

	public const string WebSitePublishingProfile = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/publishxml";

	public const string RDFENotification = "notification";

	public const string Systems = "systems";

	public const string WebWorkers = "systems/{webSystemName}/webworkers";

	public const string LoadBalancers = "systems/{webSystemName}/loadbalancers";

	public const string Publishers = "systems/{webSystemName}/publishers";

	public const string WebPlan = "/{name}/web";
}
