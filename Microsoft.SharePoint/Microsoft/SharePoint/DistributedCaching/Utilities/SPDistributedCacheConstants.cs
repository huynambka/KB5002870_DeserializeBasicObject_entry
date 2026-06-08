using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A1F RID: 6687
	internal class SPDistributedCacheConstants
	{
		// Token: 0x0400AC5C RID: 44124
		internal const string SPDistributedCacheClusterConfigDB = "SPVelocityConfigDB";

		// Token: 0x0400AC5D RID: 44125
		internal const string SPDistributedCacheClusterName = "SPDistributedCacheCluster";

		// Token: 0x0400AC5E RID: 44126
		internal const string SPDistributedCacheClusterProviderName = "SPDistributedCacheClusterProvider";

		// Token: 0x0400AC5F RID: 44127
		internal const int SPCachePort = 22233;

		// Token: 0x0400AC60 RID: 44128
		internal const int SPClusterPort = 22234;

		// Token: 0x0400AC61 RID: 44129
		internal const int SPArbitrationPort = 22235;

		// Token: 0x0400AC62 RID: 44130
		internal const int SPReplicationPort = 22236;

		// Token: 0x0400AC63 RID: 44131
		internal const string SPDistributedCacheServiceAccount = "NT Authority\\Network Service";

		// Token: 0x0400AC64 RID: 44132
		internal const string VelocityConfigRegKeyPath = "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Configuration";

		// Token: 0x0400AC65 RID: 44133
		internal const string VelocityProvidersRegKeyPath = "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Providers\\AppFabricCaching\\";

		// Token: 0x0400AC66 RID: 44134
		internal const string VelocityFeatureInstallRegKeyPath = "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\Features\\";

		// Token: 0x0400AC67 RID: 44135
		internal const string VelocityInstallRegKeyPath = "SOFTWARE\\Microsoft\\AppFabric\\V1.0\\";

		// Token: 0x0400AC68 RID: 44136
		internal const string VelocityFirewallRuleTcpIn = "AppFabric Caching Service (TCP-In)";

		// Token: 0x0400AC69 RID: 44137
		internal const string VelocityFirewallRuleTcpOut = "AppFabric Caching Service (TCP-Out)";

		// Token: 0x0400AC6A RID: 44138
		internal const string VelocityFirewallRemoteSvcRPC = "Remote Service Management (RPC)";

		// Token: 0x0400AC6B RID: 44139
		internal const string VelocityFirewallRemoteSvcRPCEPMAP = "Remote Service Management (RPC-EPMAP)";

		// Token: 0x0400AC6C RID: 44140
		internal const string VelocityFirewallRemoteSvcNPIn = "Remote Service Management (NP-In)";

		// Token: 0x0400AC6D RID: 44141
		internal const string VelocityFirewallRemoteSvcGroupName = "@FirewallAPI.dll,-29502";

		// Token: 0x0400AC6E RID: 44142
		internal const string VelocityWindowsServiceName = "AppFabricCachingService";

		// Token: 0x0400AC6F RID: 44143
		internal const string SP_END_CLIENT_VERSION = "3";

		// Token: 0x0400AC70 RID: 44144
		internal const string ReservedPortsRegKeyPath = "SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters\\";

		// Token: 0x0400AC71 RID: 44145
		internal const string ReservedPorts = "ReservedPorts";

		// Token: 0x0400AC72 RID: 44146
		internal const string CredentialSettingsName = "DistributedCache";

		// Token: 0x0400AC73 RID: 44147
		internal const string DistributedCacheConfigFileName = "DistributedCacheService.exe.config";

		// Token: 0x0400AC74 RID: 44148
		internal static readonly HashSet<string> VelocityFirewallRuleTcpInTranslatedNames = new HashSet<string> { "AppFabric 快取服務 (TCP-In)", "AppFabric 缓存服务(TCP 入站)", "AppFabric-Cachedienst (TCP-In)", "Servicio de almacenamiento en caché de AppFabric (TCP de entrada)", "Service de mise en cache d'AppFabric (TCP-Entrant)", "Servizio di memorizzazione nella cache di AppFabric (TCP-In)", "AppFabric キャッシュ サービス (TCP-In)", "AppFabric 캐싱 서비스(TCP-In)", "Serviço de Cache do AppFabric (TCP-Entrada)", "Служба кэша AppFabric (TCP — входящий трафик)" };

		// Token: 0x0400AC75 RID: 44149
		internal static readonly HashSet<string> VelocityFirewallRuleTcpOutTranslatedNames = new HashSet<string> { "AppFabric 快取服務 (TCP-Out)", "AppFabric 缓存服务(TCP 出站)", "AppFabric-Cachedienst (TCP-Out)", "Servicio de almacenamiento en caché de AppFabric (TCP de salida)", "Service de mise en cache d'AppFabric (TCP-Sortant)", "Servizio di memorizzazione nella cache di AppFabric (TCP-Out)", "AppFabric キャッシュ サービス (TCP-Out)", "AppFabric 캐싱 서비스(TCP-Out)", "Serviço de Cache do AppFabric (TCP-Saída)", "Служба кэша AppFabric (TCP — исходящий трафик)" };
	}
}
