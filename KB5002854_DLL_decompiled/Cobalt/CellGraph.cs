using System;
using System.Collections.Generic;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.BlobStorage;

namespace Cobalt;

public abstract class CellGraph : Graph<CellGraphNode, CellGraph>
{
	public class Config : DataElementGraphOnEndpointConfig
	{
		public bool AllowGraphEndpoint { get; set; }

		public bool DelayLoadCells { get; set; }

		public Config()
		{
			AllowGraphEndpoint = false;
		}
	}

	public sealed class SaveTransaction : IDisposable
	{
		private CellGraph _cellGraph;

		public ExtendedGuid.Allocator ExtendedGuidAllocator { get; private set; }

		public SaveOptions SaveOptions { get; private set; }

		public BlackBoxWriter BlackBoxWriter { get; private set; }

		public bool IsDisposed { get; private set; }

		public SaveTransaction(CellGraph cellGraph, SaveOptions saveOptions = null)
		{
			if (cellGraph.CurrentSaveTransaction != null)
			{
				throw new InvalidOperationException("Save transaction already in progress");
			}
			_cellGraph = cellGraph;
			_cellGraph.CurrentSaveTransaction = this;
			SaveOptions = saveOptions ?? SaveOptions.CreateDefault();
			_cellGraph.TheDataElementGraph.StartUpdateTransaction(SaveOptions.ExtendedCoherencyMode, SaveOptions.StoreUpdateOptions, SaveOptions.UserAgent, SaveOptions.SessionId);
			_cellGraph.TheDataElementGraph.StartUpdateTransactionExtendedGuidAllocator();
			ExtendedGuidAllocator = _cellGraph.TheDataElementGraph.ExtendedGuidAllocator;
			DataElementGraphOnStore dataElementGraphOnStore = _cellGraph.TheDataElementGraph as DataElementGraphOnStore;
			BlackBoxWriter = ((dataElementGraphOnStore != null) ? dataElementGraphOnStore.BlackBoxWriter : BlackBoxWriter.Nil);
		}

		public void Dispose()
		{
			IsDisposed = true;
			if (_cellGraph != null)
			{
				if (_cellGraph.CurrentSaveTransaction != this)
				{
					throw new CatastrophicBugException("Save transaction should be associated with the attached cell graph, but isn't. This shouldn't happen!");
				}
				_cellGraph.CurrentSaveTransaction = null;
				_cellGraph.TheDataElementGraph.FinishUpdateTransactionExtendedGuidAllocator();
				_cellGraph = null;
			}
		}
	}

	public class SaveOptions
	{
		public RevisionBuildStrategy RevisionBuildStrategy { get; set; }

		public Guid? SchemaIdUpdate { get; set; }

		public ExtendedCoherencyMode ExtendedCoherencyMode { get; set; }

		public StoreUpdateOptions StoreUpdateOptions { get; set; }

		public UserAgent UserAgent { get; set; }

		public ArrayGuid SessionId { get; set; }

		public static SaveOptions CreateDefault()
		{
			return new SaveOptions();
		}
	}

	private bool _inGraphLoad;

	private int _inLoad;

	private readonly ICobaltGraphEndpoint _endpoint;

	private readonly Config _config;

	private DataElementGraph _graph;

	private readonly RootCellGraphNode _root;

	private readonly ArrayGuid? _requiredSchema;

	private readonly bool _newGraph;

	private ArrayGuid _schemaId;

	private bool _isSchemaIdDirty;

	private bool _haveFirstLoad;

	private readonly Dictionary<CellId, CellNode> _cellNodes;

	private FilePartitionId _filePartitionId = FilePartitionId.Content;

	public Config TheConfig => _config;

	public Knowledge CurrentKnowledgeState => _graph.CurrentKnowledgeState;

	public bool IsLoadInProgressAnywhere => _inLoad > 0;

	public SaveTransaction CurrentSaveTransaction { get; private set; }

	public ArrayGuid SchemaId
	{
		get
		{
			EnsureLoaded();
			return _schemaId;
		}
		set
		{
			_schemaId = value;
			_isSchemaIdDirty = true;
		}
	}

	public DataElementGraph TheDataElementGraph => _graph;

	public RootCellGraphNode Root
	{
		get
		{
			EnsureLoaded();
			return _root;
		}
	}

