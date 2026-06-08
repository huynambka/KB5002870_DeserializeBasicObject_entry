using System;
using System.Linq;

namespace AbsBlobStore;

public abstract class SerializationElementBaseX<T> : SerializationElement
{
	protected int _elementId;

	protected SerializationElementBase _currentChild;

	protected int _idOfNext;

	public override int ElementId => _elementId;

	static SerializationElementBaseX()
	{
		if (Utils.GetSingleCustomAttribute<SerializationElementAttribute>(typeof(T)) == null)
		{
			throw new InvalidCodeException("SerializationElementBase must be templatized on a class marked with SerializationElementAttribute");
		}
	}

	protected override void BinaryReadElementData(AbsBinaryReader reader, out int idOfFirstChildElement)
	{
		checked
		{
			while (true)
			{
				SerializationHeaderFooters.Read(reader, out var headerFooterType, out var id, out var length);
				if (headerFooterType != SerializationHeaderFooters.HeaderFooterType.ItemGroupHeader)
				{
					idOfFirstChildElement = id;
					return;
				}
				long position = reader.Position;
				long positionEndOfAttributeGroup = position + (long)length;
				ReadItemGroup(reader, id, positionEndOfAttributeGroup);
				long num = (long)length - (reader.Position - position);
				if (num < 0 || num > (long)length)
				{
					break;
				}
				if (num > 0)
				{
					reader.SeekForward((int)num);
				}
			}
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
	}

	public override void Read(AbsBinaryReader reader)
	{
		int elementId = SerializationHeaderFooters.ReadElementId(reader);
		BinaryReadElementData(reader, out _idOfNext);
		_reader = reader;
		_elementId = elementId;
		ReadManagedChildElements();
	}

	public override void ReadAfterHeader(AbsBinaryReader reader, int elementId)
	{
		BinaryReadElementData(reader, out _idOfNext);
		_reader = reader;
		_elementId = elementId;
		ReadManagedChildElements();
	}

	public override SerializationElement GetNextChild(params SerializationElement[] preAllocSerializationElements)
	{
		if (_currentChild != null)
		{
			_currentChild.EnsureReadFinished();
			_currentChild = null;
		}
		Type typeOfNext;
		do
		{
			if (_idOfNext < 0)
			{
				return null;
			}
			if (_idOfNext == 0)
			{
				SerializationHeaderFooters.Read(_reader, out var headerFooterType, out var id, out var _);
				switch (headerFooterType)
				{
				case SerializationHeaderFooters.HeaderFooterType.ElementHeader:
					_idOfNext = id;
					break;
				case SerializationHeaderFooters.HeaderFooterType.ElementFooter:
					_idOfNext = -1;
					break;
				default:
					throw new ErrorException(ErrorCodes.InvalidSerialization);
				}
			}
			if (_idOfNext < 0)
			{
				return null;
			}
			typeOfNext = GetChildElementType(_idOfNext);
			if (typeOfNext == null)
			{
				SerializationElement.SkipElementData(_reader);
				_idOfNext = 0;
			}
		}
		while (_idOfNext == 0);
		SerializationElement serializationElement = preAllocSerializationElements.FirstOrDefault((SerializationElement x) => x.GetType() == typeOfNext);
		if (serializationElement == null)
		{
			serializationElement = (SerializationElement)Activator.CreateInstance(typeOfNext);
		}
		int idOfNext = _idOfNext;
		_idOfNext = 0;
		serializationElement.ReadAfterHeader(_reader, idOfNext);
		_currentChild = serializationElement;
		return serializationElement;
	}

	public override void Reset()
	{
		throw new NotSupportedException("Reset is not supported on this type of serialization element");
	}

	public override void EnsureReadFinished()
	{
		while (GetNextChild() != null)
		{
		}
	}

	protected abstract void ReadItemGroup(AbsBinaryReader reader, int groupId, long positionEndOfAttributeGroup);

	protected virtual void ReadManagedChildElements()
	{
	}
}
