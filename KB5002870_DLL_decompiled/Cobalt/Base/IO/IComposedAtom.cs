using System.Collections.Generic;

namespace Cobalt.Base.IO;

public interface IComposedAtom
{
	ICollection<Atom> GetConstituentAtoms();
}
