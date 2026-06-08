using System;
using System.Collections;
using System.Collections.Generic;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.Base.Collections;

public class ImmutableSerializedArray<TElement> : ImmutableListBase<TElement>, ISerializedArray<TElement>
{
	public class Serializer
	{
		private readonly int _elementEntrySize;

		private readonly IBinarySerializer<TElement> _elementSerializer;

		private int _count;

		private AtomBuilder _fixedSizeElementArrayBuilder;

		private readonly BitArray _oversizeBitArray;

		private int _nextOversizeDataOffset;

		private AtomBuilder _oversizeDataBuilder;

		public Serializer(int elementSize, IBinarySerializer<TElement> elementSerializer)
		{
			_elementEntrySize = elementSize;
			_elementSerializer = elementSerializer;
			_fixedSizeElementArrayBuilder = new AtomBuilder();
			_oversizeDataBuilder = new AtomBuilder();
			_oversizeBitArray = new BitArray(0);
		}

		public void Append(IEnumerable<TElement> elements)
		{
			CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(_fixedSizeElementArrayBuilder);
			checked
			{
				foreach (TElement element in elements)
				{
					using (new EnsureWriteCountOfBytes(cobaltBinaryWriter, _elementEntrySize, autoAdvance: true, 0))
					{
						ulong binarySerializedSize = _elementSerializer.GetBinarySerializedSize(element);
						bool flag = binarySerializedSize > (ulong)_elementEntrySize;
						if (!flag)
						{
							_elementSerializer.WriteToBinary(cobaltBinaryWriter, element);
						}
						else
						{
							SplitOversizeElement(binarySerializedSize, null, element, out var fixedElementData, out var oversizeData);
							cobaltBinaryWriter.WriteAtom(fixedElementData);
							WriteOversizeData(oversizeData);
						}
						_oversizeBitArray.Length++;
						_oversizeBitArray[_count] = flag;
						_count++;
					}
				}
			}
		}

		public void Append(ImmutableSerializedArray<TElement> source, int index, int count)
		{
			checked
			{
				foreach (Elements element in source.GetElements(index, count))
				{
					ContiguousSelfContainedRange contiguousSelfContainedRange = element as ContiguousSelfContainedRange;
					SingleWithExtraData singleWithExtraData = element as SingleWithExtraData;
					if (contiguousSelfContainedRange != null)
					{
						_fixedSizeElementArrayBuilder.AppendAtom(contiguousSelfContainedRange.ElementsData);
						_count += element.Count;
						_oversizeBitArray.Length += element.Count;
						continue;
					}
					if (singleWithExtraData != null)
					{
						SplitOversizeElement((ulong)singleWithExtraData.ElementData.Length, singleWithExtraData.ElementData, default(TElement), out var fixedElementData, out var oversizeData);
						_fixedSizeElementArrayBuilder.AppendAtom(fixedElementData);
						WriteOversizeData(oversizeData);
						_oversizeBitArray.Length++;
						_oversizeBitArray[_count] = true;
						_count++;
						continue;
					}
					throw new MissingCodeException();
				}
			}
		}

		public Atom Finish()
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
			SerializedListHeader serializedListHeader = new SerializedListHeader();
			checked
			{
				serializedListHeader.EntrySize = (uint)_elementEntrySize;
				serializedListHeader.ItemCount = (uint)_count;
				SerializedListHeader obj = serializedListHeader;
				CobaltSerializable.Serialize(obj, cobaltBinaryWriter);
				byte[] array = new byte[Utils.DivideUp(_count, 8)];
				_oversizeBitArray.CopyTo(array, 0);
				cobaltBinaryWriter.Write(array);
				atomBuilder.AppendAtom(_fixedSizeElementArrayBuilder.FinishBuild());
				_fixedSizeElementArrayBuilder = null;
				atomBuilder.AppendAtom(_oversizeDataBuilder.FinishBuild());
				_oversizeDataBuilder = null;
				return atomBuilder.FinishBuild();
			}
		}

