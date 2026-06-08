using System.Web.UI;

namespace Microsoft.Web.Design.Server;

public sealed class WebControlMarkupService
{
	private WebControlMarkupService()
	{
	}

	public static string GenerateDesignTimeHtml(Control control, string pageUrl, string webUrl)
	{
		IServerDocumentDesigner serverDocumentDesigner = ServerDocumentDesignerFactory.CreateDocumentDesigner(pageUrl, webUrl, pageUrl, null);
		IServerElementDesigner serverElementDesigner = serverDocumentDesigner.AddControlToZone(control, null);
		string previewHtml = serverElementDesigner.PreviewHtml;
		serverDocumentDesigner.Destroy();
		return previewHtml;
	}

	public static string GeneratePersistenceHtml(Control control, string pageUrl, string webUrl)
	{
		IServerDocumentDesigner serverDocumentDesigner = ServerDocumentDesignerFactory.CreateDocumentDesigner(pageUrl, webUrl, pageUrl, null);
		IServerElementDesigner serverElementDesigner = serverDocumentDesigner.AddControlToZone(control, null);
		string outerHtml = serverElementDesigner.Markup.OuterHtml;
		serverDocumentDesigner.Destroy();
		return outerHtml;
	}
}
