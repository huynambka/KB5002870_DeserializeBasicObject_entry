namespace Microsoft.AnalysisServices.AdomdClient;

internal class OnPremFromCloudAccessTranportClient
{
	internal IMDExternalDataChannel ExternalDataChannel;

	internal OnPremFromCloudAccessTranportClient(int timeoutInSeconds, string configurationProperties)
	{
		using (new ActCtxHelper("Microsoft.DataProxy.NativeClient.dll.manifest"))
		{
			ExternalDataChannel = (IMDExternalDataChannel)new DataProxyTransportChannel();
			ExternalDataChannel.Initialize(timeoutInSeconds, configurationProperties);
		}
	}

	internal OnPremFromCloudAccessStream GetTransportStream(string connectionString, DataType desiredRequestType, DataType desiredResponseType)
	{
		ExternalDataChannel.OpenConnection(connectionString, null, out var out_ppConnection);
		return new OnPremFromCloudAccessStream(desiredRequestType, desiredResponseType, (IMDExternalConnection)out_ppConnection);
	}
}
