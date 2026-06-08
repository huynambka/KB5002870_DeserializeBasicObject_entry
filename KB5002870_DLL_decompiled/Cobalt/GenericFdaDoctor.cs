using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.CellStorage;
using Cobalt.ProgressReporting;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.GenericFdaGraph.IntermediateNode;

namespace Cobalt;

public static class GenericFdaDoctor
{
	public class RecoveredObjects
	{
		public class Object
		{
			private readonly List<DataFragment> _fragments = new List<DataFragment>();

			public ObjectPartitionId ObjectPartitionId { get; private set; }

			public ImmutableList<ObjectId> ChildObjectIds { get; private set; }

			public Object(ObjectPartitionId objectPartitionId)
			{
				ObjectPartitionId = objectPartitionId;
			}

			public void AddObjectState(ObjectStateInObjectGroup objectState)
			{
				if (objectState.ObjectPartitionId != ObjectPartitionId)
				{
					throw new ArgumentException();
				}
				if (objectState is ObjectStateInlinedData)
				{
					ObjectStateInlinedData objectStateInlinedData = (ObjectStateInlinedData)objectState;
					_fragments.Add(checked(new DataFragment((ulong)objectStateInlinedData.Data.Length, Range.CreateFromFirstAndSize(0, (ulong)objectStateInlinedData.Data.Length), objectStateInlinedData.Data)));
					ChildObjectIds = objectState.ObjectRefs;
				}
				else if (objectState is ObjectStatePartialData)
				{
					ObjectStatePartialData objectStatePartialData = (ObjectStatePartialData)objectState;
					_fragments.Add(objectStatePartialData.Data);
					ChildObjectIds = objectState.ObjectRefs;
				}
			}

			public Atom GetData()
			{
				try
				{
					return DataFragment.Combine(_fragments, delegate
					{
						throw new ErrorExceptionTag(19162463u, ErrorValue.FragmentSizeMismatch);
					}, delegate
					{
						throw new ErrorExceptionTag(19162464u, ErrorValue.FragmentInvalid);
					});
				}
				catch (Exception)
				{
					return null;
				}
			}
		}

		private readonly Dictionary<ObjectPartitionId, Object> _objects = new Dictionary<ObjectPartitionId, Object>();

		public RecoveredObjects(IEnumerable<ObjectGroup> objectGroups)
		{
			foreach (ObjectStateInObjectGroup objectState in objectGroups.SelectMany((ObjectGroup x) => (IEnumerable<ObjectStateInObjectGroup>)x.ObjectStates))
			{
				Dictionary<ObjectPartitionId, Object> objects = _objects;
				ObjectPartitionId objectPartitionId = objectState.ObjectPartitionId;
				Func<Object> createNew = () => new Object(objectState.ObjectPartitionId);
				((IDictionary<ObjectPartitionId, Object>)objects).GetAddIfNot(objectPartitionId, createNew).AddObjectState(objectState);
			}
		}

		public Object TryGetObject(ObjectId objectId)
		{
			if (!_objects.TryGetValue(new ObjectPartitionId(objectId, PartitionId.Default), out var value))
			{
				return null;
			}
			return value;
		}

