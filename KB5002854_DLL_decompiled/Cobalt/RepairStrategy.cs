using System;

namespace Cobalt;

[Flags]
public enum RepairStrategy
{
	None = 0,
	Repair = 1,
	StopAfterFirstRecovered = 2,
	Default = 3
}
