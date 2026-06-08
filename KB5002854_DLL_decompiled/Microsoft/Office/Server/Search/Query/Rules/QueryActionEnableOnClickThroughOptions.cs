using System;

namespace Microsoft.Office.Server.Search.Query.Rules;

[Flags]
internal enum QueryActionEnableOnClickThroughOptions
{
	None = 0,
	NextPage = 1,
	Refinement = 2
}
