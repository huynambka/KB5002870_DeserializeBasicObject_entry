using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Common.Utils;

[ComImport]
[Guid("8CC497C3-A1DF-11ce-8098-00AA0047BE5D")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
public interface ITextFont
{
	ITextFont Duplicate { get; }

	void Placeholder_SetDuplicate();

	void Placeholder_CanChange();

	void Placeholder_IsEqual();

	void Placeholder_Reset();

	void Placeholder_GetStyle();

	void Placeholder_SetStyle();

	TomBool AllCaps { get; set; }

	TomAnimation Animation { get; set; }

	int BackColor { get; set; }

	TomBool Bold { get; set; }

	TomBool Emboss { get; set; }

	int ForeColor { get; set; }

	TomBool Hidden { get; set; }

	TomBool Engrave { get; set; }

	TomBool Italic { get; set; }

	void Placeholder_GetKerning();

	void Placeholder_SetKerning();

	void Placeholder_GetLanguageID();

	void Placeholder_SetLanguageID();

	string Name { get; set; }

	TomBool Outline { get; set; }

	void Placeholder_GetPosition();

	void Placeholder_SetPosition();

	TomBool Protected { get; set; }

	TomBool Shadow { get; set; }

	float Size { get; set; }

	TomBool SmallCaps { get; set; }

	void Placeholder_GetSpacing();

	void Placeholder_SetSpacing();

	TomBool StrikeThrough { get; set; }

	TomBool Subscript { get; set; }

	TomBool Superscript { get; set; }

	TomUnderline Underline { get; set; }

	int Weight { get; set; }
}
