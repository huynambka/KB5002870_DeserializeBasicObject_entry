using System;

namespace Cobalt.Base.IO;

public sealed class CopyOnWriteAtom : Bytes
{
	public delegate void BeforeChangeEventHandler(object sender, EventArgs e);

	private Atom _source;

	private Bytes _bytes;

	public override bool CanRead => true;

	public override bool CanWrite => true;

	public override long Length => ForRead.Length;

	public bool HasChanges => _bytes != null;

	private Bytes ForWrite
	{
		get
		{
			if (_bytes == null)
			{
				if (this.BeforeChangeEvent != null)
				{
					this.BeforeChangeEvent(this, EventArgs.Empty);
				}
				_bytes = Bytes.TemporaryBytes(_source);
			}
			return _bytes;
		}
	}

	private Atom ForRead
	{
		get
		{
			if (_bytes == null)
			{
				return _source;
			}
			return (Atom)_bytes;
		}
	}

	public event BeforeChangeEventHandler BeforeChangeEvent;

	public CopyOnWriteAtom(Atom source)
	{
		_source = source;
		_bytes = source;
	}

	public override void Flush()
	{
		if (_bytes != null)
		{
			_bytes.Flush();
		}
	}

	public override void SetLength(long value)
	{
		ForWrite.SetLength(value);
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		return ForRead.Read(rangeToRead, buffer, offset);
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		ForWrite.Write(rangeToWrite, buffer, offset);
	}

	public void Overwrite(ByteData data)
	{
		_source = data.GetAsAtom();
		_bytes = null;
	}

	public Atom GetAtom()
	{
		if (_bytes != null)
		{
			_source = Atom.CreateFromReadOnlyBytes(_bytes);
			_bytes = null;
		}
		return _source;
	}
}
