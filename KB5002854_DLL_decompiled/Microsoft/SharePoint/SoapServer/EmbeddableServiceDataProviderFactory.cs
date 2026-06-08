using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.SoapServer;

public class EmbeddableServiceDataProviderFactory
{
	private static readonly Guid SharePointEventPageEmbedServiceKillSwitch = new Guid("cf4a3f00-ad17-40c0-9fef-0db395699bb7");

	public static EmbeddableDataProvider CreateEmbeddableDataProvider(string urlDecoded)
	{
		if (SharePointDocDataProvider.ShouldHandleUrl(urlDecoded))
		{
			return new SharePointDocDataProvider(urlDecoded);
		}
		if (O365VideoDataProvider.ShouldHandleUrl(urlDecoded))
		{
			return new O365VideoDataProvider(urlDecoded);
		}
		if (!SPKillSwitch.IsActivated(SharePointEventPageEmbedServiceKillSwitch, "3/27/2017", "SOX_EmbedService_SharePointEventPage") && SharePointEventPageDataProvider.ShouldHandleUrl(urlDecoded))
		{
			return new SharePointEventPageDataProvider(urlDecoded);
		}
		if (SharePointPageDataProvider.ShouldHandleUrl(urlDecoded))
		{
			return new SharePointPageDataProvider(urlDecoded);
		}
		if (SharePointCrossTenantDataProvider.ShouldHandleUrl(urlDecoded))
		{
			return new SharePointCrossTenantDataProvider(urlDecoded);
		}
		if (OEmbedDataProvider.ShouldHandleUrl(urlDecoded, out var embedProvider))
		{
			using Dictionary<string, DataProviderType>.Enumerator enumerator = embedProvider.ServiceUrl.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return new OEmbedDataProvider(enumerator.Current.Key, urlDecoded);
			}
		}
		if (YouTubeDataProvider.ShouldHandleUrl(urlDecoded))
		{
			return new YouTubeDataProvider(urlDecoded);
		}
		if (BingURLPreviewDataProvider.ShouldHandleUrl(urlDecoded))
		{
			return new BingURLPreviewDataProvider(urlDecoded);
		}
		return null;
	}
}
