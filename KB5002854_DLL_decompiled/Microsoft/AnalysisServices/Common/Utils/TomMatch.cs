using System;

namespace Microsoft.AnalysisServices.Common.Utils;

[Flags]
public enum TomMatch
{
	tomMatchWord = 2,
	tomMatchCase = 4,
	tomMatchPattern = 8
}
