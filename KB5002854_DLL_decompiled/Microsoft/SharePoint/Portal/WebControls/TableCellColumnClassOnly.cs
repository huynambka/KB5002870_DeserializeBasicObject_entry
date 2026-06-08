using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class TableCellColumnClassOnly : TableCell
{
	public string Class;

	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<th class=\"");
		output.Write(HttpEncodingUtility.HtmlAttributeEncode(Class));
		output.Write("\"></th>");
	}
}
