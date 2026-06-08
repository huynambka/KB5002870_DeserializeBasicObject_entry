namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

internal class DLPExpressLaneConstants
{
	public static readonly string DiscoveryServiceEndpointPpe = "https://discovery.dlpexpresslane.o365filtering.com";

	public static readonly string DiscoveryServiceEndpointProd = "https://discovery.dlpexpresslane.protection.outlook.com";

	public static readonly string GetTenantScaleUnitUrlFormat = "/api/v{0}/ServiceInstance?Tenant={1}";

	public static readonly string GetDocRecordsByDatabaseUrlFormat = "/api/v{0}/SP/DocRecords/{1}?Trans={2}&NewTrans={3}";

	public static readonly string PostDocRecordsUrlFormat = "/api/v{0}/SP/DocRecords?Trans={1}";

	public static readonly string PostTransactionNotificationUrlFormat = "/api/v{0}/SP/DocRecords/{1}/Transaction/{2}?Op={3}";

	public static readonly string ResponseHeaderHasMore = "X-DLP-MORE";
}