		private void SplitOversizeElement(ulong elementLength, Atom elementData, TElement element, out Atom fixedElementData, out Atom oversizeData)
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
			UInt64BinarySerializer.WriteToBinary(cobaltBinaryWriter, elementLength);
			UInt64BinarySerializer.WriteToBinary(cobaltBinaryWriter, checked((ulong)_nextOversizeDataOffset));
			if (elementData != null)
			{
				atomBuilder.AppendAtom(elementData);
			}
			else
			{
				_elementSerializer.WriteToBinary(cobaltBinaryWriter, element);
			}
			cobaltBinaryWriter.Flush();
			Atom atom = atomBuilder.FinishBuild();
			fixedElementData = atom.MakeAtom(Range.CreateFromFirstAndSize(0, _elementEntrySize));
			oversizeData = atom.MakeAtom(Range.CreateFromMinMax(_elementEntrySize, atom.Length));
		}

		private void WriteOversizeData(Atom oversizeData)
		{
			_oversizeDataBuilder.AppendAtom(oversizeData);
			checked
			{
				_nextOversizeDataOffset += (int)oversizeData.Length;
			}
		}
	}

	public abstract class Elements
	{
		public abstract int Count { get; }
	}

	public class ContiguousSelfContainedRange : Elements
	{
		private readonly int _count;

		public Atom ElementsData { get; private set; }

		public override int Count => _count;

		public ContiguousSelfContainedRange(int count, Atom elementsData)
		{
			_count = count;
			ElementsData = elementsData;
		}
	}

	public class SingleWithExtraData : Elements
	{
		public Atom ElementData { get; private set; }

		public override int Count => 1;

		public SingleWithExtraData(Atom elementData)
		{
			ElementData = elementData;
		}
	}

	protected class ElementReader : IDisposable
	{
		private long _logicalReadEndPosition;

		public CobaltBinaryReader Reader { get; private set; }

		public ElementReader(int index, ImmutableSerializedArray<TElement> serializedArrayList, CobaltBinaryReader reader)
		{
			checked
			{
				_logicalReadEndPosition = reader.LogicalPosition + serializedArrayList._fixedElementSize;
				if (serializedArrayList.IsOversize(index))
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(reader);
					ulong num2 = UInt64BinarySerializer.ReadFromBinary(reader);
					long num3 = _logicalReadEndPosition - reader.LogicalPosition;
					Atom atom = reader.ReadAtom(num3);
					Atom atom2 = serializedArrayList._oversizeElementData.MakeAtom(Range.CreateFromFirstAndSize(num2, (long)num - atom.Length));
					Reader = new CobaltBinaryReader(Atom.CreateFromAtoms(atom, atom2));
					_logicalReadEndPosition = -1L;
				}
				else
				{
					Reader = reader;
				}
			}
		}

		public void Dispose()
		{
			if (_logicalReadEndPosition >= 0)
			{
				if (Reader.LogicalPosition < _logicalReadEndPosition)
				{
					Reader.SeekForward(checked(_logicalReadEndPosition - Reader.LogicalPosition));
				}
				if (Reader.LogicalPosition != _logicalReadEndPosition)
				{
					throw new InvalidOperationException();
				}
				_logicalReadEndPosition = -1L;
			}
		}
	}

	private readonly Atom _data;

	private readonly IBinarySerializer<TElement> _elementSerializer;

	private readonly int _fixedElementSize;

	private readonly int _elementCount;

	private readonly BitArray _oversizeBitArray;

	private readonly Atom _fixedSizeElementArray;

	private readonly Atom _oversizeElementData;

	internal static readonly IBinarySerializer<TElement> DefaultElementSerializer;

	public override int Count => _elementCount;

	public override TElement this[int index]
	{
		get
		{
			using ElementReader elementReader = GetElementReader(index);
			return _elementSerializer.ReadFromBinary(elementReader.Reader);
		}
	}

	public ImmutableSerializedArray()
	{
	}

	public ImmutableSerializedArray(Atom data, IBinarySerializer<TElement> elementSerializer)
	{
		_data = data;
		_elementSerializer = elementSerializer ?? DefaultElementSerializer;
		checked
		{
			if (data.Length > 0)
			{
				CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(data);
				SerializedListHeader serializedListHeader = SerializedListHeader.Deserialize(new BinarySerializationReader(cobaltBinaryReader));
				_fixedElementSize = (int)serializedListHeader.EntrySize;
				_elementCount = (int)serializedListHeader.ItemCount;
				byte[] array = new byte[Utils.DivideUp(_elementCount, 8)];
				cobaltBinaryReader.ReadBytes(array);
				_oversizeBitArray = new BitArray(array);
				_fixedSizeElementArray = cobaltBinaryReader.ReadAtom(_elementCount * _fixedElementSize);
				_oversizeElementData = cobaltBinaryReader.ReadAtom(_data.Length - cobaltBinaryReader.LogicalPosition);
			}
			else
			{
				_fixedElementSize = 0;
				_elementCount = 0;
			}
		}
	}

	public Atom Serialize()
	{
		return _data;
	}

	public static Atom Serialize(ICollection<TElement> source, int entrySize, IBinarySerializer<TElement> elementSerializer)
	{
		Serializer serializer = new Serializer(entrySize, elementSerializer ?? DefaultElementSerializer);
		serializer.Append(source);
		return serializer.Finish();
	}

	public override IEnumerator<TElement> GetEnumerator()
	{
		CobaltBinaryReader reader = new CobaltBinaryReader(_fixedSizeElementArray);
		for (int i = 0; i < _elementCount; i = checked(i + 1))
		{
			using ElementReader entryReader = new ElementReader(i, this, reader);
			yield return _elementSerializer.ReadFromBinary(entryReader.Reader);
		}
	}

	public override int IndexOf(TElement item, int index, int count, IEqualityComparer<TElement> equalityComparer)
	{
		throw new NotImplementedException();
	}

	public override int LastIndexOf(TElement item, int index, int count, IEqualityComparer<TElement> equalityComparer)
	{
		throw new NotImplementedException();
	}

	public bool IsOversize(int index)
	{
		return _oversizeBitArray[index];
	}

	public SerializedArrayMetrics GetMetrics()
	{
		SerializedArrayMetrics serializedArrayMetrics = new SerializedArrayMetrics();
		checked
		{
			for (int i = 0; i < Count; i++)
			{
				CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(_fixedSizeElementArray, i * _fixedElementSize, 4096);
				if (IsOversize(i))
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(cobaltBinaryReader);
					serializedArrayMetrics.FixedBytesUsed += (ulong)_fixedElementSize;
					serializedArrayMetrics.ElementBytes += num;
					serializedArrayMetrics.CountOfOversizeElements++;
				}
				else
				{
					long logicalPosition = cobaltBinaryReader.LogicalPosition;
					_elementSerializer.ReadFromBinary(cobaltBinaryReader);
					long num2 = cobaltBinaryReader.LogicalPosition - logicalPosition;
					serializedArrayMetrics.FixedBytesUsed += (ulong)num2;
					serializedArrayMetrics.ElementBytes += (ulong)num2;
				}
				serializedArrayMetrics.CountOfElements++;
			}
			serializedArrayMetrics.OversizeBytes = (ulong)_oversizeElementData.Length;
			serializedArrayMetrics.FixedBytesAllocated = (ulong)_fixedSizeElementArray.Length;
			return serializedArrayMetrics;
		}
	}

	public IEnumerable<Elements> GetElements(int index, int count)
	{
		checked
		{
			int indexMax = index + count;
			int last = -1;
			for (int i = index; i < indexMax; i++)
			{
				if (_oversizeBitArray[i])
				{
					if (last >= 0)
					{
						yield return new ContiguousSelfContainedRange(i - last, GetFixedElementData(last, i - last));
						last = -1;
					}
					yield return new SingleWithExtraData(GetOversizeElementData(i));
				}
				else if (last < 0)
				{
					last = i;
				}
			}
			if (last >= 0)
			{
				yield return new ContiguousSelfContainedRange(indexMax - last, GetFixedElementData(last, indexMax - last));
			}
		}
	}

	private Atom GetFixedElementData(int index, int count)
	{
		return _fixedSizeElementArray.MakeAtom(checked(Range.CreateFromFirstAndSize((ulong)(index * _fixedElementSize), (ulong)(count * _fixedElementSize))));
	}

	private Atom GetOversizeElementData(int index)
	{
		checked
		{
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(_fixedSizeElementArray, index * _fixedElementSize, 4096);
			long num = cobaltBinaryReader.LogicalPosition + _fixedElementSize;
			ulong num2 = UInt64BinarySerializer.ReadFromBinary(cobaltBinaryReader);
			ulong num3 = UInt64BinarySerializer.ReadFromBinary(cobaltBinaryReader);
			long num4 = num - cobaltBinaryReader.LogicalPosition;
			Atom atom = cobaltBinaryReader.ReadAtom(num4);
			Atom atom2 = _oversizeElementData.MakeAtom(Range.CreateFromFirstAndSize(num3, (long)num2 - atom.Length));
			return Atom.CreateFromAtoms(atom, atom2);
		}
	}

	protected ElementReader GetElementReader(int index)
	{
		if (index >= _elementCount)
		{
			throw new ArgumentOutOfRangeException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(_fixedSizeElementArray, checked(index * _fixedElementSize), 4096);
		return new ElementReader(index, this, reader);
	}

	static ImmutableSerializedArray()
	{
		DefaultElementSerializer = BinarySerializer<TElement>.Get();
	}
}
