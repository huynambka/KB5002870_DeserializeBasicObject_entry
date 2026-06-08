using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Web;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public static class ConnectionStringPreProcessor
{
	public enum PreProcessingScenario
	{
		MsolapPowerBI,
		MsolapOnPrem
	}

	public enum OleDbProvider
	{
		Default,
		MsolapPublic
	}

	public class PreProcessedConnectionString
	{
		public string ConnectionString { get; internal set; }

		public OleDbProvider Provider { get; internal set; }
	}

	internal interface IPreProcessorDependencies
	{
		string ResolveCluster(string tenantId);

		UserInfoResult GetUserInfo(string tenantId, string puid);
	}

	private class PreProcessorDependencies : IPreProcessorDependencies
	{
		public string ResolveCluster(string tenantId)
		{
			Uri fixedClusterForTenant = ClusterMapper.GetFixedClusterForTenant(tenantId, null, ClusterEndpoint.SharepointIntegrationService);
			if (fixedClusterForTenant == null || string.IsNullOrWhiteSpace(fixedClusterForTenant.ToString()))
			{
				throw new BIAzureOperationException($"Failed to resolve hosting cluster for tenant {tenantId}");
			}
			return fixedClusterForTenant.ToString();
		}

		public UserInfoResult GetUserInfo(string tenantId, string puid)
		{
			Uri fixedClusterForTenant = ClusterMapper.GetFixedClusterForTenant(tenantId, null, ClusterEndpoint.Management);
			ManagementService managementService = new ManagementService(fixedClusterForTenant);
			return managementService.GetUserInfo(tenantId, puid);
		}
	}

	private static class PropertyNames
	{
		public const string Provider = "Provider";

		public const string IntegratedSecurity = "Integrated Security";

		public const string IdentityProvider = "Identity Provider";

		public const string Certificate = "Certificate";

		public const string Location = "Location";

		public const string Gateway = "Gateway";

		public const string DMTSConnectionDetails = "DMTSConnectionDetails";

		public const string EffectiveUserName = "EffectiveUserName";

		public const string CustomData = "CustomData";

		public const string Password = "Password";

		public const string Pwd = "Pwd";

		public static readonly string[] DataSourceAliases = new string[2] { "Data Source", "DataSource" };

		public static readonly string[] InitialCatalogAliases = new string[2] { "Initial Catalog", "Catalog" };

		public static readonly string[] UserIdAliases = new string[4] { "User Id", "UserId", "UID", "UserName" };

		public static string DataSource => DataSourceAliases[0];

		public static string InitialCatalog => InitialCatalogAliases[0];

		public static string UserId => UserIdAliases[0];
	}

	private static class PropertyValues
	{
		public const string Provider_MsolapPrefix = "MSOLAP";

		public const string Location_PbiFormat = "{0}xmla?vs=sobe_wowvirtualserver&db={1}";

		public const string ProcessedInitialCatalogFormat = "sobe_wowvirtualserver-{0}";
	}

	private static class PropertyRegexes
	{
		public static readonly Regex InitialCatalog_Regex = new Regex("^(sobe_wowvirtualserver-)?([0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12})$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}

	private static class DataSources
	{
		public const string PowerBILegacyProduction = "https://analysis.windows.net/powerbi/api";

		public const string PowerBILegacyPPE = "https://analysis.windows-int.net/powerbi/api";

		public const string PowerBIPrefix = "pbiazure://";

		public const string ASAzurePrefix = "asazure://";

		public const string HttpPrefix = "http://";

		public const string HttpsPrefix = "https://";

		public const string DmtsPrefix = "dmts://";

		public const string DmtsScheme = "dmts";
	}

	private static class StagingClusterHostNames
	{
		private const string DxtClusterHostName = "wabi-staging-us-east-redirect.analysis.windows.net";

		private const string DailyClusterHostName = "wabi-daily-us-east2-redirect.analysis.windows.net";

		public const string Dxt = "DXT";

		public const string Daily = "Daily";

		public const string DxtRequestAccessHostName = "dxt.powerbi.com";

		public const string DailyRequestAccessHostName = "daily.powerbi.com";

		public static bool IsStagingClusterHostName(string hostName, out string clusterType)
		{
			if (string.Equals(hostName, "wabi-staging-us-east-redirect.analysis.windows.net", StringComparison.OrdinalIgnoreCase))
			{
				clusterType = "DXT";
				return true;
			}
			if (string.Equals(hostName, "wabi-daily-us-east2-redirect.analysis.windows.net", StringComparison.OrdinalIgnoreCase))
			{
				clusterType = "Daily";
				return true;
			}
			clusterType = null;
			return false;
		}
	}

	private static class ExemptTenantIds
	{
		private static readonly string MSProdTenant = "72f988bf-86f1-41af-91ab-2d7cd011db47";

		private static readonly string PBIMSInternalTestTenant1 = "e86e67d0-2b0b-41da-b28f-9ebb9c289183";

		private static readonly string PBIMSInternalTestTenant2 = "096b41ab-c2c5-4437-afd4-4467a5f7bc85";

		private static readonly string[] TenantIds = new string[3] { MSProdTenant, PBIMSInternalTestTenant1, PBIMSInternalTestTenant2 };

		public static bool IsExemptTenantId(string tenantId)
		{
			return Array.Find(TenantIds, (string s) => s == tenantId) != null;
		}
	}

	private static class LocationProperties
	{
		public const string VirtualServerParameterName = "vs";

		public const string VirtualServerParameterValue = "sobe_wowvirtualserver";

		public const string DatabaseParameterName = "db";
	}

	private static class PowerBiHostNames
	{
		public const string ProdHostName = "app.powerbi.com";
	}

	internal abstract class PreProcessingScenarioBase
	{
		internal abstract PreProcessingScenario ID { get; }

		protected virtual IEnumerable<string> ForbiddenInputProperties => CommonMsolapForbiddenInputProperties;

		internal abstract bool IsMatch(OleDbConnectionStringBuilder connStrBuilder);

		internal PreProcessedConnectionString PreProcess(OleDbConnectionStringBuilder connStrBuilder, string tenantId, string puid, string certificateThumbprint, IPreProcessorDependencies dependencies, bool allowLocationOverrideExemption, string excelUserPrincipalName, string excelObjectId)
		{
			connStrBuilder.VerifyNoForbiddenProperties(ForbiddenInputProperties);
			return PreProcessInternal(connStrBuilder, tenantId, puid, certificateThumbprint, dependencies, allowLocationOverrideExemption, excelUserPrincipalName, excelObjectId);
		}

		protected abstract PreProcessedConnectionString PreProcessInternal(OleDbConnectionStringBuilder connStrBuilder, string tenantId, string puid, string certificateThumbprint, IPreProcessorDependencies dependencies, bool allowLocationOverrideExemption, string excelUserPrincipalName, string objectId);
	}

	internal class ConStrMsolapPowerBI : PreProcessingScenarioBase
	{
		internal override PreProcessingScenario ID => PreProcessingScenario.MsolapPowerBI;

		internal override bool IsMatch(OleDbConnectionStringBuilder connStrBuilder)
		{
			if (connStrBuilder.IsMSOLAP())
			{
				return connStrBuilder.IsPBIDataSource();
			}
			return false;
		}

		internal bool IsValidPBIDataSource(OleDbConnectionStringBuilder connStrBuilder)
		{
			if (IsMatch(connStrBuilder) && connStrBuilder.ContainsNoForbiddenProperties(CommonMsolapForbiddenInputProperties))
			{
				return CanExtractDbGuid(connStrBuilder);
			}
			return false;
		}

		internal bool GetPbiHostNameAndDatasetGuidForPBIDataset(OleDbConnectionStringBuilder connStrBuilder, string pbiHostName, string tenantId, out string datasetGuid, out string updatedPbiHostName)
		{
			datasetGuid = null;
			updatedPbiHostName = null;
			string text = ExtractDbGuidFromInitialCatalog(connStrBuilder);
			if (string.IsNullOrWhiteSpace(text))
			{
				ServerPool.Diagnostics.LogError("GetPbiHostNameAndDatasetGuidForPBIDataset: Could not extract dataset guid from connection string");
				return false;
			}
			if (!Guid.TryParse(text, out var _))
			{
				ServerPool.Diagnostics.LogError("GetPbiHostNameAndDatasetGuidForPBIDataset: Data source database ID could not be parsed into a valid GUID.");
				return false;
			}
			string clusterType = null;
			string text2 = pbiHostName;
			if (ExemptTenantIds.IsExemptTenantId(tenantId) && IsConnectionToStagingCluster(connStrBuilder, out clusterType))
			{
				if (clusterType.Equals("Daily", StringComparison.OrdinalIgnoreCase))
				{
					text2 = "daily.powerbi.com";
				}
				else if (clusterType.Equals("DXT", StringComparison.OrdinalIgnoreCase))
				{
					text2 = "dxt.powerbi.com";
				}
				ServerPool.Diagnostics.LogWarning($"GetPbiHostNameAndDatasetGuidForPBIDataset: Connection string is for a staging cluster. Permissions host name overriden for {clusterType}");
			}
			else if (!DataSourceMatchesHostNameCluster(connStrBuilder, pbiHostName))
			{
				ServerPool.Diagnostics.LogWarning("GetPbiHostNameAndDatasetGuidForPBIDataset: Pbi host name does not match data source host name.");
				return false;
			}
			updatedPbiHostName = text2;
			datasetGuid = text;
			return true;
		}

		protected override PreProcessedConnectionString PreProcessInternal(OleDbConnectionStringBuilder connStrBuilder, string tenantId, string puid, string certificateThumbprint, IPreProcessorDependencies dependencies, bool allowLocationOverrideExemption, string excelUserPrincipalName, string excelObjectId)
		{
			string clusterType = null;
			if (!allowLocationOverrideExemption || !ExemptTenantIds.IsExemptTenantId(tenantId) || !IsConnectionToStagingCluster(connStrBuilder, out clusterType))
			{
				GenerateLocation(connStrBuilder, tenantId, dependencies);
			}
			if (Uri.TryCreate(connStrBuilder["Location"] as string, UriKind.Absolute, out var result))
			{
				ServerPool.Diagnostics.LogInformation("PBI Cluster {0}, Cluster type {1}", result.Host.Replace('.', ' '), (clusterType != null) ? clusterType : "Not DXT or Daily");
			}
			PrefixInitialCatalogIfNecessary(connStrBuilder);
			connStrBuilder.Remove("Integrated Security");
			connStrBuilder.Remove("Identity Provider");
			connStrBuilder.SetCertificateAndUserId(dependencies, tenantId, puid, certificateThumbprint, excelUserPrincipalName, excelObjectId);
			PreProcessedConnectionString preProcessedConnectionString = new PreProcessedConnectionString();
			preProcessedConnectionString.ConnectionString = connStrBuilder.ConnectionString;
			preProcessedConnectionString.Provider = OleDbProvider.MsolapPublic;
			return preProcessedConnectionString;
		}

		private bool DataSourceMatchesHostNameCluster(OleDbConnectionStringBuilder connStrBuilder, string pbiHostName)
		{
			if (!connStrBuilder.TryGetValue(PropertyNames.DataSource, out var value))
			{
				ServerPool.Diagnostics.LogWarning("DataSourceMatchesHostNameCluster: Data source property not found");
				return false;
			}
			if (value == "https://analysis.windows.net/powerbi/api")
			{
				if (pbiHostName.Equals("app.powerbi.com", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				ServerPool.Diagnostics.LogWarning("DataSourceMatchesHostNameCluster: Data source is type PowerBILegacyProduction but request access host name is not the one for production");
				return false;
			}
			Uri uri = null;
			try
			{
				uri = new Uri(value);
			}
			catch (UriFormatException)
			{
				ServerPool.Diagnostics.LogError("DataSourceMatchesHostNameCluster: data source could not be parsed into a valid URI object");
				return false;
			}
			if (uri.Scheme.Equals("pbiazure", StringComparison.OrdinalIgnoreCase))
			{
				string[] array = uri.Host.Split('.');
				string[] array2 = pbiHostName.Split('.');
				if (array.Length != 3 || array2.Length != 3)
				{
					ServerPool.Diagnostics.LogWarning("DataSourceMatchesHostNameCluster: host name components lengths do not match");
					return false;
				}
				if (!array[0].Equals("api", StringComparison.OrdinalIgnoreCase) || !array2[0].Equals("app", StringComparison.OrdinalIgnoreCase))
				{
					ServerPool.Diagnostics.LogWarning("DataSourceMatchesHostNameCluster: unexpected first component of host names pbiHostname == app is {0}, datasourceHostName == api is {1}", array2[0].Equals("app", StringComparison.OrdinalIgnoreCase), array[0].Equals("api", StringComparison.OrdinalIgnoreCase));
					return false;
				}
				if (array[1].Equals(array2[1], StringComparison.OrdinalIgnoreCase) && array[2].Equals(array2[2], StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				ServerPool.Diagnostics.LogWarning("DataSourceMatchesHostNameCluster: Host name components for the request access host name and the data source host name do no match.");
			}
			return false;
		}

		private bool IsConnectionToStagingCluster(OleDbConnectionStringBuilder connStrBuilder, out string clusterType)
		{
			string value = null;
			clusterType = null;
			if (!connStrBuilder.TryGetValue(PropertyNames.DataSource, out value))
			{
				ServerPool.Diagnostics.LogInformation("IsConnectionToStagingCluster: No data source property in the connection string");
				return false;
			}
			if (value != "https://analysis.windows.net/powerbi/api")
			{
				ServerPool.Diagnostics.LogInformation("IsConnectionToStagingCluster: DataSource does not match the Staging cluster datasource.");
				return false;
			}
			string value2 = null;
			if (!connStrBuilder.TryGetValue("Location", out value2))
			{
				ServerPool.Diagnostics.LogInformation("IsConnectionToStagingCluster: No location property in the connection string");
				return false;
			}
			Uri result = null;
			if (!Uri.TryCreate(value2, UriKind.Absolute, out result))
			{
				ServerPool.Diagnostics.LogInformation("IsConnectionToStagingCluster: Location is not a valid URI");
				return false;
			}
			if (!StagingClusterHostNames.IsStagingClusterHostName(result.Host, out clusterType))
			{
				ServerPool.Diagnostics.LogInformation("IsConnectionToStagingCluster: Location URI Host does not match any of the staging cluster host names");
				return false;
			}
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(result.Query);
			if (nameValueCollection.AllKeys.Length != 2)
			{
				ServerPool.Diagnostics.LogInformation("IsConnectionToStagingCluster: Number of query parameters does not equal the expected count of 2. Number of query parameters {0}", nameValueCollection.AllKeys.Length);
				return false;
			}
			if (!string.Equals(nameValueCollection["vs"], "sobe_wowvirtualserver", StringComparison.OrdinalIgnoreCase))
			{
				ServerPool.Diagnostics.LogInformation("IsConnectionToStagingCluster: Location URI does not contain a virtual server query parameter that matches the expected Virtual server value");
				return false;
			}
			if (!string.Equals(nameValueCollection["db"], ExtractDbGuidFromInitialCatalog(connStrBuilder), StringComparison.OrdinalIgnoreCase))
			{
				ServerPool.Diagnostics.LogInformation("IsConnectionToStagingCluster: Location URI does not contain a db query parameter that matches the one in the Initial Catalog");
				return false;
			}
			ServerPool.Diagnostics.LogInformation("Connection is to a Staging PBI cluster. ClusterType {0}", clusterType);
			return true;
		}

		private void GenerateLocation(OleDbConnectionStringBuilder connStrBuilder, string tenantId, IPreProcessorDependencies dependencies)
		{
			string text = ExtractDbGuidFromInitialCatalog(connStrBuilder);
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new FormatException($"Failed to extract model guid from initial catalog: {connStrBuilder[PropertyNames.InitialCatalog] as string}");
			}
			string arg = dependencies.ResolveCluster(tenantId);
			connStrBuilder["Location"] = $"{arg}xmla?vs=sobe_wowvirtualserver&db={text}";
		}

		private bool CanExtractDbGuid(OleDbConnectionStringBuilder connStrBuilder)
		{
			string value = ExtractDbGuidFromInitialCatalog(connStrBuilder);
			bool flag = !string.IsNullOrWhiteSpace(value);
			ServerPool.Diagnostics.LogInformation("CanExtractDbGuid: Valid model guid={0}", flag);
			return flag;
		}

		private string ExtractDbGuidFromInitialCatalog(OleDbConnectionStringBuilder connStrBuilder)
		{
			if (connStrBuilder.TryGetValue(PropertyNames.InitialCatalogAliases, out var value))
			{
				return ExtractDbGuid(value);
			}
			return null;
		}

		private string ExtractDbGuid(string initialCatalog)
		{
			Match match = PropertyRegexes.InitialCatalog_Regex.Match(initialCatalog);
			if (match.Success)
			{
				return match.Groups[2].Value;
			}
			return null;
		}

		private void PrefixInitialCatalogIfNecessary(OleDbConnectionStringBuilder connStrBuilder)
		{
			if (connStrBuilder.TryGetValue(PropertyNames.InitialCatalogAliases, out var value))
			{
				Match match = PropertyRegexes.InitialCatalog_Regex.Match(value);
				if (match.Success && string.IsNullOrEmpty(match.Groups[1].Value))
				{
					connStrBuilder.Remove(PropertyNames.InitialCatalogAliases);
					connStrBuilder[PropertyNames.InitialCatalog] = string.Format(CultureInfo.InvariantCulture, "sobe_wowvirtualserver-{0}", new object[1] { value });
				}
			}
		}
	}

	internal class ConStrMsolapOnPrem : PreProcessingScenarioBase
	{
		private static readonly IEnumerable<string> MsolapOnPremForbiddenInputProperties = CommonMsolapForbiddenInputProperties.Except(new string[1] { "Gateway" });

		internal override PreProcessingScenario ID => PreProcessingScenario.MsolapOnPrem;

		protected override IEnumerable<string> ForbiddenInputProperties => MsolapOnPremForbiddenInputProperties;

		internal override bool IsMatch(OleDbConnectionStringBuilder connStrBuilder)
		{
			if (!connStrBuilder.IsMSOLAP())
			{
				return false;
			}
			if (!connStrBuilder.TryGetValue(PropertyNames.DataSourceAliases, out var value))
			{
				return false;
			}
			if (IsPBIDataSource(value) || value.StartsWith("asazure://", StringComparison.OrdinalIgnoreCase) || value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			return true;
		}

		protected override PreProcessedConnectionString PreProcessInternal(OleDbConnectionStringBuilder connStrBuilder, string tenantId, string puid, string certificateThumbprint, IPreProcessorDependencies dependencies, bool isExemptTenantId, string excelPrincipalName, string excelObjectId)
		{
			string uri = dependencies.ResolveCluster(tenantId);
			string query = string.Format(CultureInfo.InvariantCulture, "certificate={0}&tenantId={1}&puid={2}", new object[3] { certificateThumbprint, tenantId, puid });
			UriBuilder uriBuilder = new UriBuilder(uri);
			uriBuilder.Scheme = "dmts";
			uriBuilder.Query = query;
			connStrBuilder["Gateway"] = uriBuilder.Uri.GetComponents(UriComponents.PathAndQuery | UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Fragment, UriFormat.SafeUnescaped);
			PreProcessedConnectionString preProcessedConnectionString = new PreProcessedConnectionString();
			preProcessedConnectionString.ConnectionString = connStrBuilder.ConnectionString;
			preProcessedConnectionString.Provider = OleDbProvider.MsolapPublic;
			return preProcessedConnectionString;
		}
	}

	internal static readonly string[] CommonMsolapForbiddenInputProperties = new string[6] { "Gateway", "DMTSConnectionDetails", "EffectiveUserName", "CustomData", "Password", "Pwd" };

	private static readonly PreProcessingScenarioBase[] PreProcessingScenarios = new PreProcessingScenarioBase[2]
	{
		new ConStrMsolapPowerBI(),
		new ConStrMsolapOnPrem()
	};

	public static PreProcessedConnectionString PreProcess(Func<PreProcessingScenario, bool> featureSwitchCallback, string tenantId, string puid, string clientCertificateThumbprint, string originalConnectionString)
	{
		return PreProcess(featureSwitchCallback, tenantId, puid, clientCertificateThumbprint, originalConnectionString, new PreProcessorDependencies(), allowLocationOverrideExemption: false, null, null);
	}

	public static PreProcessedConnectionString PreProcess(Func<PreProcessingScenario, bool> featureSwitchCallback, string tenantId, string puid, string clientCertificateThumbprint, string originalConnectionString, bool allowLocationOverrideExemption)
	{
		return PreProcess(featureSwitchCallback, tenantId, puid, clientCertificateThumbprint, originalConnectionString, new PreProcessorDependencies(), allowLocationOverrideExemption, null, null);
	}

	public static PreProcessedConnectionString PreProcess(Func<PreProcessingScenario, bool> featureSwitchCallback, string tenantId, string puid, string clientCertificateThumbprint, string originalConnectionString, bool allowLocationOverrideExemption, string excelUserPrincipalName, string excelObjectId)
	{
		return PreProcess(featureSwitchCallback, tenantId, puid, clientCertificateThumbprint, originalConnectionString, new PreProcessorDependencies(), allowLocationOverrideExemption, excelUserPrincipalName, excelObjectId);
	}

	public static bool IsValidPBIDataSource(string originalConnectionString)
	{
		if (string.IsNullOrWhiteSpace(originalConnectionString))
		{
			return false;
		}
		OleDbConnectionStringBuilder connStrBuilder = new OleDbConnectionStringBuilder(originalConnectionString);
		ConStrMsolapPowerBI conStrMsolapPowerBI = new ConStrMsolapPowerBI();
		return conStrMsolapPowerBI.IsValidPBIDataSource(connStrBuilder);
	}

	public static bool GetPbiHostNameAndDatasetGuidForPBIDataset(string originalConnectionString, string pbiHostName, string tenantId, out string datasetGuid, out string updatedPbiHostName)
	{
		datasetGuid = null;
		updatedPbiHostName = null;
		if (string.IsNullOrWhiteSpace(originalConnectionString))
		{
			ServerPool.Diagnostics.LogError("GetPbiHostNameAndDatasetGuidForPBIDataset: Connection string is null or empty");
			return false;
		}
		if (string.IsNullOrWhiteSpace(pbiHostName))
		{
			ServerPool.Diagnostics.LogError("GetPbiHostNameAndDatasetGuidForPBIDataset: PBI hostname is null or empty");
			return false;
		}
		if (string.IsNullOrWhiteSpace(tenantId))
		{
			ServerPool.Diagnostics.LogError("GetPbiHostNameAndDatasetGuidForPBIDataset: TenantId is null or empty");
			return false;
		}
		ServerPool.Diagnostics.LogInformation("GetPbiHostNameAndDatasetGuidForPBIDataset: Host name: {0}", pbiHostName.Replace('.', ' '));
		OleDbConnectionStringBuilder connStrBuilder = new OleDbConnectionStringBuilder(originalConnectionString);
		ConStrMsolapPowerBI conStrMsolapPowerBI = new ConStrMsolapPowerBI();
		return conStrMsolapPowerBI.GetPbiHostNameAndDatasetGuidForPBIDataset(connStrBuilder, pbiHostName, tenantId, out datasetGuid, out updatedPbiHostName);
	}

	internal static PreProcessedConnectionString PreProcess(Func<PreProcessingScenario, bool> featureSwitchCallback, string tenantId, string puid, string clientCertificateThumbprint, string originalConnectionString, IPreProcessorDependencies dependencies, bool allowLocationOverrideExemption, string excelUserPrincipalName, string excelObjectId)
	{
		if (string.IsNullOrWhiteSpace(tenantId))
		{
			throw new ArgumentNullException("tenantId");
		}
		if (string.IsNullOrWhiteSpace(puid))
		{
			throw new ArgumentNullException("puid");
		}
		if (string.IsNullOrWhiteSpace(clientCertificateThumbprint))
		{
			throw new ArgumentNullException("clientCertificateThumbprint");
		}
		OleDbConnectionStringBuilder connStrBuilder = new OleDbConnectionStringBuilder(originalConnectionString);
		PreProcessingScenarioBase[] preProcessingScenarios = PreProcessingScenarios;
		foreach (PreProcessingScenarioBase preProcessingScenarioBase in preProcessingScenarios)
		{
			if (featureSwitchCallback(preProcessingScenarioBase.ID) && preProcessingScenarioBase.IsMatch(connStrBuilder))
			{
				return preProcessingScenarioBase.PreProcess(connStrBuilder, tenantId, puid, clientCertificateThumbprint, dependencies, allowLocationOverrideExemption, excelUserPrincipalName, excelObjectId);
			}
		}
		if (connStrBuilder.IsMSOLAP())
		{
			connStrBuilder.VerifyNoForbiddenProperties(CommonMsolapForbiddenInputProperties);
		}
		PreProcessedConnectionString preProcessedConnectionString = new PreProcessedConnectionString();
		preProcessedConnectionString.ConnectionString = originalConnectionString;
		preProcessedConnectionString.Provider = OleDbProvider.Default;
		return preProcessedConnectionString;
	}

	private static void VerifyNoForbiddenProperties(this OleDbConnectionStringBuilder connStrBuilder, IEnumerable<string> forbiddenProperties)
	{
		foreach (string forbiddenProperty in forbiddenProperties)
		{
			if (connStrBuilder.ContainsKey(forbiddenProperty))
			{
				ServerPool.Diagnostics.LogInformation("VerifyNoForbiddenProperties: Forbidden property in connection string. Property Name: {0}", forbiddenProperty);
				throw new ArgumentException(null, "originalConnectionString");
			}
		}
	}

	private static bool ContainsNoForbiddenProperties(this OleDbConnectionStringBuilder connStrBuilder, IEnumerable<string> forbiddenProperties)
	{
		foreach (string forbiddenProperty in forbiddenProperties)
		{
			if (connStrBuilder.ContainsKey(forbiddenProperty))
			{
				ServerPool.Diagnostics.LogInformation("ContainsNoForbiddenProperties: Forbidden property in connection string. Property Name: {0}", forbiddenProperty);
				return false;
			}
		}
		return true;
	}

	private static bool TryGetValue(this OleDbConnectionStringBuilder connectionString, string[] aliases, out string value)
	{
		value = null;
		foreach (string name in aliases)
		{
			if (connectionString.TryGetValue(name, out value))
			{
				return true;
			}
		}
		return false;
	}

	private static bool TryGetValue(this OleDbConnectionStringBuilder connectionString, string name, out string value)
	{
		value = null;
		if (connectionString.TryGetValue(name, out var _))
		{
			string text = connectionString[name] as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				text = text.Trim();
				if (text.Length > 0)
				{
					value = text;
					return true;
				}
			}
		}
		return false;
	}

	private static string GetValue(this OleDbConnectionStringBuilder connectionString, string[] aliases)
	{
		if (!connectionString.TryGetValue(aliases, out var value))
		{
			throw new ArgumentException("Connection String");
		}
		return value;
	}

	private static string GetValue(this OleDbConnectionStringBuilder connectionString, string name)
	{
		if (!connectionString.TryGetValue(name, out var value))
		{
			throw new ArgumentException("Connection String");
		}
		return value;
	}

	private static bool HasValue(this OleDbConnectionStringBuilder connectionString, string name)
	{
		string value;
		return connectionString.TryGetValue(name, out value);
	}

	private static void Remove(this OleDbConnectionStringBuilder connectionString, params string[] aliases)
	{
		foreach (string keyword in aliases)
		{
			connectionString.Remove(keyword);
		}
	}

	private static bool IsPBIDataSource(this OleDbConnectionStringBuilder connStrBuilder)
	{
		if (!connStrBuilder.TryGetValue(PropertyNames.DataSourceAliases, out var value))
		{
			return false;
		}
		return IsPBIDataSource(value);
	}

	private static bool IsPBIDataSource(string dataSource)
	{
		if (!string.Equals(dataSource, "https://analysis.windows-int.net/powerbi/api", StringComparison.OrdinalIgnoreCase) && !string.Equals(dataSource, "https://analysis.windows.net/powerbi/api", StringComparison.OrdinalIgnoreCase))
		{
			return dataSource.StartsWith("pbiazure://", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool IsMSOLAP(this OleDbConnectionStringBuilder connStrBuilder)
	{
		if (!connStrBuilder.TryGetValue("Provider", out var value))
		{
			return false;
		}
		return value.StartsWith("MSOLAP", StringComparison.OrdinalIgnoreCase);
	}

	private static void SetCertificateAndUserId(this OleDbConnectionStringBuilder connStrBuilder, IPreProcessorDependencies dependencies, string excelTenantId, string excelPuid, string certificateThumbprint, string excelUserPrincipalName, string excelObjectId)
	{
		connStrBuilder.Remove(PropertyNames.UserIdAliases);
		string text = null;
		string text2 = null;
		string text3 = null;
		try
		{
			UserInfoResult userInfo = dependencies.GetUserInfo(excelTenantId, excelPuid);
			text = userInfo.UserPrincipalName;
			text2 = userInfo.ObjectId;
			text3 = userInfo.TenantId;
			if (excelUserPrincipalName != null && !string.Equals(text, excelUserPrincipalName, StringComparison.OrdinalIgnoreCase))
			{
				ServerPool.Diagnostics.LogWarning("UPN returned by PBI does not match the Excel UPN. PBI UPN will be used");
			}
			if (excelObjectId != null && !string.Equals(text2, excelObjectId, StringComparison.OrdinalIgnoreCase))
			{
				ServerPool.Diagnostics.LogWarning("OID returned by PBI does not match the Excel OID. OID returned by PBI will be used.");
			}
			if (!string.Equals(excelTenantId, userInfo.TenantId, StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(userInfo.ObjectId) || string.IsNullOrWhiteSpace(userInfo.UserPrincipalName))
			{
				ServerPool.Diagnostics.LogWarning("Received invalid user information for PBITenantIdMatchesExcelTenantId={0}, IsPbiOIDNull={1}, IsPbiUPNNull={2}", string.Equals(excelTenantId, userInfo.TenantId, StringComparison.OrdinalIgnoreCase), string.IsNullOrWhiteSpace(userInfo.ObjectId), string.IsNullOrWhiteSpace(userInfo.UserPrincipalName));
				throw new BIAzureOperationException(string.Format(CultureInfo.InvariantCulture, "Received invalid user information for {0}", new object[1] { text3 }));
			}
		}
		catch (SerializationException)
		{
			if (excelUserPrincipalName == null || excelObjectId == null)
			{
				ServerPool.Diagnostics.LogWarning("Rethrow:  Serialization exception when fetching User info. : IsExcelObjectIdNull={0}, IsExcelUPNNull={1}", excelObjectId == null, excelUserPrincipalName == null);
				throw;
			}
			ServerPool.Diagnostics.LogWarning("FallBack: Serialization exception when fetching User info: Fall back to OID and PUID values provided by Excel.");
			text = excelUserPrincipalName;
			text2 = excelObjectId;
			text3 = excelTenantId;
		}
		connStrBuilder["Certificate"] = certificateThumbprint;
		connStrBuilder[PropertyNames.UserId] = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}", text, text3, excelPuid, text2);
	}
}
