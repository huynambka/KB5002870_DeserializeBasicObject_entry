using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.ProgressReporting;

namespace Cobalt;

public static class CellDoctor
{
	private class CellGraph : Graph<CellGraph.CellNode, CellGraph>
	{
		public class CellNode : GraphNodeWithChildList<CellNode, CellGraph>
		{
			public CellId CellId { get; private set; }

			public Revision Revision { get; private set; }

			public CellNode(CellId cellId, Revision revision)
			{
				CellId = cellId;
				Revision = revision;
			}
		}

		private readonly Dictionary<CellId, CellNode> _cellToNode = new Dictionary<CellId, CellNode>();

		private readonly IEnumerable<Tuple<RootId, CellNode>> _roots;

		public ArrayGuid SchemaId { get; private set; }

		public override IEnumerable<CellNode> Roots => _roots.Select((Tuple<RootId, CellNode> x) => x.Item2);

		public CellGraph(Progress progress, ArrayGuid schemaId, IDictionary<RootId, CellId> roots, Func<CellId, Revision> cellStates)
		{
			using (progress = Progress.Ensure(progress, "Constructing cell graph"))
			{
				SchemaId = schemaId;
				HashSet<CellId> hashSet = new HashSet<CellId>();
				Stack<CellId> stack = new Stack<CellId>(roots.Values);
				while (stack.Count > 0)
				{
					CellId cellId = stack.Pop();
					hashSet.Add(cellId);
					if (!_cellToNode.TryGetValue(cellId, out var value))
					{
						Revision revision = cellStates(cellId);
						value = new CellNode(cellId, revision);
						_cellToNode.Add(cellId, value);
					}
					foreach (CellId item in (value.Revision != null) ? value.Revision.CellReferences : Enumerable.Empty<CellId>())
					{
						if (!hashSet.Contains(item))
						{
							stack.Push(item);
						}
					}
				}
				foreach (CellNode value3 in _cellToNode.Values)
				{
					foreach (CellId item2 in (value3.Revision != null) ? value3.Revision.CellReferences : Enumerable.Empty<CellId>())
					{
						if (_cellToNode.TryGetValue(item2, out var value2))
						{
							value3.AddChild(value2);
						}
						else
						{
							progress.ErrorOutput.WriteLine("Unexpected: Couldn't find child cell, yet we should have added it before");
						}
					}
				}
				_roots = roots.Select((KeyValuePair<RootId, CellId> x) => new Tuple<RootId, CellNode>(x.Key, _cellToNode[x.Value])).ToArray();
			}
		}

		public DataElementsDump Output(Progress progress)
		{
			checked
			{
				using (progress = Progress.Ensure(progress, "Generating recovered graph"))
				{
					using (new PushExtendedGuidAllocator(new ExtendedGuid.Allocator(synchronize: false)))
					{
						ArrayGuid guid = ArrayGuid.NewGuid();
						ulong num = 1uL;
						DataElementCollection dataElementCollection = new DataElementCollection();
						StorageIndex.Builder builder = new StorageIndex.Builder();
						StorageManifest.Builder builder2 = new StorageManifest.Builder();
						builder2.SchemaId = SchemaId;
						foreach (Tuple<RootId, CellNode> root in _roots)
						{
							builder2.RootCells.Add(root.Item1, root.Item2.CellId);
						}
						StorageManifest storageManifest = builder2.FinishBuild();
						dataElementCollection.Add(storageManifest);
						builder.AddEntry(IndexEntry.ForRoot(new DataElementGraphNodeId(storageManifest.Id), new SerialNumber(guid, num++)));
						HashSet<Revision> hashSet = new HashSet<Revision>();
						foreach (CellNode item in GetDepthFirstTraverser())
						{
							CellManifest cellManifest = null;
							if (item.Revision != null)
							{
								CellManifest.Builder builder3 = new CellManifest.Builder(DataElementId.New(), new SerialNumber(guid, num++));
								builder3.CurrrentRevisionId = item.Revision.RevisionId;
								cellManifest = builder3.FinishBuild();
								dataElementCollection.Add(cellManifest);
							}
							builder.AddEntry(IndexEntry.ForCell(item.CellId, cellManifest?.Id ?? DataElementId.Nil, new SerialNumber(guid, num++)));
							if (item.Revision != null)
							{
								hashSet.Add(item.Revision);
							}
						}
						Revision[] array = hashSet.ToArray();
						foreach (Revision revision in array)
						{
							foreach (Revision item2 in revision.RevisionChain)
							{
								hashSet.Add(item2);
							}
						}
						HashSet<DataElementId> addedOdbIds = new HashSet<DataElementId>();
						using (Progress progress2 = progress.CreateChildProgress("Writing revisions"))
						{
							foreach (Revision item3 in hashSet)
							{
								item3.Output(progress2, allowchains: true, builder, dataElementCollection, addedOdbIds);
							}
							progress.NormalOutput.WriteLineFormat("Wrote {0} revisions", hashSet.Count);
						}
						StorageIndex storageIndex = builder.FinishBuild();
						dataElementCollection.Add(storageIndex);
						return new DataElementsDump(new StoreAsDataElements(dataElementCollection, storageIndex.Id));
					}
				}
			}
		}

