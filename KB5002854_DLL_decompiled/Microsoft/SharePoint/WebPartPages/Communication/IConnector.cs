namespace Microsoft.SharePoint.WebPartPages.Communication;

internal interface IConnector
{
	InterfaceProperties GetInterfacePropertiesByName(string interfaceName);

	ConnectionRunAt CanRunAt();

	void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt);

	void PartCommunicationInit();

	void PartCommunicationMain();
}
