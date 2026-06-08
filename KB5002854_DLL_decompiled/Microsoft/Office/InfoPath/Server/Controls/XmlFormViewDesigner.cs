using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Web.UI.Design;
using System.Web.UI.Design.WebControls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

public sealed class XmlFormViewDesigner : CompositeControlDesigner
{
	internal enum Region
	{
		Form
	}

	private XmlFormView _hostComponent;

	public override bool AllowResize => true;

	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		_hostComponent = (XmlFormView)component;
	}

	public override string GetDesignTimeHtml(DesignerRegionCollection regions)
	{
		return BuildDesignTimeHtml();
	}

	private string BuildDesignTimeHtml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlFormViewDesignFormWillBeRenderedHere);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<table style='width={0};height:{1};background-color:white;'>\r\n\t\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t</tr>\r\n\t\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t\t<td style='text-align:center;vertical-align:middle;font-family:Verdana; font-size:9pt;'>\r\n\t\t\t\t\t\t\t\t{2}\r\n\t\t\t\t\t\t\t</td>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t</tr>\r\n\t\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t</tr>\r\n\t\t\t\t\t</table>", new object[3]
		{
			HttpEncodingUtility.HtmlAttributeEncode(_hostComponent.Width.ToString()),
			HttpEncodingUtility.HtmlAttributeEncode(_hostComponent.Height.ToString()),
			SPHttpUtility.HtmlEncode(text)
		});
		return stringBuilder.ToString();
	}
}
