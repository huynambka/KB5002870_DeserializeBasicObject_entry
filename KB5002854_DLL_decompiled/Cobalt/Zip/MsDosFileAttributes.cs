using System;

namespace Cobalt.Zip;

[Flags]
public enum MsDosFileAttributes : uint
{
	ReadOnly = 1u,
	HiddenFile = 2u,
	SystemFile = 4u,
	VolumeLabel = 8u,
	Subdirectory = 0x10u,
	Archive = 0x20u
}
