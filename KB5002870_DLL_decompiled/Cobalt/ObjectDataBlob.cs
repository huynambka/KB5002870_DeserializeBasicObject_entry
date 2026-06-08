using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.CellStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

[DataElement("Object Data Blob")]
[Serializable]
public sealed class ObjectDataBlob : DataElement
{
	public class Builder : BuilderBase
	{
		public Atom Data { get; set; }

		public Builder(DataElementId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
		}

		public Builder(DataElementGraphNodeId id, SerialNumber serialNumber)
			: base(id, serialNumber)
		{
		}

		public Builder()
			: this(DataElementId.New(), SerialNumber.New())
		{
		}

		public ObjectDataBlob FinishBuild()
		{
			ObjectDataBlob result = new ObjectDataBlob(base.Id, SerialNumber, Data);
			SetFinished();
			return result;
		}
	}

	public class BuilderFromFragments : BuilderBase
	{
		private List<ObjectDataBlobFragment> _fragments;

		private readonly DataElementHashes _hashesOf;

		public IList<ObjectDataBlobFragment> Fragments => _fragments.AsReadOnly();

		public BuilderFromFragments(DataElementId id)
			: base(id, SerialNumber.Nil)
		{
			_fragments = new List<ObjectDataBlobFragment>();
			_hashesOf = new DataElementHashes();
		}

		public void AddFragment(ObjectDataBlobFragment fragment)
		{
			if (fragment.FragmentOf != base.Id)
			{
				throw new ArgumentException("Fragment does not match data element being built");
			}
			if (SerialNumber.IsNil)
			{
				SerialNumber = fragment.SerialNumberOf;
			}
			else if (SerialNumber != fragment.SerialNumberOf)
			{
				throw new ErrorExceptionTag(23660301u, ErrorValue.FragmentSizeMismatch);
			}
			_hashesOf.Merge(fragment.HashesOf);
			_fragments.Add(fragment);
		}

		public ObjectDataBlob FinishBuild(bool nullIfIncomplete, Func<DataElementFragment, bool> funcIsOkayToUseExcludedStateInThisFragment = null)
		{
			IEnumerable<ObjectDataBlobState> source = _fragments.Select((ObjectDataBlobFragment x) => x.State);
			Atom atom = DataFragment.Combine(new List<DataFragment>(from x in source.OfType<ObjectDataBlobStatePartialData>()
				select x.DataFragment), delegate
			{
				throw new ErrorExceptionTag(23660302u, ErrorValue.FragmentSizeMismatch);
			}, delegate
			{
				throw new ErrorExceptionTag(23660303u, ErrorValue.FragmentInvalid);
			});
			ulong? num = ((atom != null) ? new ulong?(checked((ulong)atom.Length)) : ((ulong?)null));
			foreach (ObjectDataBlobFragment item in _fragments.Where((ObjectDataBlobFragment f) => f.State is ObjectDataBlobStateExcludedData))
			{
				ObjectDataBlobStateExcludedData objectDataBlobStateExcludedData = (ObjectDataBlobStateExcludedData)item.State;
				if (num.HasValue && num.Value != objectDataBlobStateExcludedData.StateSize)
				{
					throw new ErrorExceptionTag(23660304u, ErrorValue.FragmentSizeMismatch);
				}
				if (funcIsOkayToUseExcludedStateInThisFragment != null && funcIsOkayToUseExcludedStateInThisFragment(item))
				{
					num = objectDataBlobStateExcludedData.StateSize;
				}
			}
			if (atom == null && !num.HasValue)
			{
				if (nullIfIncomplete)
				{
					return null;
				}
				throw new ErrorExceptionTag(23660305u, ErrorValue.FragmentsIncomplete);
			}
			_fragments = null;
			DataElementId id = base.Id;
			SerialNumber serialNumber = SerialNumber;
			SetFinished();
			ObjectDataBlob objectDataBlob = new ObjectDataBlob(id, serialNumber, (atom != null) ? ((ObjectDataBlobState)new ObjectDataBlobStateFullData(atom)) : ((ObjectDataBlobState)new ObjectDataBlobStateExcludedData(num.Value)));
			objectDataBlob.Hashes.Merge(_hashesOf);
			return objectDataBlob;
		}
	}

	private const ulong SizeOverheadOfThis = 10uL;

	private readonly ObjectDataBlobState _state;

	public ObjectDataBlobState State => _state;

	public override bool IsIncomplete => !_state.IsCompleteState;

	public override ulong TotalObjectDataSize => _state.DataInThisState;

	protected override void OnSerialize(SerializationWriter writer)
	{
		ObjectDataBlobDataElement element = new ObjectDataBlobDataElement();
		writer.WriteStart(element);
		if (_state is ObjectDataBlobStateFullData objectDataBlobStateFullData)
		{
			writer.Write(new ObjectDataBlobFullDataElement
			{
				Data = objectDataBlobStateFullData.Data
			});
		}
		else
		{
			ObjectDataBlobStateExcludedData objectDataBlobStateExcludedData = (ObjectDataBlobStateExcludedData)_state;
			writer.Write(new ObjectDataBlobExcludedDataElement
			{
				DataSize = objectDataBlobStateExcludedData.StateSize
			});
		}
		writer.WriteEnd(element);
	}

	protected override DataElement OnClone(SerialNumber serialNumber)
	{
		return new ObjectDataBlob(base.Id, serialNumber, _state);
	}

