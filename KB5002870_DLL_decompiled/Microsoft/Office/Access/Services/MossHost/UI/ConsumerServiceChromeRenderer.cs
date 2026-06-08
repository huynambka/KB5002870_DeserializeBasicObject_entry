using System.Web.UI;
using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.MossHost.UI;

internal class ConsumerServiceChromeRenderer : ChromeRendererBase
{
	public ConsumerServiceChromeRenderer(ChromeRenderOptions renderOptions)
		: base(renderOptions)
	{
	}

	public override void Render(HtmlTextWriter writer)
	{
		SafeSPWeb web = Microsoft.Office.Access.Services.Host.MossHost.GetContextSite().Web;
		NavigationOptions navigationOptions = ChromeRendererBase.CreateNavigationOptions(web);
		writer.WriteBeginTag("div");
		writer.WriteAttribute("data-ms-control", "SP.UI.Controls.Navigation");
		writer.WriteAttribute("style", "background-color:#A4373A; height:30px;");
		writer.Write('>');
		writer.Write("<a class=\"ms-core-suiteLink-a\" style=\"padding: 5px 20px;\"><span class=\"chromeControl_topheader_apptitle\">{0}</span></a>", navigationOptions.AppTitle);
		writer.Write("<a style=\"color: white;float: right;padding: 5px;\" href=\"#\" onclick=\"{0}\"><span>Customize in Access</span></a>", ChromeRendererBase.GetOpenInAccessLink());
		writer.WriteEndTag("div");
	}
}
