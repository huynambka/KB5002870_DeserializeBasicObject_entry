using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.Base.Collections;

public class SerializedArray<TElement> : ArrayBuilder<TElement>
{
	private readonly int _elementSize;

	private readonly IBinarySerializer<TElement> _elementSerializer;

	public SerializedArray(int elementSize, IBinarySerializer<TElement> elementSerializer)
	{
		_elementSize = elementSize;
		_elementSerializer = elementSerializer ?? ImmutableSerializedArray<TElement>.DefaultElementSerializer;
	}

	public SerializedArray(int elementSize, IEnumerable<TElement> items, IBinarySerializer<TElement> elementSerializer)
		: base(items)
	{
		_elementSize = elementSize;
		_elementSerializer = elementSerializer ?? ImmutableSerializedArray<TElement>.DefaultElementSerializer;
	}

	public SerializedArray(int elementSize, Atom data, IBinarySerializer<TElement> elementSerializer)
		: base((IImmutableList<TElement>)new ImmutableSerializedArray<TElement>(data, elementSerializer))
	{
		_elementSize = elementSize;
		_elementSerializer = elementSerializer ?? ImmutableSerializedArray<TElement>.DefaultElementSerializer;
	}

	public SerializedArray(Atom data, IBinarySerializer<TElement> elementSerializer)
		: base((IImmutableList<TElement>)new ImmutableSerializedArray<TElement>(data, elementSerializer))
	{
		_elementSize = -1;
		_elementSerializer = elementSerializer ?? ImmutableSerializedArray<TElement>.DefaultElementSerializer;
	}

	protected SerializedArray(SerializedArray<TElement> source)
		: base((ArrayBuilder<TElement>)source)
	{
		_elementSize = source._elementSize;
		_elementSerializer = source._elementSerializer;
	}

	public Atom Serialize()
	{
		if (_elementSize < 0)
		{
			throw new InvalidOperationException("elementSize was not specified in constructor, Serialize() not supported");
		}
		ImmutableSerializedArray<TElement>.Serializer serializer = new ImmutableSerializedArray<TElement>.Serializer(_elementSize, _elementSerializer);
		foreach (ArraySegment segment in base.Segments)
		{
			if (segment.BackingList is ImmutableSerializedArray<TElement> source)
			{
				serializer.Append(source, segment.BackingListOffset, segment.CountOfElements);
			}
			else
			{
				serializer.Append(segment);
			}
		}
		Atom atom = serializer.Finish();
		ReplaceInternal(new ImmutableSerializedArray<TElement>(atom, _elementSerializer), fireUpdateEvent: false);
		return atom;
	}

	public bool IsOversize(int index)
	{
		GetElementBackingList(index, out var backingList, out var backingListOffset);
		if (!(backingList is ISerializedArray<TElement> serializedArray))
		{
			return false;
		}
		return serializedArray.IsOversize(backingListOffset);
	}

	public SerializedArray<TElement> Clone()
	{
		return new SerializedArray<TElement>(this);
	}
}
