using System;

namespace Cobalt.OneNotePropertiesX;

[Flags]
public enum ObjectStoragePhase
{
	None = 0,
	ObjectIDs = 1,
	SubspaceIDs = 2,
	ContextIDs = 4,
	Data = 8,
	All = 0xF,
	First = 1,
	Last = 8
}
