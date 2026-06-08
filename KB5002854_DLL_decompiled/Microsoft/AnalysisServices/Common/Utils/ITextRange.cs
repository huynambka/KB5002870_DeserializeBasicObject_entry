using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Common.Utils;

[ComImport]
[Guid("8CC497C2-A1DF-11ce-8098-00AA0047BE5D")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
public interface ITextRange
{
	string Text { get; set; }

	void Placeholder_get_Char();

	void Placeholder_set_Char();

	[return: MarshalAs(UnmanagedType.Interface)]
	ITextRange GetDuplicate();

	void Placeholder_get_FormattedText();

	void Placeholder_set_FormattedText();

	int Start { get; set; }

	int End { get; set; }

	ITextFont Font { get; set; }

	ITextPara Para { get; set; }

	int StoryLength { get; }

	TomStory StoryType { get; }

	void Collapse(TomStartEnd bStart);

	int Expand(TomUnit unit);

	void Placeholder_GetIndex();

	void Placeholder_SetIndex();

	void SetRange(int cp1, int cp2);

	TomBool InRange(ITextRange range);

	void Placeholder_InStory();

	TomBool IsEqual(ITextRange range);

	void Select();

	int StartOf(int type, int extend);

	int EndOf(TomUnit unit, TomExtend extend);

	int Move(TomUnit unit, int count);

	int MoveStart(TomUnit unit, int count);

	int MoveEnd(TomUnit unit, int count);

	void Placeholder_MoveWhile();

	void Placeholder_MoveStartWhile();

	void Placeholder_MoveEndWhile();

	void Placeholder_MoveUntil();

	void Placeholder_MoveStartUntil();

	void Placeholder_MoveEndUntil();

	int FindText(string bstr, int count, TomMatch flags);

	int FindTextStart(string bstr, int count, TomMatch flags);

	int FindTextEnd(string bstr, int count, TomMatch flags);

	void Placeholder_Delete();

	void Placeholder_Cut();

	void Placeholder_Copy();

	void Placeholder_Paste();

	void Placeholder_CanPaste();

	void Placeholder_CanEdit();

	void Placeholder_ChangeCase();

	[PreserveSig]
	int GetPoint(TomGetPoint type, out int px, out int py);

	void Placeholder_SetPoint();

	void ScrollIntoView(TomStartEnd scrollvalue);

	[PreserveSig]
	int GetEmbeddedObject([MarshalAs(UnmanagedType.IUnknown)] out object ppObj);
}
