using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ClientSideComponent;

internal sealed class OdspListInPlaceNavigationGenerator
{
	internal void RenderOnePageManifest(HttpResponse response, Page page)
	{
		ModuleLink moduleLink = new ModuleLink();
		moduleLink.ManifestName = "SPList";
		moduleLink.ScenarioName = "SPList";
		moduleLink.Page = page;
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		using SPTextWriter textWriter = new SPTextWriter(sPChunkedStringBuffer, CultureInfo.InvariantCulture);
		using HtmlTextWriter writer = SPUtility.CreateHtmlTextWriter(SPContext.Current.HttpRequestContext, textWriter);
		moduleLink.PostRender(writer);
		response.Write(sPChunkedStringBuffer.ToString());
	}
}
