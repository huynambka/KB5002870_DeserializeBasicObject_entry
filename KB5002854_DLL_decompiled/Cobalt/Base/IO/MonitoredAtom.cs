using Cobalt.PerformanceTracing;

namespace Cobalt.Base.IO;

public sealed class MonitoredAtom : Atom
{
	private readonly Atom _atom;

	private readonly ComponentId _id;

	public override long Length => _atom.Length;

	public static Atom Create(Atom atom, ComponentId id)
	{
		if (!ThreadTracer.IsTracingEnabledForComponent(id))
		{
			return atom;
		}
		return new MonitoredAtom(atom, id);
	}

	public MonitoredAtom(Atom atom, ComponentId id)
	{
		_atom = atom;
		_id = id;
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		using (ComponentTracer.Create(_id, "Read", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Atom.cs", 1764))
		{
			return _atom.Read(rangeToRead, buffer, offset);
		}
	}

	public override Atom MakeAtom(Range subset)
	{
		return new MonitoredAtom(_atom.MakeAtom(subset), _id);
	}
}
