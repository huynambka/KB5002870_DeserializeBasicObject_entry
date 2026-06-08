using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("Object Data Blob Fragment")]
[Serializable]
public sealed class ObjectDataBlobFragment : DataElementFragment
{
	private const ulong SizeOverheadOfThis = 10uL;

	private readonly ObjectDataBlobState _state;

	public ObjectDataBlobState State => _state;

	public override ulong TotalObjectDataSize => _state.DataInThisState;

	public override ulong SerializedSizeOf => _state.StateSize;

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		return _state.ComputeChecksum(base.ComputeCrc32Checksum(seed));
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		return _state.ComputeChecksum64(base.ComputeCrc64Checksum(seed));
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		throw new NotSupportedException();
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new ObjectDataBlobFragment(base.Id, serialNumber, FragmentOf, base.SerialNumberOf, base.HashesOf, _state);
	}

	protected override void OnSerialize(SerializationWriter writer)
	{
		ObjectDataBlobFragmentElement element = new ObjectDataBlobFragmentElement();
		writer.WriteStart(element);
		if (_state is ObjectDataBlobStatePartialData objectDataBlobStatePartialData)
		{
			writer.Write(new ObjectDataBlobFragmentPartialElement
			{
				FragmentOf = FragmentOf,
				SerialNumberOf = base.SerialNumberOf,
				DataSize = objectDataBlobStatePartialData.DataFragment.TotalSize,
				FragmentRange = objectDataBlobStatePartialData.DataFragment.FragmentRange,
				FragmentData = objectDataBlobStatePartialData.DataFragment.FragmentData
			});
		}
		else
		{
			ObjectDataBlobStateExcludedData objectDataBlobStateExcludedData = (ObjectDataBlobStateExcludedData)_state;
			writer.Write(new ObjectDataBlobFragmentExcludedElement
			{
				FragmentOf = FragmentOf,
				SerialNumberOf = base.SerialNumberOf,
				DataSize = objectDataBlobStateExcludedData.StateSize
			});
		}
		if (base.HashesOf != null)
		{
			DataElementHash hash = base.HashesOf.GetHash(HashingScheme.WindowsBranchCache);
			if (!hash.IsNil)
			{
				DataElementHashElement element2 = new DataElementHashElement();
				element2.SetHash(hash);
				writer.Write(element2);
			}
		}
		writer.WriteEnd(element);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		base.OnDiagnosticDump(table);
		table.AddRow("Complete State", State.IsCompleteState);
		table.AddRow("ODB Size", State.StateSize);
	}

	public override DataElementFragment CloneFragment(SerialNumber serialNumber, SerialNumber serialNumberOf)
	{
		return new ObjectDataBlobFragment(base.Id, serialNumber, FragmentOf, serialNumberOf, base.HashesOf, _state);
	}

	public ObjectDataBlobFragment(DataElementId fragmentOf, SerialNumber serialNumberOf, DataElementHashes hashesOf, DataFragment data)
		: this(DataElementId.New(), SerialNumber.New(), fragmentOf, serialNumberOf, hashesOf, new ObjectDataBlobStatePartialData(data))
	{
	}

	public ObjectDataBlobFragment(DataElementId id, SerialNumber serialNumber, DataElementId fragmentOf, SerialNumber serialNumberOf, DataElementHashes hashesOf, ObjectDataBlobState objectDataBlobstate)
		: base(new DataElementGraphNodeId(id), DataElementType.ObjectDataBlobFragment, serialNumber, SerialNumber.Nil, checked(10 + objectDataBlobstate.DataInThisState), sizeIncludesBaseOverhead: false, DataElementType.ObjectDataBlob, fragmentOf, serialNumberOf, hashesOf)
	{
		_state = objectDataBlobstate;
	}

	public ObjectDataBlobFragment(DataElementId fragmentOf, SerialNumber serialNumberOf, DataElementHashes hashesOf, ObjectDataBlobState objectDataBlobstate)
		: this(DataElementId.New(), SerialNumber.New(), fragmentOf, serialNumberOf, hashesOf, objectDataBlobstate)
	{
	}

	public static ObjectDataBlobFragment Deserialize(DataElementId id, SerialNumber serialNumber, DataElementDeprecatedElement dataElementElement, Action<Atom> sensitiveData = null)
	{
		DataElementId fragmentOf = DataElementId.Nil;
		SerialNumber serialNumberOf = SerialNumber.Nil;
		DataElementHashes dataElementHashes = new DataElementHashes();
		ObjectDataBlobState objectDataBlobState = null;
		foreach (SerializationElement child in dataElementElement.Children)
		{
			if (child is ObjectDataBlobFragmentPartialElement objectDataBlobFragmentPartialElement)
			{
				if (objectDataBlobState != null)
				{
					throw new ErrorExceptionTag(23659927u, ErrorValue.InvalidSerialization);
				}
				fragmentOf = objectDataBlobFragmentPartialElement.FragmentOf;
				serialNumberOf = objectDataBlobFragmentPartialElement.SerialNumberOf;
				objectDataBlobState = new ObjectDataBlobStatePartialData(new DataFragment(objectDataBlobFragmentPartialElement.DataSize, objectDataBlobFragmentPartialElement.FragmentRange, objectDataBlobFragmentPartialElement.FragmentData));
				sensitiveData?.Invoke(objectDataBlobFragmentPartialElement.FragmentData);
			}
			if (child is ObjectDataBlobFragmentExcludedElement objectDataBlobFragmentExcludedElement)
			{
				if (objectDataBlobState != null)
				{
					throw new ErrorExceptionTag(23659928u, ErrorValue.InvalidSerialization);
				}
				fragmentOf = objectDataBlobFragmentExcludedElement.FragmentOf;
				serialNumberOf = objectDataBlobFragmentExcludedElement.SerialNumberOf;
				objectDataBlobState = new ObjectDataBlobStateExcludedData(objectDataBlobFragmentExcludedElement.DataSize);
			}
			if (child is DataElementHashElement element)
			{
				dataElementHashes.Add(element.GetHash());
			}
		}
		if (objectDataBlobState == null)
		{
			throw new ErrorExceptionTag(23659929u, ErrorValue.InvalidSerialization);
		}
		return new ObjectDataBlobFragment(id, serialNumber, fragmentOf, serialNumberOf, dataElementHashes, objectDataBlobState);
	}

	public static ObjectDataBlobFragment Deserialize(DataElementId id, SerialNumber serialNumber, ObjectDataBlobFragmentElement objectDataBlobFragmentElement, Action<Atom> sensitiveData = null)
	{
		DataElementId fragmentOf = DataElementId.Nil;
		SerialNumber serialNumberOf = SerialNumber.Nil;
		DataElementHashes dataElementHashes = new DataElementHashes();
		ObjectDataBlobState objectDataBlobState = null;
		foreach (SerializationElement child in objectDataBlobFragmentElement.Children)
		{
			if (child is ObjectDataBlobFragmentPartialElement objectDataBlobFragmentPartialElement)
			{
				if (objectDataBlobState != null)
				{
					throw new ErrorExceptionTag(23659930u, ErrorValue.InvalidSerialization);
				}
				fragmentOf = objectDataBlobFragmentPartialElement.FragmentOf;
				serialNumberOf = objectDataBlobFragmentPartialElement.SerialNumberOf;
				objectDataBlobState = new ObjectDataBlobStatePartialData(new DataFragment(objectDataBlobFragmentPartialElement.DataSize, objectDataBlobFragmentPartialElement.FragmentRange, objectDataBlobFragmentPartialElement.FragmentData));
				sensitiveData?.Invoke(objectDataBlobFragmentPartialElement.FragmentData);
			}
			if (child is ObjectDataBlobFragmentExcludedElement objectDataBlobFragmentExcludedElement)
			{
				if (objectDataBlobState != null)
				{
					throw new ErrorExceptionTag(23659931u, ErrorValue.InvalidSerialization);
				}
				fragmentOf = objectDataBlobFragmentExcludedElement.FragmentOf;
				serialNumberOf = objectDataBlobFragmentExcludedElement.SerialNumberOf;
				objectDataBlobState = new ObjectDataBlobStateExcludedData(objectDataBlobFragmentExcludedElement.DataSize);
			}
			if (child is DataElementHashElement element)
			{
				dataElementHashes.Add(element.GetHash());
			}
		}
		if (objectDataBlobState == null)
		{
			throw new ErrorExceptionTag(23659932u, ErrorValue.InvalidSerialization);
		}
		return new ObjectDataBlobFragment(id, serialNumber, fragmentOf, serialNumberOf, dataElementHashes, objectDataBlobState);
	}
}
