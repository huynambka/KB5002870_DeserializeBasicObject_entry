using System;
using System.Collections.Concurrent;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal sealed class ContentFarmCertManager
{
	private static Lazy<ContentFarmCertManager> instance;

	private readonly ITargetContentFarmInfoApiClient targetContentFarmInfoApi;

	private readonly ConcurrentDictionary<string, TargetContentFarmInfo> targetContentFarmInfos;

	private readonly ThreadLocal<X509Store> keyStore = new ThreadLocal<X509Store>(() => new X509Store(StoreName.My, StoreLocation.LocalMachine));

	internal X509Store KeyStore => keyStore.Value;

	internal static ContentFarmCertManager Instance => instance.Value;

	private ContentFarmCertManager(ITargetContentFarmInfoApiClient targetContentFarmInfoApi)
	{
		this.targetContentFarmInfoApi = targetContentFarmInfoApi;
		targetContentFarmInfos = new ConcurrentDictionary<string, TargetContentFarmInfo>();
	}

	internal static void Initialize(ITargetContentFarmInfoApiClient targetContentFarmInfoApi)
	{
		instance = new Lazy<ContentFarmCertManager>(() => new ContentFarmCertManager(targetContentFarmInfoApi));
	}

	internal TargetContentFarmInfo GetTargetContentFarmInfo(string targetContentFarm)
	{
		return targetContentFarmInfos.GetOrAdd(targetContentFarm, (string key) => targetContentFarmInfoApi.GetTargetContentFarmInfo(key, KeyStore));
	}
}
