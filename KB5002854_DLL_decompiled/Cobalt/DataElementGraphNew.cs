using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.DataElementSync;

namespace Cobalt;

public class DataElementGraphNew : PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>
{
	public class Config
	{
		public static readonly Config Default = new Config();

		public static readonly Config DefaultReadOnly = new Config
		{
			ReadOnly = true
		};

		public bool ReadOnly { get; set; }
	}

	public enum SchemaType
	{
		Unknown,
		GenericFda,
		OneNoteSection,
		OneNoteSimulator
	}

	private readonly DataElementGraphStore _store;

	public Config TheConfig { get; private set; }

	public DataElementGraphNode Root
	{
		get
		{
			return GetRoot(default(SingleRootId));
		}
		set
		{
			SetRoot(default(SingleRootId), value);
		}
	}

	public SerialNumber RootSerialNumber { get; set; }

	public virtual SchemaType TheSchemaType => SchemaType.Unknown;

	public DataElementGraphStore Store => _store;

	public DataElementGraphNew(DataElementGraphStore store, Config config = null)
	{
		_store = store;
		TheConfig = config ?? Config.Default;
	}

	public override void OnBeforeRootConnected(DataElementGraphNode node)
	{
		base.OnBeforeRootConnected(node);
		if (node.Id == DataElementGraphNodeId.Root)
		{
			throw new InvalidOperationException("The root id is reserved - set the root to what you would have traditionally set the child of the root to!");
		}
		if (!IsValidRoot(node))
		{
			throw new ErrorExceptionTag(23660122u, ErrorValue.InvalidDataElementTopolgy_InvalidRootType);
		}
	}

	public override string ToText(Func<DataElementGraphNode, string> nodeToText = null)
	{
		if (nodeToText != null)
		{
			return base.ToText(nodeToText);
		}
		return base.ToText((DataElementGraphNode node) => (!(node is IndexNode indexNode)) ? node.ToString() : $"IndexNode:{indexNode.Id}");
	}

	public override DataElementGraphUpdate CreateUpdateTransaction()
	{
		return CreateUpdateTransaction(DataElementGraphUpdateOptions.Default);
	}

	public virtual DataElementGraphUpdate CreateUpdateTransaction(DataElementGraphUpdateOptions options)
	{
		using (new LogScope(ComponentId.DataElementGraphNew, Log.Level.Verbose, "Creating Update Transaction"))
		{
			if (TheConfig.ReadOnly)
			{
				throw new ErrorExceptionTag(23660123u, ErrorValue.SiteReadOnlyMode);
			}
			return new DataElementGraphUpdate(this, _store.CreateUpdateTransaction(options));
		}
	}

	protected override bool GetNodeIdForRoot(SingleRootId rootId, out DataElementGraphNodeId nodeId)
	{
		nodeId = _store.GetRoot();
		return !nodeId.IsNil;
	}

	protected override IEnumerable<SingleRootId> GetAvailableRoots()
	{
		return default(SingleRootId).AsEnumerable();
	}

	protected override DataElementGraphNode Load(DataElementGraphNodeId id, bool nullIfNotFound)
	{
		DataElementGraphNode dataElementGraphNode = _store.LoadNode(id);
		if (dataElementGraphNode == null)
		{
			dataElementGraphNode = OnGetMissingDataElementNode(id);
		}
		if (dataElementGraphNode == null && !nullIfNotFound)
		{
			throw new ErrorExceptionTag(23660124u, ErrorValue.DataElementNotFoundInStore);
		}
		return dataElementGraphNode;
	}

	protected override bool ExistsAndConnected(DataElementGraphNodeId id)
	{
		return _store.ExistsAndConnected(id);
	}

	protected override bool IsKnownNewNode(DataElementGraphNode node)
	{
		if (node is DataElementNode)
		{
			return ((DataElementNode)node).IsUnderConstruction;
		}
		return false;
	}

	public virtual void RefreshCoherentView()
	{
	}

	public TRoot GetRoot<TRoot>(ErrorValue errorValue = ErrorValue.DataElementGraphUnexpectedNode) where TRoot : DataElementGraphNode
	{
		DataElementGraphNode root = Root;
		if (root == null)
		{
			return null;
		}
		if (!(root is TRoot result))
		{
			throw new ErrorExceptionTag(25473926u, errorValue);
		}
		return result;
	}

	public IList<SyncFragment> ToSyncFragments()
	{
		List<SyncFragment> list = new List<SyncFragment>();
		if (Root != null)
		{
			list.Add(new GraphRootSyncFragment
			{
				NodeId = Root.Id
			});
		}
		foreach (DataElementGraphNode item in GetDepthFirstTraverser())
		{
			list.AddRange(item.ToSyncFragments());
		}
		return list;
	}

	public void Sync(SyncFragmentCollection syncFragments)
	{
		using DataElementGraphUpdate dataElementGraphUpdate = CreateUpdateTransaction();
		TopologyCreatorFromSyncFragments.Sync(this, dataElementGraphUpdate, syncFragments);
		dataElementGraphUpdate.Commit();
	}

	public DepthFirstTraverser<DataElementGraphNode> GetDepthFirstTraverser(DataElementGraphNode startNode, bool iterateAllPaths = false, Action<DepthFirstTraverser<DataElementGraphNode>> onEnter = null, Action<DepthFirstTraverser<DataElementGraphNode>> onExit = null)
	{
		GraphIterator<DataElementGraphNode> graphIterator = GetGraphIterator(startNode, iterateAllPaths);
		DepthFirstTraverser<DataElementGraphNode> traverser = new DepthFirstTraverser<DataElementGraphNode>(graphIterator);
		if (onEnter != null)
		{
			graphIterator.SetOnEnter(delegate
			{
				onEnter(traverser);
			});
			onEnter(traverser);
		}
		if (onExit != null)
		{
			graphIterator.SetOnExit(delegate
			{
				onExit(traverser);
			});
		}
		return traverser;
	}

	public GraphIterator<DataElementGraphNode> GetGraphIterator(DataElementGraphNode startNode = null, bool iterateAllPaths = false, Action<DataElementGraphNode> onEnter = null, Action<DataElementGraphNode> onExit = null)
	{
		GraphIterator<DataElementGraphNode> iterator = GetIterator(startNode ?? Root, iterateAllPaths);
		if (onEnter != null)
		{
			iterator.SetOnEnter(onEnter);
		}
		if (onExit != null)
		{
			iterator.SetOnEnter(onExit);
		}
		return iterator;
	}

	protected virtual bool IsValidRoot(DataElementGraphNode node)
	{
		return true;
	}

	protected virtual DataElementGraphNode OnGetMissingDataElementNode(DataElementGraphNodeId id)
	{
		return null;
	}
}