		public bool ContainsCell(CellId cellId)
		{
			return _cellToNode.ContainsKey(cellId);
		}
	}

	public class RevisionCollection
	{
		private class RevisionDependencyGraph : Graph<RevisionDependencyGraph.RevisionNode, RevisionDependencyGraph>
		{
			public class RevisionNode : GraphNodeWithSingleChild<RevisionNode, RevisionDependencyGraph, RevisionNode>
			{
				public RevisionManifest RevisionManifest { get; set; }
			}

			private readonly IEnumerable<RevisionNode> _roots;

			public override IEnumerable<RevisionNode> Roots => _roots;

			public int NodesOriginallyAdded { get; private set; }

			public RevisionDependencyGraph(IEnumerable<RevisionManifest> revisionManifests)
			{
				Dictionary<RevisionId, RevisionNode> dictionary = new Dictionary<RevisionId, RevisionNode>();
				checked
				{
					foreach (RevisionManifest revisionManifest in revisionManifests)
					{
						NodesOriginallyAdded++;
						RevisionNode addIfNot = dictionary.GetAddIfNot(revisionManifest.RevisionId);
						if (addIfNot.RevisionManifest != null || addIfNot.Child != null)
						{
							throw new CatastrophicBugException();
						}
						addIfNot.RevisionManifest = revisionManifest;
						if (!revisionManifest.BaseRevisionId.IsNil)
						{
							addIfNot.Child = dictionary.GetAddIfNot(revisionManifest.BaseRevisionId);
						}
					}
					_roots = Graph<RevisionNode, RevisionDependencyGraph>.FindRoots(dictionary.Values, detectCycles: false, findCircularCycles: false, out var _);
				}
			}
		}

		private readonly Dictionary<RevisionId, Revision> _revisions = new Dictionary<RevisionId, Revision>();

		public RevisionCollection(Progress progress, StoreAsDataElements storeAsDataElements, IEnumerable<RevisionManifest> revisionManifests)
		{
			using (progress = Progress.Ensure(progress, "Building Revision Collection"))
			{
				IList<RevisionManifest> list;
				using (Progress progress2 = progress.CreateChildProgress("Building revision dependency graph"))
				{
					RevisionDependencyGraph revisionDependencyGraph = new RevisionDependencyGraph(revisionManifests);
					list = (from x in revisionDependencyGraph.TopologicalSort()
						select x.RevisionManifest).WhereNotNull().Reverse().ToArray();
					progress2.VerboseOutput.WriteLineFormat("Processed {0} revisions, found {1} non-cyclic revisions and {2} chains", revisionDependencyGraph.NodesOriginallyAdded, list.Count, revisionDependencyGraph.Roots.Count());
				}
				foreach (RevisionManifest item in list)
				{
					_revisions.Add(item.RevisionId, new Revision(item));
				}
				using Progress progress3 = progress.CreateChildProgress("Building valid revisions");
				foreach (RevisionManifest item2 in list)
				{
					GetRevision(item2.RevisionId, nullIfNotFound: false).Build(progress3, storeAsDataElements, this);
				}
			}
		}

