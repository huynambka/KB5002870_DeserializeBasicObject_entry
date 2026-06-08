using System;

namespace AngleSharp.Attributes;

[Flags]
public enum Accessors
{
	None = 0,
	Getter = 1,
	Setter = 2,
	Deleter = 4
}
