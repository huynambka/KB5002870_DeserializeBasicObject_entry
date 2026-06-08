using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010AA RID: 4266
	internal sealed class OdspListInPlaceNavigationGenerator
	{
		// Token: 0x0600AC26 RID: 44070 RVA: 0x004540F0 File Offset: 0x004522F0
		internal void RenderOnePageManifest(HttpResponse response, Page page)
		{
			Microsoft.SharePoint.WebControls.ModuleLink moduleLink = new Microsoft.SharePoint.WebControls.ModuleLink();
			moduleLink.ManifestName = "SPList";
			moduleLink.ScenarioName = "SPList";
			moduleLink.Page = page;
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				using (SPTextWriter sptextWriter = new SPTextWriter(spchunkedStringBuffer, CultureInfo.InvariantCulture))
				{
					using (HtmlTextWriter htmlTextWriter = SPUtility.CreateHtmlTextWriter(SPContext.Current.HttpRequestContext, sptextWriter))
					{
						moduleLink.PostRender(htmlTextWriter);
						response.Write(spchunkedStringBuffer.ToString());
					}
				}
			}
		}
	}
}