	public override IEnumerable<CellGraphNode> Roots
	{
		get
		{
			EnsureLoaded();
			return _root.AsEnumerable();
		}
	}

	public event EventHandler<EventArgs> ChangeEvent;

	public event Action<object, DataElementGraph> AttachToDataElementGraphEvent;

	protected CellGraph(ICobaltGraphEndpoint endpoint, ArrayGuid? requiredSchema, Error schemaError = null, Config config = null, bool newGraph = false, FilePartitionId? filePartitionId = null)
		: base(schemaError ?? new Error(ErrorValue.CellGraphSchemaInvalid))
	{
		_endpoint = endpoint;
		_config = config ?? new Config();
		_requiredSchema = requiredSchema;
		_newGraph = newGraph;
		_filePartitionId = (filePartitionId.HasValue ? filePartitionId.Value : FilePartitionId.Content);
		RootCellGraphNode root = new RootCellGraphNode();
		OnDerivedBeforeConnectRoot(root);
		_root = root;
		OnDerivedAfterConnectRoot(root);
		_cellNodes = new Dictionary<CellId, CellNode>();
	}

	protected CellGraph(DataElementGraph graph, ArrayGuid? requiredSchema, Error schemaError, Config config = null, bool newGraph = false)
		: base(schemaError)
	{
		_graph = graph;
		_config = config ?? new Config();
		_requiredSchema = requiredSchema;
		_newGraph = newGraph;
		RootCellGraphNode root = new RootCellGraphNode();
		OnDerivedBeforeConnectRoot(root);
		_root = root;
		OnDerivedAfterConnectRoot(root);
		_cellNodes = new Dictionary<CellId, CellNode>();
	}

	public TObjectNode CreateObject<TObjectNode>() where TObjectNode : ObjectNode
	{
		return (TObjectNode)Activator.CreateInstance(typeof(TObjectNode), ObjectId.New(TheDataElementGraph.ExtendedGuidAllocator));
	}

	public CellNode FindCellNode(CellId cellId, bool nullIfNotExist = false)
	{
		return FindCellNode<CellNode>(cellId, nullIfNotExist);
	}

	public TCellNode FindCellNode<TCellNode>(CellId cellId, bool nullIfNotExist = false) where TCellNode : CellNode
	{
		EnsureLoaded();
		if (!_cellNodes.TryGetValue(cellId, out var value) && !nullIfNotExist)
		{
			throw new ErrorExceptionTag(23659785u, ErrorValue.InvalidObject);
		}
		if (value != null && !(value is TCellNode))
		{
			throw new ErrorExceptionTag(23659786u, ErrorValue.InvalidObject);
		}
		return (TCellNode)value;
	}

	public CellNode FindChildCellNodeCreateIfNotExist(ObjectNode objNodeParent, CellId cellId)
	{
		CellNode cellNode = FindCellNode<CellNode>(cellId, nullIfNotExist: true);
		if (cellNode != null)
		{
			return cellNode;
		}
		return objNodeParent.OnCreateChildCellForLoad(cellId);
	}

	public void EnsureLoaded()
	{
		if (!_inGraphLoad && !_haveFirstLoad)
		{
			Load();
		}
	}

	public void Load(bool allowSchemaChange = false, CellGraphLoadMetrics metrics = null, bool refreshDataElementGraph = true)
	{
		if (_inGraphLoad)
		{
			return;
		}
		try
		{
			using (new LogScope(ComponentId.CellGraph, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "CellGraph.Load"))
			{
				_inGraphLoad = true;
				SetLoadInProgress();
				Log.WriteTag(23659787u, ComponentId.CellGraph, Log.Level.VerboseEx, "Refreshing DEG");
				if (refreshDataElementGraph)
				{
					RefreshDataElementGraph();
				}
				bool overwriteWithNothing = false;
				DataElementGraph.StorageManifestNode childStorageManifestNode = TheDataElementGraph.RootNode.ChildStorageManifestNode;
				if (_requiredSchema.HasValue)
				{
					if (childStorageManifestNode != null)
					{
						ArrayGuid schemaId = childStorageManifestNode.TheStorageManifest.SchemaId;
						ArrayGuid? requiredSchema = _requiredSchema;
						if ((ArrayGuid?)schemaId != requiredSchema)
						{
							if (!allowSchemaChange)
							{
								throw new ErrorExceptionTag(23659788u, base.SchemaError);
							}
							_schemaId = _requiredSchema.Value;
							_isSchemaIdDirty = true;
							Log.WriteTag(23659789u, ComponentId.CellGraph, Log.Level.VerboseEx, "Schema id {0}", _schemaId);
							overwriteWithNothing = true;
						}
						else
						{
							_schemaId = childStorageManifestNode.TheStorageManifest.SchemaId;
							_isSchemaIdDirty = false;
						}
					}
					else
					{
						_schemaId = _requiredSchema.Value;
						_isSchemaIdDirty = true;
					}
				}
				else
				{
					_schemaId = childStorageManifestNode?.TheStorageManifest.SchemaId ?? ArrayGuid.Empty;
					_isSchemaIdDirty = false;
				}
				_root.Load(overwriteWithNothing, metrics);
				_haveFirstLoad = true;
			}
		}
		finally
		{
			_inGraphLoad = false;
			ClearLoadInProgress();
		}
	}

