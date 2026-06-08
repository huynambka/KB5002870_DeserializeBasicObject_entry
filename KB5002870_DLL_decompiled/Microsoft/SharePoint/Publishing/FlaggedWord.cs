using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

public struct FlaggedWord
{
	public string word;

	public SpellingErrorType type;

	public int offset;

	internal FlaggedWord(string chunk, SpellChecker.NativeMethods.STextRange range, SpellingErrorType errorType)
	{
		word = new string(chunk.ToCharArray(range.Start, range.Length));
		type = errorType;
		offset = range.Start;
	}

	internal FlaggedWord(SpellerInputBuffer inputBuffer, SpellingErrorType errorType)
	{
		checked
		{
			word = inputBuffer.pwsz.Substring((int)inputBuffer.ichStart, (int)inputBuffer.CchUse);
			offset = (int)inputBuffer.ichStart;
			type = errorType;
		}
	}
}
