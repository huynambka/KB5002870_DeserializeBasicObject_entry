using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class ExportExcelDriverList : ExportExcel
{
	public ExportExcelDriverList(string pagetitle)
		: base(pagetitle)
	{
	}

	public override void OverrideCellProperties(XmlGridRow row, XmlGridColumn col, ref string cellstyle, ref string cellhref, ref string datatype, ref string data)
	{
		if (col is XmlGridLinkColumn)
		{
			cellstyle = null;
			cellhref = null;
		}
		base.OverrideCellProperties(row, col, ref cellstyle, ref cellhref, ref datatype, ref data);
	}
}
