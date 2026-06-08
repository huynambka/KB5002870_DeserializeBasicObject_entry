using System;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CE9 RID: 3305
	public class UriElements
	{
		// Token: 0x04004F38 RID: 20280
		public const string ServiceNamespace = "http://schemas.microsoft.com/windowsazure";

		// Token: 0x04004F39 RID: 20281
		public const string Plans = "plans";

		// Token: 0x04004F3A RID: 20282
		public const string Subscriptions = "subscriptions";

		// Token: 0x04004F3B RID: 20283
		public const string Web = "web";

		// Token: 0x04004F3C RID: 20284
		public const string WebAdmin = "webadmin";

		// Token: 0x04004F3D RID: 20285
		public const string MySql = "mysql";

		// Token: 0x04004F3E RID: 20286
		public const string SqlServer = "sqlserver";

		// Token: 0x04004F3F RID: 20287
		public const string SqlAzure = "sqlAzure";

		// Token: 0x04004F40 RID: 20288
		public const string Users = "users";

		// Token: 0x04004F41 RID: 20289
		public const string ResourceProvider = "resourceprovider";

		// Token: 0x04004F42 RID: 20290
		public const string MetricDefinitions = "metricdefinitions";

		// Token: 0x04004F43 RID: 20291
		public const string Authentication = "authentication";

		// Token: 0x04004F44 RID: 20292
		public const string NameTemplateParameter = "/{name}";

		// Token: 0x04004F45 RID: 20293
		public const string CommandTemplateParameter = "?comp=command";

		// Token: 0x04004F46 RID: 20294
		public const string UsersPublishAuthN = "?publishauthenticated&source={source}&protocol={protocol}&userAddress={userAddress}";

		// Token: 0x04004F47 RID: 20295
		public const string UsersPublishAuthZ = "?publishauthorized&userName={publishingUserName}&authorizedSite={siteName}&repository={isrepository}&source={source}&protocol={protocol}&userAddress={userAddress}";

		// Token: 0x04004F48 RID: 20296
		public const string DeleteMetricsParameter = "?deleteMetrics={deleteMetrics}";

		// Token: 0x04004F49 RID: 20297
		public const string ExistsParameter = "?exists";

		// Token: 0x04004F4A RID: 20298
		public const string Root = "";

		// Token: 0x04004F4B RID: 20299
		public const string WebSitesRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites";

		// Token: 0x04004F4C RID: 20300
		public const string SqlDatabasesRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sqldbs";

		// Token: 0x04004F4D RID: 20301
		public const string MySqlDatabaseRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/mysqldbs";

		// Token: 0x04004F4E RID: 20302
		public const string SqlAzureDatabasesRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sqlazuredbs";

		// Token: 0x04004F4F RID: 20303
		public const string WebSpacesRoot = "{subscriptionName}/webspaces";

		// Token: 0x04004F50 RID: 20304
		public const string WebSpaceUsagesRoot = "{subscriptionName}/webspaces/{webspaceName}/usages";

		// Token: 0x04004F51 RID: 20305
		public const string WebSiteUsagesRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/usages";

		// Token: 0x04004F52 RID: 20306
		public const string WebSiteMetricsRoot = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/metrics?names={metrics}&startTime={startTime}&endTime={endTime}";

		// Token: 0x04004F53 RID: 20307
		public const string WebSiteConfig = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/config";

		// Token: 0x04004F54 RID: 20308
		public const string WebSiteRepository = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository";

		// Token: 0x04004F55 RID: 20309
		public const string WebSiteRepositoryDev = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev";

		// Token: 0x04004F56 RID: 20310
		public const string WebSiteAuditLogs = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/auditlogs?startTime={startTime}&endTime={endTime}";

		// Token: 0x04004F57 RID: 20311
		public const string WebSiteGetLastAuditLog = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/lastauditlog";

		// Token: 0x04004F58 RID: 20312
		public const string WebSiteSwap = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?Command={command}&OtherSiteName={otherSiteName}";

		// Token: 0x04004F59 RID: 20313
		public const string HostNameAvailability = "ishostnameavailable/{subDomain}";

		// Token: 0x04004F5A RID: 20314
		public const string WebSitesPerSubscription = "subscriptions/{subscriptionName}/sites";

		// Token: 0x04004F5B RID: 20315
		public const string SqlDatabasesPerSubscription = "subscriptions/{subscriptionName}/sqldbs";

		// Token: 0x04004F5C RID: 20316
		public const string MySqlDatabasesPerSubscription = "subscriptions/{subscriptionName}/mysqldbs";

		// Token: 0x04004F5D RID: 20317
		public const string WebSitePublishingProfile = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/publishxml";

		// Token: 0x04004F5E RID: 20318
		public const string RDFENotification = "notification";

		// Token: 0x04004F5F RID: 20319
		public const string Systems = "systems";

		// Token: 0x04004F60 RID: 20320
		public const string WebWorkers = "systems/{webSystemName}/webworkers";

		// Token: 0x04004F61 RID: 20321
		public const string LoadBalancers = "systems/{webSystemName}/loadbalancers";

		// Token: 0x04004F62 RID: 20322
		public const string Publishers = "systems/{webSystemName}/publishers";

		// Token: 0x04004F63 RID: 20323
		public const string WebPlan = "/{name}/web";
	}
}
