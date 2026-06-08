using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;

namespace Cobalt.CellStorage;

public sealed class CellStorageProcessor2 : CellDataElementGraphBasedProcessor
{
	private class PutChangesRequestHandler : RequestHandler<PutChangesRequest>
	{
		private abstract class UpdateTarget
		{
			public DataElementGraphNew Graph { get; private set; }

			public DataElementGraphNode NewTarget { get; private set; }

			public bool CheckForCoherency { get; protected set; }

			public DataElementGraphNodeId ExpectedTarget { get; protected set; }

			public bool IsCoherencyFailure
			{
				get
				{
					if (CheckForCoherency)
					{
						return InitialTargetNodeId != ExpectedTarget;
					}
					return false;
				}
			}

			public DataElementGraphNodeId InitialTargetNodeId
			{
				get
				{
					if (InitialTargetNode == null)
					{
						return DataElementGraphNodeId.Nil;
					}
					return InitialTargetNode.Id;
				}
			}

			public abstract DataElementGraphNode InitialTargetNode { get; }

			public static UpdateTarget Create(DataElementGraphNew graph, IndexEntry indexEntry, StorageIndex storageIndexExpected, bool implyNullExpectedIfNoMapping, bool ignoreRevisionManifestIndexUpdateCoherency)
			{
				DataElementGraphNode newTarget = ((!indexEntry.Edge.TargetNodeId.IsNil) ? graph.GetNode(indexEntry.Edge.TargetNodeId) : null);
				if (indexEntry.IndexNodeType == IndexNodeType.Root)
				{
					return new RootUpdateTarget(graph, newTarget, storageIndexExpected, implyNullExpectedIfNoMapping);
				}
				return new IndexNodeUpdateTarget(graph, newTarget, graph.GetNode<IndexNode>(indexEntry.Edge.SourceNodeId), indexEntry.Edge.EdgeId, storageIndexExpected, implyNullExpectedIfNoMapping, ignoreRevisionManifestIndexUpdateCoherency);
			}

			protected UpdateTarget(DataElementGraphNew graph, DataElementGraphNode newTarget)
			{
				Graph = graph;
				NewTarget = newTarget;
			}

			public void SetExpectedTarget(DataElementGraphNodeId id)
			{
				CheckForCoherency = true;
				ExpectedTarget = id;
			}

			public abstract IndexEntry GetIndexEntry(SerialNumber serialNumber);

			public abstract void SetTarget(DataElementGraphNode target);

			public abstract LogScope CreateLogScope();
		}

		private class RootUpdateTarget : UpdateTarget
		{
			private readonly DataElementGraphNode _initialTargetNode;

			public override DataElementGraphNode InitialTargetNode => _initialTargetNode;

			public RootUpdateTarget(DataElementGraphNew graph, DataElementGraphNode newTarget, StorageIndex storageIndexExpected, bool implyNullExpectedIfNoMapping)
				: base(graph, newTarget)
			{
				if (storageIndexExpected != null && storageIndexExpected.RootEdge.HasValue)
				{
					base.CheckForCoherency = true;
					base.ExpectedTarget = storageIndexExpected.RootEdge.Value.TargetNodeId;
				}
				else
				{
					base.CheckForCoherency = implyNullExpectedIfNoMapping;
					base.ExpectedTarget = DataElementGraphNodeId.Nil;
				}
				_initialTargetNode = graph.Root;
			}

			public override IndexEntry GetIndexEntry(SerialNumber serialNumber)
			{
				return IndexEntry.ForRoot(base.NewTarget.Id, serialNumber);
			}

			public override void SetTarget(DataElementGraphNode target)
			{
				base.Graph.Root = target;
			}

			public override LogScope CreateLogScope()
			{
				LogScope result = null;
				if (Log.IsEnabled(ComponentId.CellStorageNew, Log.Level.Verbose))
				{
					result = new LogScope(ComponentId.CellStorageNew, Log.Level.Verbose, "IndexUpdate: Root->{0}, checkForCoherency={1}, expectedValue={2} ", PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.GetNodeId(base.NewTarget), base.CheckForCoherency.ToString(CultureInfo.InvariantCulture), base.ExpectedTarget);
				}
				return result;
			}
		}

		private class IndexNodeUpdateTarget : UpdateTarget
		{
			private readonly BinaryId _edgeId;

			private readonly DataElementGraphNode _initialTarget;

			public IndexNode SourceNode { get; private set; }

			public override DataElementGraphNode InitialTargetNode => _initialTarget;

			public IndexNodeUpdateTarget(DataElementGraphNew graph, DataElementGraphNode newTarget, IndexNode sourceNode, BinaryId edgeId, StorageIndex storageIndexExpected, bool implyNullExpectedIfNoMapping, bool ignoreRevisionManifestIndexUpdateCoherency)
				: base(graph, newTarget)
			{
				SourceNode = sourceNode;
				_edgeId = edgeId;
				_initialTarget = sourceNode.GetChild(edgeId);
				if (storageIndexExpected != null && storageIndexExpected.TryGetEdge(sourceNode.Id, edgeId, out var edge))
				{
					base.CheckForCoherency = true;
					base.ExpectedTarget = edge.TargetNodeId;
				}
				else
				{
					base.CheckForCoherency = implyNullExpectedIfNoMapping;
					base.ExpectedTarget = DataElementGraphNodeId.Nil;
				}
				if (sourceNode is RevisionNode && ignoreRevisionManifestIndexUpdateCoherency)
				{
					base.CheckForCoherency = false;
				}
			}

			public override IndexEntry GetIndexEntry(SerialNumber serialNumber)
			{
				return new IndexEntry(new IndexNodeEdge(SourceNode.Id, base.NewTarget.Id, _edgeId, serialNumber), SourceNode.Type);
			}

			public override void SetTarget(DataElementGraphNode target)
			{
				if (base.NewTarget == null || SourceNode.GetChildId(_edgeId) != base.NewTarget.Id)
				{
					SourceNode.SetChild(_edgeId, base.NewTarget);
				}
			}

			public override LogScope CreateLogScope()
			{
				LogScope result = null;
				if (Log.IsEnabled(ComponentId.CellStorageNew, Log.Level.Verbose))
				{
					result = new LogScope(ComponentId.CellStorageNew, Log.Level.Verbose, "IndexUpdate: {0}->{1}, checkForCoherency={2}, expectedValue={3} ", SourceNode.FriendlyId, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.GetNodeId(base.NewTarget), base.CheckForCoherency.ToString(CultureInfo.InvariantCulture), base.ExpectedTarget);
				}
				return result;
			}
		}

		private static class IndexUpdater
		{
			public static IndexEntry UpdateIndex(CellDataElementGraph graph, UpdateTarget updateTarget, DataElementCollection dataElementsContainingExpected, bool checkOnly, IList<Tuple<CellId, RevisionId>> coherentRevisions)
			{
				using (updateTarget.CreateLogScope())
				{
					return UpdateIndexCore(graph, updateTarget, dataElementsContainingExpected, checkOnly, secondPass: false, allowCoherentAgainstNew: true, coherentRevisions);
				}
			}

			private static IndexEntry UpdateIndexEquivalentCoherencyCheck(CellDataElementGraph graph, UpdateTarget updateTarget, DataElementCollection dataElementsContainingExpected, DataElementNode currentTargetNode, bool checkOnly, bool allowCoherentAgainstNew, IList<Tuple<CellId, RevisionId>> coherentRevisions)
			{
				DataElement dataElement = null;
				if (!updateTarget.ExpectedTarget.IsNil)
				{
					dataElement = dataElementsContainingExpected.GetDataElement<DataElement>(updateTarget.ExpectedTarget.AsDataElementId, nullIfNotFound: true);
					if (dataElement == null)
					{
						throw new ErrorExceptionTag(19162461u, ErrorValue.CoherencyFailure);
					}
				}
				if (currentTargetNode == null)
				{
					Log.WriteTag(18998667u, ComponentId.CellStorageNew, Log.Level.Verbose, "No current mapping. Expected state for mapping must be DataElementId.Nil");
					if (dataElement == null || IsDataElementNullState(dataElement))
					{
						updateTarget.SetExpectedTarget(DataElementGraphNodeId.Nil);
						return UpdateIndexCore(graph, updateTarget, dataElementsContainingExpected, checkOnly, secondPass: true, allowCoherentAgainstNew: false, coherentRevisions);
					}
					Log.WriteTag(18998668u, ComponentId.CoherencyFailure, Log.Level.Verbose, "Expected state is not DataElementId.Nil. Coherency failure is correct.");
					throw new ErrorExceptionTag(18993988u, ErrorValue.CoherencyFailure);
				}
				if (AreDataElementsEquivalent(currentTargetNode, dataElement))
				{
					Log.WriteTag(18998669u, ComponentId.CellStorageNew, Log.Level.Verbose, "Current store state is equivalent, retrying index update (2nd pass)");
					updateTarget.SetExpectedTarget(currentTargetNode.Id);
					return UpdateIndexCore(graph, updateTarget, dataElementsContainingExpected, checkOnly, secondPass: true, allowCoherentAgainstNew: false, coherentRevisions);
				}
				if (updateTarget is IndexNodeUpdateTarget indexNodeUpdateTarget && indexNodeUpdateTarget.SourceNode is CellNodeX)
				{
					CellNodeX sourceCellNode = (CellNodeX)indexNodeUpdateTarget.SourceNode;
					CellManifest cellManifestExpected = dataElement as CellManifest;
					if (cellManifestExpected != null)
					{
						Log.WriteTag(18998670u, ComponentId.CellStorageNew, Log.Level.Verbose, "Current store state is not equivalent, checking extended coherency");
						if (coherentRevisions.Any((Tuple<CellId, RevisionId> x) => x.Item1 == sourceCellNode.CellId && x.Item2 == cellManifestExpected.CurrentRevisionId))
						{
							Log.WriteTag(18998671u, ComponentId.CellStorageNew, Log.Level.Verbose, "Extended coherency match, retrying index update (2nd pass)");
							updateTarget.SetExpectedTarget(currentTargetNode.Id);
							return UpdateIndexCore(graph, updateTarget, dataElementsContainingExpected, checkOnly, secondPass: true, allowCoherentAgainstNew: false, coherentRevisions);
						}
						Log.WriteTag(18998672u, ComponentId.CellStorageNew, Log.Level.Verbose, "Extended coherency did not match. Coherency failure is correct.");
					}
				}
				if (allowCoherentAgainstNew)
				{
					updateTarget.SetExpectedTarget(updateTarget.NewTarget.Id);
					return UpdateIndexCore(graph, updateTarget, dataElementsContainingExpected, checkOnly, secondPass: false, allowCoherentAgainstNew: false, coherentRevisions);
				}
				Log.WriteTag(18998673u, ComponentId.CoherencyFailure, Log.Level.Verbose, "Current store state is not equivalent. Coherency failure is correct.");
				throw new ErrorExceptionTag(18993994u, ErrorValue.CoherencyFailure);
			}