		public Revision GetRevision(RevisionId revisionId, bool nullIfNotFound)
		{
			if (!_revisions.TryGetValue(revisionId, out var value))
			{
				if (nullIfNotFound)
				{
					return null;
				}
				throw new ErrorExceptionTag(19162462u, ErrorValue.ReferencedRevisionNotFound);
			}
			return value;
		}
	}

	public class Revision
	{
		public class Object
		{
			private readonly List<Tuple<ObjectStateInObjectGroup, bool>> _originalStates;

			private readonly HashSet<ObjectId> _childObjectIdsToRemove = new HashSet<ObjectId>();

			public ObjectId ObjectId { get; private set; }

			public IEnumerable<ObjectId> ChildObjectIds => _originalStates.SelectMany((Tuple<ObjectStateInObjectGroup, bool> x) => (IEnumerable<ObjectId>)x.Item1.ObjectRefs);

			public IEnumerable<CellId> ChildCellIds => _originalStates.SelectMany((Tuple<ObjectStateInObjectGroup, bool> x) => (IEnumerable<CellId>)x.Item1.CellRefs);

			public IEnumerable<ObjectStateInObjectGroup> OriginalStates => _originalStates.Select((Tuple<ObjectStateInObjectGroup, bool> x) => x.Item1);

			public Object(ObjectId objectId)
			{
				ObjectId = objectId;
				_originalStates = new List<Tuple<ObjectStateInObjectGroup, bool>>();
			}

			public bool HavePartition(PartitionId partitionId)
			{
				return _originalStates.Any((Tuple<ObjectStateInObjectGroup, bool> x) => x.Item1.PartitionId == partitionId);
			}

			public void AddState(ObjectStateInObjectGroup state, bool inBaseRevision)
			{
				if (state.ObjectId != ObjectId)
				{
					throw new ArgumentException();
				}
				_originalStates.Add(new Tuple<ObjectStateInObjectGroup, bool>(state, inBaseRevision));
			}

			public void RemoveChildReference(ObjectId objectId)
			{
				_childObjectIdsToRemove.Add(objectId);
			}

			public IEnumerable<ObjectStateInObjectGroup> GetRepairedStates(Revision baseRevision)
			{
				foreach (Tuple<ObjectStateInObjectGroup, bool> tuple in _originalStates)
				{
					ObjectStateInObjectGroup state = tuple.Item1;
					bool inBaseRevision = tuple.Item2;
					if (((IEnumerable<ObjectId>)state.ObjectRefs).Any(_childObjectIdsToRemove.Contains))
					{
						yield return state.ModifyReferences(_childObjectIdsToRemove, null);
					}
					else if (!inBaseRevision || baseRevision == null || !baseRevision.HasObjectStateForObjectParition(state.ObjectPartitionId))
					{
						yield return state;
					}
				}
			}
		}

		private readonly RevisionManifest _revisionManifest;

		private List<RootAndObjectId> _rootObjectIds;

		private List<CellId> _cellReferences;

		private Dictionary<ObjectId, Object> _rootedObjects;

		private Dictionary<DataElementId, ObjectDataBlob> _objectDataBlobs;

		private Revision _baseRevision;

		public RevisionId RevisionId => _revisionManifest.RevisionId;

		public IEnumerable<Revision> RevisionChain
		{
			get
			{
				for (Revision iter = this; iter != null; iter = iter._baseRevision)
				{
					yield return iter;
				}
			}
		}

		public bool HasBeenBuilt { get; private set; }

		public IEnumerable<RootAndObjectId> RootObjectIds
		{
			get
			{
				if (!HasBeenBuilt)
				{
					throw new InvalidOperationException();
				}
				return _rootObjectIds;
			}
		}

		public IEnumerable<Object> Objects
		{
			get
			{
				if (!HasBeenBuilt)
				{
					throw new InvalidOperationException();
				}
				return _rootedObjects.Values;
			}
		}

		public IEnumerable<CellId> CellReferences
		{
			get
			{
				if (!HasBeenBuilt)
				{
					throw new InvalidOperationException();
				}
				return _cellReferences;
			}
		}

