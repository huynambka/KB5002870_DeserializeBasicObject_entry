using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Common.Utils;

[ComImport]
[Guid("8CC497C4-A1DF-11CE-8098-00AA0047BE5D")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
public interface ITextPara
{
	void Placeholder_GetDuplicate();

	void Placeholder_SetDuplicate();

	void Placeholder_CanChange();

	void Placeholder_IsEqual();

	void Placeholder_Reset();

	void Placeholder_GetStyle();

	void Placeholder_SetStyle();

	TomAlignment Alignment { get; set; }

	void Placeholder_GetHyphenation();

	void Placeholder_SetHyphenation();

	float FirstLineIndent { get; }

	void Placeholder_GetKeepTogether();

	void Placeholder_SetKeepTogether();

	void Placeholder_GetKeepWithNext();

	void Placeholder_SetKeepWithNext();

	float LeftIndent { get; }

	void Placeholder_GetLineSpacing();

	void Placeholder_GetLineSpacingRule();

	void Placeholder_GetListAlignment();

	void Placeholder_SetListAlignment();

	void Placeholder_GetListLevelIndex();

	void Placeholder_SetListLevelIndex();

	void Placeholder_GetListStart();

	void Placeholder_SetListStart();

	void Placeholder_GetListTab();

	void Placeholder_SetListTab();

	TomListType ListType { get; set; }

	void Placeholder_GetNoLineNumber();

	void Placeholder_SetNoLineNumber();

	void Placeholder_GetPageBreakBefore();

	void Placeholder_SetPageBreakBefore();

	float RightIndent { get; set; }

	void Placeholder_SetIndents();

	void Placeholder_SetLineSpacing();

	void Placeholder_GetSpaceAfter();

	void Placeholder_SetSpaceAfter();

	void Placeholder_GetSpaceBefore();

	void Placeholder_SetSpaceBefore();

	void Placeholder_GetWidowControl();

	void Placeholder_SetWidowControl();

	int TabCount { get; }

	void Placeholder_AddTab();

	void Placeholder_ClearAllTabs();

	void Placeholder_DeleteTab();

	void GetTab(int iTab, out float tbPos, out TomAlignment tbAlign, out TomLeader tbLeader);
}
