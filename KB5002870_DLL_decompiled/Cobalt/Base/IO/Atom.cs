using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using Cobalt.Base.Collections;
using Cobalt.Serialization;

namespace Cobalt.Base.IO;

[BinarySerializerForThisType(typeof(BinarySerializer))]
public abstract class Atom : Bytes, ISerializable, IEquatable<Atom>, ICloneable, IBinaryPrimitive
{
	public class BinarySerializer : IBinarySerializer<Atom>
	{
		public void WriteToBinary(CobaltBinaryWriter writer, Atom value)
		{
			Atom.WriteToBinary(writer, value);
		}

		public Atom ReadFromBinary(CobaltBinaryReader reader)
		{
			return Atom.ReadFromBinary(reader);
		}

		public ulong GetBinarySerializedSize(Atom value)
		{
			return Atom.GetBinarySerializedSize(value);
		}
	}

	public class ReferenceEqualsEqualityComparerImpl : EqualityComparer<Atom>
	{
		public override bool Equals(Atom x, Atom y)
		{
			return object.ReferenceEquals(x, y);
		}

		public override int GetHashCode(Atom obj)
		{
			return obj.GetHashCode();
		}
	}

	[Serializable]
	private sealed class EmptyAtom : Atom
	{
		public override long Length => 0L;

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			return 0;
		}

