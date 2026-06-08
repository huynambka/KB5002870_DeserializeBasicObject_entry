using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Common.Utils;

[ComImport]
[Guid("8CC497C0-A1DF-11ce-8098-00AA0047BE5D")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
public interface ITextDocument
{
	string Name { get; }

	ITextSelection Selection
	{
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	void Placeholder_StoryCount();

	void Placeholder_StoryRanges();

	void Placeholder_get_Saved();

	void Placeholder_set_Saved();

	void Placeholder_get_DefaultTabStop();

	void Placeholder_set_DefaultTabStop();

	void Placeholder_New();

	void Placeholder_Open();

	void Placeholder_Save();

	int Freeze();

	int Unfreeze();

	void Placeholder_BeginEditCollection();

	void Placeholder_EndEditCollection();

	void Placeholder_Undo();

	void Placeholder_Redo();

	[return: MarshalAs(UnmanagedType.Interface)]
	ITextRange Range(int cp1, int cp2);

	[return: MarshalAs(UnmanagedType.Interface)]
	ITextRange RangeFromPoint(int x, int y);
}
