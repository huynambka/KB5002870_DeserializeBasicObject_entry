using System;

namespace Cobalt;

[Flags]
public enum RevisionBuildStrategy
{
	Default = 0,
	Chain = 1,
	SingleObjectGroup = 2,
	NoObjectGroupFactoring = 4,
	OneNoteSpecialCasing = 8,
	OneNoteStyle = 3
}
