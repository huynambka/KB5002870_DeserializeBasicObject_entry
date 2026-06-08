using System;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class TreePickerLookupTableModelDropper : TreePickerDataModel
{
	public string PsiUrl { get; set; }

	public Guid LtUid { get; set; }

	public Guid ProjUid { get; set; }

	public DateFormatType Format { get; set; }

	public override string TreePickerModelConstructorScript => string.Format("new ProjectServer.TreePicker.LookupTableModel({0}, unescape({1}), '{2}', '{3}', unescape('{4}'), '{5}', '{6}')", string.IsNullOrEmpty(base.Data) ? "null" : base.Data, string.IsNullOrEmpty(PsiUrl) ? "escape(window.pwaRelativeUrl)" : ("'" + PJUtility.PJEscape(PsiUrl) + "'"), LtUid, PJContext.Current.PageLCID, PJUtility.PJEscape(PJContext.Current.ServerCurrency), Format, ProjUid);

	public TreePickerLookupTableModelDropper(string targetDivId, Guid ltUid)
		: base(targetDivId)
	{
		LtUid = ltUid;
		Format = DateFormatType.ShortDateTime;
	}
}
