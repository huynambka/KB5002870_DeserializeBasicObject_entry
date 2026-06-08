using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;

namespace Cobalt;

public abstract class CellGraphNew : PersistedGraph<BinaryId, CellGraphNodeNew, CellGraphNew, CellGraphCellNode, RootId, CellGraphUpdate>
{
	public class Config
	{
	}

	public class UpdateOptions
	{
		public static UpdateOptions Default = new UpdateOptions(chain: false, RevisionBuildStrategy.Default);

		public bool Chain { get; private set; }

		public RevisionBuildStrategy RevisionBuildStrategy { get; private set; }

		public UpdateOptions(bool chain, RevisionBuildStrategy revisionBuildStrategy)
		{
			Chain = chain;
			RevisionBuildStrategy = revisionBuildStrategy;
		}
	}

	internal readonly ArrayGuid? _requiredSchemaId;

	private readonly Dictionary<CellId, RevisionObjectGraph> _revisionObjectGraphs;

	public Config TheConfig { get; private set; }

	public CellDataElementGraph DataElementGraph { get; private set; }

	public ArrayGuid SchemaId
	{
		get
		{
			if (DataElementGraph.StorageManifest == null)
			{
				return ArrayGuid.Empty;
			}
			return DataElementGraph.StorageManifest.SchemaId;
		}
		set
		{
			GetUpdateThrowIfNull().SetSchemaId(value);
		}
	}

	protected CellGraphNew(CellDataElementGraph dataElementGraph, ArrayGuid? requiredSchema = null, Error schemaError = null, Config config = null)
		: base(schemaError)
	{
		DataElementGraph = dataElementGraph;
		TheConfig = config ?? new Config();
		_requiredSchemaId = requiredSchema;
		_revisionObjectGraphs = new Dictionary<CellId, RevisionObjectGraph>();
		if (DataElementGraph.StorageManifest != null && requiredSchema.HasValue && DataElementGraph.StorageManifest.SchemaId != requiredSchema.Value)
		{
			throw new ErrorExceptionTag(34939746u, base.SchemaError);
		}
	}

	public static BinaryId CellIdToBinaryId(CellId cellId)
	{
		return new BinaryId(cellId.Context, cellId.Value);
	}

	public static bool IsBinaryIdCellId(BinaryId binaryId)
	{
		return binaryId.IsExtendedGuidPair;
	}

	public static CellId CellIdFromBinaryId(BinaryId binaryId)
	{
		Tuple<ExtendedGuid, ExtendedGuid> tuple = binaryId.AsExtendedGuidPair();
		return new CellId(tuple.Item1, tuple.Item2);
	}

	public static BinaryId ObjectIdToBinaryId(CellId cellId, ObjectId objectId)
	{
		byte[] array = new byte[60];
		Buffer.BlockCopy(cellId.ToByteArray(), 0, array, 0, 40);
		objectId.ToByteArray(array, 40);
		return new BinaryId(array);
	}

	public static bool IsBinaryIdObjectId(BinaryId binaryId)
	{
		return binaryId.Length == 60;
	}

	public static ValueTuple<CellId, ObjectId> ObjectIdFromBinaryId(BinaryId binaryId)
	{
		CellId item = new CellId(binaryId.ToByteArray(), 0);
		ObjectId item2 = new ObjectId(binaryId.ToByteArray(), 40);
		return new ValueTuple<CellId, ObjectId>(item, item2);
	}

	public override CellGraphUpdate CreateUpdateTransaction()
	{
		return new CellGraphUpdate(this, UpdateOptions.Default);
	}

	public CellGraphUpdate CreateUpdateTransaction(UpdateOptions updateOptions)
	{
		return new CellGraphUpdate(this, updateOptions);
	}

	protected override bool GetNodeIdForRoot(RootId rootId, out BinaryId nodeId)
	{
		if (DataElementGraph.StorageManifest == null || !DataElementGraph.StorageManifest.RootCellIds.TryFindFirst((KeyValuePair<RootId, CellId> kv) => kv.Key == rootId, out var found))
		{
			nodeId = BinaryId.Nil;
			return false;
		}
		nodeId = CellIdToBinaryId(found.Value);
		return true;
	}

