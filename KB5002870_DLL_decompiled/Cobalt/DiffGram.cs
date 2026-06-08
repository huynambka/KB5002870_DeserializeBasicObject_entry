using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[RoundtripTestSerialization]
public class DiffGram : IEquatable<DiffGram>, ICobaltSerializable, ICloneable
{
	public class Builder
	{
		private readonly IList<DiffBlock> _diffBlocks;

		private readonly UnitOfChangeAnalysis.AnalysisTypes _analysisType;

		public Builder()
		{
			_analysisType = UnitOfChangeAnalysis.AnalysisTypes.Rdc;
			_diffBlocks = new List<DiffBlock>();
		}

		public Builder(UnitOfChangeAnalysis.AnalysisTypes analysisTypes)
		{
			_analysisType = analysisTypes;
			_diffBlocks = new List<DiffBlock>();
		}

		public void AddBlock(DiffBlock diffBlock)
		{
			_diffBlocks.Add(diffBlock);
		}

		public DiffGram FinishBuild()
		{
			return new DiffGram(_diffBlocks, _analysisType);
		}
	}

	public const ulong MetaSize = 24uL;

	public Range UpdatedDataRange
	{
		get
		{
			ulong startPositionNew = DiffBlocks.First().StartPositionNew;
			DiffBlock diffBlock = DiffBlocks.Last();
			ulong startPositionNew2 = diffBlock.StartPositionNew;
			checked
			{
				if (diffBlock is ReferenceBlock)
				{
					startPositionNew2 += (diffBlock as ReferenceBlock).ByteRange.Length;
				}
				else
				{
					if (!(diffBlock is InlineBlock))
					{
						throw new MissingCodeException();
					}
					startPositionNew2 += (ulong)(diffBlock as InlineBlock).ChangedBytes.Length;
				}
				return Range.CreateFromMinMax(startPositionNew, startPositionNew2);
			}
		}
	}

	public UnitOfChangeAnalysis.AnalysisTypes AnalysisType { get; private set; }

	public IList<DiffBlock> DiffBlocks { get; private set; }

	private DiffGram(IList<DiffBlock> diffBlocks, UnitOfChangeAnalysis.AnalysisTypes analysisType)
	{
		if (diffBlocks == null)
		{
			throw new ArgumentNullException("diffBlocks");
		}
		DiffBlocks = diffBlocks;
		AnalysisType = analysisType;
	}

