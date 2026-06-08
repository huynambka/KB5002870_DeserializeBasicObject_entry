using System;

namespace Microsoft.Office.Server.Search.Query;

[Flags]
public enum ResubmitFlag
{
	NoResubmit = 1,
	EnableSpellcheckOnResubmit = 0x1F30,
	EnableSpellcheckSuggestOnResubmit = 0x2000,
	EnableStemmingOnResubmit = 0x40,
	AddSynonymsAutomatically = 0x8000000
}
