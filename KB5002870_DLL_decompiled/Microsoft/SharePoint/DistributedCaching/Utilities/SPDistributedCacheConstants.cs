using System.Collections.Generic;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

internal class SPDistributedCacheConstants
{
	internal const string SPDistributedCacheClusterConfigDB = "SPVelocityConfigDB";

	internal const string SPDistributedCacheClusterName = "SPDistributedCacheCluster";

	internal const string SPDistributedCacheClusterProviderName = "SPDistributedCacheClusterProvider";

	internal const int SPCachePort = 22233;

	internal const int SPClusterPort = 22234;

	internal const int SPArbitrationPort = 22235;

	internal const int SPReplicationPort = 22236;

	internal const string SPDistributedCacheServiceAccount = "NT Authority\\Network Service";

	internal const string VelocityConfigRegKeyPath = "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Configuration";

	internal const string VelocityProvidersRegKeyPath = "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\";

	internal const string VelocityFeatureInstallRegKeyPath = "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Features\\";

	internal const string VelocityInstallRegKeyPath = "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\";

	internal const string VelocityFirewallRuleTcpIn = "AppFabric Caching Service (TCP-In)";

	internal const string VelocityFirewallRuleTcpOut = "AppFabric Caching Service (TCP-Out)";

	internal const string VelocityFirewallRemoteSvcRPC = "Remote Service Management (RPC)";

	internal const string VelocityFirewallRemoteSvcRPCEPMAP = "Remote Service Management (RPC-EPMAP)";

	internal const string VelocityFirewallRemoteSvcNPIn = "Remote Service Management (NP-In)";

	internal const string VelocityFirewallRemoteSvcGroupName = "@FirewallAPI.dll,-29502";

	internal const string VelocityWindowsServiceName = "AppFabricCachingService";

	internal const string SP_END_CLIENT_VERSION = "3";

	internal const string ReservedPortsRegKeyPath = "SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters\\";

	internal const string ReservedPorts = "ReservedPorts";

	internal const string CredentialSettingsName = "DistributedCache";

	internal const string DistributedCacheConfigFileName = "DistributedCacheService.exe.config";

	internal static readonly HashSet<string> VelocityFirewallRuleTcpInTranslatedNames = new HashSet<string> { "AppFabric 快取服務 (TCP-In)", "AppFabric 缓存服务(TCP 入站)", "AppFabric-Cachedienst (TCP-In)", "Servicio de almacenamiento en caché de AppFabric (TCP de entrada)", "Service de mise en cache d'AppFabric (TCP-Entrant)", "Servizio di memorizzazione nella cache di AppFabric (TCP-In)", "AppFabric キャッシュ サービス (TCP-In)", "AppFabric 캐싱 서비스(TCP-In)", "Serviço de Cache do AppFabric (TCP-Entrada)", "Служба кэша AppFabric (TCP — входящий трафик)" };

	internal static readonly HashSet<string> VelocityFirewallRuleTcpOutTranslatedNames = new HashSet<string> { "AppFabric 快取服務 (TCP-Out)", "AppFabric 缓存服务(TCP 出站)", "AppFabric-Cachedienst (TCP-Out)", "Servicio de almacenamiento en caché de AppFabric (TCP de salida)", "Service de mise en cache d'AppFabric (TCP-Sortant)", "Servizio di memorizzazione nella cache di AppFabric (TCP-Out)", "AppFabric キャッシュ サービス (TCP-Out)", "AppFabric 캐싱 서비스(TCP-Out)", "Serviço de Cache do AppFabric (TCP-Saída)", "Служба кэша AppFabric (TCP — исходящий трафик)" };
}
