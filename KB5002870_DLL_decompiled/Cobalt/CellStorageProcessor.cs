using System;
using System.Collections;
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

namespace Cobalt;

public sealed class CellStorageProcessor : DataElementGraphStorageBasedProcessor
{
	private class HandlePutChanges : RequestHandler<PutChangesRequest>
	{
		private DataElementCollection _dataElementsForPut;

		private SerialNumberKnowledge.Builder _serialKnowledgeReturn;

		private StorageIndex _storageIndexWithChanges;

		private StorageIndex _storageIndexExpected;

		private readonly HostMetadataStore _metadataStore;

		private static readonly ArrayGuid MrtStoreWaterlineSalt = new ArrayGuid("46DE661D-5AA7-4b17-8B97-3520BB89F0AA");

		public HandlePutChanges(CellStorageStore cellStorageStore, PutChangesRequest request, HostMetadataStore metadataStore)
			: base(request, cellStorageStore)
		{
			_metadataStore = metadataStore;
		}

		private DataElement GetMissingDataElement(DataElementId dataElementId, DataElementCollection fromDataElements, bool nullIfNotFound, ICollection<DataElementId> missingDataElements)
		{
			DataElement dataElement = fromDataElements.GetDataElement<DataElement>(dataElementId, nullIfNotFound);
			if (dataElement == null)
			{
				DataElementGraph.DataElementNode dataElementNode = base.Graph.FindDataElementNode(dataElementId, DataElementGraph.DeLoadSource.FromDec);
				if (dataElementNode != null)
				{
					dataElement = dataElementNode.TheDataElement;
				}
			}
			missingDataElements.Add(dataElementId);
			return dataElement;
		}

		private void ApplyChanges(StorageIndex storageIndexWithChanges, DataElementCollection dataElementsForChange, StorageIndex.Builder appliedStorageIndexBuilder, TransactionContext transactionContext, out ImmutableList<DataElementId> dataElementsAdded)
		{
			dataElementsAdded = null;
			using (new LogScope(ComponentId.CellStorage, Log.Level.Verbose, "Applying changes to graph"))
			{
				try
				{
					bool flag;
					do
					{
						flag = false;
						foreach (IndexEntry indexEntry in storageIndexWithChanges.IndexEntries)
						{
							ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
							DataElementGraph.IndexNode indexNode = base.Graph.FindIndexNode(indexEntry.IndexNodeId);
							if (indexNode.RefCount == 0 || indexNode.ChildId == indexEntry.Edge.TargetNodeId)
							{
								continue;
							}
							DataElementGraph.DataElementNode dataElementNode = base.Graph.FindDataElementNode(indexNode.Child, DataElementGraph.DeLoadSource.FromDec);
							if (base.Graph.IsExtendedCoherencyUpdate && indexNode.IndexNodeId.IndexNodeType == IndexNodeType.CellId)
							{
								DataElementGraph.DataElementNode dataElementNode2 = base.Graph.FindDataElementNode(indexNode.Child, DataElementGraph.DeLoadSource.FromDec);
								RevisionId item = ((dataElementNode2 != null) ? ((CellManifest)dataElementNode2.TheDataElement).CurrentRevisionId : RevisionId.Nil);
								if (base.Graph.ExtendedCoherencyMode == ExtendedCoherencyMode.NormalExtendedCoherency)
								{
									base.Graph.TheExtendedCoherencyInfo.CoherentRevisions.Add(new Tuple<CellId, RevisionId>(indexNode.IndexNodeId.AsCellId(), item));
								}
							}
							if (!indexEntry.Edge.TargetNodeId.IsNil)
							{
								List<DataElementId> dataElementsForChangeAddedToGraph = new List<DataElementId>();
								DepthFirstTraverser<DataElementGraph.Node> depthFirstTraverser = base.Graph.GetDepthFirstTraverser(base.Graph.FindOrAddDataElementNode(indexEntry.Edge.TargetNodeId.AsDataElementId, DataElementGraph.DeLoadSource.FromDec, (DataElementId dataElementId) => GetMissingDataElement(dataElementId, dataElementsForChange, nullIfNotFound: true, dataElementsForChangeAddedToGraph)), iterateAllPaths: false, invalidTopologyOk: true, unresolvedReferencesOk: false, null, null, (DataElementId dataElementId) => GetMissingDataElement(dataElementId, dataElementsForChange, nullIfNotFound: true, dataElementsForChangeAddedToGraph), dataElementsForChange.Count);
								while (depthFirstTraverser.Next() != null)
								{
								}
								dataElementsAdded = ImmutableList.CreateRange<DataElementId>((IEnumerable<DataElementId>)dataElementsForChangeAddedToGraph);
							}
							base.Graph.UpdateIndex(indexNode, base.Graph.FindOrAddDataElementNode(indexEntry.Edge.TargetNodeId.AsDataElementId, DataElementGraph.DeLoadSource.FromDec, (DataElementId dataElementId) => dataElementsForChange.GetDataElement<DataElement>(dataElementId, nullIfNotFound: true)), _storageIndexExpected, _dataElementsForPut, base.Request.Input.ImplyNullExpectedIfNoMapping, base.TheConfig.IgnoreRevisionManifestIndexUpdateCoherency, checkOnly: false);
							flag = true;
							appliedStorageIndexBuilder?.AddEntry(new IndexEntry(indexNode.Edge, indexNode.IndexNodeType));
							if (dataElementNode != null)
							{
								DepthFirstTraverser<DataElementGraph.Node> depthFirstTraverser2 = base.Graph.GetDepthFirstTraverser(dataElementNode, iterateAllPaths: false, invalidTopologyOk: true, unresolvedReferencesOk: true);
								while (depthFirstTraverser2.Next() != null)
								{
								}
							}
						}
					}
					while (flag);
				}
				catch (ErrorException ex)
				{
					throw new ErrorExceptionTag(18993923u, CheckForCoherencyFailureOverNotFound(ex.Error), ex);
				}
				if (base.Graph.CheckForNullRevisionMappings())
				{
					throw new ErrorExceptionTag(18993924u, ErrorValue.ReferencedRevisionNotFound);
				}
			}
		}

		private void RefactorRevision(DataElementGraph.RevisionIndexNode revision, DataElementGraph.RevisionIndexNode revisionKeepInChain, CellRequestConciseLoggingMetrics metrics = null)
		{
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			ulong num = 0uL;
			bool isOneNoteSectionGraph = revision.ContainingGraph.IsOneNoteSectionGraph;
			RevisionBuildStrategy revisionBuildStrategy = RevisionBuildStrategy.Chain;
			if (isOneNoteSectionGraph)
			{
				revisionBuildStrategy |= RevisionBuildStrategy.OneNoteSpecialCasing;
			}
			SerialNumber originalSerialNumber = revision.TheRevisionManifestNode.TheRevisionManifest.OriginalRevisionSerialNumber;
			if (originalSerialNumber.IsNil)
			{
				originalSerialNumber = revision.TheRevisionManifestNode.TheRevisionManifest.SerialNumber;
			}
			DataElementGraph.RevisionBuilder revisionBuilder = new DataElementGraph.RevisionBuilder(base.Graph, revision.RevisionId, revisionKeepInChain, originalSerialNumber, revisionBuildStrategy);
			Dictionary<RootId, ObjectId> dictionary = new Dictionary<RootId, ObjectId>();
			Dictionary<ObjectId, List<ObjectStateInObjectGroup>> dictionary2 = new Dictionary<ObjectId, List<ObjectStateInObjectGroup>>();
			ObjectId objectId = ObjectId.Nil;
			DataElementGraph.RevisionIndexNode revisionIndexNode = revision;
			bool flag = false;
			checked
			{
				while (revisionIndexNode != null)
				{
					ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
					if (revisionIndexNode == revisionKeepInChain)
					{
						flag = true;
					}
					DataElementGraph.RevisionManifestNode theRevisionManifestNode = revisionIndexNode.TheRevisionManifestNode;
					num += theRevisionManifestNode.SerializedSize;
					foreach (RootAndObjectId rootObjectId in theRevisionManifestNode.TheRevisionManifest.RootObjectIds)
					{
						if (isOneNoteSectionGraph && rootObjectId.RootId == CellStorageUsageConstants.OneNoteEncryptionKeyRootId)
						{
							if (theRevisionManifestNode.DependencyRevisionId != RevisionId.Nil)
							{
								continue;
							}
							objectId = rootObjectId.ObjectId;
							revisionBuilder.AddRoot(rootObjectId.RootId, rootObjectId.ObjectId);
						}
						if (!dictionary.ContainsKey(rootObjectId.RootId))
						{
							dictionary.Add(rootObjectId.RootId, rootObjectId.ObjectId);
							if (!flag && !revisionBuilder.HaveAddedRoot(rootObjectId.RootId))
							{
								revisionBuilder.AddRoot(rootObjectId.RootId, rootObjectId.ObjectId);
							}
						}
					}
					foreach (DataElementGraph.ObjectGroupNode objectGroupNode in theRevisionManifestNode.ObjectGroupNodes)
					{
						ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
						num += objectGroupNode.SerializedSize;
						ObjectGroup theObjectGroup = objectGroupNode.TheObjectGroup;
						Enumerator<ObjectStateInObjectGroup> enumerator3 = theObjectGroup.ObjectStates.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								ObjectStateInObjectGroup current3 = enumerator3.Current;
								ObjectStateInObjectGroup objState = current3;
								if (current3 is ObjectStateOdbData objectStateOdbData)
								{
									num += base.Graph.FindDataElementNode<DataElementGraph.ObjectDataBlobNode>(objectStateOdbData.OdbId, DataElementGraph.DeLoadSource.FromDec).SerializedSize;
								}
								if (isOneNoteSectionGraph && objectId != ObjectId.Nil && objState.ObjectId == objectId && objState.ChangeFrequency != ObjectChangeFrequency.Solo)
								{
									objState = new ObjectStateInlinedData(objState.ObjectId, objState.PartitionId, ObjectChangeFrequency.Solo, objState.ObjectRefs, objState.CellRefs, ((ObjectStateInlinedData)objState).Data);
								}
								if (!dictionary2.ContainsKey(objState.ObjectId))
								{
									dictionary2.Add(objState.ObjectId, new List<ObjectStateInObjectGroup>());
								}
								if (dictionary2[objState.ObjectId].Find((ObjectStateInObjectGroup child) => child.PartitionId == objState.PartitionId) == null)
								{
									dictionary2[objState.ObjectId].Add(objState);
									if (!flag && !revisionBuilder.HaveAddedObject(objState.ObjectPartitionId))
									{
										revisionBuilder.AddNewObjectState(objState, (theRevisionManifestNode.ObjectGroupNodes.Count() == 1) ? null : objectGroupNode, knownRooted: false);
									}
								}
							}
						}
						finally
						{
							((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
						}
					}
					revisionIndexNode = theRevisionManifestNode.DependencyRevisionIndexNode;
				}
				DataElementGraph.RevisionObjectTraverser revisionObjectTraverser = new DataElementGraph.RevisionObjectTraverser(dictionary, dictionary2);
				ObjectStateInObjectGroup objectStateInObjectGroup;
				while ((objectStateInObjectGroup = revisionObjectTraverser.Next()) != null)
				{
					if (revisionBuilder.PendingObjects.ContainsKey(objectStateInObjectGroup.ObjectId))
					{
						revisionBuilder.MarkObjectAsReferenced(objectStateInObjectGroup.ObjectPartitionId);
					}
				}
				DataElementGraph.RevisionIndexNode revisionIndexNode2 = revisionBuilder.FinishBuild();
				if (metrics == null)
				{
					return;
				}
				try
				{
					ulong num2 = 0uL;
					metrics.ChainOptimizeDataRewritten = revisionIndexNode2.TheRevisionManifestNode.SerializedSize;
					foreach (DataElementGraph.ObjectGroupNode objectGroupNode2 in revisionIndexNode2.TheRevisionManifestNode.ObjectGroupNodes)
					{
						metrics.ChainOptimizeDataRewritten += objectGroupNode2.TheDataElement.SerializedSize;
						foreach (ObjectStateInObjectGroup item in ((IEnumerable<ObjectStateInObjectGroup>)objectGroupNode2.TheObjectGroup.ObjectStates).Where((ObjectStateInObjectGroup os) => os is ObjectStateOdbData))
						{
							num2 += base.Graph.FindDataElementNode<DataElementGraph.ObjectDataBlobNode>(((ObjectStateOdbData)item).OdbId, DataElementGraph.DeLoadSource.FromDec).SerializedSize;
						}
					}
					if (num >= metrics.ChainOptimizeDataRewritten + num2)
					{
						metrics.ChainOptimizeDataOptimized = num - (metrics.ChainOptimizeDataRewritten + num2);
					}
					else
					{
						Log.WriteTag(7406745u, ComponentId.CellStorage, Log.Level.Error, "Unexpected: ChainOptimizeDataRewritten > sizePreOptimized + sizeOdbsReused during inflection point creation.");
					}
				}
				catch (Exception ex)
				{
					Log.WriteTag(7406746u, ComponentId.CellStorage, Log.Level.Error, "Exception occurred in RefactorRevision metrics update. Continuing. Exception: {0}", ex);
				}
			}
		}

