using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public static class OneNoteInflection
{
	public static RevisionNode RemoveBaseRevisionDependency(DataElementGraphUpdate update, RevisionNode revision, RevisionNode revisionKeepInChain, CellRequestConciseLoggingMetrics metrics = null)
	{
		ulong num = 0uL;
		bool flag = revision.TheGraph != null && revision.TheGraph.TheSchemaType == DataElementGraphNew.SchemaType.OneNoteSection;
		RevisionBuildStrategy revisionBuildStrategy = RevisionBuildStrategy.Chain;
		if (flag)
		{
			revisionBuildStrategy |= RevisionBuildStrategy.OneNoteSpecialCasing;
		}
		SerialNumber originalSerialNumber = revision.RevisionManifestNode.OriginalRevisionSerialNumber;
		if (originalSerialNumber.IsNil)
		{
			originalSerialNumber = revision.RevisionManifestNode.SerialNumber;
		}
		RevisionBuilder revisionBuilder = new RevisionBuilder(update, revision.RevisionId, revisionKeepInChain, null, originalSerialNumber, revisionBuildStrategy);
		Dictionary<RootId, ObjectId> dictionary = new Dictionary<RootId, ObjectId>();
		Dictionary<ObjectId, List<ObjectPartition>> dictionary2 = new Dictionary<ObjectId, List<ObjectPartition>>();
		ObjectId objectId = ObjectId.Nil;
		RevisionNode revisionNode = revision;
		bool flag2 = false;
		checked
		{
			while (revisionNode != null)
			{
				if (revisionNode == revisionKeepInChain)
				{
					flag2 = true;
				}
				RevisionManifestNode revisionManifestNode = revisionNode.RevisionManifestNode;
				num += revisionManifestNode.SerializedSize;
				foreach (RootAndObjectId rootObjectId in revisionManifestNode.RootObjectIds)
				{
					if (flag && rootObjectId.RootId == CellStorageUsageConstants.OneNoteEncryptionKeyRootId)
					{
						if (revisionManifestNode.BaseRevisionNode != null)
						{
							continue;
						}
						objectId = rootObjectId.ObjectId;
						revisionBuilder.SetRoot(rootObjectId.RootId, rootObjectId.ObjectId);
					}
					if (!dictionary.ContainsKey(rootObjectId.RootId))
					{
						dictionary.Add(rootObjectId.RootId, rootObjectId.ObjectId);
						if (!flag2 && !revisionBuilder.HaveAddedRoot(rootObjectId.RootId))
						{
							revisionBuilder.SetRoot(rootObjectId.RootId, rootObjectId.ObjectId);
						}
					}
				}
				foreach (ObjectGroupNode objectGroup in revisionManifestNode.ObjectGroups)
				{
					num += objectGroup.SerializedSize;
					foreach (ObjectPartition @object in objectGroup.Objects)
					{
						ObjectPartition objectToUse = @object;
						if (objectToUse.TheData is ObjectPartition.OdbData odbData)
						{
							num += odbData.Node.SerializedSize;
						}
						if (flag && objectId != ObjectId.Nil && objectToUse.ObjectPartitionId.ObjectId == objectId && objectToUse.ChangeFrequency != ObjectChangeFrequency.Solo)
						{
							objectToUse = new ObjectPartition(objectToUse, ObjectChangeFrequency.Solo);
						}
						if (!dictionary2.ContainsKey(objectToUse.ObjectPartitionId.ObjectId))
						{
							dictionary2.Add(objectToUse.ObjectPartitionId.ObjectId, new List<ObjectPartition>());
						}
						if (dictionary2[objectToUse.ObjectPartitionId.ObjectId].Find((ObjectPartition child) => child.ObjectPartitionId.PartitionId == objectToUse.ObjectPartitionId.PartitionId) == null)
						{
							dictionary2[objectToUse.ObjectPartitionId.ObjectId].Add(objectToUse);
							if (!flag2 && !revisionBuilder.HaveAddedObject(objectToUse.ObjectPartitionId))
							{
								revisionBuilder.UpdateObject(@object.ObjectPartitionId, objectGroup);
							}
						}
					}
				}
				revisionNode = revisionManifestNode.BaseRevisionNode;
			}
			RevisionNode revisionNode2 = revisionBuilder.FinishBuild();
			if (metrics != null)
			{
				try
				{
					ulong num2 = 0uL;
					metrics.ChainOptimizeDataRewritten = revisionNode2.RevisionManifestNode.SerializedSize;
					foreach (ObjectGroupNode objectGroup2 in revisionNode2.RevisionManifestNode.ObjectGroups)
					{
						metrics.ChainOptimizeDataRewritten += objectGroup2.SerializedSize;
						foreach (ObjectPartition.OdbData item in objectGroup2.Objects.Select((ObjectPartition x) => x.TheData).OfType<ObjectPartition.OdbData>().WhereNotNull())
						{
							num2 += item.Node.SerializedSize;
						}
					}
					if (num >= metrics.ChainOptimizeDataRewritten + num2)
					{
						metrics.ChainOptimizeDataOptimized = num - (metrics.ChainOptimizeDataRewritten + num2);
					}
					else
					{
						Log.WriteTag(19141384u, ComponentId.CellStorage, Log.Level.Error, "Unexpected: ChainOptimizeDataRewritten > sizePreOptimized + sizeOdbsReused during inflection point creation.");
					}
				}
				catch (Exception ex)
				{
					Log.WriteTag(19141385u, ComponentId.CellStorage, Log.Level.Error, "Exception occurred in RefactorRevision metrics update. Continuing. Exception: {0}", ex);
				}
			}
			return revisionNode2;
		}
	}

	public static void AnalyzeGraphForInflectionPoint(CellDataElementGraph graph, DataElementGraphUpdate update, StorageIndex storageIndexWithChanges, Request request, int pinnedRevisionLengthBeforeInflection, int minimumRevisionsForInflection)
	{
		using (new LogScope(ComponentId.CellStorage, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "AnalyzeGraphForInflectionPoint"))
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			DepthFirstTraverser<DataElementGraphNode> depthFirstTraverser = graph.GetDepthFirstTraverser();
			List<RevisionNode> list = new List<RevisionNode>();
			DataElementGraphNode dataElementGraphNode;
			while ((dataElementGraphNode = depthFirstTraverser.Next()) != null && !(dataElementGraphNode is CellNodeX))
			{
			}
			if (dataElementGraphNode != null)
			{
				do
				{
					DepthFirstTraverser<DataElementGraphNode> depthFirstTraverser2 = graph.GetDepthFirstTraverser(dataElementGraphNode);
					depthFirstTraverser2.Next();
					DataElementGraphNode dataElementGraphNode2;
					while ((dataElementGraphNode2 = depthFirstTraverser2.Next()) != null && !(dataElementGraphNode2 is CellNodeX))
					{
					}
					if (dataElementGraphNode2 != null)
					{
						do
						{
							DepthFirstTraverser<DataElementGraphNode> depthFirstTraverser3 = graph.GetDepthFirstTraverser(dataElementGraphNode2);
							depthFirstTraverser3.Next();
							DataElementGraphNode dataElementGraphNode3;
							while ((dataElementGraphNode3 = depthFirstTraverser3.Next()) != null)
							{
								if (dataElementGraphNode3 is RevisionNode revisionNode)
								{
									if (storageIndexWithChanges.ContainsEntriesFor(revisionNode.Id))
									{
										list.Add(revisionNode);
									}
									break;
								}
							}
							while ((dataElementGraphNode2 = depthFirstTraverser2.Next(skipChildren: true)) != null && !(dataElementGraphNode2 is CellNodeX))
							{
							}
						}
						while (dataElementGraphNode2 != null);
					}
					dataElementGraphNode = depthFirstTraverser.Next(skipChildren: true);
				}
				while (dataElementGraphNode != null);
			}
			CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>();
			if (metrics != null)
			{
				metrics.AnalyzeInflectionPointInMilliseconds = Convert.ToUInt64(stopwatch.ElapsedMilliseconds);
			}
			foreach (RevisionNode item in list)
			{
				int num = 0;
				for (RevisionNode revisionNode2 = item; revisionNode2 != null; revisionNode2 = revisionNode2.RevisionManifestNode.BaseRevisionNode)
				{
					if (revisionNode2.IsPinnedRevision)
					{
						num = checked(num + 1);
						if (num > pinnedRevisionLengthBeforeInflection && revisionNode2.RevisionManifestNode.BaseRevisionNode != null)
						{
							RemoveRevisionDependencies(update, revisionNode2, minimumRevisionsForInflection);
							break;
						}
					}
				}
				Log.WriteTag(19141386u, ComponentId.CellStorage, Log.Level.Verbose, "Head revision {0}: Number pinned revisions = {1}", item.RevisionId, num);
			}
		}
	}

	public static IList<RevisionNode> RemoveRevisionDependencies(DataElementGraphUpdate update, RevisionNode targetRevision, int minimumRevisionsForInflection, bool considerAllPinned = false)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		List<RevisionNode> list = new List<RevisionNode>();
		Dictionary<RootId, ObjectId> dictionary = new Dictionary<RootId, ObjectId>();
		ObjectPartitionIdDictionary<RevisionManifestNode> objectPartitionIdDictionary = new ObjectPartitionIdDictionary<RevisionManifestNode>();
		RevisionNode[] array = targetRevision.GetRevisionChain().ToArray();
		if (array.Length < minimumRevisionsForInflection)
		{
			return null;
		}
		RevisionNode baseRevision = null;
		foreach (RevisionNode item in targetRevision.GetRevisionChain())
		{
			if (!considerAllPinned && !item.IsPinnedRevision)
			{
				continue;
			}
			RevisionBuilder revisionBuilder = new RevisionBuilder(update, item, baseRevision, null, SerialNumber.Nil, RevisionBuildStrategy.Chain);
			RevisionObjectGraph objectGraph = new RevisionObjectGraph(item.RevisionManifestNode, trackObjectToSourceRevision: true);
			foreach (CellObject item2 in objectGraph.GetGraphDepthFirstTraverser())
			{
				foreach (ObjectPartition @object in item2.Objects)
				{
					RevisionManifestNode revisionForObject = objectGraph.GetRevisionForObject(@object.ObjectPartitionId);
					if (!objectPartitionIdDictionary.TryGetValue(@object.ObjectPartitionId, out var before) || !item.GetRevisionChain().Any((RevisionNode x) => object.ReferenceEquals(x.RevisionManifestNode, before)))
					{
						revisionBuilder.UpdateObject(@object);
					}
					objectPartitionIdDictionary[@object.ObjectPartitionId] = revisionForObject;
				}
			}
			Enumerator<RootId, ObjectId> enumerator4 = objectGraph.Roots.GetEnumerator();
			try
			{
				while (enumerator4.MoveNext())
				{
					KeyValuePair<RootId, ObjectId> current4 = enumerator4.Current;
					if (!dictionary.TryGetValue(current4.Key, out var value) || !(value == current4.Value))
					{
						revisionBuilder.SetRoot(current4.Key, current4.Value);
						dictionary[current4.Key] = current4.Value;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
			}
			foreach (RootId item3 in dictionary.Keys.Where((RootId x) => !objectGraph.Roots.ContainsKey(x)))
			{
				revisionBuilder.SetRoot(item3, ObjectId.Nil);
			}
			RevisionNode revisionNode = revisionBuilder.FinishBuild();
			list.Add(revisionNode);
			baseRevision = revisionNode;
		}
		return list;
	}
}
