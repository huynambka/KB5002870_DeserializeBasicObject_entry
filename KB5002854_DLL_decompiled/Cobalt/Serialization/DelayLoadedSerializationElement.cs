using System;

namespace Cobalt.Serialization;

public class DelayLoadedSerializationElement : SerializationElement
{
	private bool _readerUsed;

	private SerializationElement _loaded;

	private bool _finished;

	public DelayLoadedSerializationElement()
	{
	}

	public DelayLoadedSerializationElement(SerializationReader reader)
	{
		ReadFromReader(reader);
	}

	public DelayLoadedSerializationElement(SerializationElement loaded)
	{
		_loaded = loaded;
		base.ElementId = _loaded.ElementId;
	}

	public sealed override void EnsureReadFinished()
	{
		if (!_finished)
		{
			if (_loaded != null)
			{
				_loaded.EnsureReadFinished();
			}
			else
			{
				base.Reader.EnsureReadFinished();
			}
			_finished = true;
		}
	}

	public sealed override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		throw new InvalidOperationException("DelayLoadedSerializationElement do not support writing");
	}

	public sealed override void ReadFromReader(SerializationReader reader)
	{
		base.Reader = reader;
		base.ElementId = reader.ElementId;
		_finished = false;
		_loaded = null;
	}

	public override T Cast<T>()
	{
		if (_loaded == null)
		{
			_loaded = new T();
			_loaded.ReadFromReader(base.Reader);
		}
		if (!(_loaded is T result))
		{
			throw new ErrorExceptionTag(23621720u, ErrorValue.InvalidSerialization);
		}
		return result;
	}

	public SerializationReader UseReader()
	{
		if (_readerUsed)
		{
			throw new InvalidOperationException();
		}
		_readerUsed = true;
		return base.Reader;
	}
}
