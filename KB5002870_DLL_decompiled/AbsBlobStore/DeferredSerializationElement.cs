using System;

namespace AbsBlobStore;

public class DeferredSerializationElement : SerializationElement
{
	private int _elementId;

	private SerializationElement _deferredElement;

	private bool _finished;

	public override int ElementId => _elementId;

	public SerializationElement GetSerializationElement()
	{
		if (_deferredElement == null)
		{
			Type elementType = PushIdNamespace.Current.GetElementType(_elementId);
			_deferredElement = (SerializationElement)Activator.CreateInstance(elementType);
			_deferredElement.ReadAfterHeader(_reader, _elementId);
		}
		return _deferredElement;
	}

	public T GetSerializationElementX<T>() where T : SerializationElement
	{
		if (!(GetSerializationElement() is T result))
		{
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
		return result;
	}

	public T GetSerializationElement<T>() where T : SerializationElement, new()
	{
		if (_deferredElement == null)
		{
			_deferredElement = new T();
			_deferredElement.ReadAfterHeader(_reader, _elementId);
		}
		if (!(_deferredElement is T result))
		{
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
		return result;
	}

	public override void EnsureReadFinished()
	{
		if (!_finished)
		{
			if (_deferredElement != null)
			{
				_deferredElement.EnsureReadFinished();
			}
			else
			{
				SerializationElement.SkipElementData(_reader);
			}
			_finished = true;
		}
	}

	protected override void BinaryReadElementData(AbsBinaryReader reader, out int idOfFirstChildElement)
	{
		throw new NotImplementedException();
	}

	public override void BinaryWriteElementData(AbsBinaryWriter writer)
	{
		throw new NotSupportedException();
	}

	public override void Read(AbsBinaryReader reader)
	{
		throw new NotImplementedException();
	}

	public override void ReadAfterHeader(AbsBinaryReader reader, int elementId)
	{
		_reader = reader;
		_elementId = elementId;
	}

	public override SerializationElement GetNextChild(params SerializationElement[] preAllocSerializationElements)
	{
		throw new NotSupportedException();
	}

	public override void Reset()
	{
		throw new NotSupportedException();
	}
}