	public void SetLoadInProgress()
	{
		checked
		{
			_inLoad++;
		}
	}

	public void ClearLoadInProgress()
	{
		checked
		{
			_inLoad--;
		}
	}

	public void Save(RevisionBuildStrategy revisionBuildStrategy = RevisionBuildStrategy.Default, ExtendedCoherencyMode extendedCoherencyMode = ExtendedCoherencyMode.None, StoreUpdateOptions options = null)
	{
		using (new PushExtendedGuidAllocator(TheDataElementGraph.ExtendedGuidAllocator))
		{
			using (new LogScope(ComponentId.CellGraph, Log.Level.VerboseEx, Log.LogFlags.LogElapsedTime, "CellGraph.Save"))
			{
				_root.Save(revisionBuildStrategy, _isSchemaIdDirty ? new ArrayGuid?(_schemaId) : ((ArrayGuid?)null), extendedCoherencyMode, options);
				_isSchemaIdDirty = false;
			}
		}
	}

	public void Save(SaveTransaction saveTransaction)
	{
		if (saveTransaction == null)
		{
			throw new ArgumentNullException("saveTransaction");
		}
		if (saveTransaction.IsDisposed)
		{
			throw new InvalidOperationException();
		}
		try
		{
			using (new PushExtendedGuidAllocator(saveTransaction.ExtendedGuidAllocator))
			{
				using (new LogScope(ComponentId.CellGraph, Log.Level.VerboseEx, Log.LogFlags.LogElapsedTime, "CellGraph.Save"))
				{
					if (_root.IsTopologyDirty || _isSchemaIdDirty)
					{
						_root.SaveInternal(saveTransaction.SaveOptions.RevisionBuildStrategy, _isSchemaIdDirty ? new ArrayGuid?(_schemaId) : ((ArrayGuid?)null));
						using (new LogScope(ComponentId.CellGraph, Log.Level.VerboseEx, "Committing DEG"))
						{
							TheDataElementGraph.CommitChanges();
						}
						_root.ClearTopologyDirty();
						_isSchemaIdDirty = false;
					}
				}
			}
		}
		finally
		{
			saveTransaction.Dispose();
		}
	}

	public virtual void OnChangeEvent()
	{
		this.ChangeEvent?.Invoke(this, EventArgs.Empty);
	}

	protected abstract CellNode OnInstantiateRootCell(RootAndCellId rootAndCellId);

	internal CellNode OnInstantiateRootCellInternal(RootAndCellId rootAndCellId)
	{
		return OnInstantiateRootCell(rootAndCellId);
	}

	private void RefreshDataElementGraph()
	{
		if (_graph == null)
		{
			if (_config.AllowGraphEndpoint)
			{
				throw new NotSupportedException();
			}
			if (_graph == null)
			{
				_graph = _endpoint.GetDataElementGraph(_config, _newGraph, _filePartitionId);
			}
			if (this.AttachToDataElementGraphEvent != null)
			{
				this.AttachToDataElementGraphEvent(this, _graph);
			}
		}
		_graph.IncrementalRefresh(prefetchTopology: true);
	}

	internal void OnChildCellConnect(CellNode cellNode)
	{
		_cellNodes[cellNode.CellId] = cellNode;
	}

	internal void OnChildCellDisconnect(CellNode cellNode)
	{
		_cellNodes.Remove(cellNode.CellId);
	}
}