	public Atom ApplyTo(Atom oldData)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		foreach (DiffBlock diffBlock in DiffBlocks)
		{
			if (diffBlock is ReferenceBlock)
			{
				atomBuilder.AppendAtom(oldData.MakeAtom((diffBlock as ReferenceBlock).ByteRange));
				continue;
			}
			if (diffBlock is InlineBlock)
			{
				atomBuilder.AppendAtom((diffBlock as InlineBlock).ChangedBytes);
				continue;
			}
			throw new MissingCodeException();
		}
		return atomBuilder.FinishBuild();
	}

	public static DiffGram Compute(Manifest oldDataManifest, Atom updatedData)
	{
		Manifest manifest = Manifest.Compute(updatedData, new DeltaSyncConfig(oldDataManifest.AnalysisType));
		Builder builder = new Builder(oldDataManifest.AnalysisType);
		Dictionary<byte[], Range> dictionary = new Dictionary<byte[], Range>(ByteArrayComparer.Instance);
		foreach (UnitOfChange unitOfChange in oldDataManifest.UnitOfChangeList)
		{
			dictionary[unitOfChange.Signature] = unitOfChange.Location;
		}
		DiffBlock diffBlock = null;
		DiffBlock diffBlock2 = null;
		foreach (UnitOfChange unitOfChange2 in manifest.UnitOfChangeList)
		{
			ulong first = unitOfChange2.Location.First;
			if (dictionary.ContainsKey(unitOfChange2.Signature))
			{
				Range byteRange = dictionary[unitOfChange2.Signature];
				diffBlock2 = new ReferenceBlock(byteRange, first);
			}
			else
			{
				Atom changedBytes = updatedData.MakeAtom(unitOfChange2.Location);
				diffBlock2 = new InlineBlock(first, changedBytes);
			}
			if (diffBlock == null)
			{
				diffBlock = diffBlock2;
			}
			else if (!diffBlock.TryAppend(diffBlock2))
			{
				builder.AddBlock(diffBlock);
				diffBlock = diffBlock2;
			}
		}
		if (diffBlock != null)
		{
			builder.AddBlock(diffBlock);
		}
		return builder.FinishBuild();
	}

	public static DiffGram Compute(Manifest oldDataManifest, Bytes updatedData)
	{
		Atom updatedData2 = Atom.CreateFromStream(new StreamFromBytes(updatedData));
		return Compute(oldDataManifest, updatedData2);
	}

	public bool Equals(DiffGram other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		bool flag = AnalysisType.Equals(other.AnalysisType);
		bool result = DiffBlocks.SequenceEqual(other.DiffBlocks);
		if (flag)
		{
			return result;
		}
		return false;
	}

	public override bool Equals(object right)
	{
		if (object.ReferenceEquals(right, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals(right as DiffGram);
	}

	public override int GetHashCode()
	{
		int hash = DiffBlocks.Select((DiffBlock x) => x.GetHashCode()).Aggregate((int total, int next) => Hashing.CombineHashes(total, next));
		return Hashing.CombineHashes(checked((int)AnalysisType), hash);
	}

	public IEnumerable<DiffGram> ChunkToSize(ulong diffGramSize)
	{
		if (diffGramSize < 24)
		{
			throw new ArgumentException("The diffGram size is too small to fit just the diffGram meta.");
		}
		checked
		{
			ulong num = diffGramSize - 24;
			if (num < 20)
			{
				throw new ArgumentException("The diffGram size is too small to fit a reference block.");
			}
			List<DiffGram> list = new List<DiffGram>();
			if (DiffBlocks.Count == 0)
			{
				return list;
			}
			Builder builder = new Builder(AnalysisType);
			ulong num2 = num;
			foreach (DiffBlock diffBlock in DiffBlocks)
			{
				if (diffBlock is ReferenceBlock)
				{
					if (num2 < diffBlock.GetSerializedSizeNGSC())
					{
						list.Add(builder.FinishBuild());
						builder = new Builder(AnalysisType);
						builder.AddBlock(diffBlock);
						num2 = num - diffBlock.GetSerializedSizeNGSC();
					}
					else
					{
						builder.AddBlock(diffBlock);
						num2 -= diffBlock.GetSerializedSizeNGSC();
					}
					continue;
				}
				if (diffBlock is InlineBlock)
				{
					if (num2 < diffBlock.GetSerializedSizeNGSC())
					{
						InlineBlock inlineBlock = (InlineBlock)diffBlock;
						while (inlineBlock != null)
						{
							Tuple<InlineBlock, InlineBlock> tuple = inlineBlock.BreakUpBySize((long)num2);
							InlineBlock item = tuple.Item1;
							InlineBlock item2 = tuple.Item2;
							if (item == null && item2 == null)
							{
								throw new CatastrophicBugException("Two blocks should not both be null.");
							}
							if (item == null)
							{
								list.Add(builder.FinishBuild());
								builder = new Builder(AnalysisType);
								num2 = num;
							}
							else
							{
								builder.AddBlock(item);
								num2 -= item.GetSerializedSizeNGSC();
							}
							inlineBlock = item2;
						}
					}
					else
					{
						builder.AddBlock(diffBlock);
						num2 -= diffBlock.GetSerializedSizeNGSC();
					}
					continue;
				}
				throw new MissingCodeException();
			}
			list.Add(builder.FinishBuild());
			return list;
		}
	}

	public IEnumerable<Atom> SplitToSizeSerialized(ulong diffGramSize)
	{
		return from x in ChunkToSize(diffGramSize)
			select x.SerializeToBinary();
	}

	public IEnumerable<Atom> SplitToSizeSerializedWithPadding(ulong diffGramSize)
	{
		return from x in ChunkToSize(diffGramSize)
			select x.SerializeToBinaryWithPadding(diffGramSize);
	}

	private void WriteMetaTo(CobaltBinaryWriter writer)
	{
		writer.Write(0);
		writer.Write(0);
		writer.Write(checked((int)AnalysisType));
		ulong value = ((DiffBlocks.Count > 0) ? DiffBlocks.First().StartPositionNew : 0);
		writer.Write(value);
	}

	public Atom SerializeToBinary()
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
		WriteMetaTo(cobaltBinaryWriter);
		foreach (DiffBlock diffBlock in DiffBlocks)
		{
			diffBlock.WriteTo(cobaltBinaryWriter);
		}
		cobaltBinaryWriter.Write(2);
		return atomBuilder.FinishBuild();
	}

	public Atom SerializeToBinaryWithPadding(ulong diffGramSize)
	{
		Atom atom = SerializeToBinary();
		checked
		{
			long num = (long)diffGramSize - atom.Length;
			if (num < 0)
			{
				throw new ArgumentException("Actual diffGram is larger than the specified size.");
			}
			if (num == 0)
			{
				return atom;
			}
			AtomBuilder atomBuilder = new AtomBuilder();
			atomBuilder.AppendAtom(atom);
			atomBuilder.AppendAtom(Atom.CreateZeroAtom((ulong)num));
			return atomBuilder.FinishBuild();
		}
	}

	public static DiffGram DeserializeFromBinary(ByteData data)
	{
		CobaltBinaryReader reader = new CobaltBinaryReader(data);
		return new DiffGram(reader);
	}

	private DiffGram(CobaltBinaryReader reader)
	{
		reader.ReadInt32();
		reader.ReadInt32();
		AnalysisType = (UnitOfChangeAnalysis.AnalysisTypes)checked((uint)reader.ReadInt32());
		ulong num = reader.ReadUInt64();
		DiffBlocks = new List<DiffBlock>();
		ulong num2 = num;
		while (true)
		{
			ulong size;
			DiffBlock diffBlock = DiffBlock.ReadFrom(reader, num2, out size);
			if (object.ReferenceEquals(diffBlock, null))
			{
				break;
			}
			DiffBlocks.Add(diffBlock);
			num2 = checked(num2 + size);
		}
	}

	public DiffGram()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)AnalysisType));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)AnalysisType);
		writer.WriteBeginElement(2);
		if (DiffBlocks != null)
		{
			foreach (DiffBlock diffBlock in DiffBlocks)
			{
				diffBlock?.Serialize(writer, 1, 0);
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public static DiffGram Deserialize(SerializationReader reader)
	{
		return new DiffGram(reader);
	}

	private DiffGram(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				AnalysisType = (UnitOfChangeAnalysis.AnalysisTypes)checked((uint)num);
			}
			binaryItemGroupReader.EnsureFinished();
		}
		DiffBlocks = new List<DiffBlock>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 2)
			{
				continue;
			}
			List<DiffBlock> list = new List<DiffBlock>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					DiffBlock item = DiffBlock.Deserialize((BinarySerializationReader)serializationReader2);
					list.Add(item);
				}
			}
			DiffBlocks = list;
		}
	}

	protected DiffGram(DiffGram source)
	{
		AnalysisType = source.AnalysisType;
		DiffBlocks = source.DiffBlocks.ToList();
	}

	public virtual object Clone()
	{
		return new DiffGram(this);
	}
}