		public IEnumerable<ObjectStateInObjectGroup> OriginalObjectStates
		{
			get
			{
				if (!HasBeenBuilt)
				{
					throw new InvalidOperationException();
				}
				return _rootedObjects.Values.SelectMany((Object x) => x.OriginalStates);
			}
		}

		public Revision(RevisionManifest revisionManifest)
		{
			_revisionManifest = revisionManifest;
		}

		public void Build(Progress progress, StoreAsDataElements sourceDump, RevisionCollection revisionCollection)
		{
			using (progress = Progress.Ensure(progress, "Building revisions"))
			{
				Dictionary<ObjectId, Object> dictionary = new Dictionary<ObjectId, Object>();
				_objectDataBlobs = new Dictionary<DataElementId, ObjectDataBlob>();
				HashSet<ObjectPartitionId> hashSet = new HashSet<ObjectPartitionId>();
				foreach (ObjectGroup item3 in ((IEnumerable<DataElementId>)_revisionManifest.ObjectGroupIds).Select((DataElementId x) => sourceDump.DataElements.GetDataElement<ObjectGroup>(x)).WhereNotNull())
				{
					foreach (ObjectStateInObjectGroup objectState in ((IEnumerable<object>)item3.ObjectStates).OfType<ObjectStateInObjectGroup, ObjectStateInlinedData, ObjectStateOdbData>())
					{
						if (objectState is ObjectStateOdbData)
						{
							ObjectDataBlob dataElement = sourceDump.DataElements.GetDataElement<ObjectDataBlob>(((ObjectStateOdbData)objectState).OdbId);
							if (dataElement == null)
							{
								progress.VerboseOutput.WriteLineFormat("ObjectId={0} in revision {1}, contains unresolved ODB references", objectState.ObjectId, RevisionId);
								continue;
							}
							_objectDataBlobs[dataElement.Id] = dataElement;
						}
						hashSet.Add(objectState.ObjectPartitionId);
						((IDictionary<ObjectId, Object>)dictionary).GetAddIfNot(objectState.ObjectId, (Func<Object>)(() => new Object(objectState.ObjectId))).AddState(objectState, inBaseRevision: false);
					}
				}
				if (!_revisionManifest.BaseRevisionId.IsNil)
				{
					_baseRevision = revisionCollection.GetRevision(_revisionManifest.BaseRevisionId, nullIfNotFound: true);
					if (_baseRevision != null)
					{
						foreach (ObjectStateInObjectGroup originalObjectStateFromBase in _baseRevision.OriginalObjectStates)
						{
							if (!hashSet.Contains(originalObjectStateFromBase.ObjectPartitionId))
							{
								((IDictionary<ObjectId, Object>)dictionary).GetAddIfNot(originalObjectStateFromBase.ObjectId, (Func<Object>)(() => new Object(originalObjectStateFromBase.ObjectId))).AddState(originalObjectStateFromBase, inBaseRevision: true);
								hashSet.Add(originalObjectStateFromBase.ObjectPartitionId);
							}
						}
					}
					else
					{
						progress.VerboseOutput.WriteLineFormat("Failed to find base revision {0} for revision {1}. Objects will be lost", _revisionManifest.BaseRevisionId, RevisionId);
					}
				}
				_rootObjectIds = new List<RootAndObjectId>();
				foreach (RootAndObjectId root in _revisionManifest.RootObjectIds)
				{
					List<RootAndObjectId> rootObjectIds = _rootObjectIds;
					Func<RootAndObjectId, bool> predicate = delegate(RootAndObjectId x)
					{
						RootId rootId = x.RootId;
						RootAndObjectId rootAndObjectId5 = root;
						return rootId != rootAndObjectId5.RootId;
					};
					if (rootObjectIds.All(predicate))
					{
						RootAndObjectId rootAndObjectId = root;
						if (dictionary.TryGetValue(rootAndObjectId.ObjectId, out var _))
						{
							_rootObjectIds.Add(root);
							continue;
						}
						LineWriter verboseOutput = progress.VerboseOutput;
						object[] array = new object[1];
						RootAndObjectId rootAndObjectId2 = root;
						array[0] = rootAndObjectId2.ObjectId;
						verboseOutput.WriteLineFormat("Failed to find root object {0}", array);
					}
				}
				foreach (RootAndObjectId root2 in (_baseRevision != null) ? _baseRevision.RootObjectIds : Enumerable.Empty<RootAndObjectId>())
				{
					List<RootAndObjectId> rootObjectIds2 = _rootObjectIds;
					Func<RootAndObjectId, bool> predicate2 = delegate(RootAndObjectId x)
					{
						RootId rootId = x.RootId;
						RootAndObjectId rootAndObjectId5 = root2;
						return rootId != rootAndObjectId5.RootId;
					};
					if (rootObjectIds2.All(predicate2))
					{
						RootAndObjectId rootAndObjectId3 = root2;
						if (dictionary.TryGetValue(rootAndObjectId3.ObjectId, out var _))
						{
							_rootObjectIds.Add(root2);
							continue;
						}
						LineWriter verboseOutput2 = progress.VerboseOutput;
						object[] array2 = new object[1];
						RootAndObjectId rootAndObjectId4 = root2;
						array2[0] = rootAndObjectId4.ObjectId;
						verboseOutput2.WriteLineFormat("Failed to find root object {0}", array2);
					}
				}
				Stack<Tuple<Object, Object>> stack = new Stack<Tuple<Object, Object>>();
				_rootedObjects = new Dictionary<ObjectId, Object>();
				foreach (RootAndObjectId rootObjectId in _rootObjectIds)
				{
					Object obj = dictionary[rootObjectId.ObjectId];
					stack.Push(new Tuple<Object, Object>(obj, null));
					_rootedObjects.Add(obj.ObjectId, obj);
				}
				_cellReferences = new List<CellId>();
				while (stack.Count > 0)
				{
					Tuple<Object, Object> tuple = stack.Pop();
					Object item = tuple.Item1;
					Object item2 = tuple.Item2;
					foreach (ObjectId childObjectId in item.ChildObjectIds)
					{
						if (dictionary.TryGetValue(childObjectId, out var value3))
						{
							if (!_rootedObjects.ContainsKey(childObjectId))
							{
								_rootedObjects.Add(value3.ObjectId, value3);
								stack.Push(new Tuple<Object, Object>(value3, item));
							}
							continue;
						}
						uint num = 0u;
						if (item2 != null && item2.OriginalStates.FirstOrDefault((ObjectStateInObjectGroup x) => x.PartitionId == (PartitionId)4) is ObjectStateInlinedData objectStateInlinedData && objectStateInlinedData.Data.Length >= 4)
						{
							num = new CobaltBinaryReader(objectStateInlinedData.Data).ReadUInt32() & 0xFFFF;
						}
						progress.VerboseOutput.WriteLineFormat("Removing unresolved child reference {0}. Parent JCID={1}", childObjectId, num);
						item.RemoveChildReference(childObjectId);
					}
					_cellReferences.AddRange(item.ChildCellIds);
				}
				HasBeenBuilt = true;
			}
		}

