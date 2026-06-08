using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("Binary Data Element Fragment")]
[Serializable]
public sealed class BinaryDataElementFragment : DataElementFragmentBase
{
	private readonly DataElementId _fragmentOfDataElementId;

	private readonly DataFragment _data;

	public DataElementId FragmentOfDataElementId => _fragmentOfDataElementId;

	public DataFragment Data => _data;

	public override DataElementId FragmentOf => _fragmentOfDataElementId;

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new BinaryDataElementFragment(base.Id, serialNumber, _fragmentOfDataElementId, _data);
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		BinaryDataElementFragmentElement element = new BinaryDataElementFragmentElement();
		writer.WriteStart(element);
		DataElementFragmentElement dataElementFragmentElement = new DataElementFragmentElement();
		dataElementFragmentElement.FragmentOf = FragmentOfDataElementId;
		dataElementFragmentElement.DataElementSize = Data.TotalSize;
		dataElementFragmentElement.FragmentRange = Data.FragmentRange;
		dataElementFragmentElement.Data = Data.FragmentData;
		DataElementFragmentElement element2 = dataElementFragmentElement;
		writer.Write(element2);
		writer.WriteEnd(element);
	}

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		uint seedCrc = base.ComputeCrc32Checksum(seed);
		seedCrc = Crc32.ComputeChecksum(_fragmentOfDataElementId.Value.ToLegacyByteArray(), seedCrc);
		seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(_data.TotalSize), seedCrc);
		if (!_data.FragmentRange.IsNil)
		{
			seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(_data.FragmentRange.First), seedCrc);
			seedCrc = Crc32.ComputeChecksum(BitConverter.GetBytes(_data.FragmentRange.Length), seedCrc);
		}
		seedCrc = Crc32.ComputeChecksum(new StreamFromBytes(_data.FragmentData), 1024L, seedCrc);
		return Crc32.ComputeChecksum((byte)0, seedCrc);
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		ulong seedCrc = base.ComputeCrc64Checksum(seed);
		seedCrc = Crc64.ComputeChecksum(_fragmentOfDataElementId.Value.ToLegacyByteArray(), seedCrc);
		seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(_data.TotalSize), seedCrc);
		if (!_data.FragmentRange.IsNil)
		{
			seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(_data.FragmentRange.First), seedCrc);
			seedCrc = Crc64.ComputeChecksum(BitConverter.GetBytes(_data.FragmentRange.Length), seedCrc);
		}
		seedCrc = Crc64.ComputeChecksum(new StreamFromBytes(_data.FragmentData), 1024L, seedCrc);
		return Crc64.ComputeChecksum((byte)0, seedCrc);
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		throw new NotSupportedException();
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Fragment Of", FragmentOfDataElementId);
		table.AddRow("DataElementSize", Data.TotalSize);
		table.AddRow("FragmentRange", Data.FragmentRange);
	}

	public BinaryDataElementFragment(DataElementId id, SerialNumber serialNumber, DataElementId fragmentOfDataElementId, FragmentDescriptor fragmentDescriptor, Atom fragmentData)
		: base(new DataElementGraphNodeId(id), DataElementType.DataElementFragment, serialNumber, SerialNumber.Nil, fragmentDescriptor.FragmentRange.Length)
	{
		_fragmentOfDataElementId = fragmentOfDataElementId;
		_data = new DataFragment(fragmentDescriptor.DataElementSize, fragmentDescriptor.FragmentRange, fragmentData);
	}

	public BinaryDataElementFragment(DataElementId id, SerialNumber serialNumber, DataElementId fragmentOfDataElementId, DataFragment data)
		: base(new DataElementGraphNodeId(id), DataElementType.DataElementFragment, serialNumber, SerialNumber.Nil, data.FragmentRange.Length)
	{
		_fragmentOfDataElementId = fragmentOfDataElementId;
		_data = data;
	}

	public BinaryDataElementFragment(DataElementId id, SerialNumber serialNumber, DataElementDeprecatedElement dataElementElement)
		: base(new DataElementGraphNodeId(id), DataElementType.DataElementFragment, serialNumber, SerialNumber.Nil, 0uL)
	{
		DataElementFragmentElement dataElementFragmentElement = dataElementElement.FindChild<DataElementFragmentElement>();
		_fragmentOfDataElementId = dataElementFragmentElement.FragmentOf;
		_data = new DataFragment(dataElementFragmentElement.DataElementSize, dataElementFragmentElement.FragmentRange, dataElementFragmentElement.Data);
		SetSize(_data.FragmentRange.Length, sizeIncludesBaseOverhead: false);
	}

	public BinaryDataElementFragment(DataElementId id, SerialNumber serialNumber, BinaryDataElementFragmentElement binaryDataElementFragmentElement)
		: base(new DataElementGraphNodeId(id), DataElementType.DataElementFragment, serialNumber, SerialNumber.Nil, 0uL)
	{
		DataElementFragmentElement dataElementFragmentElement = binaryDataElementFragmentElement.FindChild<DataElementFragmentElement>();
		_fragmentOfDataElementId = dataElementFragmentElement.FragmentOf;
		_data = new DataFragment(dataElementFragmentElement.DataElementSize, dataElementFragmentElement.FragmentRange, dataElementFragmentElement.Data);
		SetSize(_data.FragmentRange.Length, sizeIncludesBaseOverhead: false);
	}
}
