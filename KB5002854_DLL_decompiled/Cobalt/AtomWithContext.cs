using System;
using Cobalt.Base.IO;

namespace Cobalt;

internal sealed class AtomWithContext : Atom
{
	[NonSerialized]
	private readonly Atom _atom;

	[NonSerialized]
	private readonly Context _context;

	public override long Length
	{
		get
		{
			using (new PushContext(_context, disposeContext: false))
			{
				return _atom.Length;
			}
		}
	}

	public AtomWithContext(Atom atom, Context context)
	{
		_atom = atom;
		_context = context;
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		using (new PushContext(_context, disposeContext: false))
		{
			return _atom.Read(rangeToRead, buffer, offset);
		}
	}

	public override void EnsureConnected()
	{
		using (new PushContext(_context, disposeContext: false))
		{
			_atom.EnsureConnected();
		}
	}
}
