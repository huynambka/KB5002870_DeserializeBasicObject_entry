using System;

namespace Microsoft.AnalysisServices.Tabular;

[Flags]
internal enum WriteOptions
{
	Default = 0,
	ForceWriteObjectPath = 1
}
