using System;
using System.IO;

namespace Cobalt.Base.IO;

public sealed class DisposableAtomFromStream : Atom, IDisposable
{
	[NonSerialized]
	private Atom _atom;

	[NonSerialized]
	private Stream _stream;

	public override long Length
	{
		get
		{
			ThrowIfDisposed();
			return _atom.Length;
		}
	}

	private bool Disposed { get; set; }

	public DisposableAtomFromStream(Stream stream)
	{
		_stream = stream;
		_atom = Atom.CreateFromStream(_stream);
		Disposed = false;
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		ThrowIfDisposed();
		return _atom.Read(rangeToRead, buffer, offset);
	}

	public override void EnsureConnected()
	{
		ThrowIfDisposed();
		_atom.EnsureConnected();
	}

	public void Dispose()
	{
		if (!Disposed)
		{
			if (_stream != null)
			{
				_stream.Dispose();
			}
			_stream = null;
			_atom = null;
			Disposed = true;
		}
	}

	private void ThrowIfDisposed()
	{
		if (Disposed)
		{
			throw new InvalidOperationException("Can't use an Atom that has already been disposed.");
		}
	}
}
