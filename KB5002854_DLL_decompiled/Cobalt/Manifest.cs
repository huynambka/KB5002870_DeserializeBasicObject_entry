using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[RoundtripTestSerialization]
public class Manifest : ICobaltSerializable, ICloneable, IEquatable<Manifest>
{
	private const uint CurrentVersion = 2u;

	private const uint HeaderSize = 12u;

	private IList<UnitOfChange> _unitOfChangeList = new List<UnitOfChange>();

	public IList<UnitOfChange> UnitOfChangeList
	{
		get
		{
			return _unitOfChangeList;
		}
		set
		{
			_unitOfChangeList = value;
		}
	}

	public UnitOfChangeAnalysis.AnalysisTypes AnalysisType { get; private set; }

	public Manifest()
	{
		AnalysisType = UnitOfChangeAnalysis.AnalysisTypes.Rdc;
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
		if (UnitOfChangeList != null)
		{
			foreach (UnitOfChange unitOfChange in UnitOfChangeList)
			{
				unitOfChange?.Serialize(writer, 1);
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public static Manifest Deserialize(SerializationReader reader)
	{
		return new Manifest(reader);
	}

	private Manifest(SerializationReader reader)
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
		UnitOfChangeList = new List<UnitOfChange>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 2)
			{
				continue;
			}
			List<UnitOfChange> list = new List<UnitOfChange>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					UnitOfChange item = UnitOfChange.Deserialize((BinarySerializationReader)serializationReader2);
					list.Add(item);
				}
			}
			UnitOfChangeList = list;
		}
	}

	protected Manifest(Manifest source)
	{
		AnalysisType = source.AnalysisType;
		UnitOfChangeList = source.UnitOfChangeList.ToList();
	}

	public virtual object Clone()
	{
		return new Manifest(this);
	}

	public Manifest(IList<UnitOfChange> unitOfChangeList, UnitOfChangeAnalysis.AnalysisTypes analysisType)
	{
		UnitOfChangeList = unitOfChangeList;
		AnalysisType = analysisType;
	}

	public Manifest(GenericFdaStream data)
	{
		UnitOfChangeList = data.GetUnitsOfChange();
		IEnumerable<int> source = UnitOfChangeList.Select((UnitOfChange uoc) => uoc.Signature.Length);
		switch ((from length in source
			group length by length into g
			orderby g.Count() descending
			select g).First().Key)
		{
		case 16:
			AnalysisType = UnitOfChangeAnalysis.AnalysisTypes.Rdc;
			break;
		case 20:
			AnalysisType = UnitOfChangeAnalysis.AnalysisTypes.Zip;
			break;
		default:
			AnalysisType = UnitOfChangeAnalysis.AnalysisTypes.Simple;
			break;
		}
	}

	public static Manifest Compute(Bytes data, DeltaSyncConfig config)
	{
		switch (config.AnalysisType)
		{
		default:
		{
			IList<UnitOfChange> unitOfChangeList = RdcUnitOfChangeAnalyzer.RdcAnalyze(data);
			return new Manifest(unitOfChangeList, UnitOfChangeAnalysis.AnalysisTypes.Rdc);
		}
		case UnitOfChangeAnalysis.AnalysisTypes.Zip:
		{
			IList<UnitOfChange> unitOfChangeList = ((!Flight.IsActive(3718)) ? ZipUnitOfChangeAnalyzer.ZipAnalyzeDepricated(data, new UnitOfChangeAnalysis.Config()) : ZipUnitOfChangeAnalyzer.ZipAnalyze(data, new UnitOfChangeAnalysis.Config()));
			if (unitOfChangeList == null)
			{
				throw new NotSupportedException("The file is not recognized as Zip.");
			}
			return new Manifest(unitOfChangeList, UnitOfChangeAnalysis.AnalysisTypes.Zip);
		}
		case UnitOfChangeAnalysis.AnalysisTypes.Simple:
		{
			IList<UnitOfChange> unitOfChangeList = FixedChunkAnalyzer.FixedChunkAnalyze(data, new UnitOfChangeAnalysis.Config());
			return new Manifest(unitOfChangeList, UnitOfChangeAnalysis.AnalysisTypes.Simple);
		}
		}
	}

	public bool Equals(Manifest other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		bool flag = UnitOfChangeList.SequenceEqual(other.UnitOfChangeList);
		bool result = AnalysisType == other.AnalysisType;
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
		return Equals(right as Manifest);
	}

	public override int GetHashCode()
	{
		int hash = UnitOfChangeList.Select((UnitOfChange x) => x.GetHashCode()).Aggregate((int total, int next) => Hashing.CombineHashes(total, next));
		return Hashing.CombineHashes(checked((int)AnalysisType), hash);
	}

	public Atom SerializeToBinary()
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
		cobaltBinaryWriter.Write(2u);
		cobaltBinaryWriter.Write(12u);
		cobaltBinaryWriter.Write((uint)AnalysisType);
		cobaltBinaryWriter.Write(GetSignatureSize(AnalysisType));
		cobaltBinaryWriter.Write(UnitOfChangeList.Count);
		foreach (UnitOfChange unitOfChange in UnitOfChangeList)
		{
			cobaltBinaryWriter.Write(unitOfChange.Location.First);
			cobaltBinaryWriter.Write(unitOfChange.Location.Last);
			cobaltBinaryWriter.Write(unitOfChange.Signature);
		}
		return atomBuilder.FinishBuild();
	}

	private uint GetSignatureSize(UnitOfChangeAnalysis.AnalysisTypes analysisType)
	{
		return analysisType switch
		{
			UnitOfChangeAnalysis.AnalysisTypes.Rdc => 16u, 
			UnitOfChangeAnalysis.AnalysisTypes.Zip => 20u, 
			UnitOfChangeAnalysis.AnalysisTypes.Simple => 8u, 
			_ => throw new MissingCodeException(), 
		};
	}

	public static Manifest DeserializeFromBinary(Atom data)
	{
		CobaltBinaryReader reader = new CobaltBinaryReader(data);
		return new Manifest(reader);
	}

	private Manifest(CobaltBinaryReader reader)
	{
		reader.ReadUInt32();
		reader.ReadUInt32();
		AnalysisType = (UnitOfChangeAnalysis.AnalysisTypes)reader.ReadUInt32();
		uint num = reader.ReadUInt32();
		uint num2 = reader.ReadUInt32();
		UnitOfChangeList = new List<UnitOfChange>();
		for (ulong num3 = 0uL; num3 < num2; num3 = checked(num3 + 1))
		{
			Range nextRange = GetNextRange(reader);
			byte[] array = new byte[num];
			reader.ReadBytes(array);
			UnitOfChangeList.Add(new UnitOfChange(nextRange, array));
		}
	}

	private static Range GetNextRange(CobaltBinaryReader reader)
	{
		ulong num = reader.ReadUInt64();
		ulong num2 = reader.ReadUInt64();
		return Range.CreateFromFirstLast(num, num2);
	}
}
