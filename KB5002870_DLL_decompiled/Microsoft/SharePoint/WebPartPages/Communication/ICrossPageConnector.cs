namespace Microsoft.SharePoint.WebPartPages.Communication;

internal interface ICrossPageConnector : IConnector
{
	ConnectionRunAt RunAt { set; }

	string InterfaceName { get; }
}
