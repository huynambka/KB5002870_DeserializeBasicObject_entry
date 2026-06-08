namespace Microsoft.SharePoint.WebPartPages.Communication;

internal interface ITransformer : IConnector
{
	string ConsumerInterfaceName { get; }

	string ProviderInterfaceName { get; }

	ConnectionRunAt RunAt { set; }

	int Qualifier { get; set; }

	string GetTransformName();

	string GetClientSideRegisterScript();
}
