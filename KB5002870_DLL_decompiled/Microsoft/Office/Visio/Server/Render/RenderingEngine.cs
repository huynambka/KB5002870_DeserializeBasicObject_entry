using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Server.TextServices;

namespace Microsoft.Office.Visio.Server.Render;

internal static class RenderingEngine
{
	public static RenderingPage ProcessPage(Page page, IRenderingObserver observer, HighContrastSettings hcSettings)
	{
		ThreadTextShared threadTextShared = null;
		RenderingPage renderingPage = new RenderingPage(page.Name);
		try
		{
			Shape.CachingEnabled = true;
			threadTextShared = new ThreadTextShared();
			renderingPage.Translate(page, observer, hcSettings);
			return renderingPage;
		}
		finally
		{
			Shape.CachingEnabled = false;
			threadTextShared.Dispose();
		}
	}
}