		public Object FindObject(ObjectId objectId)
		{
			if (!HasBeenBuilt)
			{
				throw new InvalidOperationException();
			}
			if (!_rootedObjects.TryGetValue(objectId, out var value))
			{
				return null;
			}
			return value;
		}

		public bool HasObjectStateForObjectParition(ObjectPartitionId objectPartitionId)
		{
			if (!_rootedObjects.TryGetValue(objectPartitionId.ObjectId, out var value))
			{
				return false;
			}
			return value.HavePartition(objectPartitionId.PartitionId);
		}

		public void Output(Progress progress, bool allowchains, StorageIndex.Builder storageIndexBuilder, DataElementCollection dataElementCollection, ISet<DataElementId> addedOdbIds)
		{
			RevisionManifest.Builder builder = new RevisionManifest.Builder();
			builder.SetRevisionId(RevisionId);
			Revision revision = (allowchains ? _baseRevision : null);
			if (revision != null)
			{
				builder.SetBaseRevisionId(revision.RevisionId);
			}
			ObjectId objectId = ObjectId.Nil;
			foreach (RootAndObjectId rootObjectId in _rootObjectIds)
			{
				if (revision == null || !revision.RootObjectIds.Contains(rootObjectId))
				{
					builder.SetRoot(rootObjectId.RootId, rootObjectId.ObjectId);
				}
				if (rootObjectId.RootId == CellStorageUsageConstants.OneNoteEncryptionKeyRootId)
				{
					objectId = rootObjectId.ObjectId;
				}
			}
			List<ObjectStateInObjectGroup> list = new List<ObjectStateInObjectGroup>();
			ObjectGroup.Builder builder2 = new ObjectGroup.Builder();
			foreach (Object @object in Objects)
			{
				foreach (ObjectStateInObjectGroup repairedState in @object.GetRepairedStates(_baseRevision))
				{
					if (repairedState.ObjectId == objectId)
					{
						progress.VerboseOutput.WriteLine("Found OneNote encryption key, moving to dedicated object group");
						list.Add(repairedState);
						continue;
					}
					builder2.AddObject(repairedState);
					if (repairedState is ObjectStateOdbData { OdbId: var odbId } && !addedOdbIds.Contains(odbId))
					{
						dataElementCollection.Add(_objectDataBlobs[odbId]);
						addedOdbIds.Add(odbId);
					}
				}
			}
			ObjectGroup objectGroup = builder2.FinishBuild();
			dataElementCollection.Add(objectGroup);
			builder.ObjectGroupIds.Add(objectGroup.Id);
			if (list.Any())
			{
				ObjectGroup.Builder builder3 = new ObjectGroup.Builder();
				foreach (ObjectStateInObjectGroup item in list)
				{
					builder3.AddObject(item);
				}
				ObjectGroup objectGroup2 = builder3.FinishBuild();
				dataElementCollection.Add(objectGroup2);
				builder.ObjectGroupIds.Add(objectGroup2.Id);
			}
			RevisionManifest revisionManifest = builder.FinishBuild();
			dataElementCollection.Add(revisionManifest);
			storageIndexBuilder.AddEntry(IndexEntry.ForRevision(RevisionId, revisionManifest.Id));
		}
	}

