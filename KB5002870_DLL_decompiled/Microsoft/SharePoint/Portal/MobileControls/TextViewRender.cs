using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.MobileControls;

namespace Microsoft.SharePoint.Portal.MobileControls;

internal class TextViewRender : TextView
{
	public string RenderMarkup(MobilePage page)
	{
		StringWriter stringWriter = new StringWriter(new StringBuilder(), CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = page.Adapter.CreateTextWriter(stringWriter);
		Page = page;
		OnRender(htmlTextWriter);
		string result = htmlTextWriter.InnerWriter.ToString();
		htmlTextWriter.Dispose();
		stringWriter.Dispose();
		return result;
	}
}
