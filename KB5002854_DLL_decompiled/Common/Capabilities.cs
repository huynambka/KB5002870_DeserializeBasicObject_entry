using System;

namespace Common;

[Flags]
public enum Capabilities
{
	None = 0,
	RealtimeChannel = 1,
	Rename = 2,
	SupportsChat = 4,
	All = 7
}
