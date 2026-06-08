using System;

namespace Cobalt;

public abstract class Option : ObjectWithInputOutput, ICloneable
{
	public abstract object Clone();
}
