using System;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[Flags]
public enum BreakTypes
{
	EndOfWord = 0,
	EndOfSentence = 1,
	EndOfParagraph = 2,
	EndOfChapter = 3
}