	public static DataElementsDump Repair(StoreAsDataElements dataElementsDump, Progress progress)
	{
		using (progress = Progress.Ensure(progress, "Attempting cell storage recovery"))
		{
			PrescanTopology(progress, dataElementsDump);
			dataElementsDump.StorageIndex.MapKey<StorageManifest>(IndexNodeId.Root, dataElementsDump.DataElements, throwIfKeyNotFound: false, throwIfDataElementNotFound: false, out var dataElement);
			if (dataElement == null)
			{
				progress.NormalOutput.WriteLine("No storage manifest found, cannot locate roots");
				return null;
			}
			if (dataElement.SchemaId == GenericFda.SchemaId)
			{
				progress.NormalOutput.WriteLine("GenericFDA schema detected, use the GenericFDA doctor instead");
				return null;
			}
			progress.NormalOutput.WriteLineFormat("Found storage manifest. Schema={0}, {1} roots", CellStorageUsageConstants.GetSchemaDescription(dataElement.SchemaId), dataElement.RootCells.Count);
			Dictionary<RevisionId, SingleValueOptimizedList<RevisionManifest>> revisionManifests = FindRevisionManifests(progress, dataElementsDump);
			IList<DataElementsDump> source = PerformRepair(progress, dataElementsDump, dataElement, revisionManifests);
			return source.FirstOrDefault();
		}
	}

	private static void PrescanTopology(Progress progress, StoreAsDataElements storeAsDataElements)
	{
		if (!progress.IsVerbosityEnabled(Verbosity.Verbose))
		{
			return;
		}
		using (progress = Progress.Ensure(progress, "Performing pre-scan of DataElement topology"))
		{
			DataElementTopologyInfo dataElementTopologyInfo = new DataElementTopologyInfo(storeAsDataElements.DataElements, storeAsDataElements.StorageIndex);
			progress.NormalOutput.WriteLineFormat("Unresolved references: {0}", dataElementTopologyInfo.TraverseInfo.UnresolvedReferences);
			progress.VerboseOutput.WriteObject("Orphaned Keys", dataElementTopologyInfo.OrphanedKeys);
			progress.VerboseOutput.WriteObject("Orphaned DataElements", dataElementTopologyInfo.OrphanedDataElements.Select((DataElement x) => $"{x.Type}: {x.Id}"));
		}
	}