		public bool DepthFirstBuildStream(Object obj, ulong? length, AtomBuilder atomBuilder, bool useZeroForMissingData, ref bool foundGenericFdaData)
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			Atom data = obj.GetData();
			if (!((IEnumerable<ObjectId>)obj.ChildObjectIds).Any())
			{
				if (data != null)
				{
					atomBuilder.AppendAtom(data);
				}
				else
				{
					atomBuilder.AppendAtom(length.HasValue ? Atom.CreateZeroAtom(length.Value) : Atom.Empty);
				}
				return true;
			}
			ulong? num = null;
			try
			{
				if (data != null)
				{
					StreamObjectParser streamObjectParser = new StreamObjectParser(data, 0u);
					if (streamObjectParser.MoveNext())
					{
						foundGenericFdaData = true;
						while (streamObjectParser.MoveNext())
						{
							uint typeIdOfCurrent = streamObjectParser.TypeIdOfCurrent;
							if (typeIdOfCurrent == 34)
							{
								StreamChunkSizeSO streamChunkSizeSO = streamObjectParser.Current<StreamChunkSizeSO>();
								num = streamChunkSizeSO.Size;
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			Enumerator<ObjectId> enumerator = obj.ChildObjectIds.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ObjectId current = enumerator.Current;
					Object obj2 = TryGetObject(current);
					if (obj2 != null)
					{
						if (!DepthFirstBuildStream(obj2, length, atomBuilder, useZeroForMissingData, ref foundGenericFdaData))
						{
							return false;
						}
						continue;
					}
					if (!useZeroForMissingData)
					{
						return false;
					}
					atomBuilder.AppendAtom(num.HasValue ? Atom.CreateZeroAtom(num.Value) : Atom.Empty);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			return true;
		}
	}

	public static DataElementsDump TryRepair(StoreAsDataElements storeAsDataElements, bool useZeroForMissingData, Progress progress)
	{
		using (progress = Progress.Ensure(progress, "Attempting GenericFda recovery"))
		{
			RevisionManifest dataElement = null;
			bool? flag = null;
			storeAsDataElements.StorageIndex.MapKey<StorageManifest>(IndexNodeId.Root, storeAsDataElements.DataElements, throwIfKeyNotFound: false, throwIfDataElementNotFound: false, out var dataElement2);
			if (dataElement2 != null && dataElement2.SchemaId == GenericFda.SchemaId)
			{
				progress.NormalOutput.WriteLine("Detected GenericFda schema");
				flag = true;
			}
			else
			{
				progress.NormalOutput.WriteLine("Could not find storage manifest");
			}
			if (storeAsDataElements.StorageIndex.MapKey<CellManifest>(new IndexNodeId(GenericFdaGraph.RootCellId), storeAsDataElements.DataElements, throwIfKeyNotFound: false, throwIfDataElementNotFound: false, out var dataElement3) && !dataElement3.CurrentRevisionId.IsNil)
			{
				storeAsDataElements.StorageIndex.MapKey<RevisionManifest>(new IndexNodeId(dataElement3.CurrentRevisionId), storeAsDataElements.DataElements, throwIfKeyNotFound: false, throwIfDataElementNotFound: false, out dataElement);
			}
			if (dataElement == null)
			{
				dataElement = (from x in storeAsDataElements.DataElements.OfType<RevisionManifest>()
					orderby x.SerialNumber.Sequential
					select x).LastOrDefault();
				progress.NormalOutput.WriteLine("The current revision manifest could not be found, selecting the latest");
			}
			else
			{
				progress.NormalOutput.WriteLine("Found current revision manifest");
			}
			if (dataElement == null)
			{
				progress.NormalOutput.WriteLine("No available revision manifest, unable to repair");
				return null;
			}
			ObjectGroup[] objectGroups = (from x in (IEnumerable<DataElementId>)dataElement.ObjectGroupIds
				select storeAsDataElements.DataElements.GetDataElement<ObjectGroup>(x, nullIfNotFound: true, nullIfWrongType: true) into x
				where x != null
				select x).ToArray();
			RecoveredObjects recoveredObjects = new RecoveredObjects(objectGroups);
			RecoveredObjects.Object obj = recoveredObjects.TryGetObject(dataElement.RootObjectIds.FirstOrDefault((RootAndObjectId x) => x.RootId == RootId.Default).ObjectId);
			AtomBuilder atomBuilder = new AtomBuilder();
			bool foundGenericFdaData = false;
			if (obj == null)
			{
				progress.NormalOutput.WriteLine("No root object was recovered, unable to repair");
				return null;
			}
			if (!recoveredObjects.DepthFirstBuildStream(obj, null, atomBuilder, useZeroForMissingData, ref foundGenericFdaData))
			{
				progress.NormalOutput.WriteLine("Stream data is incomplete, unable to repair");
				return null;
			}
			Atom data = atomBuilder.FinishBuild();
			if (!foundGenericFdaData && (!flag.HasValue || !flag.Value))
			{
				progress.NormalOutput.WriteLine("No evidence of generic fda schema, unable to repair");
				return null;
			}
			using (new DisposalEscrow())
			{
				using (progress.CreateChildProgress("Reshredding and generating repaired Cobalt state"))
				{
					DataElementGraphStoreFromDataElements dataElementGraphStoreFromDataElements = new DataElementGraphStoreFromDataElements();
					GenericFdaSingleStreamNew genericFdaSingleStreamNew = new GenericFdaSingleStreamNew(new CellDataElementGraph(dataElementGraphStoreFromDataElements), GenericFdaNew.ContentStreamId);
					using (GenericFdaNew.UpdateTransaction updateTransaction = genericFdaSingleStreamNew.CreateUpdateTransaction())
					{
						genericFdaSingleStreamNew.CopyInto(data);
						updateTransaction.Commit();
					}
					return new DataElementsDump(dataElementGraphStoreFromDataElements.StoreAsDataElements);
				}
			}
		}
	}
}
