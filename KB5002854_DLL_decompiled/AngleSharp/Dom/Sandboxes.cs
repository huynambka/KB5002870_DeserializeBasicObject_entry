using System;

namespace AngleSharp.Dom;

[Flags]
public enum Sandboxes : ushort
{
	None = 0,
	Navigation = 1,
	AuxiliaryNavigation = 2,
	TopLevelNavigation = 4,
	Plugins = 8,
	Origin = 0x10,
	Forms = 0x20,
	PointerLock = 0x40,
	Scripts = 0x80,
	AutomaticFeatures = 0x100,
	Fullscreen = 0x200,
	DocumentDomain = 0x400
}
