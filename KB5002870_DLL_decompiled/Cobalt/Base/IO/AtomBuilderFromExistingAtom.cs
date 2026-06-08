using System;
using System.IO;

namespace Cobalt.Base.IO;

public sealed class AtomBuilderFromExistingAtom
{
	private class BytesImpl : Bytes
	{
		private bool _finished;

		private Bytes _buffer;

		private readonly Atom _initialState;

		public override bool CanRead => true;

		public override bool CanWrite => true;

		public override long Length
		{
			get
			{
				if (_finished)
				{
					throw new InvalidOperationException("Builder been finished.");
				}
				if (_buffer == null)
				{
					if (_initialState == null)
					{
						return 0L;
					}
					return _initialState.Length;
				}
				return _buffer.Length;
			}
		}

		public BytesImpl(Atom initialState)
		{
			_initialState = initialState;
		}

		public Atom Finish()
		{
			if (_finished)
			{
				throw new InvalidOperationException("Builder been finished.");
			}
			_finished = true;
			if (_buffer != null)
			{
				return new MemoryAtom(_buffer);
			}
			if (_initialState != null)
			{
				return _initialState;
			}
			return Atom.Empty;
		}

		public override void Flush()
		{
			if (_finished)
			{
				throw new InvalidOperationException("Builder been finished.");
			}
		}

		public override void SetLength(long value)
		{
			if (_finished)
			{
				throw new InvalidOperationException("Builder been finished.");
			}
			GetWritableBuffer().SetLength(value);
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			if (_finished)
			{
				throw new InvalidOperationException("Builder been finished.");
			}
			if (_buffer != null)
			{
				return _buffer.Read(rangeToRead, buffer, offset);
			}
			if (_initialState == null)
			{
				return 0;
			}
			return _initialState.Read(rangeToRead, buffer, offset);
		}

		public override void Write(Range rangeToWrite, byte[] buffer, int offset)
		{
			if (_finished)
			{
				throw new InvalidOperationException("Builder been finished.");
			}
			GetWritableBuffer().Write(rangeToWrite, buffer, offset);
		}

		private Bytes GetWritableBuffer()
		{
			if (_buffer == null)
			{
				_buffer = Bytes.TemporaryBytes(_initialState);
			}
			return _buffer;
		}
	}

	private BytesImpl _bytesImpl;

	private Stream _stream;

	public Bytes Bytes
	{
		get
		{
			if (_bytesImpl == null)
			{
				throw new InvalidOperationException("Builder been finished.");
			}
			return _bytesImpl;
		}
	}

	public Stream Stream
	{
		get
		{
			if (_bytesImpl == null)
			{
				throw new InvalidOperationException("Builder been finished.");
			}
			if (_stream == null)
			{
				_stream = new StreamFromBytes(_bytesImpl);
			}
			return _stream;
		}
	}

	public AtomBuilderFromExistingAtom(Atom initialState = null)
	{
		_bytesImpl = new BytesImpl(initialState);
	}

	public Atom FinishBuild()
	{
		if (_bytesImpl == null)
		{
			throw new InvalidOperationException("Builder been finished.");
		}
		BytesImpl bytesImpl = _bytesImpl;
		_bytesImpl = null;
		_stream = null;
		return bytesImpl.Finish();
	}
}
