using System;
using System.Web.UI.HtmlControls;

namespace Microsoft.Office.Project.PWA;

public struct LTBtnTreeStruct
{
	public HtmlGenericControl treeDiv;

	public string iFrameName;

	public HtmlButton treeBtn;

	public Guid lookupTableUid;

	public bool multiVal;

	public bool leafOnly;

	public string currency;

	public string selectedVals;

	public LTBtnTreeStruct(HtmlGenericControl div, string iFrameName, HtmlButton btn, Guid ltUid, bool multiVal, bool leafOnly, string currency, string selectedVals)
	{
		treeDiv = div;
		this.iFrameName = iFrameName;
		treeBtn = btn;
		lookupTableUid = ltUid;
		this.multiVal = multiVal;
		this.leafOnly = leafOnly;
		this.currency = currency;
		this.selectedVals = selectedVals;
	}
}