			private static IndexEntry UpdateIndexCore(CellDataElementGraph graph, UpdateTarget updateTarget, DataElementCollection dataElementsContainingExpected, bool checkOnly, bool secondPass, bool allowCoherentAgainstNew, IList<Tuple<CellId, RevisionId>> coherentRevisions)
			{
				IndexNodeUpdateTarget indexNodeUpdateTarget = updateTarget as IndexNodeUpdateTarget;
				if (!checkOnly && updateTarget.NewTarget == null && indexNodeUpdateTarget != null && indexNodeUpdateTarget.SourceNode is RevisionNode)
				{
					Log.WriteTag(18998674u, ComponentId.CellStorageNew, Log.Level.Error, "Invalid RevisionId update. Cannot set RevisionId to Nil data element");
					throw new ErrorExceptionTag(18998675u, ErrorValue.InvalidRevisionIdIndexUpdate);
				}
				if (!updateTarget.IsCoherencyFailure)
				{
					if (!checkOnly)
					{
						updateTarget.SetTarget(updateTarget.NewTarget);
					}
					return updateTarget.GetIndexEntry(SerialNumber.Nil);
				}
				if (!updateTarget.CheckForCoherency)
				{
					Log.WriteTag(18998676u, ComponentId.DataElementGraph, Log.Level.Critical, "InternalImplementationFailure UpdateIndexCore encounterd invalid coherency failure");
					throw new ErrorExceptionTag(18998677u, ErrorValue.InternalImplementationFailure25, "InternalImplementationFailure UpdateIndexCore encounterd invalid coherency failure");
				}
				if (secondPass)
				{
					Log.WriteTag(18998678u, ComponentId.CoherencyFailure, Log.Level.Verbose, "IndexUpdate failed again on second pass. Coherency failure is correct.");
					throw new ErrorExceptionTag(18998679u, ErrorValue.CoherencyFailure);
				}
				Log.WriteTag(18998680u, ComponentId.CellStorageNew, Log.Level.Verbose, "IndexUpdate failed on 1st pass with coherency failure. Checking for equivalence against current store state");
				return UpdateIndexEquivalentCoherencyCheck(graph, updateTarget, dataElementsContainingExpected, (DataElementNode)updateTarget.InitialTargetNode, checkOnly, allowCoherentAgainstNew, coherentRevisions);
			}
		}

		private DataElementCollection _dataElementsForPut;

		private SerialNumberKnowledge.Builder _serialKnowledgeReturn;

		private StorageIndex _storageIndexWithChanges;

		private StorageIndex _storageIndexExpected;

		private readonly HostMetadataStore _metadataStore;

		public PutChangesRequestHandler(PutChangesRequest request, CellDataElementGraphBasedProcessor processor, HostMetadataStore metadataStore)
			: base(request, processor)
		{
			_metadataStore = metadataStore;
		}

		private void ApplyChanges(StorageIndex storageIndexWithChanges, DataElementCollection dataElementsForChange, StorageIndex.Builder appliedStorageIndexBuilder, out ImmutableList<DataElementId> dataElementsAdded)
		{
			dataElementsAdded = null;
			using (new LogScope(ComponentId.CellStorageNew, Log.Level.Verbose, "Applying changes to graph"))
			{
				try
				{
					TopologyCreator topologyCreator = new TopologyCreator(base.Graph, dataElementsForChange, delegate(DataElementGraphNodeId id)
					{
						TopologyCreator.NodeCreator multiSessionDataElement = base.Store.GetMultiSessionDataElement(id, from x in _dataElementsForPut.OfType<DataElementFragmentBase>()
							where x.FragmentOf == id.AsDataElementId
							select x);
						return (multiSessionDataElement != null) ? multiSessionDataElement : new IndexNodeCreatorFromStorageIndex(base.Graph.GetUpdateThrowIfNull(), id, storageIndexWithChanges);
					});
					bool flag;
					do
					{
						flag = false;
						foreach (IndexNodeEdge edge in storageIndexWithChanges.Edges)
						{
							using (new LogScope(ComponentId.CellStorageNew, Log.Level.Verbose, "Applying {0}", edge.SourceNodeId))
							{
								bool flag2 = false;
								UpdateTarget updateTarget = null;
								if (!edge.IsRoot)
								{
									IndexNode indexNode = null;
									indexNode = base.Graph.GetNode<IndexNode>(edge.SourceNodeId);
									if (indexNode == null)
									{
										flag2 = true;
										goto IL_01fc;
									}
									if (indexNode.RefCount == 0)
									{
										flag2 = true;
									}
									if (!(indexNode.GetChildId(edge.EdgeId) == edge.TargetNodeId))
									{
										DataElementNode newTarget = ((!edge.TargetNodeId.IsNil) ? topologyCreator.CreateTopology(null, edge.TargetNodeId) : null);
										updateTarget = new IndexNodeUpdateTarget(base.Graph, newTarget, indexNode, edge.EdgeId, _storageIndexExpected, base.Request.Input.ImplyNullExpectedIfNoMapping, base.TheConfig.IgnoreRevisionManifestIndexUpdateCoherency);
										goto IL_01fc;
									}
									Log.WriteTag(18998665u, ComponentId.CellStorageNew, Log.Level.Verbose, "Entry is not changed, skipping");
								}
								else
								{
									if (!(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.GetNodeId(base.Graph.Root) == edge.TargetNodeId))
									{
										DataElementNode newTarget2 = ((!edge.TargetNodeId.IsNil) ? topologyCreator.CreateTopology(null, edge.TargetNodeId) : null);
										updateTarget = new RootUpdateTarget(base.Graph, newTarget2, _storageIndexExpected, base.Request.Input.ImplyNullExpectedIfNoMapping);
										goto IL_01fc;
									}
									Log.WriteTag(25473925u, ComponentId.CellStorageNew, Log.Level.Verbose, "Entry is not changed, skipping");
								}
								goto end_IL_00a0;
								IL_01fc:
								if (flag2)
								{
									Log.WriteTag(18998666u, ComponentId.CellStorageNew, Log.Level.Verbose, "Entry is not rooted yet, skipping");
									continue;
								}
								IndexEntry entry = IndexUpdater.UpdateIndex(null, updateTarget, _dataElementsForPut, checkOnly: false, base.Store.CoherentRevisions);
								flag = true;
								appliedStorageIndexBuilder?.AddEntry(entry);
								end_IL_00a0:;
							}
						}
					}
					while (flag);
					dataElementsAdded = ImmutableList.CreateRange<DataElementId>(from x in topologyCreator.DataElementsCreated
						where x.IsDataElementId
						select x.AsDataElementId);
				}
				catch (ErrorException ex)
				{
					throw new ErrorExceptionTag(18993985u, CheckForCoherencyFailureOverNotFound(ex.Error), ex);
				}
			}
		}

		private static bool IsDataElementNullState(DataElement dataElement)
		{
			if (dataElement is StorageManifest storageManifest && storageManifest.RootCells.Any((KeyValuePair<RootId, CellId> keyvalue) => !keyvalue.Value.IsNil))
			{
				return false;
			}
			if (dataElement is CellManifest cellManifest && cellManifest.CurrentRevisionId == RevisionId.Nil)
			{
				return true;
			}
			return false;
		}

		private static bool AreDataElementsEquivalent(DataElementNode dataElement1, DataElement dataElement2)
		{
			if (dataElement1 != null && dataElement2 != null && dataElement1.Id == new DataElementGraphNodeId(dataElement2.Id))
			{
				return true;
			}
			StorageManifestNode storageManifestNode = dataElement1 as StorageManifestNode;
			StorageManifest storageManifest = dataElement2 as StorageManifest;
			if (storageManifestNode != null && storageManifest != null)
			{
				if (storageManifestNode.SchemaId != storageManifest.SchemaId)
				{
					return false;
				}
				if (!Utils.ContainsSameElements(storageManifestNode.RootCellIds, storageManifest.RootCells))
				{
					return false;
				}
				return true;
			}
			if (storageManifestNode != null && dataElement2 == null && !storageManifestNode.RootCellIds.Any())
			{
				return true;
			}
			if (dataElement1 == null && storageManifest != null && !storageManifest.RootCells.Any())
			{
				return true;
			}
			CellManifestNode cellManifestNode = dataElement1 as CellManifestNode;
			CellManifest cellManifest = dataElement2 as CellManifest;
			if (cellManifestNode != null || cellManifest != null)
			{
				RevisionId revisionId = cellManifestNode?.RevisionId ?? RevisionId.Nil;
				RevisionId revisionId2 = cellManifest?.CurrentRevisionId ?? RevisionId.Nil;
				if (revisionId == revisionId2)
				{
					return true;
				}
			}
			return false;
		}

		protected override TransactionContext OnGetTransactionContextForGraph()
		{
			TransactionContext currentTransactionContext = GetCurrentTransactionContext(base.Request.Input.PutChangesType, base.Request.CoreRequestBatchOption.Input.UserAgent.Client);
			if (currentTransactionContext != TransactionContext.FinalMultiSession)
			{
				return currentTransactionContext;
			}
			return TransactionContext.MultiSession;
		}

		protected override MultiSessionGraphMode OnGetMultiSessionGraphMode()
		{
			return MultiSessionGraphMode.AllowOrphans;
		}

		private bool RequestNewVersionBeCreated(out bool userNewInSessionKeyPresent)
		{
			try
			{
				if (_metadataStore != null)
				{
					HostMetadataStore.KeyQuery keyQuery = new HostMetadataStore.KeyQuery();
					keyQuery.Key = _metadataStore.CurrentUserNewInSessionKey;
					HostMetadataStore.KeyQuery keyQuery2 = keyQuery;
					_metadataStore.ExecuteQuery(keyQuery2);
					if (keyQuery2.Value != null)
					{
						userNewInSessionKeyPresent = true;
						return true;
					}
				}
			}
			catch (Exception ex)
			{
				Log.WriteTag(16848387u, ComponentId.CellStorageNew, Log.Level.Error, "RequestNewVersionBeCreated threw exception. Ignoring and continuing the PutChangesRequest. Exception: {0}", ex);
			}
			userNewInSessionKeyPresent = false;
			return false;
		}