		public override void EnsureConnected()
		{
		}
	}

	[Serializable]
	private sealed class AtomFromByteArray : Atom, IMemoryBytes
	{
		[NonSerialized]
		private readonly byte[] _array;

		public override long Length => _array.Length;

		public bool IsMemoryAccessAvailable => true;

		public IList<ArraySegment<byte>> MemoryArrayRanges => new ArraySegment<byte>[1]
		{
			new ArraySegment<byte>(_array, 0, _array.Length)
		};

		public AtomFromByteArray(byte[] array)
		{
			_array = array;
		}

		private AtomFromByteArray(SerializationInfo serializationInfo, StreamingContext context)
		{
			_array = (byte[])serializationInfo.GetValue("data", typeof(byte[]));
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			checked
			{
				lock (_array)
				{
					int num = Math.Min((int)rangeToRead.Length, _array.Length - (int)rangeToRead.First);
					Buffer.BlockCopy(_array, (int)rangeToRead.First, buffer, offset, num);
					return num;
				}
			}
		}

		public override void EnsureConnected()
		{
		}
	}

	[Serializable]
	private sealed class AtomFromStream : Atom
	{
		[NonSerialized]
		private readonly Stream _stream;

		public override long Length => _stream.Length;

		public AtomFromStream(Stream stream)
		{
			_stream = new PositionCachingStream(stream, takeOwnership: false, cacheLength: true);
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			checked
			{
				lock (_stream)
				{
					_stream.Position = (long)rangeToRead.First;
					return _stream.Read(buffer, offset, (int)rangeToRead.Length);
				}
			}
		}

		public override void EnsureConnected()
		{
		}
	}

	[Serializable]
	private sealed class AtomFromReadOnlyBytes : Atom
	{
		[NonSerialized]
		private readonly Bytes _readOnlyBytes;

		public override long Length => _readOnlyBytes.Length;

		public AtomFromReadOnlyBytes(Bytes readOnlyBytes)
		{
			_readOnlyBytes = readOnlyBytes;
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			return _readOnlyBytes.Read(rangeToRead, buffer, offset);
		}

		public override void EnsureConnected()
		{
			_readOnlyBytes.EnsureConnected();
		}
	}

	private sealed class AtomFromNativeMemory : Atom
	{
		private readonly IntPtr _nativeMemoryBuffer;

		private readonly int _length;

		public override long Length => _length;

		public AtomFromNativeMemory(IntPtr nativeMemoryBuffer, int length)
		{
			_nativeMemoryBuffer = nativeMemoryBuffer;
			_length = length;
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			checked
			{
				int num = Math.Min((int)rangeToRead.Length, _length - (int)rangeToRead.First);
				if (num == 0)
				{
					return 0;
				}
				Marshal.Copy((IntPtr)((long)_nativeMemoryBuffer + (long)rangeToRead.Min), buffer, offset, num);
				return num;
			}
		}
	}

	[Serializable]
	internal sealed class AtomFromAtoms : Atom, IComposedAtom
	{
		private class Comparer : IComparer<ValueTuple<Atom, Range>>
		{
			public static Comparer Singleton = new Comparer();

			private Comparer()
			{
			}

			public int Compare(ValueTuple<Atom, Range> x, ValueTuple<Atom, Range> y)
			{
				return x.Item2.CompareTo(y.Item2, treatAdjacentAsEqual: false);
			}
		}

		[NonSerialized]
		private readonly ValueTuple<Atom, Range>[] _atomsAndPositions;

		public IList<ValueTuple<Atom, Range>> AtomsAndPositions => _atomsAndPositions;

		public override long Length
		{
			get
			{
				if (_atomsAndPositions.Length <= 0)
				{
					return 0L;
				}
				return checked((long)_atomsAndPositions.Last().Item2.Max);
			}
		}

		public static Atom Create(ICollection<Atom> atoms)
		{
			ValueTuple<Atom, Range>[] array = CalculatePositions(atoms);
			if (array.Length == 0)
			{
				return Empty;
			}
			if (array.Length == 1)
			{
				return array[0].Item1;
			}
			return new AtomFromAtoms(array);
		}

		public static Atom CreateWithRange(ICollection<Atom> atoms, Range range)
		{
			ValueTuple<Atom, Range>[] array = CalculatePositions(atoms, range);
			if (array.Length == 0)
			{
				return Empty;
			}
			if (array.Length == 1)
			{
				return array[0].Item1;
			}
			return new AtomFromAtoms(array);
		}

		public AtomFromAtoms(ICollection<Atom> atoms)
			: this(CalculatePositions(atoms))
		{
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			Range item = Range.CreateFromSingleValue(rangeToRead.First);
			int num = Array.BinarySearch(_atomsAndPositions, new ValueTuple<Atom, Range>(null, item), Comparer.Singleton);
			if (num < 0)
			{
				return 0;
			}
			return checked(_atomsAndPositions[num].Item1.Read((long)(item.First - _atomsAndPositions[num].Item2.First), buffer, offset, (int)rangeToRead.Length));
		}

		public override void EnsureConnected()
		{
			foreach (Atom item in _atomsAndPositions.Select((ValueTuple<Atom, Range> x) => x.Item1))
			{
				item.EnsureConnected();
			}
		}

		public override Atom MakeAtom(Range subset)
		{
			if (!subset.IsNil)
			{
				int num = Array.BinarySearch(_atomsAndPositions, new ValueTuple<Atom, Range>(null, Range.CreateFromSingleValue(subset.First)), Comparer.Singleton);
				if (num < 0)
				{
					throw new ArgumentException("Specified subset exceeds atom size");
				}
				if (_atomsAndPositions[num].Item2.Contains(subset))
				{
					Range subset2 = Range.CreateRelativeTo(_atomsAndPositions[num].Item2, subset);
					_atomsAndPositions[num].Item1.MakeAtom(subset2);
				}
			}
			return base.MakeAtom(subset);
		}

		public ICollection<Atom> GetConstituentAtoms()
		{
			return _atomsAndPositions.SelectCollection((ValueTuple<Atom, Range> x) => x.Item1);
		}

		private AtomFromAtoms(ValueTuple<Atom, Range>[] atomsAndPositions)
		{
			_atomsAndPositions = atomsAndPositions;
		}

		private static ValueTuple<Atom, Range>[] CalculatePositions(ICollection<Atom> atoms, Range range)
		{
			List<ValueTuple<Atom, Range>> list = new List<ValueTuple<Atom, Range>>();
			ulong num = 0uL;
			ulong num2 = 0uL;
			checked
			{
				foreach (Atom item2 in FlattenAtomsCollection(atoms))
				{
					if (item2 == null || item2.Length == 0)
					{
						continue;
					}
					Range range2 = Range.CreateFromFirstAndSize(num, (ulong)item2.Length);
					if (range2.IsBefore(range))
					{
						num += (ulong)item2.Length;
						continue;
					}
					Range inner = Range.Intersection(range2, range);
					if (!inner.IsNil)
					{
						Atom atom = item2.MakeAtom(Range.CreateRelativeTo(range2, inner));
						Range item = Range.CreateFromFirstAndSize(num2, (ulong)atom.Length);
						num2 += (ulong)atom.Length;
						list.Add(new ValueTuple<Atom, Range>(atom, item));
						num += (ulong)item2.Length;
						continue;
					}
					break;
				}
				return list.ToArray();
			}
		}

		private static ValueTuple<Atom, Range>[] CalculatePositions(ICollection<Atom> atoms)
		{
			ICollection<Atom> collection = FlattenAtomsCollection(atoms);
			ValueTuple<Atom, Range>[] array = new ValueTuple<Atom, Range>[collection.Count((Atom x) => x != null && x.Length > 0)];
			ulong num = 0uL;
			int num2 = 0;
			checked
			{
				foreach (Atom item in collection)
				{
					if (item != null && item.Length != 0)
					{
						ref ValueTuple<Atom, Range> reference = ref array[num2];
						reference = new ValueTuple<Atom, Range>(item, Range.CreateFromFirstAndSize(num, (ulong)item.Length));
						num2++;
						num += (ulong)item.Length;
					}
				}
				return array;
			}
		}

		private static ICollection<Atom> FlattenAtomsCollection(ICollection<Atom> atoms)
		{
			if (!KillSwitch.IsActive(AtomSubsetKillSwitch, "4/3/2018", "AtomSubsetKillSwitch") && atoms.All((Atom x) => !(x is AtomFromAtoms)))
			{
				return atoms;
			}
			List<Atom> list = new List<Atom>();
			Stack<IEnumerator<Atom>> stack = new Stack<IEnumerator<Atom>>();
			stack.Push(atoms.GetEnumerator());
			while (stack.Count > 0)
			{
				IEnumerator<Atom> enumerator = stack.Peek();
				if (enumerator.MoveNext())
				{
					Atom current = enumerator.Current;
					if (current is AtomFromAtoms atomFromAtoms)
					{
						stack.Push(atomFromAtoms.GetConstituentAtoms().GetEnumerator());
					}
					else
					{
						list.Add(current);
					}
				}
				else
				{
					stack.Pop();
				}
			}
			return list;
		}
	}

	[Serializable]
	private class AtomFromAtomSubset : Atom
	{
		[NonSerialized]
		private readonly Atom _baseAtom;

		[NonSerialized]
		private readonly Range _subset;

		public override long Length => checked((long)_subset.Length);

		public Atom BaseAtom => _baseAtom;

		public Range Subset => _subset;

		public AtomFromAtomSubset(Atom atom, Range subset)
		{
			if (subset.Max > checked((ulong)atom.Length))
			{
				throw new ArgumentException("Specified subset exceeds atom size");
			}
			_baseAtom = atom;
			_subset = subset;
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			checked
			{
				Range range = Range.Intersection(Range.CreateFromFirstAndSize(_subset.First + rangeToRead.First, rangeToRead.Length), _subset);
				if (range.IsNil)
				{
					return 0;
				}
				return _baseAtom.Read((long)range.First, buffer, offset, (int)range.Length);
			}
		}

		public override Atom MakeAtom(Range subset)
		{
			checked
			{
				ulong num = (ulong)Length;
				if (subset.Max > num)
				{
					throw new ArgumentException("Specified subset exceeds atom size");
				}
				if (subset.IsNil)
				{
					return Empty;
				}
				if (subset.First == 0 && subset.Length == num)
				{
					return this;
				}
				Range range = Range.CreateFromFirstAndSize(_subset.First + subset.First, subset.Length);
				if (!_subset.Contains(range))
				{
					throw new ArgumentException("Specified subset exceeds atom size");
				}
				return _baseAtom.MakeAtom(range);
			}
		}

		public override void EnsureConnected()
		{
			_baseAtom.EnsureConnected();
		}
	}

	public abstract class WrappingAtomBase : Atom, IComposedAtom
	{
		public override long Length => BaseAtom.Length;

		protected Atom BaseAtom { get; private set; }

		protected WrappingAtomBase(Atom baseAtom)
		{
			BaseAtom = baseAtom;
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			return BaseAtom.Read(rangeToRead, buffer, offset);
		}

		public override void EnsureConnected()
		{
			BaseAtom.EnsureConnected();
		}

		public ICollection<Atom> GetConstituentAtoms()
		{
			return new Atom[1] { BaseAtom };
		}
	}

	[Serializable]
	internal sealed class RepeatedByteAtom : Atom, IVirtualAtom
	{
		[NonSerialized]
		private readonly ulong _length;

		[NonSerialized]
		private readonly byte _value;

		public override long Length => checked((long)_length);

		public RepeatedByteAtom(ulong length, byte value = 0)
		{
			_length = length;
			_value = value;
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			checked
			{
				int num = (int)Range.Intersection(rangeToRead, Range.CreateFromFirstAndSize(0, _length)).Length;
				for (int i = offset; i < offset + num; i++)
				{
					buffer[i] = _value;
				}
				return num;
			}
		}

		public override Atom MakeAtom(Range subset)
		{
			if (subset.Max > _length)
			{
				throw new ArgumentException("Specified subset exceeds atom size");
			}
			return new RepeatedByteAtom(subset.Length, _value);
		}

		public override void EnsureConnected()
		{
		}
	}

	public static readonly Guid AtomSubsetKillSwitch = new Guid("{3278B56D-3455-48F2-9C47-94FBA75E2D80}");

	private int? _cachedHashCode;

	public static readonly EqualityComparer<Atom> ReferenceEqualsEqualityComparer = new ReferenceEqualsEqualityComparerImpl();

	public static readonly Atom Empty = new EmptyAtom();

	public sealed override bool CanRead => true;

	public sealed override bool CanWrite => false;

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		if (!(right is Atom other))
		{
			return false;
		}
		return Equals(other);
	}

	public bool Equals(Atom other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return Bytes.AreEqualBytes(this, other);
	}

	public sealed override int GetHashCode()
	{
		if (!_cachedHashCode.HasValue)
		{
			_cachedHashCode = Hashing.Hash(this);
		}
		return _cachedHashCode.Value;
	}

	public override string ToString()
	{
		return $"Length: {Length}";
	}

	[ExcludeFromCodeCoverage]
	public sealed override void Flush()
	{
	}

	[ExcludeFromCodeCoverage]
	public sealed override void SetLength(long value)
	{
		throw new NotSupportedException("Atom is immutable and does not support write operations");
	}

	[ExcludeFromCodeCoverage]
	public sealed override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		throw new NotSupportedException("Atom is immutable and does not support write operations");
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("data", new CobaltBinaryReader(this).ReadBytes(checked((int)Length)));
		info.SetType(typeof(AtomFromByteArray));
	}

	public object Clone()
	{
		return this;
	}

	public static Atom ReadFromBinary(CobaltBinaryReader reader)
	{
		ulong num = UInt64BinarySerializer.ReadFromBinary(reader);
		return reader.ReadAtom(num);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, Atom value)
	{
		if (value != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)value.Length));
			writer.WriteAtom(value);
		}
		else
		{
			UInt64BinarySerializer.WriteToBinary(writer, 0uL);
		}
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, Bytes value)
	{
		if (value != null)
		{
			UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)value.Length));
			writer.WriteBytes(value);
		}
		else
		{
			UInt64BinarySerializer.WriteToBinary(writer, 0uL);
		}
	}

	public static ulong GetBinarySerializedSize(Atom value)
	{
		if (value != null)
		{
			return checked(UInt64BinarySerializer.GetBinarySerializedSize((ulong)value.Length) + (ulong)value.Length);
		}
		return UInt64BinarySerializer.GetBinarySerializedSize(0uL);
	}

	public static ulong GetBinarySerializedSize(Bytes value)
	{
		if (value != null)
		{
			return checked(UInt64BinarySerializer.GetBinarySerializedSize((ulong)value.Length) + (ulong)value.Length);
		}
		return UInt64BinarySerializer.GetBinarySerializedSize(0uL);
	}

	public virtual Atom MakeAtom(Range subset)
	{
		ulong num = checked((ulong)Length);
		if (subset.Max > num)
		{
			throw new ArgumentException("Specified subset exceeds atom size");
		}
		if (subset.IsNil)
		{
			return Empty;
		}
		if (subset.First == 0 && subset.Length == num)
		{
			return this;
		}
		if (!KillSwitch.IsActive(AtomSubsetKillSwitch, "4/3/2018", "AtomSubsetKillSwitch"))
		{
			if (this is IComposedAtom composedAtom)
			{
				ICollection<Atom> constituentAtoms = composedAtom.GetConstituentAtoms();
				if (constituentAtoms.Count > 1 || constituentAtoms.FirstOrDefault() is AtomFromAtoms)
				{
					return AtomFromAtoms.CreateWithRange(constituentAtoms, subset);
				}
			}
		}
		else if (this is IComposedAtom)
		{
			return AtomFromAtoms.CreateWithRange(((IComposedAtom)this).GetConstituentAtoms().ToList(), subset);
		}
		return new AtomFromAtomSubset(this, subset);
	}

	public static Atom CreateZeroAtom(ulong length)
	{
		return new RepeatedByteAtom(length, 0);
	}

	public static Atom CreateRepeatedByteAtom(ulong length, byte value)
	{
		return new RepeatedByteAtom(length, value);
	}

	public static Atom CreateFromArray(byte[] array)
	{
		return new AtomFromByteArray(array);
	}

	public static Atom CreateFromBytesCopy(Bytes bytes)
	{
		return CreateFromStreamCopy(new StreamFromBytes(bytes));
	}

	public static Atom CreateFromReadOnlyBytes(Bytes bytes)
	{
		return new AtomFromReadOnlyBytes(bytes);
	}

	public static Atom CreateFromFile(string path)
	{
		return CreateFromStream(File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read));
	}

	public static Atom CreateFromBase64(string text)
	{
		return CreateFromArray(Convert.FromBase64String(text));
	}

	public static Atom CreateFromHexOrBase64(string text)
	{
		text = string.Join("", text.Where((char c) => !char.IsWhiteSpace(c)));
		if (text.StartsWith("0x"))
		{
			return BytesUtils.DecodeBinaryTextData(new StringReader(text));
		}
		return CreateFromArray(Convert.FromBase64String(text));
	}

	public static Atom CreateFromStream(Stream stream)
	{
		return new AtomFromStream(stream);
	}

	public static Atom CreateFromStreamCopy(Stream stream)
	{
		if (stream == null)
		{
			return Empty;
		}
		AtomBuilder atomBuilder = new AtomBuilder();
		stream.CopyTo(atomBuilder);
		return atomBuilder.FinishBuild();
	}

	public static Atom CreateRandom(PositiveInt length, Random random = null)
	{
		random = random ?? new Random();
		AtomBuilder atomBuilder = new AtomBuilder();
		CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
		byte[] array = new byte[4096];
		while ((ulong)length != 0)
		{
			random.NextBytes(array);
			int num = PositiveInt.Min(length, array.Length);
			cobaltBinaryWriter.Write(array, 0, num);
			length -= (PositiveInt)num;
		}
		cobaltBinaryWriter.Flush();
		return atomBuilder.FinishBuild();
	}

	public static Atom CreateFromNativeMemory(IntPtr nativeMemoryBuffer, int length)
	{
		return new AtomFromNativeMemory(nativeMemoryBuffer, length);
	}

	public static Atom CreateFromAtoms(ICollection<Atom> atoms)
	{
		if (atoms.Count > 1)
		{
			return AtomFromAtoms.Create(atoms);
		}
		if (atoms.Count == 1)
		{
			return atoms.First();
		}
		return Empty;
	}

	public static Atom CreateFromAtoms(params Atom[] atoms)
	{
		return CreateFromAtoms((ICollection<Atom>)atoms);
	}

	public static Atom CreateFromAtomSubset(Atom atom, Range subset)
	{
		return atom.MakeAtom(subset);
	}

	public static Atom CreateLengthPrefixedString(string str)
	{
		MemoryStream stream = new MemoryStream();
		CobaltBinaryWriter writer = new CobaltBinaryWriter(stream);
		StringBinarySerializer.WriteToBinary(writer, str);
		return CreateFromStream(stream);
	}

	public static string StringFromAtomWithLengthPrefixedString(Atom atom)
	{
		CobaltBinaryReader reader = new CobaltBinaryReader(atom);
		return StringBinarySerializer.ReadFromBinary(reader);
	}

	public static Atom CreateFromString(string str, Encoding encoding = null)
	{
		encoding = encoding ?? Encoding.Default;
		return CreateFromArray(encoding.GetBytes(str));
	}

	public static string StringFromAtom(Atom atom, Encoding encoding = null)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom);
		encoding = encoding ?? Encoding.Default;
		return encoding.GetString(cobaltBinaryReader.ReadBytes(checked((int)atom.Length)));
	}
}
