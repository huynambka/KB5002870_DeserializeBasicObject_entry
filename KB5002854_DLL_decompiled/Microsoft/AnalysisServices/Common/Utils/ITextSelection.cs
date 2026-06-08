using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Common.Utils;

[ComImport]
[Guid("8CC497C1-A1DF-11ce-8098-00AA0047BE5D")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
public interface ITextSelection : ITextRange
{
	new string Text { get; set; }

	new void Placeholder_get_Char();

	new void Placeholder_set_Char();

	[return: MarshalAs(UnmanagedType.Interface)]
	new ITextRange GetDuplicate();

	new void Placeholder_get_FormattedText();

	new void Placeholder_set_FormattedText();

	new int Start { get; set; }

	new int End { get; set; }

	new ITextFont Font { get; set; }

	new ITextPara Para { get; set; }

	new int StoryLength { get; }

	new TomStory StoryType { get; }

	new void Collapse(TomStartEnd bStart);

	new int Expand(TomUnit unit);

	new void Placeholder_GetIndex();

	new void Placeholder_SetIndex();

	new void SetRange(int cp1, int cp2);

	new TomBool InRange(ITextRange range);

	new void Placeholder_InStory();

	new TomBool IsEqual(ITextRange range);

	new void Select();

	new int StartOf(int type, int extend);

	new int EndOf(TomUnit unit, TomExtend extend);

	new int Move(TomUnit unit, int count);

	new int MoveStart(TomUnit unit, int count);

	new int MoveEnd(TomUnit unit, int count);

	new void Placeholder_MoveWhile();

	new void Placeholder_MoveStartWhile();

	new void Placeholder_MoveEndWhile();

	new void Placeholder_MoveUntil();

	new void Placeholder_MoveStartUntil();

	new void Placeholder_MoveEndUntil();

	new int FindText(string bstr, int count, TomMatch flags);

	new int FindTextStart(string bstr, int count, TomMatch flags);

	new int FindTextEnd(string bstr, int count, TomMatch flags);

	new void Placeholder_Delete();

	new void Placeholder_Cut();

	new void Placeholder_Copy();

	new void Placeholder_Paste();

	new void Placeholder_CanPaste();

	new void Placeholder_CanEdit();

	new void Placeholder_ChangeCase();

	[PreserveSig]
	new int GetPoint(TomGetPoint type, out int px, out int py);

	new void Placeholder_SetPoint();

	new void ScrollIntoView(TomStartEnd scrollvalue);

	[PreserveSig]
	new int GetEmbeddedObject([MarshalAs(UnmanagedType.IUnknown)] out object ppObj);

	TomSelectionFlags Flags { get; set; }

	void Placeholder_Type();

	void Placeholder_MoveLeft();

	void Placeholder_MoveRight();

	void Placeholder_MoveUp();

	void Placeholder_MoveDown();

	void Placeholder_HomeKey();

	void Placeholder_EndKey();

	void Placeholder_TypeText();
}