		private void AnalyzeGraphForInflectionPoint()
		{
			using (new LogScope(ComponentId.CellStorage, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "AnalyzeGraphForInflectionPoint"))
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				DepthFirstTraverser<DataElementGraph.Node> depthFirstTraverser = base.Graph.GetDepthFirstTraverser();
				List<DataElementGraph.RevisionIndexNode> list = new List<DataElementGraph.RevisionIndexNode>();
				DataElementGraph.Node node;
				while ((node = depthFirstTraverser.Next()) != null)
				{
					ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
					if (node is DataElementGraph.CellIndexNode)
					{
						break;
					}
				}
				if (node != null)
				{
					do
					{
						ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
						DepthFirstTraverser<DataElementGraph.Node> depthFirstTraverser2 = base.Graph.GetDepthFirstTraverser(node);
						depthFirstTraverser2.Next();
						DataElementGraph.Node node2;
						while ((node2 = depthFirstTraverser2.Next()) != null && !(node2 is DataElementGraph.CellIndexNode))
						{
						}
						if (node2 != null)
						{
							do
							{
								DepthFirstTraverser<DataElementGraph.Node> depthFirstTraverser3 = base.Graph.GetDepthFirstTraverser(node2);
								depthFirstTraverser3.Next();
								DataElementGraph.Node node3;
								while ((node3 = depthFirstTraverser3.Next()) != null)
								{
									if (node3 is DataElementGraph.RevisionIndexNode revisionIndexNode)
									{
										if (_storageIndexWithChanges.ContainsEntriesFor(revisionIndexNode.NodeId))
										{
											list.Add(revisionIndexNode);
										}
										break;
									}
								}
								while ((node2 = depthFirstTraverser2.Next(skipChildren: true)) != null && !(node2 is DataElementGraph.CellIndexNode))
								{
								}
							}
							while (node2 != null);
						}
						node = depthFirstTraverser.Next(skipChildren: true);
					}
					while (node != null);
				}
				CellRequestConciseLoggingMetrics metrics = base.Request.GetMetrics<CellRequestConciseLoggingMetrics>();
				if (metrics != null)
				{
					metrics.AnalyzeInflectionPointInMilliseconds = Convert.ToUInt64(stopwatch.ElapsedMilliseconds);
				}
				foreach (DataElementGraph.RevisionIndexNode item in list)
				{
					ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
					int num = 0;
					for (DataElementGraph.RevisionIndexNode revisionIndexNode2 = item; revisionIndexNode2 != null; revisionIndexNode2 = revisionIndexNode2.TheRevisionManifestNode.DependencyRevisionIndexNode)
					{
						if (revisionIndexNode2.IsPinnedRevision)
						{
							num = checked(num + 1);
							if (num > base.TheConfig.PinnedRevisionLengthBeforeInflection && revisionIndexNode2.TheRevisionManifestNode.DependencyRevisionIndexNode != null)
							{
								CreateInflectionPoint(revisionIndexNode2, metrics);
								break;
							}
						}
					}
					Log.WriteTag(7406747u, ComponentId.CellStorage, Log.Level.Verbose, "Head revision {0}: Number pinned revisions = {1}", item.RevisionId, num);
				}
			}
		}

