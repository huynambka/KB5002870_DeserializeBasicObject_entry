using System;

namespace Cobalt.Base.IO;

public abstract class DisposableAtom : Atom, IDisposable
{
	public abstract void Dispose();
}
