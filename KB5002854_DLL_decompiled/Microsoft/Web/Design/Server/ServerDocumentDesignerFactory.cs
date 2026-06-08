namespace Microsoft.Web.Design.Server;

public static class ServerDocumentDesignerFactory
{
	public static IServerDocumentDesigner CreateDocumentDesigner(string documentUrl, string webUrl, string contextUrl, IServerWebApplication webApplication)
	{
		return new ServerDocument(documentUrl, webUrl, contextUrl, webApplication);
	}
}