		private void CreateInflectionPoint(DataElementGraph.RevisionIndexNode revision, CellRequestConciseLoggingMetrics metrics)
		{
			//IL_0506: Unknown result type (might be due to invalid IL or missing references)
			//IL_050b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0594: Unknown result type (might be due to invalid IL or missing references)
			//IL_0599: Unknown result type (might be due to invalid IL or missing references)
			//IL_0902: Unknown result type (might be due to invalid IL or missing references)
			//IL_0907: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				try
				{
					using (new LogScope(ComponentId.CellStorage, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "CreateInflectionPoint for revision: {0}", revision.RevisionId))
					{
						Stopwatch stopwatch = new Stopwatch();
						stopwatch.Start();
						Stack<DataElementGraph.RevisionIndexNode> stack = new Stack<DataElementGraph.RevisionIndexNode>();
						ulong num = 0uL;
						for (DataElementGraph.RevisionIndexNode revisionIndexNode = revision; revisionIndexNode != null; revisionIndexNode = revisionIndexNode.TheRevisionManifestNode.DependencyRevisionIndexNode)
						{
							num += revisionIndexNode.TheRevisionManifestNode.SerializedSize;
							foreach (DataElementGraph.ObjectGroupNode objectGroupNode in revisionIndexNode.TheRevisionManifestNode.ObjectGroupNodes)
							{
								num += objectGroupNode.TheDataElement.SerializedSize;
								foreach (ObjectStateInObjectGroup item in ((IEnumerable<ObjectStateInObjectGroup>)objectGroupNode.TheObjectGroup.ObjectStates).Where((ObjectStateInObjectGroup os) => os is ObjectStateOdbData))
								{
									num += base.Graph.FindDataElementNode<DataElementGraph.ObjectDataBlobNode>(((ObjectStateOdbData)item).OdbId, DataElementGraph.DeLoadSource.FromDec).SerializedSize;
								}
							}
							stack.Push(revisionIndexNode);
						}
						if (stack.Count < base.TheConfig.MinimumRevisionsForInflection)
						{
							Log.WriteTag(7406748u, ComponentId.CellStorage, Log.Level.Verbose, "Not creating inflection point as chain length of {0} does not exceed minimum of {1}", stack.Count, base.TheConfig.MinimumRevisionsForInflection);
							return;
						}
						Log.WriteTag(7406749u, ComponentId.CellStorage, Log.Level.Verbose, "Creating inflection point at Revision: {0} with SN {1}. # revisions being inverted = {2}", revision.RevisionId, revision.SerialNumber, stack.Count - 1);
						Log.WriteTag(7406750u, ComponentId.CellStorage, Log.Level.Verbose, "Pre inflection point chain: {0}", stack.Aggregate("", (string text, DataElementGraph.RevisionIndexNode rev) => string.Concat(text, rev.RevisionId, "  ")));
						Dictionary<ObjectId, IList<ObjectStateInObjectGroup>> dictionary = new Dictionary<ObjectId, IList<ObjectStateInObjectGroup>>();
						Dictionary<ObjectId, IList<ObjectStateInObjectGroup>> dictionary2 = new Dictionary<ObjectId, IList<ObjectStateInObjectGroup>>();
						Dictionary<ObjectId, List<ExtendedGuid>> dictionary3 = new Dictionary<ObjectId, List<ExtendedGuid>>();
						Dictionary<RootId, ObjectId> dictionary4 = new Dictionary<RootId, ObjectId>();
						Dictionary<RootId, ObjectId> dictionary5 = new Dictionary<RootId, ObjectId>();
						DataElementGraph.RevisionIndexNode revisionIndexNode2 = null;
						List<ObjectStateInObjectGroup> list = new List<ObjectStateInObjectGroup>();
						List<DataElementGraph.RevisionBuilder> list2 = new List<DataElementGraph.RevisionBuilder>();
						DataElementGraph.RevisionIndexNode revisionIndexNode3 = null;
						while (stack.Count > 0)
						{
							ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
							revisionIndexNode3 = stack.Pop();
							foreach (RootAndObjectId rootObjectId in revisionIndexNode3.TheRevisionManifestNode.TheRevisionManifest.RootObjectIds)
							{
								ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
								ObjectId objectId = (dictionary4.ContainsKey(rootObjectId.RootId) ? dictionary4[rootObjectId.RootId] : ObjectId.Nil);
								if (objectId != ObjectId.Nil)
								{
									if (rootObjectId.RootId == CellStorageUsageConstants.OneNoteEncryptionKeyRootId)
									{
										continue;
									}
									try
									{
										dictionary3[objectId].Remove(rootObjectId.RootId.Value);
									}
									catch (Exception)
									{
										throw new ErrorExceptionTag(18993925u, ErrorValue.InvalidRevisionTopology);
									}
								}
								if (rootObjectId.ObjectId != ObjectId.Nil)
								{
									if (!dictionary3.ContainsKey(rootObjectId.ObjectId))
									{
										dictionary3.Add(rootObjectId.ObjectId, new List<ExtendedGuid>());
									}
									dictionary3[rootObjectId.ObjectId].Add(rootObjectId.RootId.Value);
								}
								if (!dictionary4.ContainsKey(rootObjectId.RootId))
								{
									dictionary4.Add(rootObjectId.RootId, rootObjectId.ObjectId);
								}
								else
								{
									dictionary4[rootObjectId.RootId] = rootObjectId.ObjectId;
								}
							}
							foreach (ObjectStateInObjectGroup item2 in revisionIndexNode3.TheRevisionManifestNode.ObjectGroupNodes.SelectMany((DataElementGraph.ObjectGroupNode og) => (IEnumerable<ObjectStateInObjectGroup>)og.TheObjectGroup.ObjectStates))
							{
								ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
								ObjectStateInObjectGroup objState = item2;
								if (!dictionary.ContainsKey(objState.ObjectId))
								{
									if (!dictionary3.ContainsKey(objState.ObjectId))
									{
										dictionary3.Add(objState.ObjectId, new List<ExtendedGuid>());
									}
									dictionary.Add(objState.ObjectId, new List<ObjectStateInObjectGroup>());
								}
								ObjectStateInObjectGroup objectStateInObjectGroup = dictionary[objState.ObjectId].FirstOrDefault((ObjectStateInObjectGroup obj) => obj.PartitionId == objState.PartitionId);
								if (objectStateInObjectGroup == null && dictionary2.ContainsKey(objState.ObjectId))
								{
									objectStateInObjectGroup = dictionary2[objState.ObjectId].FirstOrDefault((ObjectStateInObjectGroup obj) => obj.PartitionId == objState.PartitionId);
								}
								if (objState.PartitionId == PartitionId.Default)
								{
									ImmutableList<ObjectId> val = ((objectStateInObjectGroup == null) ? ImmutableList<ObjectId>.Empty : objectStateInObjectGroup.ObjectRefs);
									ImmutableList<ObjectId> objectRefs = objState.ObjectRefs;
									Enumerator<ObjectId> enumerator5 = objectRefs.GetEnumerator();
									try
									{
										while (enumerator5.MoveNext())
										{
											ObjectId current5 = enumerator5.Current;
											if (!val.Contains(current5))
											{
												if (!dictionary3.ContainsKey(current5))
												{
													dictionary3.Add(current5, new List<ExtendedGuid>());
												}
												List<ExtendedGuid> list3 = dictionary3[current5];
												if (!list3.Contains(objState.ObjectId.Value))
												{
													list3.Add(objState.ObjectId.Value);
												}
											}
										}
									}
									finally
									{
										((IDisposable)enumerator5/*cast due to .constrained prefix*/).Dispose();
									}
									enumerator5 = val.GetEnumerator();
									try
									{
										while (enumerator5.MoveNext())
										{
											ObjectId current6 = enumerator5.Current;
											if (!objectRefs.Contains(current6))
											{
												dictionary3[current6].Remove(objState.ObjectId.Value);
											}
										}
									}
									finally
									{
										((IDisposable)enumerator5/*cast due to .constrained prefix*/).Dispose();
									}
								}
								dictionary[objState.ObjectId].Add(objState);
								if (objectStateInObjectGroup == null)
								{
									continue;
								}
								dictionary[objState.ObjectId].Remove(objectStateInObjectGroup);
								if (dictionary2.ContainsKey(objState.ObjectId) && !list.Any((ObjectStateInObjectGroup obj) => obj.ObjectPartitionId == objState.ObjectPartitionId))
								{
									list.Add(dictionary2[objState.ObjectId].First((ObjectStateInObjectGroup os) => os.ObjectPartitionId == objState.ObjectPartitionId));
								}
							}
							if (!revisionIndexNode3.IsPinnedRevision)
							{
								continue;
							}
							if (revisionIndexNode2 != null)
							{
								RevisionBuildStrategy revisionBuildStrategy = RevisionBuildStrategy.Chain;
								if (revision.ContainingGraph.IsOneNoteSectionGraph)
								{
									revisionBuildStrategy |= RevisionBuildStrategy.OneNoteSpecialCasing;
								}
								Log.WriteTag(7406751u, ComponentId.CellStorage, Log.Level.Verbose, "Inverting {0} to be based on {1}", revisionIndexNode2.RevisionId, revisionIndexNode3.RevisionId);
								SerialNumber serialNumber = revisionIndexNode2.TheRevisionManifestNode.TheRevisionManifest.OriginalRevisionSerialNumber;
								if (serialNumber == SerialNumber.Nil)
								{
									serialNumber = revisionIndexNode2.TheRevisionManifestNode.TheRevisionManifest.SerialNumber;
								}
								DataElementGraph.RevisionBuilder revisionBuilder = new DataElementGraph.RevisionBuilder(base.Graph, revisionIndexNode2.RevisionId, revisionIndexNode3, serialNumber, revisionBuildStrategy);
								foreach (KeyValuePair<RootId, ObjectId> item3 in dictionary4)
								{
									ObjectId objectId2 = (dictionary5.ContainsKey(item3.Key) ? dictionary5[item3.Key] : ObjectId.Nil);
									if (objectId2 == ObjectId.Nil)
									{
										revisionBuilder.AddRoot(item3.Key, ObjectId.Nil);
									}
									else if (item3.Value != objectId2 || item3.Key == CellStorageUsageConstants.OneNoteEncryptionKeyRootId)
									{
										revisionBuilder.AddRoot(item3.Key, objectId2);
									}
								}
								foreach (ObjectStateInObjectGroup item4 in list)
								{
									revisionBuilder.AddNewObjectState(item4, null, knownRooted: true);
								}
								List<ObjectId> list4;
								do
								{
									ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
									list4 = (from keyvalue in dictionary3
										where keyvalue.Value.Count == 0
										select keyvalue.Key).ToList();
									foreach (ObjectId item5 in list4)
									{
										ObjectId orphanId = item5;
										IList<ObjectStateInObjectGroup> list5 = (dictionary.ContainsKey(orphanId) ? dictionary[orphanId] : dictionary2[orphanId]);
										foreach (ObjectStateInObjectGroup item6 in list5)
										{
											Enumerator<ObjectId> enumerator5 = item6.ObjectRefs.GetEnumerator();
											try
											{
												while (enumerator5.MoveNext())
												{
													ObjectId current11 = enumerator5.Current;
													dictionary3[current11].Remove(item6.ObjectId.Value);
												}
											}
											finally
											{
												((IDisposable)enumerator5/*cast due to .constrained prefix*/).Dispose();
											}
										}
										if (dictionary2.ContainsKey(orphanId))
										{
											if (list.All((ObjectStateInObjectGroup os) => os.ObjectId != orphanId))
											{
												foreach (ObjectStateInObjectGroup item7 in dictionary2[orphanId])
												{
													revisionBuilder.AddNewObjectState(item7, null, knownRooted: true);
												}
											}
											dictionary2.Remove(orphanId);
										}
										dictionary.Remove(orphanId);
										dictionary3.Remove(orphanId);
									}
								}
								while (list4.Count != 0);
								list2.Add(revisionBuilder);
							}
							revisionIndexNode2 = revisionIndexNode3;
							dictionary5 = new Dictionary<RootId, ObjectId>(dictionary4);
							foreach (KeyValuePair<ObjectId, IList<ObjectStateInObjectGroup>> item8 in dictionary)
							{
								if (dictionary2.ContainsKey(item8.Key))
								{
									dictionary2[item8.Key] = item8.Value;
								}
								else
								{
									dictionary2.Add(item8.Key, item8.Value);
								}
							}
							dictionary = new Dictionary<ObjectId, IList<ObjectStateInObjectGroup>>();
							list = new List<ObjectStateInObjectGroup>();
						}
						List<DataElementGraph.RevisionIndexNode> list6 = new List<DataElementGraph.RevisionIndexNode>();
						RefactorRevision(revisionIndexNode3, null);
						if (revisionIndexNode3 == null)
						{
							throw new ErrorExceptionTag(18993926u, ErrorValue.InternalImplementationFailure41);
						}
						list6.Add(revisionIndexNode3);
						ulong num2 = 0uL;
						ulong num3 = revisionIndexNode3.TheRevisionManifestNode.SerializedSize;
						foreach (DataElementGraph.ObjectGroupNode objectGroupNode2 in revisionIndexNode3.TheRevisionManifestNode.ObjectGroupNodes)
						{
							ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
							num3 += objectGroupNode2.TheDataElement.SerializedSize;
							foreach (ObjectStateInObjectGroup item9 in ((IEnumerable<ObjectStateInObjectGroup>)objectGroupNode2.TheObjectGroup.ObjectStates).Where((ObjectStateInObjectGroup os) => os is ObjectStateOdbData))
							{
								num2 += base.Graph.FindDataElementNode<DataElementGraph.ObjectDataBlobNode>(((ObjectStateOdbData)item9).OdbId, DataElementGraph.DeLoadSource.FromDec).SerializedSize;
							}
						}
						ulong num4 = 0uL;
						foreach (DataElementGraph.RevisionBuilder item10 in list2)
						{
							DataElementGraph.RevisionIndexNode revisionIndexNode4 = item10.FinishBuild();
							list6.Add(revisionIndexNode4);
							num4 += revisionIndexNode4.TheRevisionManifestNode.SerializedSize;
							num4 = revisionIndexNode4.TheRevisionManifestNode.ObjectGroupNodes.Aggregate(num4, (ulong num5, DataElementGraph.ObjectGroupNode objectGroup) => num5 + objectGroup.TheDataElement.SerializedSize);
						}
						if (metrics != null)
						{
							metrics.InflectionPointDataRewritten = num3 + num4;
							if (num4 <= num)
							{
								metrics.InflectionPointDataOptimized = num - (num3 + num2);
							}
							else
							{
								Log.WriteTag(7406752u, ComponentId.CellStorage, Log.Level.Error, "Unexpected: sizeInflectedData > sizePreOptimized during inflection point creation.");
							}
							metrics.InflectionPointDurationInMilliseconds = Convert.ToUInt64(stopwatch.ElapsedMilliseconds);
						}
						try
						{
							foreach (DataElementGraph.RevisionIndexNode item11 in list6)
							{
								VerifyObjectGraphForRevision(item11);
							}
						}
						catch (Exception e)
						{
							if (HostServices.Current.IsInternalHostException(e))
							{
								throw;
							}
							Log.WriteTag(7406753u, ComponentId.CellStorage, Log.Level.Error, "Missing object in reflected revision after creating inflection point at revision {0}", revision.RevisionId);
							throw new ErrorExceptionTag(18993927u, ErrorValue.InvalidObject);
						}
						Log.WriteTag(7406754u, ComponentId.CellStorage, Log.Level.Verbose, "Inflection Point created. Size of rewritten data: " + (num3 + num4));
					}
				}
				catch (KeyNotFoundException ex2)
				{
					Log.WriteTag(7406755u, ComponentId.CellStorage, Log.Level.Error, "KeyNotFound in CreateInflectionPoint. Message: {0}, Stack: {1}, TargetSite: {2}", ex2.Message, ex2.StackTrace, ex2.TargetSite);
					throw new ErrorExceptionTag(18993928u, ErrorValue.InvalidRevisionTopology);
				}
			}
		}

		private void VerifyObjectGraphForRevision(DataElementGraph.RevisionIndexNode revision)
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			Dictionary<RootId, ObjectId> dictionary = new Dictionary<RootId, ObjectId>();
			Dictionary<ObjectId, List<ObjectStateInObjectGroup>> dictionary2 = new Dictionary<ObjectId, List<ObjectStateInObjectGroup>>();
			while (revision != null)
			{
				ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
				DataElementGraph.RevisionManifestNode theRevisionManifestNode = revision.TheRevisionManifestNode;
				foreach (RootAndObjectId rootObjectId in theRevisionManifestNode.TheRevisionManifest.RootObjectIds)
				{
					if (!(theRevisionManifestNode.TheRevisionManifest.BaseRevisionId != RevisionId.Nil) || !(rootObjectId.RootId == CellStorageUsageConstants.OneNoteEncryptionKeyRootId))
					{
						if (!dictionary.ContainsKey(rootObjectId.RootId))
						{
							dictionary.Add(rootObjectId.RootId, rootObjectId.ObjectId);
						}
						else if (rootObjectId.ObjectId == ObjectId.Nil)
						{
							dictionary.Remove(rootObjectId.RootId);
						}
					}
				}
				foreach (DataElementGraph.ObjectGroupNode objectGroupNode in theRevisionManifestNode.ObjectGroupNodes)
				{
					Enumerator<ObjectStateInObjectGroup> enumerator3 = objectGroupNode.TheObjectGroup.ObjectStates.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							ObjectStateInObjectGroup current3 = enumerator3.Current;
							ObjectStateInObjectGroup obj = current3;
							if (!dictionary2.ContainsKey(current3.ObjectId))
							{
								dictionary2.Add(current3.ObjectId, new List<ObjectStateInObjectGroup>());
							}
							if (dictionary2[current3.ObjectId].Find((ObjectStateInObjectGroup child) => child.PartitionId == obj.PartitionId) == null)
							{
								dictionary2[obj.ObjectId].Add(obj);
							}
						}
					}
					finally
					{
						((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
					}
				}
				revision = theRevisionManifestNode.DependencyRevisionIndexNode;
			}
			DataElementGraph.RevisionObjectTraverser revisionObjectTraverser = new DataElementGraph.RevisionObjectTraverser(dictionary, dictionary2);
			while (revisionObjectTraverser.Next() != null)
			{
			}
		}

		protected override TransactionContext OnGetTransactionContextForGraph()
		{
			TransactionContext currentTransactionContext = GetCurrentTransactionContext(base.Request);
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
				Log.WriteTag(7406784u, ComponentId.CellStorage, Log.Level.Error, "RequestNewVersionBeCreated threw exception. Ignoring and continuing the PutChangesRequest. Exception: {0}", ex);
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
				_dataElementsForPut = base.Request.CellRequestBatchOption.Input.RequestDataElementCollection;
				_storageIndexWithChanges = (base.Request.Input.StorageIndexId.IsNil ? StorageIndex.Empty : _dataElementsForPut.GetDataElement<StorageIndex>(base.Request.Input.StorageIndexId));
				_storageIndexExpected = null;
				if (!base.Request.Input.StorageIndexIdExpected.IsNil)
				{
					_storageIndexExpected = _dataElementsForPut.GetDataElement<StorageIndex>(base.Request.Input.StorageIndexIdExpected);
				}
				if (base.VerboseEnabled)
				{
					Log.WriteTag(7406785u, ComponentId.CellStorage, Log.Level.Verbose, "Client Knowledge: {0}", (base.Request.Input.ClientKnowledge != null) ? base.Request.Input.ClientKnowledge.ToString() : "No knowledge");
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
					Log.WriteTag(7406786u, ComponentId.CellStorage, Log.Level.Verbose, "Flags={0}", stringBuilder.ToString());
				}
				try
				{
					ulong value = ulong.MaxValue;
					if (base.Request.Input.ClientKnowledge != null && !base.Request.Input.ClientKnowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.IndexWaterlineGuid, out value))
					{
						value = ulong.MaxValue;
					}
					base.Graph.GetRevisionIdOfDefaultRootCell(out var _, out var rootRevisionId);
					RevisionId revisionOfDefaultRootCellFromStorageIndexMerge = base.Graph.GetRevisionOfDefaultRootCellFromStorageIndexMerge(_storageIndexWithChanges, _dataElementsForPut);
					RevisionId revisionId = RevisionId.Nil;
					bool flag = false;
					if (base.Graph.RootNode != null && _storageIndexWithChanges != null && _storageIndexExpected != null && _storageIndexWithChanges.RootEdge.HasValue && _storageIndexExpected.RootEdge.HasValue && base.Graph.RootNode.ChildId == _storageIndexExpected.RootEdge.Value.TargetNodeId)
					{
						revisionId = rootRevisionId;
						flag = true;
					}
					if (!flag)
					{
						revisionId = base.Graph.GetRevisionOfDefaultRootCellFromStorageIndexMerge(_storageIndexExpected, _dataElementsForPut);
					}
					Log.WriteTag(25450141u, ComponentId.CellStorage, Log.Level.Info, "PutChangesCoherency: CurrentRevision={0}, ExpectedRevision={1}, PutRevision={2}, StoreBsn={3}, ClientBsn={4}{5}", rootRevisionId, revisionId, revisionOfDefaultRootCellFromStorageIndexMerge, base.Graph.CurrentStoreBsn, (value < ulong.MaxValue) ? value.ToString() : "<not provided>", flag ? " [ClientReplacedStorageManifest]" : "");
				}
				catch (Exception exception)
				{
					Log.WriteTag(25450142u, ComponentId.CellStorage, exception, Log.Level.Critical, logStackTrace: false, "OnExecute", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CellStorage.cs", 1488);
				}
				if (base.Request.Input.ClientKnowledge != null)
				{
					if (!base.Request.Input.ClientKnowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.BlobWaterlineGuid, out var value2))
					{
						value2 = ulong.MaxValue;
					}
					if (!base.Request.Input.ClientKnowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.IndexWaterlineGuid, out var value3))
					{
						value3 = ulong.MaxValue;
					}
					if (value2 != ulong.MaxValue && value3 != ulong.MaxValue && (value2 > base.Graph.CurrentStoreBsn || value3 > base.Graph.CurrentStoreBsn))
					{
						Log.WriteTag(7406787u, ComponentId.CellStorage, Log.Level.Verbose, "Rollback detected: Client has a 'future' waterline of {0} compared to the store's {1}. Resetting waterline to 0", value2, base.Graph.CurrentStoreBsn);
						throw new ErrorExceptionTag(18993929u, ErrorValue.BadKnowledge);
					}
				}
				if (base.Request.Input.StorageIndexId.IsNil && base.Request.Input.PutChangesType != PutChangesRequest.Type.Partial)
				{
					Log.WriteTag(7406788u, ComponentId.CellStorage, Log.Level.Verbose, "No storage index supplied for non-partial PutChanges");
					throw new ErrorExceptionTag(18998660u, ErrorValue.RequestArgumentsInvalid);
				}
				TransactionContext currentTransactionContext = GetCurrentTransactionContext(base.Request);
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
				LockId? lockId = base.Request.Input.LockId;
				VersioningBehavior versioningBehavior2 = versioningBehavior;
				StoreUpdateOptions options = new StoreUpdateOptions(currentTransactionContext, requiredExistingEtag, lockId, lockRequest, null, versioningBehavior2);
				base.Graph.StartUpdateTransaction(base.Request.Input.ExtendedCoherencyUpdate ? ExtendedCoherencyMode.NormalExtendedCoherency : ExtendedCoherencyMode.None, options, base.Request.CoreRequestBatchOption.Input.UserAgent);
				AddBlackBoxRecordsToGraphStore(base.Graph);
				if (!base.Request.CellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed.IsNil)
				{
					base.Graph.CommitOpportunisticExtendedGuidRange(base.Request.CellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed);
				}
				if (!base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent.IsEmpty)
				{
					Log.WriteTag(7406789u, ComponentId.CellStorage, Log.Level.Verbose, "TransferredExtendedGuidRange: Guid={0} Integer Start={1}", base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent, base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeIntegerRangeStart);
					base.Graph.TryTransferExtendedGuidRange(base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent, base.Request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeIntegerRangeStart);
				}
				ExtendedGuid.Allocator allocator = PushExtendedGuidAllocator.Current ?? new ExtendedGuid.Allocator(synchronize: false);
				base.Graph.StartUpdateTransactionExtendedGuidAllocator();
				pushExtendedGuidAllocator.Allocator = base.Graph.ExtendedGuidAllocator;
				if (base.Request.Input.PutChangesType == PutChangesRequest.Type.Single && base.Request.RequestDataElementCollection.Any((DataElement de) => de is DataElementFragment || de is BinaryDataElementFragment))
				{
					Log.WriteTag(7406790u, ComponentId.CellStorage, Log.Level.Verbose, "Assembling fragments in Single request");
					FragmentAssemblingDataElementCollectionWithBinarySupport fragmentAssemblingDataElementCollectionWithBinarySupport = new FragmentAssemblingDataElementCollectionWithBinarySupport();
					fragmentAssemblingDataElementCollectionWithBinarySupport.AddDataElements(base.Request.RequestDataElementCollection);
					fragmentAssemblingDataElementCollectionWithBinarySupport.AssembleFragments();
					_dataElementsForPut = fragmentAssemblingDataElementCollectionWithBinarySupport;
				}
				if (currentTransactionContext == TransactionContext.Normal && base.Request.Input.PutChangesType == PutChangesRequest.Type.LastPartial && base.MrtStore != null)
				{
					using (new LogScope(ComponentId.CellStorage, Log.Level.Verbose, "Request is LAST PARTIAL. Extracting MRT DEs from temporary MRT store for PutChanges"))
					{
						using (new PushGlobalGuidTable(base.Graph.TheIdCompressionInfo.GuidTable))
						{
							BlobStore.ChangesQuery changesQuery = new BlobStore.ChangesQuery();
							base.MrtStore.Reader.ExecuteQuery(changesQuery);
							FragmentAssemblingDataElementCollectionWithBinarySupport fragmentAssemblingDataElementCollectionWithBinarySupport2 = new FragmentAssemblingDataElementCollectionWithBinarySupport();
							foreach (BlobStore.Blob queriedBlob in changesQuery.QueriedBlobs)
							{
								DataElement dataElement = DataElement.DataElementFromBlob(queriedBlob.Data, nullIfNotDataElement: true);
								if (dataElement != null)
								{
									fragmentAssemblingDataElementCollectionWithBinarySupport2.Add(dataElement);
								}
							}
							fragmentAssemblingDataElementCollectionWithBinarySupport2.AddDataElements(base.Request.CellRequestBatchOption.Input.RequestDataElementCollection);
							fragmentAssemblingDataElementCollectionWithBinarySupport2.AssembleFragments();
							_dataElementsForPut = fragmentAssemblingDataElementCollectionWithBinarySupport2;
						}
					}
				}
				if (base.Graph.CellSchemaId == ArrayGuid.Empty)
				{
					bool flag2 = false;
					foreach (DataElement item2 in _dataElementsForPut)
					{
						if (item2 is StorageManifest storageManifest)
						{
							flag2 |= storageManifest.SchemaId != GenericFda.SchemaId;
							break;
						}
						if (item2 is ObjectDataBlob)
						{
							flag2 = true;
						}
						if (item2 is ObjectGroup objectGroup)
						{
							flag2 |= ((IEnumerable)objectGroup.ObjectStates).OfType<ObjectStateOdbData>().Any() || ((IEnumerable<ObjectStateInObjectGroup>)objectGroup.ObjectStates).Any((ObjectStateInObjectGroup x) => ((IEnumerable<CellId>)x.CellRefs).Any());
						}
						if (flag2)
						{
							break;
						}
					}
					base.Graph.NonGenericFdaSchemaUpdate = flag2;
				}
				else
				{
					base.Graph.NonGenericFdaSchemaUpdate = base.Graph.CellSchemaId != GenericFda.SchemaId;
				}
				if (base.Request.Input.CheckForIdReuse)
				{
					using (new LogScope(ComponentId.CellStorage, Log.Level.VerboseEx, "Checking incoming data elements for immutability inconsistencies"))
					{
						foreach (DataElement item3 in _dataElementsForPut)
						{
							DataElementGraph.DataElementNode dataElementNode = base.Graph.FindDataElementNode(item3.Id, DataElementGraph.DeLoadSource.FromDec, nullIfNotFound: true);
							if (dataElementNode != null)
							{
								bool flag3 = false;
								if (item3.Type == dataElementNode.Type && (DebugFlag.IsActive(35019) || dataElementNode.Crc32Checksum == 0 || item3.ComputeCrc32Checksum() == dataElementNode.Crc32Checksum) && ((IEnumerable<DataElementId>)item3.DataElementReferences).OrderBy((DataElementId de) => de).SequenceEqual(((IEnumerable<DataElementId>)dataElementNode.ChildDataElements).OrderBy((DataElementId de) => de)) && ((IEnumerable<IndexNodeId>)item3.IndexNodeReferences).OrderBy((IndexNodeId key) => key).SequenceEqual(((IEnumerable<IndexNodeId>)dataElementNode.ChildIndexNodes).OrderBy((IndexNodeId key) => key)))
								{
									flag3 = true;
								}
								if (!flag3)
								{
									Log.WriteTag(7406791u, ComponentId.CellStorage, Log.Level.Error, "Client roll back detected. DataElementId {0} collision.", item3.Id);
									throw new ErrorExceptionTag(18998661u, ErrorValue.ExtendedGuidCollision);
								}
							}
						}
					}
				}
				CellRequestConciseLoggingMetrics metrics = base.Request.GetMetrics<CellRequestConciseLoggingMetrics>();
				if (metrics != null)
				{
					metrics.WasPartialRequest = !base.Request.Input.StorageIndexIdExpected.IsNil && (_storageIndexExpected == null || !_storageIndexExpected.RootEdge.HasValue || !_storageIndexExpected.RootEdge.Value.TargetNodeId.IsNil);
				}
				StorageIndex.Builder builder = new StorageIndex.Builder(DataElementId.New(allocator), SerialNumber.New());
				ApplyChanges(_storageIndexWithChanges, _dataElementsForPut, builder, currentTransactionContext, out var dataElementsAdded);
				StorageIndex appliedStorageIndex = builder.FinishBuild();
				foreach (IndexEntry item4 in _storageIndexWithChanges.IndexEntries.Where((IndexEntry e) => !appliedStorageIndex.ContainsEntriesFor(e.Edge.SourceNodeId)))
				{
					ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
					DataElementGraph.IndexNode indexNode = base.Graph.FindIndexNode(item4.IndexNodeId);
					if (base.Request.Input.RequireStorageMappingsRooted && indexNode.RefCount == 0)
					{
						Log.WriteTag(7406792u, ComponentId.CoherencyFailure, Log.Level.Verbose, "Client requested RequireStorageMappingsRooted. Found unrooted mappings, throwing coherency failure");
						throw new ErrorExceptionTag(18998662u, new Error(ErrorValue.CoherencyFailure)
						{
							ChainedError = new Error(ErrorValue.UnrootedStorageMapping)
						});
					}
					if (!base.Request.Input.CoherencyCheckOnlyAppliedIndexEntries && item4.IndexNodeType != IndexNodeType.RevisionId)
					{
						base.Graph.UpdateIndex(indexNode, base.Graph.FindDataElementNode(item4.Edge.TargetNodeId.AsDataElementId, DataElementGraph.DeLoadSource.FromDec, nullIfNotFound: true), _storageIndexExpected, _dataElementsForPut, base.Request.Input.ImplyNullExpectedIfNoMapping, base.TheConfig.IgnoreRevisionManifestIndexUpdateCoherency, checkOnly: true);
					}
				}
				CollabVectorClock collabVectorClockUpdates = base.Request.CellRequestBatchOption.Input.CollabVectorClockUpdates;
				if (collabVectorClockUpdates != null && collabVectorClockUpdates.Any())
				{
					foreach (ClockData item5 in collabVectorClockUpdates)
					{
						item5.LastModified = DateTime.UtcNow;
						base.Graph.TheCollabVectorClock.Add(item5);
					}
					base.Graph.TheCollabVectorClock.MaxCapacity = base.TheConfig.CollabVectorClockMaxCapacity;
					base.Graph.TheCollabVectorClock.TrimItemsToMaxCapacity();
				}
				if (base.TheConfig.OptimizeRevisionDependencyChainsThreshold > 0 && !base.Request.CoreRequestBatchOption.Input.UserAgent.Is14Wac)
				{
					List<DataElementGraph.RevisionIndexNode> list = base.Graph.LoadedIndexNodes.OfType<DataElementGraph.RevisionIndexNode>().ToList();
					foreach (DataElementGraph.RevisionIndexNode item6 in list)
					{
						ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
						if (item6.RefCount == 0 || !item6.IsPinnedRevision)
						{
							continue;
						}
						int num = 0;
						DataElementGraph.RevisionIndexNode revisionIndexNode = null;
						DataElementGraph.RevisionIndexDependencyTraverser revisionIndexDependencyTraverser = new DataElementGraph.RevisionIndexDependencyTraverser(item6, base.Graph);
						revisionIndexDependencyTraverser.Next();
						DataElementGraph.RevisionIndexNode revisionIndexNode2;
						while ((revisionIndexNode2 = revisionIndexDependencyTraverser.Next()) != null)
						{
							if (revisionIndexNode2.IsPinnedRevision)
							{
								revisionIndexNode = revisionIndexNode2;
								break;
							}
							num++;
						}
						bool flag4 = false;
						if (base.Request.RequestOptions.HasOption<DiagnosticRequestOption>())
						{
							flag4 = base.Request.RequestOptions.Option<DiagnosticRequestOption>().Input.ForceRevisionChainOptimization ?? false;
						}
						if (num < base.TheConfig.OptimizeRevisionDependencyChainsThreshold + base.TheConfig.OptimizeRevisionDependencyChainsHead && (num <= 0 || !flag4))
						{
							continue;
						}
						bool flag5 = HostServices.Current.IsHostTooBusyForNoninteractiveWork();
						if (!flag5 || flag4)
						{
							DataElementGraph.RevisionIndexNode revisionIndexNode3 = item6;
							if (!flag4)
							{
								for (int num2 = 0; num2 < base.TheConfig.OptimizeRevisionDependencyChainsHead; num2++)
								{
									revisionIndexNode3 = revisionIndexNode3.TheRevisionManifestNode.DependencyRevisionIndexNode;
								}
							}
							else
							{
								base.Request.RequestOptions.Option<DiagnosticRequestOption>().Output.ForcedOptimizationOccurred = true;
							}
							Log.WriteTag(7406793u, ComponentId.CellStorage, Log.Level.Verbose, "Refactoring from revision {0}({1}) to {2}({3}) ({4})", revisionIndexNode3.RevisionId, revisionIndexNode3.SerialNumber, revisionIndexNode?.RevisionId ?? RevisionId.Nil, revisionIndexNode?.SerialNumber ?? SerialNumber.Nil, flag4 ? "forced" : "unforced");
							RefactorRevision(revisionIndexNode3, revisionIndexNode, base.Request.GetMetrics<CellRequestConciseLoggingMetrics>());
						}
						if (flag5)
						{
							Log.WriteTag(25817611u, ComponentId.CellStorage, Log.Level.Warning, "RefactorRevision() {5}throttled due to high Farm CPU or DB usage (between revision {0}({1}) and {2}({3}) ({4}))", item6.RevisionId, item6.SerialNumber, revisionIndexNode?.RevisionId ?? RevisionId.Nil, revisionIndexNode?.SerialNumber ?? SerialNumber.Nil, flag4 ? "forced" : "unforced", flag4 ? "maybe should have been, but wasn't " : "");
						}
					}
				}
				HashSet<DataElementGraph.Node> hashSet = new HashSet<DataElementGraph.Node>();
				DepthFirstTraverser<DataElementGraph.Node> depthFirstTraverser = base.Graph.GetDepthFirstTraverser();
				DataElementGraph.Node item;
				while ((item = depthFirstTraverser.Next()) != null)
				{
					hashSet.Add(item);
				}
				if (currentTransactionContext != TransactionContext.MultiSession)
				{
					base.Graph.RemoveUnrootedNodes(hashSet);
				}
				base.Graph.CheckForRevisionCycles();
				if (base.TheConfig.PinnedRevisionLengthBeforeInflection > 0 && (base.Graph.IsOneNoteSectionGraph || base.Graph.CellSchemaId.Equals(CellStorageUsageConstants.OneNoteSimulatorCellSchemaId)) && !base.Request.CoreRequestBatchOption.Input.UserAgent.Is14Wac)
				{
					if (!HostServices.Current.IsHostTooBusyForNoninteractiveWork())
					{
						AnalyzeGraphForInflectionPoint();
					}
					else
					{
						Log.WriteTag(25817612u, ComponentId.CellStorage, Log.Level.Warning, "Not running AnalyzeGraphForInflectionPoint() due to high Farm CPU or DB usage");
					}
				}
				ulong value4 = 0uL;
				ulong value5 = 0uL;
				if (base.Request.Input.ClientKnowledge != null)
				{
					base.Request.Input.ClientKnowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.BlobWaterlineGuid, out value4);
					base.Request.Input.ClientKnowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(base.IndexWaterlineGuid, out value5);
				}
				if (currentTransactionContext == TransactionContext.MultiSession)
				{
					using (new LogScope(ComponentId.CellStorage, Log.Level.Verbose, "Request is PARTIAL and it is a multi-session update transaction. Writing multi-session data elements to the store."))
					{
						foreach (DataElement item7 in _dataElementsForPut)
						{
							if (!(item7 is StorageIndex))
							{
								base.Graph.FindOrAddDataElementNode(item7.Id, DataElementGraph.DeLoadSource.FromDec, (DataElementId dataElementId) => _dataElementsForPut.GetDataElement<DataElement>(dataElementId));
							}
						}
					}
				}
				if (base.Request.Input.ExpectedFinalDataHash != null && base.Request.Input.PutChangesType != PutChangesRequest.Type.Partial && base.TheConfig.ComputeDataHashes && base.Graph.CellSchemaId == GenericFda.SchemaId && base.Request.Input.ExpectedFinalDataHash.Type == FileHash.HashType.AggregatedXorHash)
				{
					Stopwatch stopwatch2 = new Stopwatch();
					DataHashingMetrics dataHashingMetrics = new DataHashingMetrics();
					stopwatch.Start();
					GenericFda genericFda = new GenericFda(base.Graph, new GenericFda.Config
					{
						ComputeDataHashes = true
					});
					genericFda.Refresh(onlyIfFirstTime: false, allowSchemaChange: false, refreshDataElementGraph: false);
					bool success;
					byte[] dataHashForCommittedGraph = genericFda.GetContentStream().GetDataHashForCommittedGraph(out success, DataHashComputeOption.RecomputeIfLoadedOrUnhashed, dataHashingMetrics);
					stopwatch2.Stop();
					Log.WriteTag(7443264u, ComponentId.FileHashing, Log.Level.Verbose, "File Hash Validation: succeed={4}, {0}msec, {1} hashes computed, {2} blobs read, {3} bytes read", stopwatch2.ElapsedMilliseconds, dataHashingMetrics.DataHashesComputed, dataHashingMetrics.BlobsRead, dataHashingMetrics.BlobBytesRead, success.ToString());
					if (!success || !dataHashForCommittedGraph.SequenceEqual(base.Request.Input.ExpectedFinalDataHash.DataHash))
					{
						Log.WriteTag(7443265u, ComponentId.FileHashing, Log.Level.Error, "Client provided file hash failed validation: possible corruption.");
						throw new ErrorExceptionTag(18998663u, ErrorValue.FileHashDoesNotMatch);
					}
				}
				BlackBoxPutChangesUpdateRecord record = new BlackBoxPutChangesUpdateRecord();
				base.Graph.BlackBoxWriter.AddRecord(record);
				base.Graph.CommitChanges(_serialKnowledgeReturn, value4, base.Request.Input.ClientKnowledge, (IReadOnlyList<ContentProperty>)base.Request.Input.ContentPropertiesToUpdate, out var updatedWaterline);
				if (currentTransactionContext != TransactionContext.MultiSession)
				{
					DataElementGraph.IndexNode indexNode2 = base.Graph.FindIndexNode(IndexNodeId.Root);
					DataElementGraph.StorageManifestNode storageManifestNode = base.Graph.FindDataElementNode<DataElementGraph.StorageManifestNode>(indexNode2.Child, DataElementGraph.DeLoadSource.OnlyIfLoaded, nullIfNotFound: true);
					StorageManifest storageManifest2 = ((storageManifestNode != null) ? ((StorageManifest)storageManifestNode.TheDataElementIfLoaded) : null);
					if (storageManifest2 != null)
					{
						base.TheCellStorageMetrics.LastObservedSchemaId = storageManifest2.SchemaId;
					}
				}
				WaterlineKnowledge.Builder builder2 = new WaterlineKnowledge.Builder();
				if (value4 == value5 && base.TheConfig.SafeToReturnUpdatedWaterlinesForPutChanges)
				{
					builder2.SetWaterline(base.BlobWaterlineGuid, updatedWaterline);
					builder2.SetWaterline(base.IndexWaterlineGuid, updatedWaterline);
					Log.WriteTag(7406794u, ComponentId.CellStorage, Log.Level.Verbose, "Client knowledge optimization: Updating client's waterline to {0}", updatedWaterline);
				}
				OpaqueKnowledge.Builder builder3 = new OpaqueKnowledge.Builder();
				builder3.SetData(base.Graph.TheMasterInfo.GenerationKnowledgeGuid, (base.Graph.TheLineage != null && base.Graph.TheLineage.Current != null) ? CobaltSerializable.Serialize(base.Graph.TheLineage.Current) : null);
				ContainedKnowledge containedKnowledge = null;
				if (base.Request.Input.PutChangesType == PutChangesRequest.Type.Partial && currentTransactionContext == TransactionContext.Normal)
				{
					using (new LogScope(ComponentId.CellStorage, Log.Level.Verbose, "Request is PARTIAL. Writing unreferenced DEs to temporary MRT store"))
					{
						if (base.MrtStore == null)
						{
							throw new ErrorExceptionTag(18993934u, ErrorValue.MrtNotSupported);
						}
						BlobStore.Update update = base.MrtStore.CreateUpdate();
						List<DataElement> list2 = (Log.IsEnabled(ComponentId.CellStorage, Log.Level.VerboseEx) ? new List<DataElement>() : null);
						foreach (DataElement item8 in _dataElementsForPut)
						{
							BinaryDataElementFragment binaryDataElementFragment = item8 as BinaryDataElementFragment;
							DataElementFragment dataElementFragment = item8 as DataElementFragment;
							ulong num3 = binaryDataElementFragment?.Data.TotalSize ?? dataElementFragment?.SerializedSizeOf ?? item8.SerializedSize;
							if (num3 > base.Graph.UnderlyingHostBlobStore.MaxStoreSize)
							{
								throw new ErrorExceptionTag(18993935u, ErrorValue.QuotaExceeded);
							}
							if (base.Graph.FindDataElementNode(item8.Id, DataElementGraph.DeLoadSource.OnlyIfLoaded, nullIfNotFound: true) == null)
							{
								Atom data = item8.SerializeDataElement(base.TheConfig.EnableLocalIdCompression);
								update.PutBlob(new BlobStore.BlobId(item8.Id.Value, 0u), data, new BlobStore.BlobProperties(0, BlobChangeFrequency.Infrequent), 0uL, 0uL);
								list2?.Add(item8);
							}
						}
						update.FinalizeBlobGrouping(BlobStore.BlobGrouping.NonRootGrouping);
						update.Commit();
						Log.WriteCollection(ComponentId.CellStorage, Log.Level.VerboseEx, "Written data elements", list2);
					}
					WaterlineKnowledge.Builder builder4 = new WaterlineKnowledge.Builder();
					builder4.SetWaterline(new ExtendedGuid(ArrayGuid.XorGuid(base.Graph.UnderlyingHostBlobStore.UniqueId, MrtStoreWaterlineSalt), 1u), base.MrtStore.Reader.CurrentStoreBsn);
					containedKnowledge = builder4.FinishBuild();
				}
				DataElementId appliedStorageIndexId = DataElementId.Nil;
				if (base.Request.Input.ReturnAppliedStorageIndexIdEntries)
				{
					base.Request.CellRequestBatchOption.Output.ResponseDataElementCollection.Add(appliedStorageIndex);
					appliedStorageIndexId = appliedStorageIndex.Id;
				}
				Knowledge.Builder builder5 = new Knowledge.Builder();
				builder5.AddContainedKnowledge(_serialKnowledgeReturn.FinishBuild());
				builder5.AddContainedKnowledge(builder2.FinishBuild());
				builder5.AddContainedKnowledge(builder3.FinishBuild());
				if (containedKnowledge != null && !builder5.Contains(containedKnowledge))
				{
					builder5.AddContainedKnowledge(containedKnowledge);
				}
				if (base.Request.CellRequestBatchOption.Input.ReturnVersionIdKnowledge)
				{
					builder5.AddContainedKnowledge(new VersionTokenKnowledge(new BsnVersionToken(base.Graph.CurrentStoreBsn)));
				}
				Knowledge resultantKnowledge = builder5.FinishBuild();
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
						HostMetadataStore.Update update2 = _metadataStore.CreateUpdate();
						update2.Remove(_metadataStore.CurrentUserNewInSessionKey);
						update2.Commit();
					}
				}
				catch (Exception ex)
				{
					Log.WriteTag(7406795u, ComponentId.CellStorage, Log.Level.Error, "HandlePutChanges failed to update metadata key. Ignoring and continuing with PutChangesRequest. Exception: {0}", ex);
				}
				Log.WriteTag(7406796u, ComponentId.CellStorage, Log.Level.Verbose, "Resultant Knowledge: {0}", base.Request.Output.ResultantKnowledge);
			}
		}

		private Error CheckForCoherencyFailureOverNotFound(Error error)
		{
			if (!base.TheConfig.FavorCoherencyFailureOverNotFound || (error.ErrorValue != ErrorValue.ReferencedDataElementNotFound && error.ErrorValue != ErrorValue.ReferencedRevisionNotFound))
			{
				return error;
			}
			Log.WriteTag(7406797u, ComponentId.CellStorage, Log.Level.Verbose, "Checking for primary coherency failure, prior to returning {0}", error);
			try
			{
				foreach (IndexEntry indexEntry in _storageIndexWithChanges.IndexEntries)
				{
					DataElementGraph.IndexNode indexNode = base.Graph.FindIndexNode(indexEntry.IndexNodeId);
					if (indexNode.RefCount == 0)
					{
						if (_storageIndexExpected.TryGetEdge(indexEntry.Edge.SourceNodeId, BinaryId.Nil, out var edge))
						{
							if (!edge.TargetNodeId.IsNil)
							{
								Log.WriteTag(7640218u, ComponentId.CoherencyFailure, Log.Level.Info, "Returning Coherency failure instead of {0}", error);
								throw new ErrorExceptionTag(18993936u, ErrorValue.CoherencyFailure);
							}
						}
						else if (!base.Request.Input.ImplyNullExpectedIfNoMapping)
						{
							Log.WriteTag(7640219u, ComponentId.CoherencyFailure, Log.Level.Info, "Returning Coherency failure instead of {0} since ImplyNullExpectedIfNoMapping={1}", error, base.Request.Input.ImplyNullExpectedIfNoMapping);
							throw new ErrorExceptionTag(18993937u, ErrorValue.CoherencyFailure);
						}
					}
					else
					{
						base.Graph.UpdateIndex(indexNode, base.Graph.FindOrAddDataElementNode(indexEntry.Edge.TargetNodeId.AsDataElementId, DataElementGraph.DeLoadSource.FromDec, (DataElementId dataElementId) => _dataElementsForPut.GetDataElement<DataElement>(dataElementId, nullIfNotFound: true)), _storageIndexExpected, _dataElementsForPut, base.Request.Input.ImplyNullExpectedIfNoMapping, base.TheConfig.IgnoreRevisionManifestIndexUpdateCoherency, checkOnly: true);
					}
				}
			}
			catch (ErrorException ex)
			{
				if (ex.Error.ErrorValue == ErrorValue.CoherencyFailure)
				{
					Log.WriteTag(7406798u, ComponentId.CoherencyFailure, Log.Level.Verbose, "Coherency failure confirmed as primary error");
					return new Error(ErrorValue.CoherencyFailure);
				}
				Log.WriteTag(7406799u, ComponentId.CellStorage, Log.Level.Verbose, "Coherency failure check yielded error '{0}'. Continuing with primary failure.", ex.Error);
			}
			Log.WriteTag(7406800u, ComponentId.CellStorage, Log.Level.Verbose, "Original error ({0}) confirmed as primary.", error);
			return error;
		}

		private TransactionContext GetCurrentTransactionContext(PutChangesRequest request)
		{
			UserAgentClient client = request.CoreRequestBatchOption.Input.UserAgent.Client;
			if (!base.SupportsMultiSessionUpdates || client == UserAgentClient.Known.OneNote || client == UserAgentClient.Known.OneNoteService || client == UserAgentClient.Known.UniversalOneNote || client == UserAgentClient.Known.OneNoteModernSync || request.CellRequestBatchOption.Input.NonGenericSchema)
			{
				return TransactionContext.Normal;
			}
			return request.Input.PutChangesType switch
			{
				PutChangesRequest.Type.Single => TransactionContext.Normal, 
				PutChangesRequest.Type.Partial => TransactionContext.MultiSession, 
				PutChangesRequest.Type.LastPartial => TransactionContext.FinalMultiSession, 
				_ => throw new ArgumentException("Put changes type not supported."), 
			};
		}
	}

	private class HandleQueryChanges : RequestHandler<QueryChangesRequest>
	{
		private static readonly Guid LargeBsnKillSwith = new Guid("{9868D637-C1C1-4F22-9E9A-085EB9D60A40}");

		private SerialNumberKnowledge _clientSerialNumberKnowledge;

		public HandleQueryChanges(CellStorageStore cellStorageStore, QueryChangesRequest request)
			: base(request, cellStorageStore)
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
				Log.WriteTag(7406801u, ComponentId.CellStorage, Log.Level.Verbose, "Quota: {0}, Fragments {1}, RoundInputKnowledgeToWholeCellChanges {2}", base.Request.Input.DataElementQuotaInBytes.ToString(CultureInfo.InvariantCulture), base.Request.Input.AllowFragments.ToString(CultureInfo.InvariantCulture), base.Request.Input.RoundInputKnowledgeToWholeCellChanges.ToString(CultureInfo.InvariantCulture));
				Log.WriteTag(7406802u, ComponentId.CellStorage, Log.Level.Verbose, "Knowledge: {0}", (base.Request.Input.Knowledge != null) ? base.Request.Input.Knowledge.ToString() : "No knowledge");
				Log.WriteTag(7406803u, ComponentId.CellStorage, Log.Level.Verbose, "Filters: {0}", (base.Request.Input.TheFilter != null) ? base.Request.Input.TheFilter.ToString() : "No filters");
			}
			if (base.Request.Input.CheckForFileExists && base.Graph.UnderlyingHostBlobStore != null && base.Graph.UnderlyingHostBlobStore.SupportedQueries.HasFlag(HostBlobStore.SupportedQueriesFlags.BackingFileExistsQuery))
			{
				HostBlobStore.BackingFileExistsQuery backingFileExistsQuery = new HostBlobStore.BackingFileExistsQuery();
				base.Graph.UnderlyingHostBlobStore.ExecuteQuery(backingFileExistsQuery);
				if (!backingFileExistsQuery.Exists)
				{
					throw new ErrorExceptionTag(18993938u, ErrorValue.FileNotFound);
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
			Log.WriteTag(23643333u, ComponentId.CellStorage, Log.Level.Info, "Client knowledge waterline: {0}", value);
			if (value2 > value)
			{
				Log.WriteTag(7406804u, ComponentId.CellStorage, Log.Level.Verbose, "Waterline error: Index waterline is greater than blob waterline. Resetting.");
				value2 = value;
			}
			if (value > base.Graph.CurrentStoreBsn || value2 > base.Graph.CurrentStoreBsn)
			{
				Log.WriteTag(7406805u, ComponentId.CellStorage, Log.Level.Verbose, "Rollback detected: Client has a 'future' waterline of {0} compared to the store's {1}. Resetting waterline to 0", value, base.Graph.CurrentStoreBsn);
				throw new ErrorExceptionTag(18993939u, ErrorValue.BadKnowledge);
			}
			Log.WriteTag(7406806u, ComponentId.CellStorage, Log.Level.Verbose, "Waterlines: Client Blob Waterline = {0}, Client Index Waterline = {1}, Store Waterline = {2}", value, value2, base.Graph.CurrentStoreBsn);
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
			bool excludeLeafData = false;
			FilterDataElementPayLoadSize filterDataElementPayLoadSize = null;
			FilterImp filterImp = null;
			if (base.Request.Input.TheFilter is FilterCustom)
			{
				FilterCustom filterCustom = (FilterCustom)base.Request.Input.TheFilter;
				if (filterCustom.CustomFilterId == FilterCustom.GenericFdaTopologyFilter)
				{
					excludeLeafData = true;
					filterImp = FilterImp.CreateForFilter(base.Graph, null, null);
				}
			}
			bool flag = false;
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
						excludeLeafData = true;
						filterImp = FilterImp.CreateForFilter(base.Graph, null, null);
						filterDataElementPayLoadSize = filterDataElementPayLoadSize2;
						flag = true;
					}
				}
				else if (orChain.Count == 3)
				{
					FilterCustom filterCustom3 = orChain.OfType<FilterCustom>().FirstOrDefault();
					FilterDataElementPayLoadSize filterDataElementPayLoadSize3 = orChain.OfType<FilterDataElementPayLoadSize>().FirstOrDefault();
					FilterStoreSize filterStoreSize = orChain.OfType<FilterStoreSize>().FirstOrDefault();
					if (filterCustom3 != null && filterDataElementPayLoadSize3 != null && filterStoreSize != null)
					{
						excludeLeafData = true;
						filterImp = FilterImp.CreateForFilter(base.Graph, null, null);
						filterDataElementPayLoadSize = filterDataElementPayLoadSize3;
						FilterImpStoreSize filterImpStoreSize = new FilterImpStoreSize(base.Graph, null, filterStoreSize);
						if (filterImpStoreSize.DataElementMatchCharacteristics != FilterImp.MatchCharacteristics.Everything)
						{
							flag = true;
						}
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
					bool flag2 = DoesFilterTreeContainCellScope(base.Request.Input.TheFilter);
					filterImp = FilterImp.CreateForFilter(base.Graph, null, flag2 ? FilterOr.Create(base.Request.Input.TheFilter, filter) : FilterAnd.Create(base.Request.Input.TheFilter, filter));
				}
				else
				{
					filterImp = FilterImp.CreateForFilter(base.Graph, null, base.Request.Input.TheFilter);
				}
			}
			bool flag3 = false;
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
					bool flag9 = flag;
					queryChangesResult = base.Graph.QueryChanges(value, _clientSerialNumberKnowledge, flag9 ? ulong.MaxValue : base.Request.Input.DataElementQuotaInBytes, base.Request.Input.AllowFragments, flag4, flag5, excludeLeafData, filterImp.DataElementTypeMatchesFilter(DataElementType.ObjectDataBlob) == FilterImp.Match.No, base.Request.CellRequestBatchOption.Input.RequestHashesInsteadOfData, rawFragments: false, list);
				}
				bsnWaterline = queryChangesResult.UpdatedWaterline;
				num = queryChangesResult.ConsumedBsnUpTo;
			}
			else
			{
				ulong bsnConsumedUpTo;
				using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Verbose, "Graph.QueryWaterLines"))
				{
					base.Graph.QueryWaterlines(out bsnWaterline, out bsnConsumedUpTo);
				}
				num = bsnConsumedUpTo;
			}
			checked
			{
				if (flag)
				{
					using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Verbose, "Partial download case"))
					{
						flag3 = true;
						num = null;
						if (queryChangesResult.AreChangesIncomplete)
						{
							throw new ShipAssertFailedException();
						}
						ulong num2 = ((base.Request.Input.DataElementQuotaInBytes == 0) ? ulong.MaxValue : base.Request.Input.DataElementQuotaInBytes);
						List<DataElement> list2 = new List<DataElement>(queryChangesResult.QueriedDataElements);
						list2.Sort((DataElement x, DataElement y) => x.SerialNumber.Sequential.CompareTo(y.SerialNumber.Sequential));
						List<DataElementId> list3 = new List<DataElementId>();
						foreach (DataElement item in list2)
						{
							if (_clientSerialNumberKnowledge != null && _clientSerialNumberKnowledge.IsSerialNumberKnown(item.SerialNumber))
							{
								continue;
							}
							if (item is ObjectGroup { IsIncomplete: not false } objectGroup && filterDataElementPayLoadSize.MatchesDataElementWithPayLoadSize(objectGroup.ExcludedSize))
							{
								if ((resultsDataElementCollection.Count > 0 || list3.Count > 0) && num2 < objectGroup.ExcludedSize)
								{
									partialResult = true;
									break;
								}
								num2 = Utils.SubtractMinZero(num2, objectGroup.ExcludedSize);
								list3.Add(objectGroup.Id);
							}
							else
							{
								if ((resultsDataElementCollection.Count > 0 || list3.Count > 0) && num2 < item.SerializedSize)
								{
									partialResult = true;
									break;
								}
								num2 = Utils.SubtractMinZero(num2, item.SerializedSize);
								resultsDataElementCollection.Add(item);
							}
							learnedSerialNumberKnowledge.AddSerialNumber(item.SerialNumber);
							num = item.SerialNumber.Sequential;
						}
						DataElementCollection dataElements = base.Graph.QueryDataElementsById(list3, throwIfAnyNotFound: true);
						resultsDataElementCollection.AddDataElements(dataElements);
						if (!partialResult && queryChangesResult.QueriedIndexEntries != null)
						{
							foreach (IndexEntry indexEntry in queryChangesResult.QueriedIndexEntries.IndexEntries)
							{
								bool flag10 = indexEntry.Edge.TargetNodeId.IsNil && indexEntry.SerialNumber == SerialNumber.Nil;
								if (!flag10 && indexEntry.SerialNumber.Guid != base.Graph.TheMasterInfo.IndexKnowledgeGuid)
								{
									Log.WriteTag(7406813u, ComponentId.CellStorage, Log.Level.Error, "Store based index entry contains an invalid serial number guid component. IndexEntry={0}. Store is corrupt.", indexEntry.ToString());
									throw new ErrorExceptionTag(18993942u, ErrorValue.DataElementGraphCorruptStoreIndexInvalidSerialNumber);
								}
								if (flag10 || _clientSerialNumberKnowledge == null || !_clientSerialNumberKnowledge.IsSerialNumberKnown(indexEntry.SerialNumber))
								{
									if (filterImp.IndexEntryMatchesFilter(indexEntry))
									{
										if (base.VerboseExEnabled)
										{
											Log.WriteTag(7406814u, ComponentId.CellStorage, Log.Level.VerboseEx, "Returning IndexEntry: Entry={0}", indexEntry.ToString());
										}
										storageIndexBuilder.AddEntry(indexEntry);
										if (!base.Request.Input.IncludeFilteredOutInKnowledge && !flag10)
										{
											learnedSerialNumberKnowledge.AddSerialNumber(indexEntry.SerialNumber);
										}
									}
									else
									{
										if (base.VerboseExEnabled)
										{
											Log.WriteTag(7406815u, ComponentId.CellStorage, Log.Level.VerboseEx, "Skipping filtered out IndexEntry: Entry={0}", indexEntry.ToString());
										}
										filteredAnythingOut = true;
									}
								}
								else if (base.VerboseExEnabled)
								{
									Log.WriteTag(7406816u, ComponentId.CellStorage, Log.Level.VerboseEx, "Skipping client-known IndexEntry: Entry={0}", indexEntry.ToString());
								}
							}
						}
					}
				}
				else if (queryChangesResult == null || filterImp.FilterRequiresFullTraversal)
				{
					using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Verbose, "DE graph traversal"))
					{
						base.Request.GetMetrics<CellRequestConciseLoggingMetrics>(ensureExist: true).QueryChangesUsedGraphTraversal = true;
						ulong quotaRemaining = ((base.Request.Input.DataElementQuotaInBytes == 0) ? ulong.MaxValue : base.Request.Input.DataElementQuotaInBytes);
						if (queryChangesResult != null)
						{
							base.Graph.AddPrefetchedDataElements(queryChangesResult.QueriedDataElements);
						}
						HashSet<DataElementId> dataElementsToFetch = new HashSet<DataElementId>();
						HashSet<DataElementId> hashSet = new HashSet<DataElementId>();
						bool isQueryChangesSmallQuotaFixEnabled = Flight.IsActive(3714);
						Action<IEnumerable<DataElementGraph.Node>, DepthFirstTraverser<DataElementGraph.Node>, HashSet<DataElementGraph.CellIndexNode>, bool> action = delegate(IEnumerable<DataElementGraph.Node> iterator, DepthFirstTraverser<DataElementGraph.Node> depthFirstTraverser3, HashSet<DataElementGraph.CellIndexNode> cellIndexParentsOfResults, bool mustFullyIterate)
						{
							bool skipChildren = false;
							IEnumerator<DataElementGraph.Node> enumerator7 = ((depthFirstTraverser3 == null) ? iterator.GetEnumerator() : null);
							while (true)
							{
								ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
								DataElementGraph.Node node;
								if (enumerator7 != null)
								{
									if (!enumerator7.MoveNext())
									{
										return;
									}
									node = enumerator7.Current;
								}
								else
								{
									node = depthFirstTraverser3.Next(skipChildren);
									if (node == null)
									{
										return;
									}
								}
								skipChildren = false;
								if (conciseMetrics != null)
								{
									conciseMetrics.DataElementGraphNodeIterationCount++;
								}
								if (isQueryChangesSmallQuotaFixEnabled)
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
								if (cellIndexParentsOfResults != null && (_clientSerialNumberKnowledge == null || !_clientSerialNumberKnowledge.IsSerialNumberKnown(node.SerialNumber)))
								{
									DataElementGraph.CellIndexNode cellIndexNode = depthFirstTraverser3.Iterator.Path.OfType<DataElementGraph.CellIndexNode>().FirstOrDefault();
									if (cellIndexNode != null)
									{
										cellIndexParentsOfResults.Add(cellIndexNode);
									}
								}
								if (filterImp.NodeMatchesFilter(node))
								{
									if (_clientSerialNumberKnowledge == null || !_clientSerialNumberKnowledge.IsSerialNumberKnown(node.SerialNumber))
									{
										if (node is DataElementGraph.DataElementNode dataElementNode)
										{
											bool flag12 = quotaRemaining >= dataElementNode.SerializedSize;
											bool flag13 = ((!isQueryChangesSmallQuotaFixEnabled) ? (!base.Request.Input.AllowFragments && (resultsDataElementCollection.Any() || dataElementsToFetch.Any())) : (!base.Request.Input.AllowFragments && resultsDataElementCollection.Count == 0 && dataElementsToFetch.Count == 0));
											if (flag12 || flag13)
											{
												quotaRemaining = Utils.SubtractMinZero(quotaRemaining, dataElementNode.SerializedSize);
												DataElement theDataElementIfLoaded = dataElementNode.TheDataElementIfLoaded;
												if (theDataElementIfLoaded != null)
												{
													if (base.VerboseExEnabled)
													{
														Log.WriteTag(7406807u, ComponentId.CellStorage, Log.Level.VerboseEx, "Returning DE: ID={0}", dataElementNode.Id.ToString());
													}
													resultsDataElementCollection.Add(theDataElementIfLoaded);
													learnedSerialNumberKnowledge.AddSerialNumber(theDataElementIfLoaded.SerialNumber);
												}
												else
												{
													if (base.VerboseExEnabled)
													{
														Log.WriteTag(7406808u, ComponentId.CellStorage, Log.Level.VerboseEx, "Returning DE (explicit query): ID={0}", dataElementNode.Id.ToString());
													}
													dataElementsToFetch.Add(dataElementNode.Id);
												}
											}
											else if (quotaRemaining != 0 && base.Request.Input.AllowFragments)
											{
												DataElementCollection fragments = dataElementNode.GetFragments(_clientSerialNumberKnowledge, quotaRemaining);
												resultsDataElementCollection.AddDataElements(fragments);
												foreach (DataElement item2 in fragments)
												{
													learnedSerialNumberKnowledge.AddSerialNumber(item2.SerialNumber);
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
												DataElementGraph.CellIndexNode cellIndexNode2 = depthFirstTraverser3.Iterator.Path.OfType<DataElementGraph.CellIndexNode>().FirstOrDefault();
												if (cellIndexNode2 != null)
												{
													cellIndexParentsOfResults.Add(cellIndexNode2);
												}
											}
										}
										if (node is DataElementGraph.IndexNode indexNode)
										{
											if (!indexNode.IndexEntry.Edge.TargetNodeId.IsNil)
											{
												storageIndexBuilder.AddEntry(indexNode.IndexEntry);
											}
											needToAddStorageIndexEntriesToKnowlege = true;
										}
									}
								}
								else
								{
									filteredAnythingOut = true;
									if (base.Request.Input.IncludeFilteredOutInKnowledge)
									{
										learnedSerialNumberKnowledge.AddSerialNumber(node.SerialNumber);
									}
								}
								if (!filterImp.ShouldTraverseToChildren(node))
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
								DataElementGraph.DataElementNode[] array = (from id2 in (IEnumerable<DataElementId>)filterImp.MatchesDataElementIdSuperset
									select base.Graph.FindDataElementNode(id2, DataElementGraph.DeLoadSource.FromDec, nullIfNotFound: true) into x
									where x != null
									select x).ToArray();
								filteredAnythingOut = true;
								hashSet.UnionWith(array.Select((DataElementGraph.DataElementNode x) => x.Id));
								action(array, null, null, arg4: false);
							}
							else if (flag8)
							{
								DataElementGraph.DataElementGraphIterator dataElementGraphIterator = new DataElementGraph.DataElementGraphIterator(base.Graph, iterateAllPaths: true);
								DepthFirstTraverser<DataElementGraph.Node> traverser2 = new DepthFirstTraverser<DataElementGraph.Node>(dataElementGraphIterator);
								Stack<SerialNumberKnowledge.Builder> stack = new Stack<SerialNumberKnowledge.Builder>();
								Dictionary<DataElementGraph.CellIndexNode, SerialNumberKnowledge.Builder> dict = new Dictionary<DataElementGraph.CellIndexNode, SerialNumberKnowledge.Builder>();
								Action<DataElementGraph.Node> onEnter = delegate(DataElementGraph.Node node)
								{
									if (node is DataElementGraph.CellIndexNode key)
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
								Action<DataElementGraph.Node> onExit = delegate(DataElementGraph.Node node)
								{
									if (node is DataElementGraph.CellIndexNode)
									{
										stack.Pop();
									}
									filterImp.OnTraversalExit(traverser2);
								};
								dataElementGraphIterator.SetOnEnter(onEnter);
								dataElementGraphIterator.SetOnExit(onExit);
								HashSet<DataElementGraph.CellIndexNode> hashSet2 = new HashSet<DataElementGraph.CellIndexNode>();
								action(traverser2, traverser2, hashSet2, arg4: true);
								if (stack.Count > 0)
								{
									throw new ErrorExceptionTag(18993940u, ErrorValue.InternalImplementationFailure18, "Traversal not complete");
								}
								SerialNumberKnowledge.Builder builder3 = new SerialNumberKnowledge.Builder();
								builder3.Merge(_clientSerialNumberKnowledge);
								foreach (DataElementGraph.CellIndexNode item3 in hashSet2)
								{
									if (!dict.TryGetValue(item3, out var value3))
									{
										throw new ErrorExceptionTag(18998664u, ErrorValue.InternalImplementationFailure19);
									}
									SerialNumberKnowledge serialNumberKnowledge2 = (SerialNumberKnowledge)value3.FinishBuild();
									foreach (SerialNumberRange serialNumberRange in serialNumberKnowledge2.SerialNumberRanges)
									{
										builder3.RemoveSerialNumberRange(serialNumberRange);
									}
								}
								_clientSerialNumberKnowledge = (SerialNumberKnowledge)builder3.FinishBuild();
								serialNumberKnowledge = _clientSerialNumberKnowledge;
								foreach (DataElementGraph.CellIndexNode item4 in hashSet2)
								{
									DepthFirstTraverser<DataElementGraph.Node> depthFirstTraverser = base.Graph.GetDepthFirstTraverser(item4, filterImp.FilterRequiresAllPathsDuringTraversal, invalidTopologyOk: false, unresolvedReferencesOk: false, delegate(DepthFirstTraverser<DataElementGraph.Node> t)
									{
										filterImp.OnTraversalEnter(t);
									}, delegate(DepthFirstTraverser<DataElementGraph.Node> t)
									{
										filterImp.OnTraversalExit(t);
									});
									action(depthFirstTraverser, depthFirstTraverser, null, arg4: false);
								}
							}
							else
							{
								DepthFirstTraverser<DataElementGraph.Node> depthFirstTraverser2 = base.Graph.GetDepthFirstTraverser(base.Graph.RootNode, filterImp.FilterRequiresAllPathsDuringTraversal, invalidTopologyOk: false, unresolvedReferencesOk: false, delegate(DepthFirstTraverser<DataElementGraph.Node> t)
								{
									filterImp.OnTraversalEnter(t);
								}, delegate(DepthFirstTraverser<DataElementGraph.Node> t)
								{
									filterImp.OnTraversalExit(t);
								});
								action(depthFirstTraverser2, depthFirstTraverser2, null, arg4: false);
							}
						}
						using (new LogScope(ComponentId.CellStorage, Log.Level.Verbose, "Batch requesting required DEs"))
						{
							DataElementCollection dataElementCollection = base.Graph.QueryDataElementsById(dataElementsToFetch, throwIfAnyNotFound: false);
							dataElementsToFetch.ExceptWith(dataElementCollection.Select((DataElement x) => x.Id));
							dataElementsToFetch.ExceptWith(hashSet);
							if (dataElementsToFetch.Count > 0)
							{
								Log.WriteTag(36828319u, ComponentId.CellStorage, Log.Level.Error, "{0} data elements remaining, treated as ReferencedDataElementNotFound", dataElementsToFetch.Count);
								throw new ErrorExceptionTag(23131349u, ErrorValue.ReferencedDataElementNotFound);
							}
							resultsDataElementCollection.AddDataElements(dataElementCollection);
							foreach (DataElement item5 in dataElementCollection)
							{
								learnedSerialNumberKnowledge.AddSerialNumber(item5.SerialNumber);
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
								ThrowIfTimeoutReached(TaggingUtils.ReserveTag(0u));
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
											Log.WriteTag(7406809u, ComponentId.CellStorage, Log.Level.VerboseEx, "Returning DE: ID={0}", queriedDataElement.Id.ToString());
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
											Log.WriteTag(7406810u, ComponentId.CellStorage, Log.Level.VerboseEx, "Skipping filtered out DE: ID={0}", queriedDataElement.Id.ToString());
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
										Log.WriteTag(7406811u, ComponentId.CellStorage, Log.Level.VerboseEx, "Skipping refactored DE: ID={0} of size={1}", queriedDataElement.Id.ToString(), queriedDataElement.SerializedSize);
									}
									else
									{
										Log.WriteTag(7406812u, ComponentId.CellStorage, Log.Level.VerboseEx, "Skipping client-known DE: ID={0}", queriedDataElement.Id.ToString());
									}
								}
							}
						}
						if (!partialResult)
						{
							if (value > value2)
							{
								DataElementGraphOnStore.QueryChangesResult queryChangesResult2 = base.Graph.QueryChanges(value2, _clientSerialNumberKnowledge, ulong.MaxValue, allowFragments: true, includeDataElements: false, includeIndexChanges: true, excludeLeafData: false, excludeOdbData: false, excludeHashedData: false);
								queryChangesResult = queryChangesResult2;
							}
							if (queryChangesResult.QueriedIndexEntries != null)
							{
								foreach (IndexEntry indexEntry2 in queryChangesResult.QueriedIndexEntries.IndexEntries)
								{
									bool flag11 = indexEntry2.Edge.TargetNodeId.IsNil && indexEntry2.SerialNumber == SerialNumber.Nil;
									if (!flag11 && indexEntry2.SerialNumber.Guid != base.Graph.TheMasterInfo.IndexKnowledgeGuid)
									{
										Log.WriteTag(36709575u, ComponentId.CellStorage, Log.Level.Error, "Store based index entry contains an invalid serial number guid component. IndexEntry={0}. Store is corrupt.", indexEntry2.ToString());
										throw new ErrorExceptionTag(36709576u, ErrorValue.DataElementGraphCorruptStoreIndexInvalidSerialNumber);
									}
									if (flag11 || _clientSerialNumberKnowledge == null || !_clientSerialNumberKnowledge.IsSerialNumberKnown(indexEntry2.SerialNumber))
									{
										if (filterImp.IndexEntryMatchesFilter(indexEntry2))
										{
											if (base.VerboseExEnabled)
											{
												Log.WriteTag(36709577u, ComponentId.CellStorage, Log.Level.VerboseEx, "Returning IndexEntry: Entry={0}", indexEntry2.ToString());
											}
											storageIndexBuilder.AddEntry(indexEntry2);
											if (!base.Request.Input.IncludeFilteredOutInKnowledge && !flag11)
											{
												learnedSerialNumberKnowledge.AddSerialNumber(indexEntry2.SerialNumber);
											}
										}
										else
										{
											if (base.VerboseExEnabled)
											{
												Log.WriteTag(36709578u, ComponentId.CellStorage, Log.Level.VerboseEx, "Skipping filtered out IndexEntry: Entry={0}", indexEntry2.ToString());
											}
											filteredAnythingOut = true;
										}
									}
									else if (base.VerboseExEnabled)
									{
										Log.WriteTag(36709579u, ComponentId.CellStorage, Log.Level.VerboseEx, "Skipping client-known IndexEntry: Entry={0}", indexEntry2.ToString());
									}
								}
							}
						}
					}
				}
				using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Verbose, "Optimizing knowledge"))
				{
					if (base.Graph.TheMasterInfo != null && num.HasValue && (base.Request.Input.IncludeFilteredOutInKnowledge || !filteredAnythingOut))
					{
						learnedSerialNumberKnowledge.AddSerialNumberRange(new SerialNumberRange(base.Graph.TheMasterInfo.DataElementKnowledgeGuid, RangeSet.CreateFromFirstLast(0uL, num.Value)));
						if (!flag3)
						{
							builder2.SetWaterline(base.BlobWaterlineGuid, bsnWaterline);
						}
						if (!partialResult)
						{
							learnedSerialNumberKnowledge.AddSerialNumberRange(new SerialNumberRange(base.Graph.TheMasterInfo.IndexKnowledgeGuid, RangeSet.CreateFromFirstLast(0uL, num.Value)));
							if (!flag3)
							{
								builder2.SetWaterline(base.IndexWaterlineGuid, bsnWaterline);
							}
						}
					}
				}
				if (!KillSwitch.IsActive(LargeBsnKillSwith, "4/11/2018", "LargeBsnKillSwith") && bsnWaterline > 2147483646)
				{
					Log.WriteTag(36807135u, ComponentId.CellStorage, Log.Level.Always, "Large BSN detected: {0}", bsnWaterline);
				}
				if (base.Request.Input.Knowledge != null && base.Graph.TheLineage != null)
				{
					Atom data = base.Request.Input.Knowledge.GetContainedKnowledge<OpaqueKnowledge>().GetData(base.Graph.TheMasterInfo.GenerationKnowledgeGuid);
					if (data != null && data.Length > 0)
					{
						DataElementGraph.GenerationId generationId = CobaltSerializable.Deserialize<DataElementGraph.GenerationId>(data);
						Log.WriteTag(7406817u, ComponentId.CellStorage, Log.Level.Verbose, "Client supplied lineage generation id : UniqueId={0}, LineagePosition={1}", generationId.UniqueId, generationId.LineagePosition);
						DataElementGraph.Lineage.IsInLineageResult isInLineageResult = base.Graph.TheLineage.IsInLineage(generationId);
						switch (isInLineageResult)
						{
						case DataElementGraph.Lineage.IsInLineageResult.InLineage:
							Log.WriteTag(7406818u, ComponentId.CellStorage, Log.Level.Verbose, "Client is in server's lineage. Continuing");
							break;
						case DataElementGraph.Lineage.IsInLineageResult.InThePastNotTracked:
							Log.WriteTag(7406819u, ComponentId.CellStorage, Log.Level.Verbose, "Client is old enough to have fallen off server's lineage. Continuing");
							break;
						case DataElementGraph.Lineage.IsInLineageResult.InTheFuture:
							Log.WriteTag(7406848u, ComponentId.CellStorage, Log.Level.Verbose, "Rollback detected: Client has a future generation that is not in the server's lineage. Returning BadKnowledge.");
							throw new ErrorExceptionTag(18993943u, ErrorValue.BadKnowledge, "LineageFuture");
						case DataElementGraph.Lineage.IsInLineageResult.InDifferentLineage:
							Log.WriteTag(7406849u, ComponentId.CellStorage, Log.Level.Verbose, "Rollback detected: Client is from a branched lineage. Returning BadKnowledge.");
							throw new ErrorExceptionTag(18993944u, ErrorValue.BadKnowledge, "LineageBranch");
						}
						if (queryChangesResult != null)
						{
							int num3 = ((queryChangesResult.QueriedIndexEntries != null) ? queryChangesResult.QueriedIndexEntries.Count : 0);
							int num4 = ((queryChangesResult.QueriedDataElements != null) ? queryChangesResult.QueriedDataElements.Count : 0);
							if (num3 == 0 && num4 == 0 && filterImp.MatchesEverything && base.Graph.TheLineage.Current != null && base.Graph.TheLineage.Current != generationId && isInLineageResult == DataElementGraph.Lineage.IsInLineageResult.InLineage && base.Graph.RootNode.ChildStorageManifestNode != null)
							{
								Log.WriteTag(7406850u, ComponentId.CellStorage, Log.Level.Verbose, "Detected a bad client waterline.");
								throw new ErrorExceptionTag(18993945u, ErrorValue.BadKnowledge, "LineageNCInconsistent");
							}
						}
					}
				}
				base.Request.Output = new QueryChangesRequest.OutputType();
				if (!partialResult)
				{
					Log.WriteTag(7406851u, ComponentId.CellStorage, Log.Level.Verbose, "Changes complete. Returning index entries");
					StorageIndex storageIndex = storageIndexBuilder.FinishBuild();
					resultsDataElementCollection.AddDataElement(storageIndex);
					base.Request.Output.StorageIndexId = storageIndex.Id;
					if (needToAddStorageIndexEntriesToKnowlege)
					{
						foreach (IndexEntry indexEntry3 in storageIndex.IndexEntries)
						{
							learnedSerialNumberKnowledge.AddSerialNumber(indexEntry3.SerialNumber);
						}
					}
					CellRequestConciseLoggingMetrics metrics2 = base.Request.GetMetrics<CellRequestConciseLoggingMetrics>();
					if (metrics2 != null)
					{
						metrics2.NoChanges = storageIndex.Count == 0;
					}
				}
				if (base.Request.Input.ContentPropertiesToReturn != null && base.Graph.UnderlyingBxStore != null)
				{
					base.Request.Output.QueriedContentProperties = ImmutableList.ToImmutableList<ContentProperty>((IEnumerable<ContentProperty>)ContentProperties.GetProperties((IEnumerable<ContentPropertyNamespaceAndId>)base.Request.Input.ContentPropertiesToReturn, DateTimeNow.GetUtc(), base.Graph.UnderlyingBxStore.Reader.GetIndex(DataElementGraphOnStore.ContentPropertiesIndexId)));
				}
				if (serialNumberKnowledge != null)
				{
					learnedSerialNumberKnowledge.Merge(serialNumberKnowledge);
				}
				builder.AddContainedKnowledge(learnedSerialNumberKnowledge.FinishBuild());
				builder.AddContainedKnowledge(builder2.FinishBuild());
				if (base.Graph.TheMasterInfo != null)
				{
					OpaqueKnowledge.Builder builder4 = new OpaqueKnowledge.Builder();
					builder4.SetData(base.Graph.TheMasterInfo.GenerationKnowledgeGuid, (base.Graph.TheLineage != null && base.Graph.TheLineage.Current != null) ? CobaltSerializable.Serialize(base.Graph.TheLineage.Current) : null);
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
				if (!partialResult)
				{
					foreach (RevisionId item6 in list)
					{
						RevisionId id = item6;
						if (!base.Graph.TheExtendedCoherencyInfo.CoherentRevisions.All((Tuple<CellId, RevisionId> x) => x.Item2 != id))
						{
							base.Request.RequestOptions.Option<WssCellRequestOption>().Output.HaveOnlyDemotionChanges = true;
							break;
						}
					}
				}
				if (base.Graph.TheExtendedCoherencyInfo.CreationBsn.HasValue)
				{
					ulong num5 = value2;
					ulong? creationBsn = base.Graph.TheExtendedCoherencyInfo.CreationBsn;
					if (num5 >= creationBsn.GetValueOrDefault() && creationBsn.HasValue && base.Graph.TheExtendedCoherencyInfo.CoherentRevisions.Any())
					{
						base.Request.RequestOptions.Option<WssCellRequestOption>().Output.HaveOnlyDemotionChanges = true;
					}
				}
				if (base.Request.CellRequestBatchOption.Input.ReturnVersionIdKnowledge)
				{
					builder.AddContainedKnowledge(new VersionTokenKnowledge(new BsnVersionToken(base.Graph.CurrentStoreBsn)));
				}
				base.Request.Output.LearnedKnowledge = builder.FinishBuild();
				base.Request.Output.IsPartialResult = partialResult;
				base.Request.SetCompletedSuccessfully();
				try
				{
					base.Graph.GetRevisionIdOfDefaultRootCell(out var _, out var rootRevisionId);
					Log.WriteTag(25450143u, ComponentId.CellStorage, Log.Level.Info, "QueryChangesCoherency: CurrentRevision={0}, StoreBsn={1}, ClientBsn={2}", rootRevisionId, base.Graph.CurrentStoreBsn, (value2 != 0) ? value2.ToString() : "<not provided>");
				}
				catch (Exception exception)
				{
					Log.WriteTag(25450144u, ComponentId.CellStorage, exception, Log.Level.Critical, logStackTrace: false, "OnExecute", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\CellStorage.cs", 3511);
				}
				Log.WriteTag(7406852u, ComponentId.CellStorage, Log.Level.Verbose, "Learned Knowledge: {0}", base.Request.Output.LearnedKnowledge);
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

	private class HandleQueryTotalDataElementSize : RequestHandler<QueryTotalDataElementSizeRequest>
	{
		public HandleQueryTotalDataElementSize(CellStorageStore cellStorageStore, QueryTotalDataElementSizeRequest request)
			: base(request, cellStorageStore)
		{
		}

		protected override void OnExecute()
		{
			base.Request.Output = new QueryTotalDataElementSizeRequest.OutputType
			{
				TotalSize = base.Graph.GetCurrentTotalDataElementSize()
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	private class HandleAllocateExtendedGuidRange : RequestHandler<AllocateExtendedGuidRangeRequest>
	{
		public HandleAllocateExtendedGuidRange(CellStorageStore cellStorageStore, AllocateExtendedGuidRangeRequest request)
			: base(request, cellStorageStore)
		{
		}

		protected override void OnExecute()
		{
			DataElementGraphOnStore graph = base.Graph;
			if (graph == null || !base.TheConfig.SupportExtendedGuidAllocations)
			{
				throw new ErrorExceptionTag(18993946u, ErrorValue.RequestNotSupported);
			}
			if (!base.Request.Input.OpportunisticallyReserve)
			{
				graph.StartUpdateTransaction(ExtendedCoherencyMode.UserEquivalentChange);
			}
			graph.AllocateExtendedGuidRange(Math.Min(base.Request.Input.RequestedIdCount, base.TheConfig.MaxAllocationsPerAllocRequest), base.Request.Input.OpportunisticallyReserve, out var allocatedRange, out var wroteToStore);
			base.Request.Output = new AllocateExtendedGuidRangeRequest.OutputType
			{
				GuidComponent = allocatedRange.Guid,
				IntegerRange = allocatedRange.IntegerRange
			};
			if (wroteToStore)
			{
				BlackBoxAllocateExtendedGuidRangeRecord blackBoxAllocateExtendedGuidRangeRecord = new BlackBoxAllocateExtendedGuidRangeRecord();
				blackBoxAllocateExtendedGuidRangeRecord.GuidComponent = allocatedRange.Guid;
				blackBoxAllocateExtendedGuidRangeRecord.IntegerRange = allocatedRange.IntegerRange;
				BlackBoxAllocateExtendedGuidRangeRecord record = blackBoxAllocateExtendedGuidRangeRecord;
				graph.BlackBoxWriter.AddRecord(record);
				graph.CommitChanges();
			}
			base.Request.SetCompletedSuccessfully();
		}
	}

	private class HandleQueryDiagnosticStorageDump : RequestHandler<QueryDiagnosticStorageDumpRequest>
	{
		public HandleQueryDiagnosticStorageDump(CellStorageStore cellStorageStore, QueryDiagnosticStorageDumpRequest request)
			: base(request, cellStorageStore)
		{
		}

		protected override void OnExecute()
		{
			try
			{
				DataElementGraphOnStore graph = base.Graph;
				if (graph == null || !base.TheConfig.SupportExtendedGuidAllocations)
				{
					throw new ErrorExceptionTag(18993947u, ErrorValue.RequestNotSupported);
				}
				base.Graph.BypassStoreConfigurationRwChecks = true;
				if (base.Request.Input.DumpFormatId != QueryDiagnosticStorageDumpRequest.HostBlobStoreFormatId && base.Request.Input.DumpFormatId != QueryDiagnosticStorageDumpRequest.HostBlobStoreWithMultiSessionFormatId)
				{
					throw new ErrorExceptionTag(18993948u, ErrorValue.RequestNotSupported);
				}
				if (graph.UnderlyingHostBlobStore == null)
				{
					throw new ErrorExceptionTag(18993949u, ErrorValue.RequestNotSupported);
				}
				if (graph.UnderlyingHostBlobStore.SupportedQueries.HasFlag(HostBlobStore.SupportedQueriesFlags.BackingFileExistsQuery))
				{
					HostBlobStore.BackingFileExistsQuery backingFileExistsQuery = new HostBlobStore.BackingFileExistsQuery();
					graph.UnderlyingHostBlobStore.ExecuteQuery(backingFileExistsQuery);
					if (!backingFileExistsQuery.Exists)
					{
						throw new ErrorExceptionTag(18993950u, ErrorValue.FileNotFound);
					}
				}
				if (base.Request.Input.CoherencyId != 0 && base.Request.Input.CoherencyId != graph.CurrentStoreBsn)
				{
					Log.WriteTag(7640220u, ComponentId.CoherencyFailure, Log.Level.Info, "Request input Coherency ID does not match Store BSN; returning coherency failure.");
					throw new ErrorExceptionTag(18993951u, ErrorValue.CoherencyFailure);
				}
				base.Request.Output = new QueryDiagnosticStorageDumpRequest.OutputType();
				HostBlobStoreDump.Serialize(graph.UnderlyingHostBlobStore, base.Request.Input.StartPoint, base.Request.Input.Quota, base.Request.Input.DumpFormatId == QueryDiagnosticStorageDumpRequest.HostBlobStoreWithMultiSessionFormatId, out var serializedData, out var updatedWaterline, out var isIncomplete);
				base.Request.Output.Dump = serializedData;
				base.Request.Output.NextStartPoint = updatedWaterline;
				base.Request.Output.IsPartialResult = isIncomplete;
				base.Request.Output.CoherencyId = graph.CurrentStoreBsn;
				base.Request.SetCompletedSuccessfully();
			}
			finally
			{
				if (base.Graph != null)
				{
					base.Graph.BypassStoreConfigurationRwChecks = false;
				}
			}
		}
	}

	private class HandleQueryDiagnosticInfo : RequestHandler<QueryDiagnosticInfoRequest>
	{
		public HandleQueryDiagnosticInfo(CellStorageStore cellStorageStore, QueryDiagnosticInfoRequest request)
			: base(request, cellStorageStore)
		{
		}

		protected override void OnExecute()
		{
			try
			{
				if (base.Graph.UnderlyingBxStore == null)
				{
					throw new ErrorExceptionTag(18993952u, ErrorValue.RequestNotSupported);
				}
				if (base.Request.Input.DiagnosticInfoId != QueryDiagnosticInfoRequest.QueryBlackBloxId)
				{
					throw new ErrorExceptionTag(18993953u, ErrorValue.RequestNotSupported);
				}
				base.Graph.BypassStoreConfigurationRwChecks = true;
				BlackBoxQuery blackBoxQuery = new BlackBoxQuery();
				base.Graph.UnderlyingBxStore.Reader.ExecuteQuery(blackBoxQuery);
				BlackBox blackBox = blackBoxQuery.BlackBox;
				base.Request.Output = new QueryDiagnosticInfoRequest.OutputType
				{
					DiagnosticInfo = CobaltSerializable.Serialize(blackBox)
				};
				base.Request.SetCompletedSuccessfully();
			}
			finally
			{
				if (base.Graph != null)
				{
					base.Graph.BypassStoreConfigurationRwChecks = false;
				}
			}
		}
	}

	private class HandleGetCollabVectorClock : RequestHandler<GetCollabVectorClockRequest>
	{
		public HandleGetCollabVectorClock(CellStorageStore cellStorageStore, GetCollabVectorClockRequest request)
			: base(request, cellStorageStore)
		{
		}

		protected override void OnExecute()
		{
			try
			{
				if (base.Graph.UnderlyingBxStore == null)
				{
					throw new ErrorExceptionTag(21571288u, ErrorValue.RequestNotSupported);
				}
				base.Graph.BypassStoreConfigurationRwChecks = true;
				base.Request.Output = new GetCollabVectorClockRequest.OutputType
				{
					CollabVectorClock = base.Graph.TheCollabVectorClock
				};
				base.Request.SetCompletedSuccessfully();
			}
			finally
			{
				if (base.Graph != null)
				{
					base.Graph.BypassStoreConfigurationRwChecks = false;
				}
			}
		}
	}

	private class HandleQueryExpectedAccess : RequestHandler<QueryExpectedAccessRequest>
	{
		public HandleQueryExpectedAccess(CellStorageStore cellStorageStore, QueryExpectedAccessRequest request)
			: base(request, cellStorageStore)
		{
		}

		protected override void OnExecute()
		{
			ExpectedStoreAccess expectedStoreAccess = base.CellStorageStore.GetExpectedStoreAccess();
			base.Request.Output = new QueryExpectedAccessRequest.OutputType
			{
				ErrorExpectedOnRead = expectedStoreAccess.Read,
				ErrorExpectedOnWrite = expectedStoreAccess.Write,
				ErrorExpectedOnReviewWrite = expectedStoreAccess.ReviewWrite
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	private class HandleGetStoreConfigurationRequest : RequestHandler<GetStoreConfigurationRequest>
	{
		public HandleGetStoreConfigurationRequest(CellStorageStore cellStorageStore, GetStoreConfigurationRequest request)
			: base(request, cellStorageStore)
		{
		}

		protected override void OnExecute()
		{
			try
			{
				if (base.Graph.UnderlyingBxStore == null)
				{
					throw new ErrorExceptionTag(18993954u, ErrorValue.RequestNotSupported);
				}
				base.Graph.BypassStoreConfigurationRwChecks = true;
				BlackBoxQuery blackBoxQuery = new BlackBoxQuery();
				base.Graph.UnderlyingBxStore.Reader.ExecuteQuery(blackBoxQuery);
				BlackBox blackBox = blackBoxQuery.BlackBox;
				DataElementStoreConfiguration dataElementStoreConfiguration = base.Graph.TheMasterInfo.StoreConfiguration ?? new DataElementStoreConfiguration();
				base.Request.Output = new GetStoreConfigurationRequest.OutputType
				{
					StoreConfiguration = new StoreConfiguration
					{
						BlackBoxVerbosity = blackBox.Verbosity,
						BlackBoxLength = blackBox.MaxLengthInBytes,
						DisableReads = dataElementStoreConfiguration.DisableReads,
						DisableWrites = dataElementStoreConfiguration.DisableWrites
					}
				};
				base.Request.SetCompletedSuccessfully();
			}
			finally
			{
				if (base.Graph != null)
				{
					base.Graph.BypassStoreConfigurationRwChecks = false;
				}
			}
		}
	}

	private class HandleSetStoreConfigurationRequest : RequestHandler<SetStoreConfigurationRequest>
	{
		public HandleSetStoreConfigurationRequest(CellStorageStore cellStorageStore, SetStoreConfigurationRequest request)
			: base(request, cellStorageStore)
		{
		}

		protected override void OnExecute()
		{
			try
			{
				base.Graph.BypassStoreConfigurationRwChecks = true;
				base.Graph.StartUpdateTransaction();
				base.Graph.TheMasterInfo.StoreConfiguration = new DataElementStoreConfiguration(base.Request.Input.StoreConfiguration.DisableReads, base.Request.Input.StoreConfiguration.DisableWrites);
				base.Graph.BlackBoxWriter.SetVerbosity(base.Request.Input.StoreConfiguration.BlackBoxVerbosity);
				base.Graph.BlackBoxWriter.SetBlackBoxLength(base.Request.Input.StoreConfiguration.BlackBoxLength);
				base.Graph.CommitChanges();
				base.Request.SetCompletedSuccessfully();
			}
			finally
			{
				if (base.Graph != null)
				{
					base.Graph.BypassStoreConfigurationRwChecks = false;
				}
			}
		}
	}

	private readonly HostMetadataStore _metadataStore;

	public CellStorageProcessor(CellStorageStore cellStorageStore, HostMetadataStore metadataStore)
		: base(cellStorageStore)
	{
		_metadataStore = metadataStore;
	}

	public override bool HandlesRequest(Request request)
	{
		if (request.RequestCategory == RequestCategory.Cell)
		{
			if (base.CellStorageStore.PartitionId.HasValue)
			{
				FilePartitionId partitionId = request.PartitionId;
				FilePartitionId? partitionId2 = base.CellStorageStore.PartitionId;
				return partitionId == partitionId2;
			}
			return true;
		}
		return false;
	}

	protected override void OnExecuteRequest(Request request)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CellStorage, Log.Level.Info, "CellStorageProcessor.OnExecuteRequest Executing {0}", request.GetType().Name))
		{
			try
			{
				if (request.ResponseDataElementCollection.TrackingGroupIds && request.RequestBatch.LastRequestIdTracker != null)
				{
					request.ResponseDataElementCollection.CurrentGroupId = request.RequestBatch.LastRequestIdTracker.GetGroupForRequest(request);
				}
				if (request is QueryChangesRequest request2)
				{
					new HandleQueryChanges(base.CellStorageStore, request2).ExecuteRequest();
				}
				else if (request is PutChangesRequest request3)
				{
					new HandlePutChanges(base.CellStorageStore, request3, _metadataStore).ExecuteRequest();
				}
				else if (request is QueryTotalDataElementSizeRequest request4)
				{
					new HandleQueryTotalDataElementSize(base.CellStorageStore, request4).ExecuteRequest();
				}
				else if (request is AllocateExtendedGuidRangeRequest request5)
				{
					new HandleAllocateExtendedGuidRange(base.CellStorageStore, request5).ExecuteRequest();
				}
				else if (request is QueryDiagnosticStorageDumpRequest request6)
				{
					new HandleQueryDiagnosticStorageDump(base.CellStorageStore, request6).ExecuteRequest();
				}
				else if (request is QueryDiagnosticInfoRequest request7)
				{
					new HandleQueryDiagnosticInfo(base.CellStorageStore, request7).ExecuteRequest();
				}
				else if (request is GetCollabVectorClockRequest request8)
				{
					new HandleGetCollabVectorClock(base.CellStorageStore, request8).ExecuteRequest();
				}
				else if (request is QueryExpectedAccessRequest request9)
				{
					new HandleQueryExpectedAccess(base.CellStorageStore, request9).ExecuteRequest();
				}
				else if (request is GetStoreConfigurationRequest request10)
				{
					new HandleGetStoreConfigurationRequest(base.CellStorageStore, request10).ExecuteRequest();
				}
				else if (request is SetStoreConfigurationRequest request11)
				{
					new HandleSetStoreConfigurationRequest(base.CellStorageStore, request11).ExecuteRequest();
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
