using System;

namespace Microsoft.AnalysisServices.Tabular;

[Flags]
internal enum CopyFlags
{
	Normal = 1,
	UserCopy = 0x341,
	IncludeObjectIds = 2,
	CloningBody = 4,
	DontTrackObjectChanges = 8,
	Incremental = 0x10,
	ShallowCopy = 0x20,
	IgnoreIdsForChildLinks = 0x40,
	DontResolveCrossLinks = 0x80,
	IgnoreInferredProperties = 0x100,
	IgnoreInferredObjects = 0x200
}