	protected override IEnumerable<RootId> GetAvailableRoots()
	{
		if (DataElementGraph.StorageManifest == null)
		{
			return Enumerable.Empty<RootId>();
		}
		return DataElementGraph.StorageManifest.RootCellIds.Select((KeyValuePair<RootId, CellId> kv) => kv.Key);
	}

	protected override CellGraphNodeNew Load(BinaryId id, bool nullIfNotFound)
	{
		if (IsBinaryIdCellId(id))
		{
			return OnLoadCell(CellIdFromBinaryId(id));
		}
		if (IsBinaryIdObjectId(id))
		{
			ValueTuple<CellId, ObjectId> valueTuple = ObjectIdFromBinaryId(id);
			CellGraphCellNode node = GetNode<CellGraphCellNode>(CellIdToBinaryId(valueTuple.Item1));
			RevisionObjectGraph revisionObjectGraph = GetRevisionObjectGraph(valueTuple.Item1);
			CellObjectFromObjectGroups cellObject = revisionObjectGraph.GetObject(valueTuple.Item2);
			return node.LoadObject(valueTuple.Item1, cellObject);
		}
		throw new ShipAssertFailedException();
	}

	protected override bool ExistsAndConnected(BinaryId id)
	{
		if (IsBinaryIdCellId(id))
		{
			CellNodeX node = DataElementGraph.GetNode<CellNodeX>(new DataElementGraphNodeId(CellIdFromBinaryId(id)));
			return node != null;
		}
		if (IsBinaryIdObjectId(id))
		{
			ValueTuple<CellId, ObjectId> valueTuple = ObjectIdFromBinaryId(id);
			return GetRevisionObjectGraph(valueTuple.Item1)?.HasObject(valueTuple.Item2) ?? false;
		}
		throw new ShipAssertFailedException();
	}

	public TCellNode GetRootCell<TCellNode>(RootId rootId) where TCellNode : CellGraphCellNode
	{
		return GetRoot<TCellNode>(rootId);
	}

	public TCellNode GetRootCell<TCellNode>(RootId rootId, CellId? cellIdExpected, Func<CellGraphNew, CellId, TCellNode> createFunc, bool expectSingleRoot) where TCellNode : CellGraphCellNode
	{
		TCellNode val = GetRootCell<TCellNode>(rootId);
		if (val == null)
		{
			if (expectSingleRoot && base.CountOfRoots > 0)
			{
				throw new ErrorExceptionTag(34939747u, base.SchemaError);
			}
			val = createFunc(this, cellIdExpected ?? CellId.New(DataElementGraph.Update.GuidAllocator));
			SetRoot(rootId, val);
		}
		else
		{
			if (expectSingleRoot && base.CountOfRoots > 1)
			{
				throw new ErrorExceptionTag(34939776u, base.SchemaError);
			}
			if (cellIdExpected.HasValue && val.CellId != cellIdExpected.Value)
			{
				throw new ErrorExceptionTag(34939777u, base.SchemaError);
			}
		}
		return val;
	}

	public void Load(bool allowSchemaChange = false, bool refreshDataElementGraph = true)
	{
	}

	internal RevisionObjectGraph GetRevisionObjectGraph(CellId cellId)
	{
		if (!_revisionObjectGraphs.TryGetValue(cellId, out var value))
		{
			CellNodeX node = DataElementGraph.GetNode<CellNodeX>(new DataElementGraphNodeId(cellId));
			if (node == null)
			{
				return null;
			}
			if (node.CellManifest == null || node.CellManifest.Revision == null)
			{
				return null;
			}
			value = new RevisionObjectGraph(node.CellManifest.Revision);
			_revisionObjectGraphs.Add(cellId, value);
		}
		return value;
	}

	protected abstract CellGraphCellNode OnLoadCell(CellId cellId);
}
