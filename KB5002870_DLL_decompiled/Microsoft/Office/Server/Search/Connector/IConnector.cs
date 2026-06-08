namespace Microsoft.Office.Server.Search.Connector;

public interface IConnector
{
	IIndexableItem FetchItem(IConnectionContext context);
}