	protected override DataElement OnExcludeHashedData()
	{
		if (State is ObjectDataBlobStateExcludedData)
		{
			return this;
		}
		ObjectDataBlob objectDataBlob = new ObjectDataBlob(base.Id, base.SerialNumber, State.StateSize);
		objectDataBlob.Hashes.Merge(base.Hashes);
		return objectDataBlob;
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Complete State", State.IsCompleteState);
		table.AddRow("ODB Size", State.StateSize);
	}

	public override Atom GetHashableData()
	{
		if (_state is ObjectDataBlobStateFullData objectDataBlobStateFullData)
		{
			return objectDataBlobStateFullData.Data;
		}
		throw new InvalidOperationException("Object state is not of type ObjectDataBlobStateFullData");
	}

	public override uint ComputeCrc32Checksum(uint seed = 0u)
	{
		return _state.ComputeChecksum(base.ComputeCrc32Checksum(seed));
	}

	public override ulong ComputeCrc64Checksum(ulong seed = 0uL)
	{
		return _state.ComputeChecksum64(base.ComputeCrc64Checksum(seed));
	}

	public override DataElementNode CreateNode(int refCount)
	{
		return new ObjectDataBlobNode(this, refCount);
	}

	public override TopologyCreator.NodeFromDataElementCreator GetNodeCreator()
	{
		return new ObjectDataBlobNodeFromDataElementCreator(this);
	}

	public ObjectDataBlob(DataElementId id, SerialNumber serialNumber, Atom data)
		: base(new DataElementGraphNodeId(id), DataElementType.ObjectDataBlob, serialNumber, SerialNumber.Nil, checked(10 + (ulong)data.Length))
	{
		_state = new ObjectDataBlobStateFullData(data);
	}

	public ObjectDataBlob(DataElementId id, SerialNumber serialNumber, ulong stateSize)
		: base(new DataElementGraphNodeId(id), DataElementType.ObjectDataBlob, serialNumber, SerialNumber.Nil, 10uL)
	{
		_state = new ObjectDataBlobStateExcludedData(stateSize);
	}

	public ObjectDataBlob(DataElementId id, SerialNumber serialNumber, DataElementDeprecatedElement dataElementElement, bool excludedObjectStateOk)
		: base(new DataElementGraphNodeId(id), DataElementType.ObjectDataBlob, serialNumber, SerialNumber.Nil, 0uL)
	{
		foreach (SerializationElement child in dataElementElement.Children)
		{
			if (child is ObjectDataBlobFullDataElement objectDataBlobFullDataElement)
			{
				if (_state != null)
				{
					throw new ErrorExceptionTag(23660295u, ErrorValue.InvalidSerialization);
				}
				_state = new ObjectDataBlobStateFullData(objectDataBlobFullDataElement.Data);
			}
			if (child is ObjectDataBlobExcludedDataElement objectDataBlobExcludedDataElement)
			{
				if (_state != null)
				{
					throw new ErrorExceptionTag(23660296u, ErrorValue.InvalidSerialization);
				}
				if (!excludedObjectStateOk)
				{
					throw new ErrorExceptionTag(23660297u, ErrorValue.IncompleteDataElement);
				}
				_state = new ObjectDataBlobStateExcludedData(objectDataBlobExcludedDataElement.DataSize);
			}
		}
		if (_state == null)
		{
			SerializationElement.ThrowExpectedNotFound();
		}
		SetSize(_state.StateSize, sizeIncludesBaseOverhead: false);
	}

	public ObjectDataBlob(DataElementId id, SerialNumber serialNumber, ObjectDataBlobDataElement objectDataBlobDataElement, bool excludedObjectStateOk, Action<Atom> sensitiveData = null)
		: base(new DataElementGraphNodeId(id), DataElementType.ObjectDataBlob, serialNumber, SerialNumber.Nil, 0uL)
	{
		foreach (SerializationElement child in objectDataBlobDataElement.Children)
		{
			if (child is ObjectDataBlobFullDataElement objectDataBlobFullDataElement)
			{
				if (_state != null)
				{
					throw new ErrorExceptionTag(23660298u, ErrorValue.InvalidSerialization);
				}
				_state = new ObjectDataBlobStateFullData(objectDataBlobFullDataElement.Data);
				sensitiveData?.Invoke(objectDataBlobFullDataElement.Data);
			}
			if (child is ObjectDataBlobExcludedDataElement objectDataBlobExcludedDataElement)
			{
				if (_state != null)
				{
					throw new ErrorExceptionTag(23660299u, ErrorValue.InvalidSerialization);
				}
				if (!excludedObjectStateOk)
				{
					throw new ErrorExceptionTag(23660300u, ErrorValue.IncompleteDataElement);
				}
				_state = new ObjectDataBlobStateExcludedData(objectDataBlobExcludedDataElement.DataSize);
			}
		}
		if (_state == null)
		{
			SerializationElement.ThrowExpectedNotFound();
		}
		SetSize(_state.StateSize, sizeIncludesBaseOverhead: false);
	}

	private ObjectDataBlob(DataElementId id, SerialNumber serialNumber, ObjectDataBlobState state)
		: base(new DataElementGraphNodeId(id), DataElementType.ObjectDataBlob, serialNumber, SerialNumber.Nil, checked(10 + state.DataInThisState))
	{
		_state = state;
	}
}
