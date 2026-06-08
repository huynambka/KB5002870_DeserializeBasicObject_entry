using System;

namespace Microsoft.Office.Server.Search.Query.Rules;

[Flags]
public enum MatchingOptions : byte
{
	FullQuery = 1,
	ProperPrefix = 2,
	ProperSuffix = 4
}
