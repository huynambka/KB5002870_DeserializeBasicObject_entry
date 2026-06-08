using System;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.DataElementStorage;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class ExpiryDictionaryValueNode : DataElementNode
{
	[DataElement("Expiry Dictionary Value")]
	public class ExpiryDictionaryValueDataElement : DataElement
	{
		public BinaryId Key { get; private set; }

		public DateTime Expiry { get; private set; }

		public DataElementGraphNodeId ChildStorageObjectId { get; private set; }

		public ExpiryDictionaryValueDataElement(DataElementGraphNodeId id, SerialNumber serialNumber, BinaryId key, DateTime expiry, DataElementGraphNodeId childStorageObjectId, ulong size = 0uL, bool sizeIncludesBaseOverhead = false)
			: base(DataElementType.ExpiryDictionaryValueNode, id, serialNumber, size, sizeIncludesBaseOverhead)
		{
			Key = key;
			Expiry = expiry;
			ChildStorageObjectId = childStorageObjectId;
		}

		protected override void OnDiagnosticDump(DiagnosticDumpTable table)
		{
			throw new NotImplementedException();
		}

		protected override void OnSerialize(SerializationWriter writer)
		{
			throw new NotImplementedException();
		}

		protected override DataElement OnClone(SerialNumber serialNumber)
		{
			throw new NotImplementedException();
		}
	}

	private BinaryId _key;

	private DisambiguatedTime _expiration;

	private readonly ByTypeDelayLoadedChildren<DataElementGraphNode> _children;

	protected override PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.IDelayLoadedChildren DerivedDelayLoadedChildrenX => _children;

	protected override bool IsDelayLoadedChildrenXImplemented => true;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 39u);

	public BinaryId Key
	{
		get
		{
			return _key;
		}
		set
		{
			MarkDirty(DirtyReason.NodeContent);
			_key = value;
		}
	}

	public DisambiguatedTime Expiration
	{
		get
		{
			return _expiration;
		}
		set
		{
			MarkDirty(DirtyReason.NodeContent);
			_expiration = value;
		}
	}

	public DataElementGraphNode ChildStorageObject
	{
		get
		{
			return _children.GetChild<DataElementGraphNode>(onlyIfLoaded: false, nullIfNotExist: true);
		}
		set
		{
			_children.SetChild(value);
		}
	}

	public ExpiryDictionaryValue ExpiryDictionaryValue => new ExpiryDictionaryValue((IStorageObject)ChildStorageObject, Expiration.DateTime);

	public ExpiryDictionaryValueNode(DataElementGraphUpdate update, DataElementGraphNodeId? id = null)
	{
		DataElementGraphNodeId? dataElementGraphNodeId = id;
		base._002Ector(dataElementGraphNodeId.HasValue ? ((NewArgs)dataElementGraphNodeId.GetValueOrDefault()) : null);
		_children = new ByTypeDelayLoadedChildren<DataElementGraphNode>(this);
	}

	public override void StartConstructFromDataElement(DataElement dataElement)
	{
		if (!(dataElement is ExpiryDictionaryValueDataElement expiryDictionaryValueDataElement))
		{
			throw new ArgumentException();
		}
		Key = expiryDictionaryValueDataElement.Key;
		Expiration = new DisambiguatedTime(expiryDictionaryValueDataElement.Expiry);
	}

	public override void FinishConstructFromDataElement(DataElement dataElement, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		if (!(dataElement is ExpiryDictionaryValueDataElement expiryDictionaryValueDataElement))
		{
			throw new ArgumentException();
		}
		_children.SetChild(nodeGetter.GetNode<DataElementGraphNode>(expiryDictionaryValueDataElement.ChildStorageObjectId));
	}

	public ExpiryDictionaryValueNode(DataElementGraphNodeId id, ExpiryDictionaryValueNodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader)
		: base(id, nodeMetadata, serialNumberGuid)
	{
		Key = nodeMetadata.Key;
		Expiration = new DisambiguatedTime(nodeMetadata.Time, nodeMetadata.TimeDisambiguator);
		_children = new ByTypeDelayLoadedChildren<DataElementGraphNode>(this, nodeMetadata.ChildStorageObjectId);
		base.IsUnderConstruction = false;
	}

	public static void Register()
	{
		DataElementNode.Register(new DataElementGraphNodeType(IdSpace.Core, 39u), (DataElementGraphNodeId id, NodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader) => new ExpiryDictionaryValueNode(id, (ExpiryDictionaryValueNodeMetadata)nodeMetadata, serialNumberGuid, dataElementNodeLoader));
	}

	public override int GetContentHash()
	{
		return Hashing.CombineHashes(Key.GetHashCode(), Expiration.GetHashCode());
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (!(other is ExpiryDictionaryValueNode expiryDictionaryValueNode))
		{
			return false;
		}
		if (Key.Equals(expiryDictionaryValueNode.Key))
		{
			return Expiration.Equals(expiryDictionaryValueNode.Expiration);
		}
		return false;
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public override NodeMetadata SaveNodeMetadata()
	{
		ExpiryDictionaryValueNodeMetadata expiryDictionaryValueNodeMetadata = new ExpiryDictionaryValueNodeMetadata();
		expiryDictionaryValueNodeMetadata.RefCount = checked((ulong)base.RefCount);
		expiryDictionaryValueNodeMetadata.IntegerOfStoreAssignedSerialNumber = base.SerialNumber.Sequential;
		expiryDictionaryValueNodeMetadata.Key = Key;
		expiryDictionaryValueNodeMetadata.Time = Expiration.DateTime;
		expiryDictionaryValueNodeMetadata.TimeDisambiguator = Expiration.Disambiguator;
		expiryDictionaryValueNodeMetadata.ChildStorageObjectId = ChildStorageObject.Id;
		return expiryDictionaryValueNodeMetadata;
	}

	public override NewNodeMetadata NewSaveNodeMetadata()
	{
		NewExpiryDictionaryValueNodeMetadata newExpiryDictionaryValueNodeMetadata = new NewExpiryDictionaryValueNodeMetadata();
		newExpiryDictionaryValueNodeMetadata.RefCount = checked((ulong)base.RefCount);
		newExpiryDictionaryValueNodeMetadata.IntegerOfStoreAssignedSerialNumber = base.SerialNumber.Sequential;
		newExpiryDictionaryValueNodeMetadata.Key = Key;
		newExpiryDictionaryValueNodeMetadata.Time = Expiration.DateTime;
		newExpiryDictionaryValueNodeMetadata.TimeDisambiguator = Expiration.Disambiguator;
		newExpiryDictionaryValueNodeMetadata.ChildStorageObjectId = ChildStorageObject.Id;
		return newExpiryDictionaryValueNodeMetadata;
	}

	protected override DataElement OnGetDataElement()
	{
		return new ExpiryDictionaryValueDataElement(Id, base.SerialNumber, Key, Expiration.DateTime, _children.GetChildId<DataElementGraphNode>(), 0uL);
	}
}
