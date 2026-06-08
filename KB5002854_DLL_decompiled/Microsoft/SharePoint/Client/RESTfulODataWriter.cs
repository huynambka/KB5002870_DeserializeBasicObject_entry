namespace Microsoft.SharePoint.Client;

public abstract class RESTfulODataWriter
{
	internal abstract object UnderlyingODataWriter { get; }

	internal abstract void Flush();

	internal abstract void WriteEnd();

	internal abstract void WriteStart(RESTfulODataEntry entry);

	internal abstract void WriteStart(RESTfulODataFeed feed);

	internal abstract void WriteStart(RESTfulODataNavigationLink navigationLink);
}
