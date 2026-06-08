namespace Microsoft.SharePoint.Client;

public abstract class RESTfulODataMessageWriter
{
	internal abstract void WriteServiceDocument(RESTfulODataServiceDocument serviceDocument);
}
