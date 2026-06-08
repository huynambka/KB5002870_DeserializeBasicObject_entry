namespace Cobalt.Base.IO;

public class NoCopyAtom : Atom.WrappingAtomBase, INoCopyAtom
{
	public static Atom CreateWithKillSwitch(Atom baseAtom)
	{
		if (!KillSwitch.IsActive(Atom.AtomSubsetKillSwitch, "4/3/2018", "AtomSubsetKillSwitch"))
		{
			return baseAtom;
		}
		return new NoCopyAtom(baseAtom);
	}

	public NoCopyAtom(Atom baseAtom)
		: base(baseAtom)
	{
	}
}