	private static Dictionary<RevisionId, SingleValueOptimizedList<RevisionManifest>> FindRevisionManifests(Progress progress, StoreAsDataElements storeAsDataElements)
	{
		Dictionary<RevisionId, SingleValueOptimizedList<RevisionManifest>> dictionary = new Dictionary<RevisionId, SingleValueOptimizedList<RevisionManifest>>();
		foreach (RevisionManifest item in storeAsDataElements.DataElements.OfType<RevisionManifest>())
		{
			dictionary.GetAddIfNot(item.RevisionId).Add(item);
		}
		progress.NormalOutput.WriteLineFormat("Found {0} revision manifests", dictionary.Count);
		return dictionary;
	}

	private static IList<DataElementsDump> PerformRepair(Progress progress, StoreAsDataElements storeAsDataElements, StorageManifest storageManifest, Dictionary<RevisionId, SingleValueOptimizedList<RevisionManifest>> revisionManifests)
	{
		List<DataElementsDump> list = new List<DataElementsDump>();
		using (progress = Progress.Ensure(progress, "Enumerating revision manifest combinations"))
		{
			int num = 0;
			CombinationEnumerator<RevisionManifest> combinationEnumerator = CombinationEnumerator<RevisionManifest>.Create(revisionManifests.Values);
			while (combinationEnumerator.MoveNext())
			{
				using Progress progress2 = progress.CreateChildProgress($"Combination {checked(num++)}");
				RevisionCollection revisionList = new RevisionCollection(progress2, storeAsDataElements, combinationEnumerator.Current);
				CellGraph cellGraph;
				using (Progress progress3 = progress2.CreateChildProgress("Building cell graph"))
				{
					cellGraph = new CellGraph(progress3, storageManifest.SchemaId, storageManifest.RootCells, (CellId cellId) => (storeAsDataElements.StorageIndex.MapKey<CellManifest>(new IndexNodeId(cellId), storeAsDataElements.DataElements, throwIfKeyNotFound: false, throwIfDataElementNotFound: false, out var dataElement) && dataElement != null && !dataElement.CurrentRevisionId.IsNil) ? revisionList.GetRevision(dataElement.CurrentRevisionId, nullIfNotFound: false) : null);
				}
				HashSet<Revision> hashSet = new HashSet<Revision>((from x in cellGraph.GetDepthFirstTraverser()
					select x.Revision).WhereNotNull());
				Revision[] array = hashSet.SelectMany((Revision x) => x.RevisionChain).ToArray();
				foreach (Revision item in array)
				{
					hashSet.Add(item);
				}
				HashSet<RevisionId> revisionIds = new HashSet<RevisionId>(hashSet.Select((Revision x) => x.RevisionId));
				List<CellId> list2 = new List<CellId>();
				List<RevisionId> list3 = new List<RevisionId>();
				foreach (IndexEntry indexEntry in storeAsDataElements.StorageIndex.IndexEntries)
				{
					switch (indexEntry.IndexNodeType)
					{
					case IndexNodeType.CellId:
						if (!cellGraph.ContainsCell(indexEntry.IndexNodeId.AsCellId()))
						{
							list2.Add(indexEntry.IndexNodeId.AsCellId());
						}
						break;
					case IndexNodeType.RevisionId:
						if (!revisionIds.Contains(indexEntry.IndexNodeId.AsRevisionId()))
						{
							list3.Add(indexEntry.IndexNodeId.AsRevisionId());
						}
						break;
					}
				}
				progress2.VerboseOutput.WriteObject($"Found {list2.Count} orphaned cells", list2);
				progress2.VerboseOutput.WriteObject($"Found {list3.Count} orphaned revisions", list3);
				RevisionManifest[] array2 = (from x in revisionManifests.SelectMany((KeyValuePair<RevisionId, SingleValueOptimizedList<RevisionManifest>> x) => x.Value)
					where !revisionIds.Contains(x.RevisionId)
					select x).ToArray();
				progress2.VerboseOutput.WriteObject($"Found {array2.Length} orphaned RevisionManifests", array2);
				list.Add(cellGraph.Output(progress));
			}
			return list;
		}
	}
}
