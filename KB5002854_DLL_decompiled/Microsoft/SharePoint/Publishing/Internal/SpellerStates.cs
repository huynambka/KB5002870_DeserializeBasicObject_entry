using System;

namespace Microsoft.SharePoint.Publishing.Internal;

[Flags]
public enum SpellerStates
{
	IsContinued = 1,
	StartsSentence = 2,
	IsEditedChange = 4,
	NoStateInfo = 0
}
