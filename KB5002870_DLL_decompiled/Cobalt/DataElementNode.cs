using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.DataElementStorage;
using Cobalt.DataElementSync;
using Cobalt.StreamStorage;

namespace Cobalt;

public abstract class DataElementNode : DataElementGraphNode
{
	public delegate DataElementNode LoadDataElementNode(DataElementGraphNodeId id, NodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader);

	public delegate DataElementNode NewLoadDataElementNode(DataElementGraphNodeId id, NewNodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader);

	public delegate DataElementNode CreateDataElementNode(DataElementGraphNodeId id, CompleteDataElementNodeSyncFragment completeDataElementNodeSyncFragment);

	public class NodeContentsImpl : PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeContents
	{
		private readonly NodeCompleteSyncContents _contents;

		public NodeContentsImpl(DataElementNode node)
		{
			_contents = node.GetNodeSyncContents();
		}

		public override int GetHashCode2()
		{
			return _contents.GetHashCode();
		}

		public override bool Equals(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeContents other)
		{
			if (!(other is NodeContentsImpl nodeContentsImpl))
			{
				return false;
			}
			return _contents.Equals(nodeContentsImpl._contents);
		}
	}

	private static readonly ReaderWriterLockSlim Lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

	private static readonly Dictionary<DataElementGraphNodeType, LoadDataElementNode> TypeToLoadDataElementNodeMethod = new Dictionary<DataElementGraphNodeType, LoadDataElementNode>();

	private static readonly Dictionary<DataElementGraphNodeType, NewLoadDataElementNode> NewTypeToLoadDataElementNodeMethod = new Dictionary<DataElementGraphNodeType, NewLoadDataElementNode>();

	private static readonly Dictionary<DataElementGraphNodeType, CreateDataElementNode> TypeToCreateDataElementNodeMethod = new Dictionary<DataElementGraphNodeType, CreateDataElementNode>();

	public DataElementType Type => DataElementTypeConversions.FromNodeType(NodeType);

	public bool IsUnderConstruction { get; internal set; }

	public ulong TotalObjectDataSize => 10uL;

	public uint Crc32Checksum => 0u;

	public override ulong SerializedSize => checked(30 + DataElementGraphNodeId.StandardSerializedSize + SerialNumber.StandardSerializedSize);

	public virtual bool UsesDataElementBlobData => false;

	public static DataElementNode Load(DataElementGraphNodeId id, NodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader)
	{
		Lock.EnterReadLock();
		TypeToLoadDataElementNodeMethod.TryGetValue(nodeMetadata.NodeType, out var value);
		Lock.ExitReadLock();
		if (value == null)
		{
			throw new ErrorExceptionTag(33560779u, ErrorValue.DataElementGraphUnknownNodeType);
		}
		return value(id, nodeMetadata, serialNumberGuid, dataElementNodeLoader);
	}

	public static DataElementNode Load(DataElementGraphNodeId id, NewNodeMetadata nodeMetadata, ArrayGuid serialNumberGuid, IDataElementNodeLoader dataElementNodeLoader)
	{
		Lock.EnterReadLock();
		NewTypeToLoadDataElementNodeMethod.TryGetValue(nodeMetadata.NodeType, out var value);
		Lock.ExitReadLock();
		if (value == null)
		{
			throw new ErrorExceptionTag(36966925u, ErrorValue.DataElementGraphUnknownNodeType);
		}
		return value(id, nodeMetadata, serialNumberGuid, dataElementNodeLoader);
	}

	public static DataElementNode LoadCreate(DataElementGraphNodeId id, CompleteDataElementNodeSyncFragment syncFragment)
	{
		Lock.EnterReadLock();
		TypeToCreateDataElementNodeMethod.TryGetValue(syncFragment.NodeType, out var value);
		Lock.ExitReadLock();
		if (value == null)
		{
			throw new ErrorExceptionTag(36315217u, ErrorValue.DataElementGraphUnknownNodeType);
		}
		return value(id, syncFragment);
	}

	public virtual void FinishConstructFromSyncFragments(CompleteDataElementNodeSyncFragment syncFragment, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		throw new NotImplementedException();
	}

	public static void Register(DataElementGraphNodeType nodeType, LoadDataElementNode loadDataElementNode = null, CreateDataElementNode createDataElementNode = null, NewLoadDataElementNode newLoadDataElementNode = null)
	{
		Lock.EnterWriteLock();
		TypeToLoadDataElementNodeMethod.Add(nodeType, loadDataElementNode);
		TypeToCreateDataElementNodeMethod.Add(nodeType, createDataElementNode);
		NewTypeToLoadDataElementNodeMethod.Add(nodeType, newLoadDataElementNode);
		Lock.ExitWriteLock();
	}

