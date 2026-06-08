using System;
using System.Globalization;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal class TargetContentFarmInfoApiHttpClient : AbstractAzureApiHttpClient, ITargetContentFarmInfoApiClient
{
	internal TargetContentFarmInfoApiHttpClient(HttpMessageHandler messageHandler, IAzureBackendApiConfiguration config, string nodeName)
		: base(messageHandler, (IAzureApiConfiguration)config, nodeName, string.Format(CultureInfo.InvariantCulture, "Azure Migration Broker (Info) {0}: ", new object[1] { ((IAzureApiConfiguration)config).FarmId }))
	{
		((AbstractAzureApiHttpClient)this).ConnectionLimit = Math.Max(2, config.NumberOfFlows * 2);
	}

	public TargetContentFarmInfo GetTargetContentFarmInfo(string targetContentFarm, X509Store keyStore)
	{
		TargetContentFarmInfoWrapperItem targetContentFarmInfoFromApi = GetTargetContentFarmInfoFromApi(targetContentFarm);
		if (targetContentFarmInfoFromApi == null)
		{
			throw new ArgumentException("Can't find information for target content farm");
		}
		return TargetContentFarmInfo.CreateFromTargetContentFarmInfoHttpItem(targetContentFarm, targetContentFarmInfoFromApi, keyStore);
	}

	private TargetContentFarmInfoWrapperItem GetTargetContentFarmInfoFromApi(string targetContentFarm)
	{
		string text = $"index-internal/migration/{targetContentFarm}";
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(8255515u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "{0}Getting target content farm info for '{1}'", new object[2]
			{
				((AbstractAzureApiHttpClient)this).LogPrefix,
				targetContentFarm
			});
		}
		HttpResponseMessage httpResponseMessage = ((AbstractAzureApiHttpClient)this).ReadData(text, true);
		return ((AbstractAzureApiHttpClient)this).ParseRequestJson<TargetContentFarmInfoWrapperItem>(httpResponseMessage.Content.ReadAsStreamAsync().Result);
	}
}