		protected override void OnExecute()
		{
			checked
			{
				using PushExtendedGuidAllocator pushExtendedGuidAllocator = new PushExtendedGuidAllocator();
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				_serialKnowledgeReturn = new SerialNumberKnowledge.Builder();
				if (base.VerboseEnabled)
				{
					Log.WriteTag(16848388u, ComponentId.CellStorageNew, Log.Level.Verbose, "Client Knowledge: {0}", (base.Request.Input.ClientKnowledge != null) ? base.Request.Input.ClientKnowledge.ToString() : "No knowledge");
					StringBuilder stringBuilder = new StringBuilder();
					if (base.Request.Input.PutChangesType == PutChangesRequest.Type.Single)
					{
						stringBuilder.Append("[Single]");
					}
					else if (base.Request.Input.PutChangesType == PutChangesRequest.Type.Partial)
					{
						stringBuilder.Append("[Partial]");
					}
					else
					{
						stringBuilder.Append("[LastPartial]");
					}
					if (base.Request.Input.ImplyNullExpectedIfNoMapping)
					{
						stringBuilder.Append("[ImplyNullExpectedIfNoMapping]");
					}
					if (base.Request.Input.FavorCoherencyFailureOverNotFound)
					{
						stringBuilder.Append("[FavorCoherencyFailureOverNotFound]");
					}
					if (base.Request.Input.ExtendedCoherencyUpdate)
					{
						stringBuilder.Append("[ExtendedCoherencyUpdate]");
					}
					Log.WriteTag(16848389u, ComponentId.CellStorageNew, Log.Level.Verbose, "Flags={0}", stringBuilder.ToString());
				}
				if (base.Request.Input.ClientKnowledge != null)
				{
					if (!base.Request.Input.ClientKnowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.BlobWaterlineGuid, out var value))
					{
						value = ulong.MaxValue;
					}
					if (!base.Request.Input.ClientKnowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.IndexWaterlineGuid, out var value2))
					{
						value2 = ulong.MaxValue;
					}
					if (value != ulong.MaxValue && value2 != ulong.MaxValue && (value > base.Store.CurrentStoreBsn || value2 > base.Store.CurrentStoreBsn))
					{
						Log.WriteTag(16848390u, ComponentId.CellStorageNew, Log.Level.Verbose, "Rollback detected: Client has a 'future' waterline of {0} compared to the store's {1}. Resetting waterline to 0", value, base.Store.CurrentStoreBsn);
						throw new ErrorExceptionTag(18994004u, ErrorValue.BadKnowledge);
					}
				}
				ulong value3 = 0uL;
				ulong value4 = 0uL;
				if (base.Request.Input.ClientKnowledge != null)
				{
					base.Request.Input.ClientKnowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.BlobWaterlineGuid, out value3);
					base.Request.Input.ClientKnowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.IndexWaterlineGuid, out value4);
				}
				if (base.Request.Input.StorageIndexId.IsNil && base.Request.Input.PutChangesType != PutChangesRequest.Type.Partial)
				{
					Log.WriteTag(16848391u, ComponentId.CellStorageNew, Log.Level.Verbose, "No storage index supplied for non-partial PutChanges");
					throw new ErrorExceptionTag(18998683u, ErrorValue.RequestArgumentsInvalid);
				}
				TransactionContext currentTransactionContext = GetCurrentTransactionContext(base.Request.Input.PutChangesType, base.Request.CoreRequestBatchOption.Input.UserAgent.Client);
				string text = null;
				StoreOptionsLockRequest lockRequest = null;
				WssCellRequestOption wssCellRequestOption = base.Request.RequestOptions.OptionOrNull<WssCellRequestOption>();
				if (wssCellRequestOption != null && wssCellRequestOption.Input != null)
				{
					if (wssCellRequestOption.Input.ExclusiveLockId.HasValue)
					{
						lockRequest = new StoreOptionsLockRequest(wssCellRequestOption.Input.ExclusiveLockId.Value, LockType.ExclusiveLock, wssCellRequestOption.Input.Timeout.HasValue ? new TimeSpan?(TimeSpan.FromSeconds(wssCellRequestOption.Input.Timeout.Value)) : ((TimeSpan?)null));
					}
					text = base.Request.WssCellRequestOption.Input.Etag;
				}
				VersioningBehavior versioningBehavior = base.Request.Input.RequestedVersioningBehavior;
				bool userNewInSessionKeyPresent = false;
				if (RequestNewVersionBeCreated(out userNewInSessionKeyPresent))
				{
					versioningBehavior = VersioningBehavior.VersionedChange;
				}
				string requiredExistingEtag = text;
				VersioningBehavior versioningBehavior2 = versioningBehavior;
				StoreUpdateOptions storeUpdateOptions = new StoreUpdateOptions(TransactionContext.Normal, requiredExistingEtag, base.Request.Input.LockId, lockRequest, null, versioningBehavior2);
				bool commitMultiSessionTransaction = currentTransactionContext == TransactionContext.FinalMultiSession;
				DataElementGraphStoreInBlobs.UpdateOptions options = new DataElementGraphStoreInBlobs.UpdateOptions(base.Request.Input.ExtendedCoherencyUpdate ? ExtendedCoherencyMode.NormalExtendedCoherency : ExtendedCoherencyMode.None, base.Request.CoreRequestBatchOption.Input.UserAgent, commitMultiSessionTransaction, storeUpdateOptions);
				ImmutableList<DataElementId> dataElementsAdded;
				StorageIndex appliedStorageIndex;
				ulong updatedWaterline;
				using (DataElementGraphUpdate dataElementGraphUpdate = base.Graph.CreateUpdateTransaction(options))
				{
					DataElementGraphStoreInBlobs.UpdateImpl updateImpl = (DataElementGraphStoreInBlobs.UpdateImpl)dataElementGraphUpdate.StoreUpdate;
					if (!base.Request.CellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed.IsNil)
					{
						updateImpl.IdCompressionInfo.CommitOpportunisticExtendedGuidRange(base.Request.CellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed);
					}
					if (!base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent.IsEmpty)
					{
						Log.WriteTag(16848392u, ComponentId.CellStorageNew, Log.Level.Verbose, "TransferredExtendedGuidRange: Guid={0} Integer Start={1}", base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent, base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeIntegerRangeStart);
						updateImpl.IdCompressionInfo.TryTransferExtendedGuidRange(base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent, base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeIntegerRangeStart);
					}
					ExtendedGuid.Allocator allocator = PushExtendedGuidAllocator.Current ?? new ExtendedGuid.Allocator(synchronize: false);
					pushExtendedGuidAllocator.Allocator = dataElementGraphUpdate.GuidAllocator;
					_dataElementsForPut = base.Request.CellRequestBatchOption.Input.RequestDataElementCollection;
					if (base.Request.Input.PutChangesType == PutChangesRequest.Type.Single && base.Request.RequestDataElementCollection.Any((DataElement de) => de is DataElementFragment || de is BinaryDataElementFragment))
					{
						Log.WriteTag(16848393u, ComponentId.CellStorageNew, Log.Level.Verbose, "Assembling fragments in single request");
						FragmentAssemblingDataElementCollectionWithBinarySupport fragmentAssemblingDataElementCollectionWithBinarySupport = new FragmentAssemblingDataElementCollectionWithBinarySupport();
						fragmentAssemblingDataElementCollectionWithBinarySupport.AddDataElements(base.Request.RequestDataElementCollection);
						fragmentAssemblingDataElementCollectionWithBinarySupport.AssembleFragments();
						_dataElementsForPut = fragmentAssemblingDataElementCollectionWithBinarySupport;
					}
					if (base.Request.Input.CheckForIdReuse)
					{
						using (new LogScope(ComponentId.CellStorageNew, Log.Level.VerboseEx, "Checking incoming data elements for immutability inconsistencies"))
						{
							foreach (DataElement item in _dataElementsForPut)
							{
								DataElementNode node = base.Graph.GetNode<DataElementNode>(item.DataElementGraphNodeId);
								if (node != null)
								{
									bool flag = false;
									if (item.Type == node.Type && (node.Crc32Checksum == 0 || item.ComputeCrc32Checksum() == node.Crc32Checksum) && ((IEnumerable<DataElementId>)item.DataElementReferences).OrderBy((DataElementId de) => de).SequenceEqual(from x in node.Children.OfType<DataElementNode>()
										select x.Id.AsDataElementId into de
										orderby de
										select de) && (from x in (IEnumerable<IndexNodeId>)item.IndexNodeReferences
										select new DataElementGraphNodeId(x) into key
										orderby key
										select key).SequenceEqual(from x in node.Children.OfType<IndexNode>()
										select x.Id into key
										orderby key
										select key))
									{
										flag = true;
									}
									if (!flag)
									{
										Log.WriteTag(16848394u, ComponentId.CellStorageNew, Log.Level.Error, "Client roll back detected. DataElementId {0} collision.", item.Id);
										throw new ErrorExceptionTag(18994006u, ErrorValue.ExtendedGuidCollision);
									}
								}
							}
						}
					}
					_storageIndexWithChanges = (base.Request.Input.StorageIndexId.IsNil ? StorageIndex.Empty : _dataElementsForPut.GetDataElement<StorageIndex>(base.Request.Input.StorageIndexId));
					_storageIndexExpected = null;
					if (!base.Request.Input.StorageIndexIdExpected.IsNil)
					{
						_storageIndexExpected = _dataElementsForPut.GetDataElement<StorageIndex>(base.Request.Input.StorageIndexIdExpected);
					}
					CellRequestConciseLoggingMetrics metrics = base.Request.GetMetrics<CellRequestConciseLoggingMetrics>();
					if (metrics != null)
					{
						metrics.WasPartialRequest = !base.Request.Input.StorageIndexIdExpected.IsNil && (_storageIndexExpected == null || !_storageIndexExpected.RootEdge.HasValue || !_storageIndexExpected.RootEdge.Value.TargetNodeId.IsNil);
					}
					StorageIndex.Builder builder = new StorageIndex.Builder(DataElementId.New(allocator), SerialNumber.New());
					ApplyChanges(_storageIndexWithChanges, _dataElementsForPut, builder, out dataElementsAdded);
					appliedStorageIndex = builder.FinishBuild();
					foreach (IndexEntry item2 in _storageIndexWithChanges.IndexEntries.Where((IndexEntry e) => !appliedStorageIndex.ContainsEntriesFor(e.Edge.SourceNodeId)))
					{
						IndexNode indexNode = base.Graph.GetNode<IndexNode>(item2.Edge.SourceNodeId);
						if (indexNode == null)
						{
							indexNode = CellDataElementGraph.CreateIndexNode(dataElementGraphUpdate, item2.Edge.SourceNodeId);
						}
						if (base.Request.Input.RequireStorageMappingsRooted && indexNode.RefCount == 0)
						{
							Log.WriteTag(16848395u, ComponentId.CoherencyFailure, Log.Level.Verbose, "Client requested RequireStorageMappingsRooted. Found unrooted mappings, throwing coherency failure");
							throw new ErrorExceptionTag(18994007u, new Error(ErrorValue.CoherencyFailure)
							{
								ChainedError = new Error(ErrorValue.UnrootedStorageMapping)
							});
						}
						if (!base.Request.Input.CoherencyCheckOnlyAppliedIndexEntries && item2.IndexNodeType != IndexNodeType.RevisionId)
						{
							IndexNodeUpdateTarget updateTarget = new IndexNodeUpdateTarget(base.Graph, base.Graph.GetNode(item2.Edge.TargetNodeId), indexNode, item2.Edge.EdgeId, _storageIndexExpected, base.Request.Input.ImplyNullExpectedIfNoMapping, base.TheConfig.IgnoreRevisionManifestIndexUpdateCoherency);
							IndexUpdater.UpdateIndex(base.Graph, updateTarget, _dataElementsForPut, checkOnly: true, base.Store.CoherentRevisions);
						}
					}
					if (base.TheConfig.OptimizeRevisionDependencyChainsThreshold > 0 && !base.Request.CoreRequestBatchOption.Input.UserAgent.Is14Wac)
					{
						List<RevisionNode> list = base.Graph.LoadNodes<RevisionNode>().ToList();
						foreach (RevisionNode item3 in list)
						{
							if (item3.RefCount == 0 || !item3.IsPinnedRevision)
							{
								continue;
							}
							int num = 0;
							RevisionNode revisionNode = null;
							foreach (RevisionNode item4 in item3.GetRevisionChain().Skip(1))
							{
								if (item4.IsPinnedRevision)
								{
									revisionNode = item4;
									break;
								}
								num++;
							}
							bool flag2 = false;
							if (base.Request.RequestOptions.HasOption<DiagnosticRequestOption>())
							{
								flag2 = base.Request.RequestOptions.Option<DiagnosticRequestOption>().Input.ForceRevisionChainOptimization ?? false;
							}
							if (num >= base.TheConfig.OptimizeRevisionDependencyChainsThreshold + base.TheConfig.OptimizeRevisionDependencyChainsHead || (num > 0 && flag2))
							{
								RevisionNode revisionNode2 = item3;
								if (!flag2)
								{
									revisionNode2 = revisionNode2.GetRevisionChain().ElementAtOrDefault(base.TheConfig.OptimizeRevisionDependencyChainsHead);
								}
								else
								{
									base.Request.RequestOptions.Option<DiagnosticRequestOption>().Output.ForcedOptimizationOccurred = true;
								}
								Log.WriteTag(19141382u, ComponentId.CellStorage, Log.Level.Verbose, "Refactoring from revision {0}({1}) to {2}({3}) ({4})", revisionNode2.RevisionId, revisionNode2.SerialNumber, revisionNode?.RevisionId ?? RevisionId.Nil, revisionNode?.SerialNumber ?? SerialNumber.Nil, flag2 ? "forced" : "unforced");
								OneNoteInflection.RemoveBaseRevisionDependency(dataElementGraphUpdate, revisionNode2, revisionNode, base.Request.GetMetrics<CellRequestConciseLoggingMetrics>());
							}
						}
					}
					if (base.TheConfig.PinnedRevisionLengthBeforeInflection > 0 && (base.Graph.TheSchemaType == DataElementGraphNew.SchemaType.OneNoteSection || base.Graph.TheSchemaType == DataElementGraphNew.SchemaType.OneNoteSimulator) && !base.Request.CoreRequestBatchOption.Input.UserAgent.Is14Wac)
					{
						OneNoteInflection.AnalyzeGraphForInflectionPoint(base.Graph, dataElementGraphUpdate, _storageIndexWithChanges, base.Request, base.TheConfig.PinnedRevisionLengthBeforeInflection, base.TheConfig.MinimumRevisionsForInflection);
					}
					if (currentTransactionContext == TransactionContext.MultiSession)
					{
						using (new LogScope(ComponentId.CellStorageNew, Log.Level.Verbose, "Request is PARTIAL and it is a multi-session update transaction. Writing multi-session data elements to the store."))
						{
							foreach (DataElement item5 in _dataElementsForPut)
							{
								if (!item5.IsEphemeral && base.Graph.GetNode(item5.DataElementGraphNodeId) == null)
								{
									updateImpl.AddMultiSessionOrphanDataElement(item5);
								}
							}
						}
					}
					CollabVectorClock collabVectorClockUpdates = base.Request.CellRequestBatchOption.Input.CollabVectorClockUpdates;
					if (collabVectorClockUpdates != null && collabVectorClockUpdates.Any())
					{
						foreach (ClockData item6 in collabVectorClockUpdates)
						{
							item6.LastModified = DateTime.UtcNow;
							updateImpl.CollabVectorClock.Add(item6);
						}
						updateImpl.CollabVectorClock.MaxCapacity = base.TheConfig.CollabVectorClockMaxCapacity;
						updateImpl.CollabVectorClock.TrimItemsToMaxCapacity();
					}
					DataElementGraphStoreInBlobs.CommitOptions commitOptions = new DataElementGraphStoreInBlobs.CommitOptions();
					commitOptions.SerialNumberKnowledgeBuilder = _serialKnowledgeReturn;
					commitOptions.ClientCurrentWaterline = value3;
					commitOptions.ClientCurrentKnowledge = base.Request.Input.ClientKnowledge;
					commitOptions.ContentProperties = (IImmutableList<ContentProperty>)(object)base.Request.Input.ContentPropertiesToUpdate;
					DataElementGraphStoreInBlobs.CommitOptions commitOptions2 = commitOptions;
					try
					{
						dataElementGraphUpdate.Commit(commitOptions2);
					}
					catch (ErrorException ex)
					{
						if (ex.Error.ErrorValue == ErrorValue.InvalidRevisionIdIndexUpdate)
						{
							throw new ErrorExceptionTag(18994008u, ErrorValue.ReferencedRevisionNotFound);
						}
						throw;
					}
					updatedWaterline = commitOptions2.UpdatedWaterline;
				}
				if (base.Store.TheMasterInfo == null)
				{
					throw new CatastrophicBugException();
				}
				base.TheCellStorageMetrics.LastObservedSchemaId = base.Graph.CellSchemaId;
				WaterlineKnowledge.Builder builder2 = new WaterlineKnowledge.Builder();
				if (value3 == value4 && base.TheConfig.SafeToReturnUpdatedWaterlinesForPutChanges)
				{
					builder2.SetWaterline(base.BlobWaterlineGuid, updatedWaterline);
					builder2.SetWaterline(base.IndexWaterlineGuid, updatedWaterline);
					Log.WriteTag(16848399u, ComponentId.CellStorageNew, Log.Level.Verbose, "Client knowledge optimization: Updating client's waterline to {0}", updatedWaterline);
				}
				OpaqueKnowledge.Builder builder3 = new OpaqueKnowledge.Builder();
				builder3.SetData(base.Store.TheMasterInfo.GenerationKnowledgeGuid, (base.Store.TheLineage != null && base.Store.TheLineage.Current != null) ? CobaltSerializable.Serialize(base.Store.TheLineage.Current) : null);
				DataElementId appliedStorageIndexId = DataElementId.Nil;
				if (base.Request.Input.ReturnAppliedStorageIndexIdEntries)
				{
					base.Request.CellRequestBatchOption.Output.ResponseDataElementCollection.Add(appliedStorageIndex);
					appliedStorageIndexId = appliedStorageIndex.Id;
				}
				Knowledge.Builder builder4 = new Knowledge.Builder();
				builder4.AddContainedKnowledge(_serialKnowledgeReturn.FinishBuild());
				builder4.AddContainedKnowledge(builder2.FinishBuild());
				builder4.AddContainedKnowledge(builder3.FinishBuild());
				if (base.Request.CellRequestBatchOption.Input.ReturnVersionIdKnowledge)
				{
					builder4.AddContainedKnowledge(new VersionTokenKnowledge(new BsnVersionToken(updatedWaterline)));
				}
				Knowledge resultantKnowledge = builder4.FinishBuild();
				base.Request.Output = new PutChangesRequest.OutputType
				{
					ResultantKnowledge = resultantKnowledge,
					AppliedStorageIndexId = appliedStorageIndexId,
					DataElementsAdd = (base.Request.Input.ReturnDataElementsAdded ? dataElementsAdded : ImmutableList<DataElementId>.Empty)
				};
				base.Request.SetCompletedSuccessfully();
				try
				{
					if (userNewInSessionKeyPresent && _metadataStore != null && base.Request.PartitionId == FilePartitionId.Content)
					{
						HostMetadataStore.Update update = _metadataStore.CreateUpdate();
						update.Remove(_metadataStore.CurrentUserNewInSessionKey);
						update.Commit();
					}
				}
				catch (Exception ex2)
				{
					Log.WriteTag(16848400u, ComponentId.CellStorageNew, Log.Level.Error, "PutChangesRequestHandler failed to update metadata key. Ignoring and continuing with PutChangesRequest. Exception: {0}", ex2);
				}
				Log.WriteTag(16848401u, ComponentId.CellStorageNew, Log.Level.Verbose, "Resultant Knowledge: {0}", base.Request.Output.ResultantKnowledge);
			}
		}

		private Error CheckForCoherencyFailureOverNotFound(Error error)
		{
			if (!base.TheConfig.FavorCoherencyFailureOverNotFound || (error.ErrorValue != ErrorValue.ReferencedDataElementNotFound && error.ErrorValue != ErrorValue.ReferencedRevisionNotFound))
			{
				return error;
			}
			Log.WriteTag(16848402u, ComponentId.CellStorageNew, Log.Level.Verbose, "Checking for primary coherency failure, prior to returning {0}", error);
			try
			{
				foreach (IndexEntry indexEntry in _storageIndexWithChanges.IndexEntries)
				{
					IndexNode node = base.Graph.GetNode<IndexNode>(indexEntry.Edge.SourceNodeId);
					if (node.RefCount == 0)
					{
						if (_storageIndexExpected.TryGetEdge(indexEntry.Edge.SourceNodeId, BinaryId.Nil, out var edge))
						{
							if (!edge.TargetNodeId.IsNil)
							{
								Log.WriteTag(16848403u, ComponentId.CoherencyFailure, Log.Level.Info, "Returning Coherency failure instead of {0}", error);
								throw new ErrorExceptionTag(18994009u, ErrorValue.CoherencyFailure);
							}
						}
						else if (!base.Request.Input.ImplyNullExpectedIfNoMapping)
						{
							Log.WriteTag(16848404u, ComponentId.CoherencyFailure, Log.Level.Info, "Returning Coherency failure instead of {0} since ImplyNullExpectedIfNoMapping={1}", error, base.Request.Input.ImplyNullExpectedIfNoMapping);
							throw new ErrorExceptionTag(18994010u, ErrorValue.CoherencyFailure);
						}
					}
					else
					{
						UpdateTarget updateTarget = UpdateTarget.Create(base.Graph, indexEntry, _storageIndexExpected, base.Request.Input.ImplyNullExpectedIfNoMapping, base.TheConfig.IgnoreRevisionManifestIndexUpdateCoherency);
						IndexUpdater.UpdateIndex(base.Graph, updateTarget, _dataElementsForPut, checkOnly: true, base.Store.CoherentRevisions);
					}
				}
			}
			catch (ErrorException ex)
			{
				if (ex.Error.ErrorValue == ErrorValue.CoherencyFailure)
				{
					Log.WriteTag(16848405u, ComponentId.CoherencyFailure, Log.Level.Verbose, "Coherency failure confirmed as primary error");
					return new Error(ErrorValue.CoherencyFailure);
				}
				Log.WriteTag(16848406u, ComponentId.CellStorageNew, Log.Level.Verbose, "Coherency failure check yielded error '{0}'. Continuing with primary failure.", ex.Error);
			}
			Log.WriteTag(16848407u, ComponentId.CellStorageNew, Log.Level.Verbose, "Original error ({0}) confirmed as primary.", error);
			return error;
		}

		private TransactionContext GetCurrentTransactionContext(PutChangesRequest.Type putChangesType, UserAgentClient userAgentClient)
		{
			return putChangesType switch
			{
				PutChangesRequest.Type.Single => TransactionContext.Normal, 
				PutChangesRequest.Type.Partial => TransactionContext.MultiSession, 
				PutChangesRequest.Type.LastPartial => TransactionContext.FinalMultiSession, 
				_ => throw new ArgumentException("Put changes type not supported."), 
			};
		}
	}

	private class QueryChangesRequestHandler : RequestHandler<QueryChangesRequest>
	{
		private SerialNumberKnowledge _clientSerialNumberKnowledge;

		public QueryChangesRequestHandler(QueryChangesRequest request, CellDataElementGraphBasedProcessor processor)
			: base(request, processor)
		{
			if (base.Request.Input.Knowledge == null)
			{
				base.Request.Input.Knowledge = Knowledge.Empty;
			}
			CellRequestConciseLoggingMetrics metrics = base.Request.GetMetrics<CellRequestConciseLoggingMetrics>();
			if (metrics != null)
			{
				metrics.WasPartialRequest = !base.Request.Input.Knowledge.KnowsNothing;
			}
		}

		protected override void OnExecute()
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			if (base.VerboseEnabled)
			{
				Log.WriteTag(16848408u, ComponentId.CellStorageNew, Log.Level.Verbose, "Quota: {0}, Fragments {1}, RoundInputKnowledgeToWholeCellChanges {2}", base.Request.Input.DataElementQuotaInBytes.ToString(CultureInfo.InvariantCulture), base.Request.Input.AllowFragments.ToString(CultureInfo.InvariantCulture), base.Request.Input.RoundInputKnowledgeToWholeCellChanges.ToString(CultureInfo.InvariantCulture));
				Log.WriteTag(16848409u, ComponentId.CellStorageNew, Log.Level.Verbose, "Knowledge: {0}", (base.Request.Input.Knowledge != null) ? base.Request.Input.Knowledge.ToString() : "No knowledge");
				Log.WriteTag(16848410u, ComponentId.CellStorageNew, Log.Level.Verbose, "Filters: {0}", (base.Request.Input.TheFilter != null) ? base.Request.Input.TheFilter.ToString() : "No filters");
			}
			if (base.Request.Input.CheckForFileExists)
			{
				bool? flag = base.Store.BackingFileExists();
				if (flag.HasValue && !flag.Value)
				{
					throw new ErrorExceptionTag(18994011u, ErrorValue.FileNotFound);
				}
			}
			CellRequestConciseLoggingMetrics conciseMetrics = base.Request.GetMetrics<CellRequestConciseLoggingMetrics>();
			_clientSerialNumberKnowledge = ((base.Request.Input.Knowledge != null) ? base.Request.Input.Knowledge.GetContainedKnowledge<SerialNumberKnowledge>() : null);
			ulong value = 0uL;
			ulong value2 = 0uL;
			if (base.Request.Input.Knowledge != null)
			{
				base.Request.Input.Knowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.BlobWaterlineGuid, out value);
				base.Request.Input.Knowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.IndexWaterlineGuid, out value2);
			}
			if (value2 > value)
			{
				Log.WriteTag(16848411u, ComponentId.CellStorageNew, Log.Level.Verbose, "Waterline error: Index waterline is greater than blob waterline. Resetting.");
				value2 = value;
			}
			if (value > base.Store.CurrentStoreBsn || value2 > base.Store.CurrentStoreBsn)
			{
				Log.WriteTag(16848412u, ComponentId.CellStorageNew, Log.Level.Verbose, "Rollback detected: Client has a 'future' waterline of {0} compared to the store's {1}. Resetting waterline to 0", value, base.Store.CurrentStoreBsn);
				throw new ErrorExceptionTag(18994012u, ErrorValue.BadKnowledge);
			}
			Log.WriteTag(16848413u, ComponentId.CellStorageNew, Log.Level.Verbose, "Waterlines: Client Blob Waterline = {0}, Client Index Waterline = {1}, Store Waterline = {2}", value, value2, base.Store.CurrentStoreBsn);
			bool partialResult = false;
			bool filteredAnythingOut = false;
			DataElementCollection resultsDataElementCollection = new DataElementCollection();
			bool needToAddStorageIndexEntriesToKnowlege = false;
			StorageIndex.Builder storageIndexBuilder = new StorageIndex.Builder(DataElementId.New(), SerialNumber.New());
			List<RevisionId> list = new List<RevisionId>();
			Knowledge.Builder builder = new Knowledge.Builder();
			SerialNumberKnowledge.Builder learnedSerialNumberKnowledge = new SerialNumberKnowledge.Builder();
			WaterlineKnowledge.Builder builder2 = new WaterlineKnowledge.Builder();
			SerialNumberKnowledge serialNumberKnowledge = null;
			bool flag2 = false;
			FilterDataElementPayLoadSize filterDataElementPayLoadSize = null;
			FilterImpStoreSize filterImpStoreSize = null;
			FilterImp filterImp = null;
			if (base.Request.Input.TheFilter is FilterCustom)
			{
				FilterCustom filterCustom = (FilterCustom)base.Request.Input.TheFilter;
				if (filterCustom.CustomFilterId == FilterCustom.GenericFdaTopologyFilter)
				{
					flag2 = true;
					filterImp = FilterImp.CreateForFilter(null, base.Graph, null);
				}
			}
			if (base.Request.Input.TheFilter is FilterOr)
			{
				FilterOr filterOr = (FilterOr)base.Request.Input.TheFilter;
				List<Filter> orChain = filterOr.GetOrChain();
				if (orChain.Count == 2)
				{
					FilterCustom filterCustom2 = orChain.OfType<FilterCustom>().FirstOrDefault();
					FilterDataElementPayLoadSize filterDataElementPayLoadSize2 = orChain.OfType<FilterDataElementPayLoadSize>().FirstOrDefault();
					if (filterCustom2 != null && filterDataElementPayLoadSize2 != null)
					{
						flag2 = true;
						filterImp = FilterImp.CreateForFilter(null, base.Graph, null);
						filterDataElementPayLoadSize = filterDataElementPayLoadSize2;
					}
				}
				else if (orChain.Count == 3)
				{
					FilterCustom filterCustom3 = orChain.OfType<FilterCustom>().FirstOrDefault();
					FilterDataElementPayLoadSize filterDataElementPayLoadSize3 = orChain.OfType<FilterDataElementPayLoadSize>().FirstOrDefault();
					FilterStoreSize filterStoreSize = orChain.OfType<FilterStoreSize>().FirstOrDefault();
					if (filterCustom3 != null && filterDataElementPayLoadSize3 != null && filterStoreSize != null)
					{
						flag2 = true;
						filterImp = FilterImp.CreateForFilter(null, base.Graph, null);
						filterDataElementPayLoadSize = filterDataElementPayLoadSize3;
						filterImpStoreSize = new FilterImpStoreSize(null, base.Graph, filterStoreSize);
					}
				}
			}
			if (filterImp == null)
			{
				if (!base.Request.Input.IncludeStorageManifestChanges || !base.Request.Input.IncludeCellChanges || !base.Request.Input.ScopeToCellId.IsNil)
				{
					Filter filter = null;
					if (!base.Request.Input.IncludeStorageManifestChanges && !base.Request.Input.IncludeCellChanges)
					{
						filter = new FilterNot(new FilterAll());
					}
					else
					{
						Filter filter2 = new FilterIndexHierarchy(IndexNodeId.Root, FilterIndexHierarchy.Depth.TraverseFirstEdge);
						Filter filter3 = ((!base.Request.Input.ScopeToCellId.IsNil) ? ((Filter)new FilterIndexHierarchy(new IndexNodeId(base.Request.Input.ScopeToCellId), FilterIndexHierarchy.Depth.SingleLevel)) : ((Filter)new FilterNot(new FilterIndexHierarchy(IndexNodeId.Root, FilterIndexHierarchy.Depth.TraverseFirstEdge))));
						filter = FilterOr.Create(base.Request.Input.IncludeStorageManifestChanges ? filter2 : null, base.Request.Input.IncludeCellChanges ? filter3 : null);
					}
					bool flag3 = DoesFilterTreeContainCellScope(base.Request.Input.TheFilter);
					filterImp = FilterImp.CreateForFilter(null, base.Graph, flag3 ? FilterOr.Create(base.Request.Input.TheFilter, filter) : FilterAnd.Create(base.Request.Input.TheFilter, filter));
				}
				else
				{
					filterImp = FilterImp.CreateForFilter(null, base.Graph, base.Request.Input.TheFilter);
				}
			}
			bool flag4 = filterImp.DataElementMatchCharacteristics != FilterImp.MatchCharacteristics.Nothing;
			bool flag5 = filterImp.IndexEntryMatchCharacteristics != FilterImp.MatchCharacteristics.Nothing;
			bool flag6 = !flag4 && !flag5;
			DataElementGraphOnStore.QueryChangesResult queryChangesResult = null;
			bool flag7 = filterImp.MatchesEverything || base.Request.Input.IncludeFilteredOutInKnowledge;
			bool flag8 = base.Request.Input.RoundInputKnowledgeToWholeCellChanges && base.Request.Input.Knowledge != null && !base.Request.Input.Knowledge.KnowsNothing;
			ulong bsnWaterline;
			ulong? num;
			if (!flag8 && (filterImp.MatchesNothing || filterImp.MatchesEverything || (flag7 && !filterImp.FilterExcludesMostNodes && filterImp.MatchesDataElementIdSuperset == null)))
			{
				using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Verbose, "Graph.QueryChanges"))
				{
					queryChangesResult = base.Store.QueryChanges(value, _clientSerialNumberKnowledge, base.Request.Input.DataElementQuotaInBytes, base.Request.Input.AllowFragments, flag4, flag5, flag2, filterImp.DataElementTypeMatchesFilter(DataElementType.ObjectDataBlob) == FilterImp.Match.No, base.Request.CellRequestBatchOption.Input.RequestHashesInsteadOfData, rawFragments: false, list);
				}
				bsnWaterline = queryChangesResult.UpdatedWaterline;
				num = queryChangesResult.ConsumedBsnUpTo;
			}
			else
			{
				ulong bsnConsumedUpTo;
				using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Verbose, "Graph.QueryWaterlines"))
				{
					base.Store.QueryWaterlines(out bsnWaterline, out bsnConsumedUpTo);
				}
				num = bsnConsumedUpTo;
			}
			checked
			{
				if (queryChangesResult == null || filterImp.FilterRequiresFullTraversal)
				{
					using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Verbose, "DE graph traversal"))
					{
						base.Request.GetMetrics<CellRequestConciseLoggingMetrics>(ensureExist: true).QueryChangesUsedGraphTraversal = true;
						ulong quotaRemaining = ((base.Request.Input.DataElementQuotaInBytes == 0) ? ulong.MaxValue : base.Request.Input.DataElementQuotaInBytes);
						List<DataElementId> dataElementsToFetch = new List<DataElementId>();
						Action<IEnumerable<DataElementGraphNode>, DepthFirstTraverser<DataElementGraphNode>, HashSet<CellNodeX>, bool> action = delegate(IEnumerable<DataElementGraphNode> iterator, DepthFirstTraverser<DataElementGraphNode> depthFirstTraverser3, HashSet<CellNodeX> cellIndexParentsOfResults, bool mustFullyIterate)
						{
							bool skipChildren = false;
							IEnumerator<DataElementGraphNode> enumerator6 = ((depthFirstTraverser3 == null) ? iterator.GetEnumerator() : null);
							while (true)
							{
								DataElementGraphNode dataElementGraphNode;
								if (enumerator6 != null)
								{
									if (!enumerator6.MoveNext())
									{
										return;
									}
									dataElementGraphNode = enumerator6.Current;
								}
								else
								{
									dataElementGraphNode = depthFirstTraverser3.Next(skipChildren);
									if (dataElementGraphNode == null)
									{
										return;
									}
								}
								skipChildren = false;
								if (conciseMetrics != null)
								{
									conciseMetrics.DataElementGraphNodeIterationCount++;
								}
								if (Flight.IsActive(3714))
								{
									if (quotaRemaining == 0 && partialResult && !mustFullyIterate)
									{
										return;
									}
								}
								else if (quotaRemaining == 0 && !mustFullyIterate)
								{
									return;
								}
								if (filterImp.IsFinished && !base.Request.Input.IncludeFilteredOutInKnowledge && !mustFullyIterate)
								{
									break;
								}
								if (cellIndexParentsOfResults != null && (_clientSerialNumberKnowledge == null || !_clientSerialNumberKnowledge.IsSerialNumberKnown(dataElementGraphNode.SerialNumber)))
								{
									CellNodeX cellNodeX = depthFirstTraverser3.Iterator.Path.OfType<CellNodeX>().FirstOrDefault();
									if (cellNodeX != null)
									{
										cellIndexParentsOfResults.Add(cellNodeX);
									}
								}
								if (filterImp.NodeMatchesFilter(dataElementGraphNode))
								{
									if (_clientSerialNumberKnowledge == null || !_clientSerialNumberKnowledge.IsSerialNumberKnown(dataElementGraphNode.SerialNumber))
									{
										if (dataElementGraphNode is DataElementNode dataElementNode)
										{
											bool flag10 = quotaRemaining >= dataElementNode.SerializedSize;
											bool flag11 = ((!Flight.IsActive(3714)) ? (!base.Request.Input.AllowFragments && (resultsDataElementCollection.Any() || dataElementsToFetch.Any())) : (!base.Request.Input.AllowFragments && resultsDataElementCollection.Count == 0 && dataElementsToFetch.Count == 0));
											if (flag10 || flag11)
											{
												quotaRemaining = Utils.SubtractMinZero(quotaRemaining, dataElementNode.SerializedSize);
												if (base.VerboseExEnabled)
												{
													Log.WriteTag(16848414u, ComponentId.CellStorageNew, Log.Level.VerboseEx, "Returning DE (explicit query): ID={0}", dataElementNode.Id.ToString());
												}
												dataElementsToFetch.Add(dataElementNode.Id.AsDataElementId);
											}
											else if (quotaRemaining != 0 && base.Request.Input.AllowFragments)
											{
												DataElementCollection fragments = base.Store.GetFragments(dataElementNode.Id, _clientSerialNumberKnowledge, quotaRemaining);
												resultsDataElementCollection.AddDataElements(fragments);
												foreach (DataElement item in fragments)
												{
													learnedSerialNumberKnowledge.AddSerialNumber(item.SerialNumber);
												}
												ulong b = fragments.Aggregate(0uL, (ulong acc, DataElement dataElement) => acc + dataElement.TotalObjectDataSize);
												quotaRemaining = Utils.SubtractMinZero(quotaRemaining, b);
												partialResult = true;
											}
											else
											{
												partialResult = true;
											}
											if (cellIndexParentsOfResults != null)
											{
												CellNodeX cellNodeX2 = depthFirstTraverser3.Iterator.Path.OfType<CellNodeX>().FirstOrDefault();
												if (cellNodeX2 != null)
												{
													cellIndexParentsOfResults.Add(cellNodeX2);
												}
											}
										}
										if (dataElementGraphNode is IndexNode indexNode)
										{
											storageIndexBuilder.AddEntry(indexNode.IndexEntries.Single());
											needToAddStorageIndexEntriesToKnowlege = true;
										}
									}
								}
								else
								{
									filteredAnythingOut = true;
									if (base.Request.Input.IncludeFilteredOutInKnowledge)
									{
										learnedSerialNumberKnowledge.AddSerialNumber(dataElementGraphNode.SerialNumber);
									}
								}
								if (!filterImp.ShouldTraverseToChildren(dataElementGraphNode))
								{
									skipChildren = true;
								}
							}
							filteredAnythingOut = true;
						};
						if (!flag6)
						{
							if (!filterImp.FilterRequiresFullTraversal && filterImp.MatchesDataElementIdSuperset != null)
							{
								IEnumerable<DataElementGraphNode> arg = from dataElementId in (IEnumerable<DataElementId>)filterImp.MatchesDataElementIdSuperset
									select base.Store.LoadNode(new DataElementGraphNodeId(dataElementId)) into x
									where x != null
									select x;
								filteredAnythingOut = true;
								action(arg, null, null, arg4: false);
							}
							else if (flag8)
							{
								GraphIterator<DataElementGraphNode> graphIterator = base.Graph.GetGraphIterator(null, iterateAllPaths: true);
								DepthFirstTraverser<DataElementGraphNode> traverser2 = new DepthFirstTraverser<DataElementGraphNode>(graphIterator);
								Stack<SerialNumberKnowledge.Builder> stack = new Stack<SerialNumberKnowledge.Builder>();
								Dictionary<CellNodeX, SerialNumberKnowledge.Builder> dict = new Dictionary<CellNodeX, SerialNumberKnowledge.Builder>();
								Action<DataElementGraphNode> onEnter = delegate(DataElementGraphNode node)
								{
									if (node is CellNodeX key)
									{
										SerialNumberKnowledge.Builder builder5 = new SerialNumberKnowledge.Builder();
										dict.Add(key, builder5);
										stack.Push(builder5);
									}
									else if (stack.Count > 0)
									{
										SerialNumberKnowledge.Builder builder6 = stack.Peek();
										builder6.AddSerialNumber(node.SerialNumber);
									}
									filterImp.OnTraversalEnter(traverser2);
								};
								Action<DataElementGraphNode> onExit = delegate(DataElementGraphNode node)
								{
									if (node is CellNodeX)
									{
										stack.Pop();
									}
									filterImp.OnTraversalExit(traverser2);
								};
								graphIterator.SetOnEnter(onEnter);
								graphIterator.SetOnExit(onExit);
								HashSet<CellNodeX> hashSet = new HashSet<CellNodeX>();
								action(traverser2, traverser2, hashSet, arg4: true);
								if (stack.Count > 0)
								{
									throw new ErrorExceptionTag(18994013u, ErrorValue.InternalImplementationFailure18, "Traversal not complete");
								}
								SerialNumberKnowledge.Builder builder3 = new SerialNumberKnowledge.Builder();
								builder3.Merge(_clientSerialNumberKnowledge);
								foreach (CellNodeX item2 in hashSet)
								{
									if (!dict.TryGetValue(item2, out var value3))
									{
										throw new ErrorExceptionTag(18994014u, ErrorValue.InternalImplementationFailure19);
									}
									SerialNumberKnowledge serialNumberKnowledge2 = (SerialNumberKnowledge)value3.FinishBuild();
									foreach (SerialNumberRange serialNumberRange in serialNumberKnowledge2.SerialNumberRanges)
									{
										builder3.RemoveSerialNumberRange(serialNumberRange);
									}
								}
								_clientSerialNumberKnowledge = (SerialNumberKnowledge)builder3.FinishBuild();
								serialNumberKnowledge = _clientSerialNumberKnowledge;
								foreach (CellNodeX item3 in hashSet)
								{
									DepthFirstTraverser<DataElementGraphNode> depthFirstTraverser = base.Graph.GetDepthFirstTraverser(item3, filterImp.FilterRequiresAllPathsDuringTraversal, delegate(DepthFirstTraverser<DataElementGraphNode> t)
									{
										filterImp.OnTraversalEnter(t);
									}, delegate(DepthFirstTraverser<DataElementGraphNode> t)
									{
										filterImp.OnTraversalExit(t);
									});
									action(depthFirstTraverser, depthFirstTraverser, null, arg4: false);
								}
							}
							else
							{
								DepthFirstTraverser<DataElementGraphNode> depthFirstTraverser2 = base.Graph.GetDepthFirstTraverser(null, filterImp.FilterRequiresAllPathsDuringTraversal, delegate(DepthFirstTraverser<DataElementGraphNode> t)
								{
									filterImp.OnTraversalEnter(t);
								}, delegate(DepthFirstTraverser<DataElementGraphNode> t)
								{
									filterImp.OnTraversalExit(t);
								});
								action(depthFirstTraverser2, depthFirstTraverser2, null, arg4: false);
							}
						}
						using (new LogScope(ComponentId.CellStorageNew, Log.Level.Verbose, "Batch requesting required DEs"))
						{
							IEnumerable<DataElement> enumerable = base.Store.QueryDataElementsById(dataElementsToFetch.Select((DataElementId x) => new DataElementGraphNodeId(x)), throwIfAnyNotFound: true);
							resultsDataElementCollection.AddDataElements(enumerable);
							foreach (DataElement item4 in enumerable)
							{
								learnedSerialNumberKnowledge.AddSerialNumber(item4.SerialNumber);
							}
						}
						if (partialResult)
						{
							num = null;
						}
					}
				}
				else
				{
					filteredAnythingOut |= queryChangesResult.AreChangesFiltered;
					using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Verbose, "Waterline query"))
					{
						partialResult = queryChangesResult.AreChangesIncomplete;
						if (queryChangesResult.QueriedDataElements != null)
						{
							foreach (DataElement queriedDataElement in queryChangesResult.QueriedDataElements)
							{
								if (queriedDataElement.IsEphemeral)
								{
									continue;
								}
								if (_clientSerialNumberKnowledge == null || (!_clientSerialNumberKnowledge.IsSerialNumberKnown(queriedDataElement.SerialNumber) && (queriedDataElement.OriginalRevisionSerialNumber == SerialNumber.Nil || !_clientSerialNumberKnowledge.IsSerialNumberKnown(queriedDataElement.OriginalRevisionSerialNumber))))
								{
									if (filterImp.DataElementMatchesFilter(queriedDataElement))
									{
										if (!queriedDataElement.OriginalRevisionSerialNumber.IsNil && _clientSerialNumberKnowledge != null && !_clientSerialNumberKnowledge.KnowsNothing)
										{
											CellRequestConciseLoggingMetrics metrics = base.Request.GetMetrics<CellRequestConciseLoggingMetrics>();
											if (metrics != null)
											{
												metrics.RefactoredDataDownloaded += queriedDataElement.SerializedSize;
												if (queriedDataElement is RevisionManifest && ((RevisionManifest)queriedDataElement).BaseRevisionId.IsNil)
												{
													metrics.RefactoredDataContainsInflectionPoint = true;
												}
											}
										}
										if (base.VerboseExEnabled)
										{
											Log.WriteTag(16848415u, ComponentId.CellStorageNew, Log.Level.VerboseEx, "Returning DE: ID={0}", queriedDataElement.Id.ToString());
										}
										resultsDataElementCollection.AddDataElement(queriedDataElement);
										if (!base.Request.Input.IncludeFilteredOutInKnowledge)
										{
											learnedSerialNumberKnowledge.AddSerialNumber(queriedDataElement.SerialNumber);
										}
									}
									else
									{
										if (base.VerboseExEnabled)
										{
											Log.WriteTag(16848416u, ComponentId.CellStorageNew, Log.Level.VerboseEx, "Skipping filtered out DE: ID={0}", queriedDataElement.Id.ToString());
										}
										filteredAnythingOut = true;
									}
									continue;
								}
								if (queriedDataElement is CellManifest cellManifest)
								{
									list.Add(cellManifest.CurrentRevisionId);
								}
								if (base.VerboseExEnabled)
								{
									if (!queriedDataElement.OriginalRevisionSerialNumber.IsNil && _clientSerialNumberKnowledge.IsSerialNumberKnown(queriedDataElement.OriginalRevisionSerialNumber))
									{
										Log.WriteTag(16848417u, ComponentId.CellStorageNew, Log.Level.VerboseEx, "Skipping refactored DE: ID={0} of size={1}", queriedDataElement.Id.ToString(), queriedDataElement.SerializedSize);
									}
									else
									{
										Log.WriteTag(16848418u, ComponentId.CellStorageNew, Log.Level.VerboseEx, "Skipping client-known DE: ID={0}", queriedDataElement.Id.ToString());
									}
								}
							}
						}
						if (!partialResult)
						{
							if (value > value2)
							{
								DataElementGraphOnStore.QueryChangesResult queryChangesResult2 = base.Store.QueryChanges(value2, _clientSerialNumberKnowledge, ulong.MaxValue, allowFragments: true, includeDataElements: false, includeIndexChanges: true, excludeLeafData: false, excludeOdbData: false, excludeHashedData: false);
								queryChangesResult = queryChangesResult2;
							}
							if (queryChangesResult.QueriedIndexEntries != null)
							{
								foreach (IndexEntry indexEntry in queryChangesResult.QueriedIndexEntries.IndexEntries)
								{
									bool flag9 = indexEntry.Edge.TargetNodeId.IsNil && indexEntry.SerialNumber == SerialNumber.Nil;
									if (!flag9 && indexEntry.SerialNumber.Guid != base.Store.TheMasterInfo.IndexKnowledgeGuid)
									{
										Log.WriteTag(16848419u, ComponentId.CellStorageNew, Log.Level.Error, "Store based index entry contains an invalid serial number guid component. IndexEntry={0}. Store is corrupt.", indexEntry.ToString());
										throw new ErrorExceptionTag(18994015u, ErrorValue.DataElementGraphCorruptStoreIndexInvalidSerialNumber);
									}
									if (flag9 || _clientSerialNumberKnowledge == null || !_clientSerialNumberKnowledge.IsSerialNumberKnown(indexEntry.SerialNumber))
									{
										if (filterImp.IndexEntryMatchesFilter(indexEntry))
										{
											if (base.VerboseExEnabled)
											{
												Log.WriteTag(16848448u, ComponentId.CellStorageNew, Log.Level.VerboseEx, "Returning IndexEntry: Entry={0}", indexEntry.ToString());
											}
											storageIndexBuilder.AddEntry(indexEntry);
											if (!base.Request.Input.IncludeFilteredOutInKnowledge && !flag9)
											{
												learnedSerialNumberKnowledge.AddSerialNumber(indexEntry.SerialNumber);
											}
										}
										else
										{
											if (base.VerboseExEnabled)
											{
												Log.WriteTag(16848449u, ComponentId.CellStorageNew, Log.Level.VerboseEx, "Skipping filtered out IndexEntry: Entry={0}", indexEntry.ToString());
											}
											filteredAnythingOut = true;
										}
									}
									else if (base.VerboseExEnabled)
									{
										Log.WriteTag(16848450u, ComponentId.CellStorageNew, Log.Level.VerboseEx, "Skipping client-known IndexEntry: Entry={0}", indexEntry.ToString());
									}
								}
							}
						}
					}
				}
				if (flag2 && filterDataElementPayLoadSize != null)
				{
					List<DataElementGraphNodeId> list2 = new List<DataElementGraphNodeId>();
					foreach (DataElement item5 in resultsDataElementCollection)
					{
						if (item5 is ObjectGroup { IsIncomplete: not false } objectGroup && (filterDataElementPayLoadSize.MatchesDataElementWithPayLoadSize(objectGroup.TotalStateSize) || (filterImpStoreSize != null && filterImpStoreSize.DataElementMatchesFilter(objectGroup))))
						{
							list2.Add(objectGroup.DataElementGraphNodeId);
						}
					}
					IEnumerable<DataElement> dataElements = base.Store.QueryDataElementsById(list2, throwIfAnyNotFound: true);
					resultsDataElementCollection.ReplaceDataElements(dataElements);
				}
				using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Verbose, "Optimizing Knowledge"))
				{
					if (base.Store.TheMasterInfo != null && num.HasValue && (base.Request.Input.IncludeFilteredOutInKnowledge || !filteredAnythingOut))
					{
						learnedSerialNumberKnowledge.AddSerialNumberRange(new SerialNumberRange(base.Store.TheMasterInfo.DataElementKnowledgeGuid, RangeSet.CreateFromFirstLast(0uL, num.Value)));
						builder2.SetWaterline(base.BlobWaterlineGuid, bsnWaterline);
						if (!partialResult)
						{
							learnedSerialNumberKnowledge.AddSerialNumberRange(new SerialNumberRange(base.Store.TheMasterInfo.IndexKnowledgeGuid, RangeSet.CreateFromFirstLast(0uL, num.Value)));
							builder2.SetWaterline(base.IndexWaterlineGuid, bsnWaterline);
						}
					}
				}
				if (base.Request.Input.Knowledge != null && base.Store.TheLineage != null)
				{
					Atom data = base.Request.Input.Knowledge.GetContainedKnowledge<OpaqueKnowledge>().GetData(base.Store.TheMasterInfo.GenerationKnowledgeGuid);
					if (data != null && data.Length > 0)
					{
						DataElementGraph.GenerationId generationId = CobaltSerializable.Deserialize<DataElementGraph.GenerationId>(data);
						Log.WriteTag(16848451u, ComponentId.CellStorageNew, Log.Level.Verbose, "Client supplied lineage generation id : UniqueId={0}, LineagePosition={1}", generationId.UniqueId, generationId.LineagePosition);
						DataElementGraph.Lineage.IsInLineageResult isInLineageResult = base.Store.TheLineage.IsInLineage(generationId);
						switch (isInLineageResult)
						{
						case DataElementGraph.Lineage.IsInLineageResult.InLineage:
							Log.WriteTag(16848452u, ComponentId.CellStorageNew, Log.Level.Verbose, "Client is in server's lineage. Continuing");
							break;
						case DataElementGraph.Lineage.IsInLineageResult.InThePastNotTracked:
							Log.WriteTag(16848453u, ComponentId.CellStorageNew, Log.Level.Verbose, "Client is old enough to have fallen off server's lineage. Continuing");
							break;
						case DataElementGraph.Lineage.IsInLineageResult.InTheFuture:
							Log.WriteTag(16848454u, ComponentId.CellStorageNew, Log.Level.Verbose, "Rollback detected: Client has a future generation that is not in the server's lineage. Returning BadKnowledge.");
							throw new ErrorExceptionTag(18994016u, ErrorValue.BadKnowledge, "LineageFuture");
						case DataElementGraph.Lineage.IsInLineageResult.InDifferentLineage:
							Log.WriteTag(16848455u, ComponentId.CellStorageNew, Log.Level.Verbose, "Rollback detected: Client is from a branched lineage. Returning BadKnowledge.");
							throw new ErrorExceptionTag(18994017u, ErrorValue.BadKnowledge, "LineageBranch");
						}
						if (queryChangesResult != null)
						{
							int num2 = ((queryChangesResult.QueriedIndexEntries != null) ? queryChangesResult.QueriedIndexEntries.Count : 0);
							int num3 = ((queryChangesResult.QueriedDataElements != null) ? queryChangesResult.QueriedDataElements.Count : 0);
							if (num2 == 0 && num3 == 0 && filterImp.MatchesEverything && base.Store.TheLineage.Current != null && base.Store.TheLineage.Current != generationId && isInLineageResult == DataElementGraph.Lineage.IsInLineageResult.InLineage && base.Graph.StorageManifest != null)
							{
								Log.WriteTag(16848456u, ComponentId.CellStorageNew, Log.Level.Verbose, "Detected a bad client waterline.");
								throw new ErrorExceptionTag(18994018u, ErrorValue.BadKnowledge, "LineageNCInconsistent");
							}
						}
					}
				}
				base.Request.Output = new QueryChangesRequest.OutputType();
				if (!partialResult)
				{
					Log.WriteTag(16848457u, ComponentId.CellStorageNew, Log.Level.Verbose, "Changes complete. Returning index entries");
					StorageIndex storageIndex = storageIndexBuilder.FinishBuild();
					resultsDataElementCollection.AddDataElement(storageIndex);
					base.Request.Output.StorageIndexId = storageIndex.Id;
					if (needToAddStorageIndexEntriesToKnowlege)
					{
						foreach (IndexEntry indexEntry2 in storageIndex.IndexEntries)
						{
							learnedSerialNumberKnowledge.AddSerialNumber(indexEntry2.SerialNumber);
						}
					}
					CellRequestConciseLoggingMetrics metrics2 = base.Request.GetMetrics<CellRequestConciseLoggingMetrics>();
					if (metrics2 != null)
					{
						metrics2.NoChanges = storageIndex.Count == 0;
					}
				}
				if (base.Request.Input.ContentPropertiesToReturn != null)
				{
					base.Request.Output.QueriedContentProperties = ImmutableList.ToImmutableList<ContentProperty>((IEnumerable<ContentProperty>)base.Store.GetContentProperties((IEnumerable<ContentPropertyNamespaceAndId>)base.Request.Input.ContentPropertiesToReturn));
				}
				if (serialNumberKnowledge != null)
				{
					learnedSerialNumberKnowledge.Merge(serialNumberKnowledge);
				}
				builder.AddContainedKnowledge(learnedSerialNumberKnowledge.FinishBuild());
				builder.AddContainedKnowledge(builder2.FinishBuild());
				if (base.Store.TheMasterInfo != null)
				{
					OpaqueKnowledge.Builder builder4 = new OpaqueKnowledge.Builder();
					builder4.SetData(base.Store.TheMasterInfo.GenerationKnowledgeGuid, (base.Store.TheLineage != null && base.Store.TheLineage.Current != null) ? CobaltSerializable.Serialize(base.Store.TheLineage.Current) : null);
					builder.AddContainedKnowledge(builder4.FinishBuild());
				}
				StorageManifest storageManifest = resultsDataElementCollection.OfType<StorageManifest>().FirstOrDefault();
				if (storageManifest != null)
				{
					base.TheCellStorageMetrics.LastObservedSchemaId = storageManifest.SchemaId;
				}
				if (base.Request.CellRequestBatchOption.Input.RequestHashesInsteadOfData)
				{
					base.Request.CellRequestBatchOption.Output.ResponseDataElementCollection.AddDataElements(resultsDataElementCollection.Select((DataElement dataElement) => dataElement.ExcludeHashedData(base.Request.CellRequestBatchOption.Input.HashingScheme)));
				}
				else if (!base.Request.CellRequestBatchOption.Input.ReturnDataElementHashes)
				{
					base.Request.CellRequestBatchOption.Output.ResponseDataElementCollection.AddDataElements(resultsDataElementCollection.Select((DataElement dataElement) => dataElement.StripHashes()));
				}
				else
				{
					base.Request.CellRequestBatchOption.Output.ResponseDataElementCollection.AddDataElements(resultsDataElementCollection);
				}
				if (base.Store.TheExtendedCoherencyInfo != null)
				{
					if (!partialResult)
					{
						foreach (RevisionId item6 in list)
						{
							RevisionId id = item6;
							if (!base.Store.CoherentRevisions.All((Tuple<CellId, RevisionId> x) => x.Item2 != id))
							{
								base.Request.RequestOptions.Option<WssCellRequestOption>().Output.HaveOnlyDemotionChanges = true;
								break;
							}
						}
					}
					if (base.Store.TheExtendedCoherencyInfo.CreationBsn.HasValue)
					{
						ulong num4 = value2;
						ulong? creationBsn = base.Store.TheExtendedCoherencyInfo.CreationBsn;
						if (num4 >= creationBsn.GetValueOrDefault() && creationBsn.HasValue && base.Store.CoherentRevisions.Any())
						{
							base.Request.RequestOptions.Option<WssCellRequestOption>().Output.HaveOnlyDemotionChanges = true;
						}
					}
				}
				if (base.Request.CellRequestBatchOption.Input.ReturnVersionIdKnowledge)
				{
					builder.AddContainedKnowledge(new VersionTokenKnowledge(new BsnVersionToken(base.Store.CurrentStoreBsn)));
				}
				base.Request.Output.LearnedKnowledge = builder.FinishBuild();
				base.Request.Output.IsPartialResult = partialResult;
				base.Request.SetCompletedSuccessfully();
				Log.WriteTag(16848458u, ComponentId.CellStorageNew, Log.Level.Verbose, "Learned Knowledge: {0}", base.Request.Output.LearnedKnowledge);
			}
		}

		private static bool DoesFilterTreeContainCellScope(Filter filter)
		{
			if (filter == null)
			{
				return false;
			}
			if (filter is FilterCellHierarchy)
			{
				return true;
			}
			if (filter is FilterCustom filterCustom && (filterCustom.CustomFilterId == FilterCustom.RootCellFilter || filterCustom.CustomFilterId == FilterCustom.RootCellAndFirstChildCellFilter))
			{
				return true;
			}
			return filter.Children.Any(DoesFilterTreeContainCellScope);
		}
	}

	private class QueryTotalDataElementSizeRequestHandler : RequestHandler<QueryTotalDataElementSizeRequest>
	{
		public QueryTotalDataElementSizeRequestHandler(QueryTotalDataElementSizeRequest request, CellDataElementGraphBasedProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			base.Request.Output = new QueryTotalDataElementSizeRequest.OutputType
			{
				TotalSize = base.Graph.GetDepthFirstTraverser().Aggregate(0uL, (ulong acc, DataElementGraphNode x) => checked(acc + x.SerializedSize))
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	private class AllocateExtendedGuidRangeRequestHandler : RequestHandler<AllocateExtendedGuidRangeRequest>
	{
		public AllocateExtendedGuidRangeRequestHandler(AllocateExtendedGuidRangeRequest request, CellDataElementGraphBasedProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			if (!base.TheConfig.SupportExtendedGuidAllocations)
			{
				throw new ErrorExceptionTag(18994019u, ErrorValue.RequestNotSupported);
			}
			bool allowWrite = !base.Request.Input.OpportunisticallyReserve;
			DataElementGraphStoreInBlobs.UpdateImpl updateImpl = (DataElementGraphStoreInBlobs.UpdateImpl)base.Store.CreateUpdateTransaction();
			updateImpl.IdCompressionInfo.AllocateExtendedGuidRange(Math.Min(base.Request.Input.RequestedIdCount, base.TheConfig.MaxAllocationsPerAllocRequest), base.TheConfig.MinAllocationsPerAllocRequest, base.TheConfig.MaxGuidAllocations, allowWrite, base.Request.Input.OpportunisticallyReserve, out var allocatedRange, out var wroteToStore);
			base.Request.Output = new AllocateExtendedGuidRangeRequest.OutputType
			{
				GuidComponent = allocatedRange.Guid,
				IntegerRange = allocatedRange.IntegerRange
			};
			if (wroteToStore)
			{
				updateImpl.Commit();
			}
			base.Request.SetCompletedSuccessfully();
		}
	}

	private class QueryDiagnosticStorageDumpRequestHandler : RequestHandler<QueryDiagnosticStorageDumpRequest>
	{
		public QueryDiagnosticStorageDumpRequestHandler(QueryDiagnosticStorageDumpRequest request, CellDataElementGraphBasedProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			HostBlobStore underlyingHostBlobStore = base.Store.BxStore.UnderlyingHostBlobStore;
			if (underlyingHostBlobStore == null || !base.TheConfig.SupportExtendedGuidAllocations)
			{
				throw new ErrorExceptionTag(18994048u, ErrorValue.RequestNotSupported);
			}
			if (base.Request.Input.DumpFormatId != QueryDiagnosticStorageDumpRequest.HostBlobStoreFormatId && base.Request.Input.DumpFormatId != QueryDiagnosticStorageDumpRequest.HostBlobStoreWithMultiSessionFormatId)
			{
				throw new ErrorExceptionTag(18994049u, ErrorValue.RequestNotSupported);
			}
			if (base.Request.Input.CoherencyId != 0 && base.Request.Input.CoherencyId != underlyingHostBlobStore.CurrentStoreBsn)
			{
				Log.WriteTag(16848459u, ComponentId.CoherencyFailure, Log.Level.Info, "Request input Coherency ID does not match Store BSN; returning coherency failure.");
				throw new ErrorExceptionTag(18998684u, ErrorValue.CoherencyFailure);
			}
			base.Request.Output = new QueryDiagnosticStorageDumpRequest.OutputType();
			HostBlobStoreDump.Serialize(underlyingHostBlobStore, base.Request.Input.StartPoint, base.Request.Input.Quota, base.Request.Input.DumpFormatId == QueryDiagnosticStorageDumpRequest.HostBlobStoreWithMultiSessionFormatId, out var serializedData, out var updatedWaterline, out var isIncomplete);
			base.Request.Output.Dump = serializedData;
			base.Request.Output.NextStartPoint = updatedWaterline;
			base.Request.Output.IsPartialResult = isIncomplete;
			base.Request.Output.CoherencyId = underlyingHostBlobStore.CurrentStoreBsn;
			base.Request.SetCompletedSuccessfully();
		}
	}

	private class QueryDiagnosticInfoHandler : RequestHandler<QueryDiagnosticInfoRequest>
	{
		public QueryDiagnosticInfoHandler(QueryDiagnosticInfoRequest request, CellDataElementGraphBasedProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			if (base.Request.Input.DiagnosticInfoId != QueryDiagnosticInfoRequest.QueryBlackBloxId)
			{
				throw new ErrorExceptionTag(19141383u, ErrorValue.RequestNotSupported);
			}
			BlackBoxQuery blackBoxQuery = new BlackBoxQuery();
			base.Store.BxStore.Reader.ExecuteQuery(blackBoxQuery);
			BlackBox blackBox = blackBoxQuery.BlackBox;
			base.Request.Output = new QueryDiagnosticInfoRequest.OutputType
			{
				DiagnosticInfo = CobaltSerializable.Serialize(blackBox)
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	private class GetCollabVectorClockHandler : RequestHandler<GetCollabVectorClockRequest>
	{
		public GetCollabVectorClockHandler(GetCollabVectorClockRequest request, CellDataElementGraphBasedProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			base.Request.Output = new GetCollabVectorClockRequest.OutputType
			{
				CollabVectorClock = base.Store.TheCollabVectorClock
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	private class QueryExpectedAccessRequestHandler : RequestHandler<QueryExpectedAccessRequest>
	{
		public QueryExpectedAccessRequestHandler(QueryExpectedAccessRequest request, CellDataElementGraphBasedProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			ExpectedAccessQuery expectedAccessQuery = new ExpectedAccessQuery();
			base.Store.BxStore.Reader.ExecuteQuery(expectedAccessQuery);
			base.Request.Output = new QueryExpectedAccessRequest.OutputType
			{
				ErrorExpectedOnRead = expectedAccessQuery.ExpectedStoreAccess.Read,
				ErrorExpectedOnWrite = expectedAccessQuery.ExpectedStoreAccess.Write,
				ErrorExpectedOnReviewWrite = expectedAccessQuery.ExpectedStoreAccess.ReviewWrite
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	public static CellStorageProcessor2 Create(CellStorageStore cellStorageStore, HostMetadataStore metadataStore)
	{
		CellStorageMetrics metrics = new CellStorageMetrics();
		return new CellStorageProcessor2(DataElementGraphRequestProcessorInput.Create(cellStorageStore.TheBxStore, cellStorageStore.TheConfig), cellStorageStore.PartitionId, metrics);
	}

	public CellStorageProcessor2(DataElementGraphRequestProcessorInput dataElementGraphRequestProcessorInput, FilePartitionId? targetFilePartitionId, CellStorageMetrics metrics)
		: base(dataElementGraphRequestProcessorInput, targetFilePartitionId, metrics)
	{
	}

	public override bool HandlesRequest(Request request)
	{
		if (request.RequestCategory == RequestCategory.Cell)
		{
			if (base.TargetPartitionId.HasValue)
			{
				FilePartitionId partitionId = request.PartitionId;
				FilePartitionId? targetPartitionId = base.TargetPartitionId;
				return partitionId == targetPartitionId;
			}
			return true;
		}
		return false;
	}

	protected override void OnExecuteRequest(Request request)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorageNew, Log.Level.Info, "CellStorageProcessor.OnExecuteRequest Executing {0}", request.GetType().Name))
		{
			try
			{
				if (request.ResponseDataElementCollection.TrackingGroupIds && request.RequestBatch.LastRequestIdTracker != null)
				{
					request.ResponseDataElementCollection.CurrentGroupId = request.RequestBatch.LastRequestIdTracker.GetGroupForRequest(request);
				}
				if (request is QueryChangesRequest request2)
				{
					new QueryChangesRequestHandler(request2, this).ExecuteRequest();
				}
				else if (request is PutChangesRequest request3)
				{
					new PutChangesRequestHandler(request3, this, null).ExecuteRequest();
				}
				else if (request is QueryTotalDataElementSizeRequest request4)
				{
					new QueryTotalDataElementSizeRequestHandler(request4, this).ExecuteRequest();
				}
				else if (request is AllocateExtendedGuidRangeRequest request5)
				{
					new AllocateExtendedGuidRangeRequestHandler(request5, this).ExecuteRequest();
				}
				else if (request is QueryDiagnosticStorageDumpRequest request6)
				{
					new QueryDiagnosticStorageDumpRequestHandler(request6, this).ExecuteRequest();
				}
				else if (request is QueryDiagnosticInfoRequest request7)
				{
					new QueryDiagnosticInfoHandler(request7, this).ExecuteRequest();
				}
				else if (request is GetCollabVectorClockRequest request8)
				{
					new GetCollabVectorClockHandler(request8, this).ExecuteRequest();
				}
				else if (request is QueryExpectedAccessRequest request9)
				{
					new QueryExpectedAccessRequestHandler(request9, this).ExecuteRequest();
				}
			}
			finally
			{
				if (request.ResponseDataElementCollection.TrackingGroupIds && request.RequestBatch.LastRequestIdTracker != null)
				{
					request.ResponseDataElementCollection.CurrentGroupId = uint.MaxValue;
				}
			}
		}
	}
}
