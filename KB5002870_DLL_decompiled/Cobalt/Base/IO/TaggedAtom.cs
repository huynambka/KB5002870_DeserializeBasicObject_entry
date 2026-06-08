namespace Cobalt.Base.IO;

public abstract class TaggedAtom : Atom.WrappingAtomBase, INoCopyAtom
{
	public abstract object TagAsObject { get; }

	protected TaggedAtom(Atom baseAtom)
		: base(baseAtom)
	{
	}
}
public class TaggedAtom<T> : TaggedAtom
{
	public T Tag { get; private set; }

	public override object TagAsObject => Tag;

	public TaggedAtom(Atom atom)
		: base(atom)
	{
	}

	public TaggedAtom(Atom atom, T tag)
		: base(atom)
	{
		Tag = tag;
	}
}