	protected DataElementNode(NewArgs newArgs = null)
		: base(newArgs)
	{
		IsUnderConstruction = true;
	}

	protected DataElementNode(DataElementGraphNodeId id, CompleteDataElementNodeSyncFragment syncFragment)
		: base(id)
	{
		IsUnderConstruction = true;
	}

	protected DataElementNode(DataElement dataElement, int refCount)
		: base(dataElement.DataElementGraphNodeId, refCount)
	{
		base.SerialNumber = dataElement.SerialNumber;
	}

	protected DataElementNode(DataElementGraphNodeId id, SerialNumber serialNumber, int refCount)
		: base(id, refCount)
	{
		base.SerialNumber = serialNumber;
	}

	protected DataElementNode(DataElementGraphNodeId id, NodeMetadata nodeMetadata, ArrayGuid serialNumberGuid)
		: base(id, nodeMetadata)
	{
		base.SerialNumber = new SerialNumber(serialNumberGuid, nodeMetadata.IntegerOfStoreAssignedSerialNumber);
	}

	protected DataElementNode(DataElementGraphNodeId id, NewNodeMetadata nodeMetadata, ArrayGuid serialNumberGuid)
		: base(id, nodeMetadata)
	{
		base.SerialNumber = new SerialNumber(serialNumberGuid, nodeMetadata.IntegerOfStoreAssignedSerialNumber);
	}

	public virtual void StartConstructFromDataElement(DataElement dataElement)
	{
		throw new NotImplementedException();
	}

	public virtual void FinishConstructFromDataElement(DataElement dataElement, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		throw new NotImplementedException();
	}

	public override string ToString()
	{
		return $"[{GetType().Name}, Id:{Id}]";
	}

	public sealed override void DisconnectChild(DataElementGraphNode node)
	{
		throw new NotSupportedException("DataElements are immutable, you can't remove a child!");
	}

	protected override void OnBeforeChildConnect(DataElementGraphNode child)
	{
		base.OnBeforeChildConnect(child);
		if (!IsUnderConstruction && base.TheGraph != null && !base.TheGraph.UnderLoadScope)
		{
			throw new InvalidOperationException("DataElements are immutable");
		}
	}

	public sealed override PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeContents GetContents()
	{
		return new NodeContentsImpl(this);
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Id", Id);
		diagnosticDumpTable.AddRow("Ref Count", base.RefCount);
		diagnosticDumpTable.AddRow("Child References", base.ChildIds);
		diagnosticDumpTable.AddRow("SerialNumber", base.SerialNumber);
		OnDiagnosticDump(diagnosticDumpTable);
		return diagnosticDumpTable;
	}

	internal void FinishConstruction()
	{
		if (!IsUnderConstruction)
		{
			throw new InvalidOperationException("Node is not under construction");
		}
		base.SerialNumber = SerialNumber.New();
		IsUnderConstruction = false;
	}

	public DataElement GetDataElement()
	{
		if (IsUnderConstruction)
		{
			FinishConstruction();
		}
		return OnGetDataElement();
	}

	public override SyncFragmentsForNode ToSyncFragments()
	{
		CompleteDataElementNodeSyncFragment completeDataElementNodeSyncFragment = new CompleteDataElementNodeSyncFragment();
		completeDataElementNodeSyncFragment.NodeId = Id;
		completeDataElementNodeSyncFragment.NodeType = NodeType;
		completeDataElementNodeSyncFragment.Children = (IImmutableList<DataElementGraphNodeId>)(object)ImmutableList.CreateRange<DataElementGraphNodeId>(base.ChildIds);
		completeDataElementNodeSyncFragment.Contents = GetNodeSyncContents();
		CompleteDataElementNodeSyncFragment syncFragment = completeDataElementNodeSyncFragment;
		return new SyncFragmentsForCompleteDataElementNode(syncFragment);
	}

	protected virtual DataElement OnGetDataElement()
	{
		throw new NotSupportedException();
	}

	protected virtual NodeCompleteSyncContents GetNodeSyncContents()
	{
		throw new NotSupportedException();
	}

	public virtual NodeMetadata SaveNodeMetadata()
	{
		throw new NotSupportedException();
	}

	public virtual NewNodeMetadata NewSaveNodeMetadata()
	{
		throw new NotSupportedException();
	}

	public virtual IEnumerable<DataElementBlobData> SaveDataElementBlobData()
	{
		throw new NotSupportedException();
	}
}
