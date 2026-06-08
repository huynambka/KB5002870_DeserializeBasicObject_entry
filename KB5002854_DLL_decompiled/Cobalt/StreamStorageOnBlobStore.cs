using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.Serialization;
using Cobalt.StreamStorage;

namespace Cobalt;

public abstract class StreamStorageOnBlobStore : BxStoreUser, IStreamStorage
{
	public class TransactedStreamForWrite : ITransacted<Bytes>
	{
		private readonly StreamPath _streamPath;

		private readonly StreamStorageOnBlobStore _streamStorage;

		private StreamGraph _streamGraph;

		private CopyOnWriteAtom _copyOnWrite;

		private GenericFda _genericFda;

		private Bytes _genericFdaBytes;

		private CellGraph.SaveTransaction _genericFdaTransaction;

		public Bytes Object => _copyOnWrite ?? _genericFdaBytes;

		public TransactedStreamForWrite(StreamPath streamPath, StreamStorageOnBlobStore streamStorage)
		{
			_streamPath = streamPath;
			_streamStorage = streamStorage;
			SchemaSelector schemaSelector = SchemaSelector.Get(_streamStorage, streamPath.PartitionId, nullIfPartitionNotSupported: false);
			if (schemaSelector is StreamGraphSchemaSelector)
			{
				_streamGraph = ((StreamGraphSchemaSelector)schemaSelector).StreamGraph;
				_copyOnWrite = new CopyOnWriteAtom(_streamGraph.GetStreamData(streamPath.StreamId));
				return;
			}
			CellGraph.SaveOptions saveOptions = CellGraph.SaveOptions.CreateDefault();
			_genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
			_genericFdaBytes = _genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
			_genericFdaTransaction = new CellGraph.SaveTransaction(_genericFda.TheGraph, saveOptions);
		}

		public void Commit()
		{
			if (_streamGraph != null)
			{
				throw new NotImplementedException();
			}
			_genericFda.CommitChanges(_genericFdaTransaction);
			_genericFda = null;
			_genericFdaBytes = null;
			_genericFdaTransaction.Dispose();
			_genericFdaTransaction = null;
		}

		public void Abort()
		{
		}
	}

	private abstract class SchemaSelector
	{
		public abstract BxStore BxStore { get; }

		public static SchemaSelector Get(StreamStorageOnBlobStore streamStorage, FilePartitionId partitionId, bool nullIfPartitionNotSupported, TransactionContext transactionContext = TransactionContext.Normal, MultiSessionGraphMode multiSessionGraphMode = MultiSessionGraphMode.Standard)
		{
			streamStorage.GetBxStore(partitionId, transactionContext, nullIfPartitionNotSupported, out var bxStore, out var storeSchemaDetails);
			if (bxStore == null)
			{
				return null;
			}
			switch (storeSchemaDetails.StoreSchema)
			{
			case Cobalt.StoreSchema.GenericFda:
				return new GenericFdaSchemaSelector(bxStore, partitionId, transactionContext, multiSessionGraphMode);
			case Cobalt.StoreSchema.CurrentStreamGraph:
				return new StreamGraphSchemaSelector(bxStore, partitionId, transactionContext, multiSessionGraphMode, streamStorage.Config);
			case Cobalt.StoreSchema.Empty:
				if (partitionId.AsKnown == FilePartitionId.Known.Content)
				{
					return new GenericFdaSchemaSelector(bxStore, partitionId, transactionContext, multiSessionGraphMode);
				}
				return new StreamGraphSchemaSelector(bxStore, partitionId, transactionContext, multiSessionGraphMode, streamStorage.Config);
			default:
				throw new MissingCodeException();
			}
		}

		public static SchemaSelector Get(StreamStorageOnBlobStore streamStorage, StreamPath streamPath, bool nullIfPartitionNotSupported, TransactionContext transactionContext = TransactionContext.Normal, MultiSessionGraphMode multiSessionGraphMode = MultiSessionGraphMode.Standard)
		{
			return Get(streamStorage, streamPath.PartitionId, nullIfPartitionNotSupported, transactionContext, multiSessionGraphMode);
		}

		public static SchemaSelector Get(StreamStorageOnBlobStore streamStorage, ScopePath scopePath, bool nullIfPartitionNotSupported, TransactionContext transactionContext = TransactionContext.Normal, MultiSessionGraphMode multiSessionGraphMode = MultiSessionGraphMode.Standard)
		{
			return Get(streamStorage, scopePath.PartitionId, nullIfPartitionNotSupported, transactionContext, multiSessionGraphMode);
		}
	}

	private class GenericFdaSchemaSelector : SchemaSelector
	{
		private readonly BxStore _bxStore;

		public GenericFda GenericFda { get; private set; }

		public override BxStore BxStore => _bxStore;

		public GenericFdaSchemaSelector(BxStore bxStore, FilePartitionId partitionId, TransactionContext transactionContext, MultiSessionGraphMode multiSessionGraphMode)
		{
			DataElementGraphOnStore dataElementGraph = new DataElementGraphOnStore(bxStore, BxStoreUser.GetCellStorageConfig(bxStore.UnderlyingHostBlobStore, partitionId), transactionContext)
			{
				MultiSessionGraphMode = multiSessionGraphMode,
				CalculateDataElementCrcValues = false
			};
			GenericFda = new GenericFda(dataElementGraph, new GenericFda.Config
			{
				SingleUseOnFailure = true,
				ComputeDataHashes = true
			});
			_bxStore = bxStore;
		}
	}

	private class StreamGraphSchemaSelector : SchemaSelector
	{
		private readonly BxStore _bxStore;

		public StreamGraph StreamGraph { get; private set; }

		public override BxStore BxStore => _bxStore;

		public StreamGraphSchemaSelector(BxStore bxStore, FilePartitionId partitionId, TransactionContext transactionContext, MultiSessionGraphMode multiSessionGraphMode, StreamStorageConfig config)
		{
			StreamGraphStoreInBlobs store = new StreamGraphStoreInBlobs(bxStore, transactionContext);
			StreamGraph = new StreamGraph(store, null, config);
			_bxStore = bxStore;
		}
	}

	public StreamStorageConfig Config { get; private set; }

	static StreamStorageOnBlobStore()
	{
		TypeFactory<CobaltBaseTypeFactory>.Register();
		TypeFactory<CobaltCoreTypeFactory>.Register();
	}

	protected StreamStorageOnBlobStore(StreamStorageConfig config)
	{
		Config = config;
	}

	public ImmutableList<StreamPath> EnumerateStreams(ScopePath scopePath)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult streamStorageOperationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					StreamStorageOperationResult streamStorageOperationResult2 = new StreamStorageOperationResult(StreamStorageOperationKind.EnumerateStreams);
					streamStorageOperationResult2.StreamPath = scopePath;
					streamStorageOperationResult = streamStorageOperationResult2;
					current.AddOperationResult(streamStorageOperationResult);
					OnAddToOperationResult(streamStorageOperationResult);
				}
				try
				{
					Builder<StreamPath> val = ImmutableList.CreateBuilder<StreamPath>();
					if (StreamPath.Content.IsUnder(scopePath))
					{
						val.Add(StreamPath.Content);
					}
					SchemaSelector schemaSelector = SchemaSelector.Get(this, FilePartitionId.Preview, nullIfPartitionNotSupported: true);
					if (schemaSelector is StreamGraphSchemaSelector)
					{
						StreamGraph streamGraph = ((StreamGraphSchemaSelector)schemaSelector).StreamGraph;
						foreach (BinaryId objectId in streamGraph.GetObjectIds())
						{
							StreamPath previewStream = StreamPath.GetPreviewStream(objectId);
							if (previewStream.IsUnder(scopePath))
							{
								val.Add(previewStream);
							}
						}
					}
					else if (schemaSelector is GenericFdaSchemaSelector)
					{
						GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
						foreach (ExtendedGuid streamId in genericFda.StreamIds)
						{
							StreamPath previewStream2 = StreamPath.GetPreviewStream(streamId);
							if (previewStream2.IsUnder(scopePath))
							{
								val.Add(previewStream2);
							}
						}
					}
					if (streamStorageOperationResult != null)
					{
						streamStorageOperationResult.CountOfStreams = val.Count;
					}
					return val.ToImmutable();
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36540945u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(streamStorageOperationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	public Task<ImmutableList<StreamPath>> EnumerateStreamsAsync(ScopePath scopePath, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				return EnumerateStreams(scopePath);
			}
		});
	}

	public ImmutableList<StreamInfo> GetStreamInfo(IEnumerable<Cobalt.StreamStorage.Path> paths)
	{
		checked
		{
			using (CallContext.Ensure())
			{
				using (PushInstrumentationScope.CreateIfNotPushed())
				{
					StreamStorageOperationResult streamStorageOperationResult = null;
					InstrumentationScope current = InstrumentationScope.Current;
					if (current != null)
					{
						StreamStorageOperationResult streamStorageOperationResult2 = new StreamStorageOperationResult(StreamStorageOperationKind.GetStreamInfo);
						streamStorageOperationResult2.StreamPath = paths.FirstOrDefault();
						streamStorageOperationResult = streamStorageOperationResult2;
						current.AddOperationResult(streamStorageOperationResult);
						OnAddToOperationResult(streamStorageOperationResult);
					}
					try
					{
						Builder<StreamInfo> val = ImmutableList.CreateBuilder<StreamInfo>();
						foreach (KeyValuePair<FilePartitionId, List<Cobalt.StreamStorage.Path>> item in SortPathsByFilePartition(paths))
						{
							FilePartitionId key = item.Key;
							List<Cobalt.StreamStorage.Path> value = item.Value;
							SchemaSelector schemaSelector = SchemaSelector.Get(this, key, nullIfPartitionNotSupported: true);
							if (schemaSelector is StreamGraphSchemaSelector)
							{
								StreamGraph streamGraph = ((StreamGraphSchemaSelector)schemaSelector).StreamGraph;
								foreach (BinaryId objectId in streamGraph.GetObjectIds())
								{
									StreamPath streamPath = new StreamPath(key, objectId);
									if (value.Any((Cobalt.StreamStorage.Path x) => streamPath.IsUnderOrEqual(x)))
									{
										IStreamStorageObject stream = streamGraph.GetStream(objectId);
										val.Add(new StreamInfo(streamPath, exists: true, (ulong)stream.Length, null, null));
									}
									if (streamStorageOperationResult != null)
									{
										streamStorageOperationResult.CountOfStreams++;
									}
								}
							}
							else
							{
								if (!(schemaSelector is GenericFdaSchemaSelector))
								{
									continue;
								}
								GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
								foreach (ExtendedGuid streamId in genericFda.StreamIds)
								{
									StreamPath streamPath2 = new StreamPath(key, streamId);
									if (value.Any((Cobalt.StreamStorage.Path x) => streamPath2.IsUnderOrEqual(x)))
									{
										GenericFdaStream stream2 = genericFda.GetStream(streamId);
										val.Add(new StreamInfo(streamPath2, exists: true, (ulong)stream2.Length, stream2.GetXorHash(), null));
									}
									if (streamStorageOperationResult != null)
									{
										streamStorageOperationResult.CountOfStreams++;
									}
								}
							}
						}
						return val.ToImmutable();
					}
					catch (Exception exception)
					{
						ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729312u, HostServices.Current.MapExceptionToCobaltError(exception));
						LogExceptionInInstrumentationScope(streamStorageOperationResult, errorExceptionTag);
						throw errorExceptionTag;
					}
				}
			}
		}
	}

	public Task<ImmutableList<StreamInfo>> GetStreamInfoAsync(IEnumerable<Cobalt.StreamStorage.Path> paths, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				return GetStreamInfo(paths);
			}
		});
	}

	public IEnumerable<GetStreamDataResult> GetStreamData(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null)
	{
		checked
		{
			using (CallContext.Ensure())
			{
				using (PushInstrumentationScope.CreateIfNotPushed())
				{
					StreamStorageOperationResult streamStorageOperationResult = null;
					InstrumentationScope current = InstrumentationScope.Current;
					if (current != null)
					{
						StreamStorageOperationResult streamStorageOperationResult2 = new StreamStorageOperationResult(StreamStorageOperationKind.GetStreamData);
						streamStorageOperationResult2.StreamPath = streamPath;
						streamStorageOperationResult = streamStorageOperationResult2;
						current.AddOperationResult(streamStorageOperationResult);
						OnAddToOperationResult(streamStorageOperationResult);
					}
					try
					{
						List<GetStreamDataResult> list = new List<GetStreamDataResult>();
						SchemaSelector schemaSelector = SchemaSelector.Get(this, streamPath.PartitionId, nullIfPartitionNotSupported: false);
						if (schemaSelector is StreamGraphSchemaSelector)
						{
							StreamGraph streamGraph = ((StreamGraphSchemaSelector)schemaSelector).StreamGraph;
							Atom atom = streamGraph.GetStreamData(streamPath.StreamId) ?? Atom.Empty;
							ulong num = 0uL;
							foreach (Range streamRange in streamRanges)
							{
								Atom atom2 = Atom.CreateFromAtomSubset(atom, Range.Intersection(streamRange, Range.CreateFromFirstAndSize(0, (ulong)atom.Length)));
								num += (ulong)atom2.Length;
								list.Add(new GetStreamDataResult(atom2, streamRange, (ulong)atom.Length, null));
							}
							if (streamStorageOperationResult != null)
							{
								streamStorageOperationResult.StoreVersionInfo = schemaSelector.BxStore.StoreVersionInfo ?? default(BxStoreVersionInfo);
								streamStorageOperationResult.StoreSchema = StoreSchema.StreamGraph;
								streamStorageOperationResult.StreamLengthBefore = (ulong)atom.Length;
								streamStorageOperationResult.StreamLengthAfter = (ulong)atom.Length;
								streamStorageOperationResult.CountOfStreams = streamGraph.CountOfObjects;
								streamStorageOperationResult.BytesReadWritten = num;
							}
						}
						else
						{
							GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
							GenericFdaStream stream = genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
							ulong num2 = 0uL;
							foreach (Range streamRange2 in streamRanges)
							{
								Atom atom3 = Atom.CreateFromAtomSubset(Atom.CreateFromStream(new StreamFromBytes(stream)), Range.Intersection(streamRange2, Range.CreateFromFirstAndSize(0, (ulong)stream.Length)));
								num2 += (ulong)atom3.Length;
								list.Add(new GetStreamDataResult(atom3, streamRange2, (ulong)stream.Length, null));
							}
							if (streamStorageOperationResult != null)
							{
								streamStorageOperationResult.StoreVersionInfo = schemaSelector.BxStore.StoreVersionInfo ?? default(BxStoreVersionInfo);
								streamStorageOperationResult.StoreSchema = StoreSchema.StreamGraph;
								streamStorageOperationResult.StreamLengthBefore = (ulong)stream.Length;
								streamStorageOperationResult.StreamLengthAfter = (ulong)stream.Length;
								streamStorageOperationResult.CountOfStreams = genericFda.CountOfStreams;
								streamStorageOperationResult.BytesReadWritten = num2;
							}
						}
						return list;
					}
					catch (Exception exception)
					{
						ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729313u, HostServices.Current.MapExceptionToCobaltError(exception));
						LogExceptionInInstrumentationScope(streamStorageOperationResult, errorExceptionTag);
						throw errorExceptionTag;
					}
				}
			}
		}
	}

	public Task<IEnumerable<GetStreamDataResult>> GetStreamDataAsync(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				return GetStreamData(streamPath, streamRanges, coherencyToken);
			}
		});
	}

	public GetStreamDataResult GetStreamData(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null)
	{
		checked
		{
			using (CallContext.Ensure())
			{
				using (PushInstrumentationScope.CreateIfNotPushed())
				{
					StreamStorageOperationResult streamStorageOperationResult = null;
					InstrumentationScope current = InstrumentationScope.Current;
					if (current != null)
					{
						StreamStorageOperationResult streamStorageOperationResult2 = new StreamStorageOperationResult(StreamStorageOperationKind.GetStreamData);
						streamStorageOperationResult2.StreamPath = streamPath;
						streamStorageOperationResult = streamStorageOperationResult2;
						current.AddOperationResult(streamStorageOperationResult);
						OnAddToOperationResult(streamStorageOperationResult);
					}
					try
					{
						SchemaSelector schemaSelector = SchemaSelector.Get(this, streamPath.PartitionId, nullIfPartitionNotSupported: false);
						if (schemaSelector is StreamGraphSchemaSelector)
						{
							StreamGraph streamGraph = ((StreamGraphSchemaSelector)schemaSelector).StreamGraph;
							Atom atom = streamGraph.GetStreamData(streamPath.StreamId) ?? Atom.Empty;
							Atom atom2 = Atom.CreateFromAtomSubset(atom, Range.Intersection(streamRange, Range.CreateFromFirstAndSize(0, (ulong)atom.Length)));
							new StreamFromBytes(atom2).CopyTo(destStream);
							if (streamStorageOperationResult != null)
							{
								streamStorageOperationResult.StoreVersionInfo = schemaSelector.BxStore.StoreVersionInfo ?? default(BxStoreVersionInfo);
								streamStorageOperationResult.StreamLengthBefore = (ulong)atom.Length;
								streamStorageOperationResult.StreamLengthAfter = (ulong)atom.Length;
								streamStorageOperationResult.CountOfStreams = streamGraph.CountOfObjects;
								streamStorageOperationResult.BytesReadWritten = (ulong)atom2.Length;
							}
							return new GetStreamDataResult(null, streamRange, (ulong)atom2.Length, null);
						}
						GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
						GenericFdaStream stream = genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
						Atom atom3 = Atom.CreateFromAtomSubset(Atom.CreateFromStream(new StreamFromBytes(stream)), Range.Intersection(streamRange, Range.CreateFromFirstAndSize(0, (ulong)stream.Length)));
						new StreamFromBytes(atom3).CopyTo(destStream);
						if (streamStorageOperationResult != null)
						{
							streamStorageOperationResult.StoreVersionInfo = schemaSelector.BxStore.StoreVersionInfo ?? default(BxStoreVersionInfo);
							streamStorageOperationResult.StreamLengthBefore = (ulong)stream.Length;
							streamStorageOperationResult.StreamLengthAfter = (ulong)stream.Length;
							streamStorageOperationResult.CountOfStreams = genericFda.CountOfStreams;
							streamStorageOperationResult.BytesReadWritten = (ulong)atom3.Length;
						}
						return new GetStreamDataResult(null, streamRange, (ulong)atom3.Length, null);
					}
					catch (Exception exception)
					{
						ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729314u, HostServices.Current.MapExceptionToCobaltError(exception));
						LogExceptionInInstrumentationScope(streamStorageOperationResult, errorExceptionTag);
						throw errorExceptionTag;
					}
				}
			}
		}
	}

	public Task<GetStreamDataResult> GetStreamDataAsync(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				return GetStreamData(streamPath, streamRange, destStream, coherencyToken);
			}
		});
	}

	public void SetStreamData(IEnumerable<SetStreamData> streamsToSet)
	{
		StreamPath primaryStream = streamsToSet.Select((SetStreamData x) => x.StreamPath).FirstOrDefault();
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult operationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					operationResult = new StreamStorageOperationResult(StreamStorageOperationKind.SetStreamData)
					{
						StreamPath = primaryStream
					};
					current.AddOperationResult(operationResult);
					OnAddToOperationResult(operationResult);
				}
				try
				{
					if (!streamsToSet.Select((SetStreamData x) => x.StreamPath.Scope).AreAllElementsTheSame(out var value))
					{
						throw new ArgumentException("All stream paths must be under the same scope");
					}
					if (value.IsUnderOrEqual(ScopePath.Content))
					{
						List<SetStreamData> list = new List<SetStreamData>();
						foreach (SetStreamData item in streamsToSet)
						{
							using CobaltStream cobaltStream = item.Data.GetAsStream();
							bool flag;
							using (CobaltStream cobaltStream2 = cobaltStream.Fork())
							{
								flag = PackagingFormat.IsPackage(cobaltStream2);
							}
							if (flag)
							{
								PackagingUtils.PutStream(cobaltStream, GetCobaltEndpointForNonStreamUpload());
							}
							else
							{
								list.Add(item);
							}
						}
						StreamStorageUtils.SetStreamDataUsingFragmentSessionIfNecessary(this, delegate(IEnumerable<SetStreamData> streams)
						{
							SetStreamDataInternal(streams, primaryStream, operationResult);
						}, list, HostServices.Current.UploadBufferBlockSize);
					}
					else
					{
						SetStreamDataInternal(streamsToSet, primaryStream, operationResult);
					}
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729315u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(operationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	private void SetStreamDataInternal(IEnumerable<SetStreamData> streamsToSet, StreamPath pathToInstrument, StreamStorageOperationResult operationResult)
	{
		if (!streamsToSet.Any())
		{
			return;
		}
		if (!streamsToSet.Select((SetStreamData x) => x.StreamPath.Scope).AreAllElementsTheSame(out var value))
		{
			throw new ArgumentException("All stream paths must be under the same scope");
		}
		SchemaSelector schemaSelector = SchemaSelector.Get(this, value, nullIfPartitionNotSupported: false);
		checked
		{
			if (schemaSelector is StreamGraphSchemaSelector)
			{
				StreamGraph streamGraph = ((StreamGraphSchemaSelector)schemaSelector).StreamGraph;
				using DataElementGraphUpdate dataElementGraphUpdate = streamGraph.CreateUpdateTransaction();
				foreach (SetStreamData item in streamsToSet)
				{
					if (item.IsDiffGram)
					{
						throw new NotSupportedException();
					}
					if (operationResult != null && item.StreamPath == pathToInstrument)
					{
						operationResult.StreamLengthBefore = (ulong)(streamGraph.GetStreamData(item.StreamPath.StreamId)?.Length ?? 0);
						operationResult.StreamLengthAfter = (item.Data.Length.HasValue ? ((ulong)item.Data.Length.Value) : 0);
						operationResult.CountOfStreams = streamGraph.CountOfObjects;
						if (item.Data.Length.HasValue)
						{
							operationResult.BytesReadWritten += (ulong)item.Data.Length.Value;
						}
					}
					streamGraph.SetStream(item.StreamPath.StreamId, item.Data.GetAsAtom());
					if (operationResult != null && item.StreamPath == pathToInstrument)
					{
						operationResult.StoreVersionInfo = schemaSelector.BxStore.StoreVersionInfo ?? default(BxStoreVersionInfo);
					}
				}
				dataElementGraphUpdate.Commit();
				return;
			}
			GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
			DataElementGraphOnStore dataElementGraphOnStore = (DataElementGraphOnStore)genericFda.TheGraph.TheDataElementGraph;
			CellGraph.SaveOptions saveOptions = CellGraph.SaveOptions.CreateDefault();
			using PushExtendedGuidAllocator pushExtendedGuidAllocator = new PushExtendedGuidAllocator();
			using CellGraph.SaveTransaction saveTransaction = new CellGraph.SaveTransaction(genericFda.TheGraph, saveOptions);
			pushExtendedGuidAllocator.Allocator = dataElementGraphOnStore.ExtendedGuidAllocator;
			foreach (SetStreamData item2 in streamsToSet)
			{
				GenericFdaStream stream = genericFda.GetStream(item2.StreamPath.StreamId.AsExtendedGuid);
				if (operationResult != null && item2.StreamPath == pathToInstrument)
				{
					operationResult.StreamLengthBefore = (ulong)(stream?.Length ?? 0);
				}
				if (item2.IsDiffGram)
				{
					Atom oldData = Atom.CreateFromBytesCopy(stream);
					DiffGram diffGram = CobaltSerializable.Deserialize<DiffGram>(item2.Data.GetAsAtom());
					Atom data = diffGram.ApplyTo(oldData);
					stream.CopyFrom(data);
				}
				else
				{
					stream.CopyFrom(item2.Data.GetAsBytes());
				}
				if (operationResult != null && item2.StreamPath == pathToInstrument)
				{
					operationResult.StreamLengthAfter = (ulong)stream.Length;
					operationResult.CountOfStreams = genericFda.CountOfStreams;
					operationResult.StoreVersionInfo = schemaSelector.BxStore.StoreVersionInfo ?? default(BxStoreVersionInfo);
					if (item2.Data.Length.HasValue)
					{
						operationResult.BytesReadWritten += (ulong)item2.Data.Length.Value;
					}
				}
				if (item2.ExpectedFinalDataHash != null && genericFda.DataHashingEnabled)
				{
					bool success;
					byte[] dataHashForCommittedGraph = stream.GetDataHashForCommittedGraph(out success, DataHashComputeOption.ComputeUnhashedNodes);
					if (!success || !ByteArrayUtils.AreEqualBytes(dataHashForCommittedGraph, item2.ExpectedFinalDataHash.DataHash))
					{
						Log.WriteTag(23660549u, ComponentId.FileHashing, Log.Level.Error, "Client provided file hash failed validation: possible corruption.");
						throw new ErrorExceptionTag(23660550u, ErrorValue.FileHashDoesNotMatch);
					}
				}
			}
			genericFda.CommitChanges(saveTransaction);
		}
	}

	public Task SetStreamDataAsync(IEnumerable<SetStreamData> streamsToSet, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				SetStreamData(streamsToSet);
			}
		});
	}

	public ITransacted<Bytes> GetStreamForWrite(StreamPath streamPath)
	{
		return new TransactedStreamForWrite(streamPath, this);
	}

	public void RemoveStreams(IEnumerable<Cobalt.StreamStorage.Path> paths)
	{
		Cobalt.StreamStorage.Path streamPath = paths.FirstOrDefault();
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult operationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					StreamStorageOperationResult streamStorageOperationResult = new StreamStorageOperationResult(StreamStorageOperationKind.RemoveStreams);
					streamStorageOperationResult.StreamPath = streamPath;
					operationResult = streamStorageOperationResult;
					current.AddOperationResult(operationResult);
					OnAddToOperationResult(operationResult);
				}
				try
				{
					foreach (KeyValuePair<FilePartitionId, List<Cobalt.StreamStorage.Path>> item in SortPathsByFilePartition(paths))
					{
						FilePartitionId key = item.Key;
						List<Cobalt.StreamStorage.Path> value = item.Value;
						SchemaSelector schemaSelector = SchemaSelector.Get(this, key, nullIfPartitionNotSupported: true);
						if (schemaSelector is StreamGraphSchemaSelector)
						{
							throw new NotImplementedException();
						}
						if (!(schemaSelector is GenericFdaSchemaSelector))
						{
							continue;
						}
						GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
						DataElementGraphOnStore dataElementGraphOnStore = (DataElementGraphOnStore)genericFda.TheGraph.TheDataElementGraph;
						CellGraph.SaveOptions saveOptions = CellGraph.SaveOptions.CreateDefault();
						using PushExtendedGuidAllocator pushExtendedGuidAllocator = new PushExtendedGuidAllocator();
						using CellGraph.SaveTransaction saveTransaction = new CellGraph.SaveTransaction(genericFda.TheGraph, saveOptions);
						pushExtendedGuidAllocator.Allocator = dataElementGraphOnStore.ExtendedGuidAllocator;
						if (value.Contains(new ScopePath(key)))
						{
							ExtendedGuid[] array = genericFda.StreamIds.ToArray();
							foreach (ExtendedGuid streamId in array)
							{
								genericFda.DeleteStream(streamId);
							}
						}
						else
						{
							foreach (StreamPath item2 in value.OfType<StreamPath>())
							{
								genericFda.DeleteStream(item2.StreamId.AsExtendedGuid);
							}
						}
						genericFda.CommitChanges(saveTransaction);
					}
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729344u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(operationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	public Task RemoveStreamsAsync(IEnumerable<Cobalt.StreamStorage.Path> paths, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				RemoveStreams(paths);
			}
		});
	}

	public UpdateSessionStatus CreateStreamUpdateSession(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult operationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					StreamStorageOperationResult streamStorageOperationResult = new StreamStorageOperationResult(StreamStorageOperationKind.CreateStreamUpdateSession);
					streamStorageOperationResult.StreamPath = streamPath;
					operationResult = streamStorageOperationResult;
					current.AddOperationResult(operationResult);
					OnAddToOperationResult(operationResult);
				}
				try
				{
					SchemaSelector schemaSelector = SchemaSelector.Get(this, streamPath, nullIfPartitionNotSupported: false, TransactionContext.MultiSession);
					if (schemaSelector is StreamGraphSchemaSelector)
					{
						throw new NotImplementedException();
					}
					GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
					DataElementGraphOnStore dataElementGraphOnStore = (DataElementGraphOnStore)genericFda.TheGraph.TheDataElementGraph;
					CellGraph.SaveOptions saveOptions = CellGraph.SaveOptions.CreateDefault();
					using PushExtendedGuidAllocator pushExtendedGuidAllocator = new PushExtendedGuidAllocator();
					using CellGraph.SaveTransaction saveTransaction = new CellGraph.SaveTransaction(genericFda.TheGraph, saveOptions);
					pushExtendedGuidAllocator.Allocator = dataElementGraphOnStore.ExtendedGuidAllocator;
					GenericFdaStream stream = genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
					if (Flight.IsActive(3718))
					{
						stream.StartMultiSessionCopy(sessionId);
					}
					else
					{
						stream.StartMultiSessionCopy(sessionId, new FixedChunkAnalyzer(new UnitOfChangeAnalysis.Config()));
					}
					saveTransaction.BlackBoxWriter.AddRecord(new BlackBoxCreateStreamUpdateSessionRecord());
					genericFda.CommitChanges(saveTransaction);
					return GetUpdateSessionStatus(stream);
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729345u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(operationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	public Task<UpdateSessionStatus> CreateStreamUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				return CreateStreamUpdateSessionAsync(streamPath, sessionId, coherencyToken);
			}
		});
	}

	public ulong StreamFragmentUpdate(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult operationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					StreamStorageOperationResult streamStorageOperationResult = new StreamStorageOperationResult(StreamStorageOperationKind.StreamFragmentUpdate);
					streamStorageOperationResult.StreamPath = streamPath;
					operationResult = streamStorageOperationResult;
					current.AddOperationResult(operationResult);
					OnAddToOperationResult(operationResult);
				}
				try
				{
					SchemaSelector schemaSelector = SchemaSelector.Get(this, streamPath, nullIfPartitionNotSupported: false, TransactionContext.MultiSession);
					if (schemaSelector is StreamGraphSchemaSelector)
					{
						throw new NotImplementedException();
					}
					GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
					DataElementGraphOnStore dataElementGraphOnStore = (DataElementGraphOnStore)genericFda.TheGraph.TheDataElementGraph;
					CellGraph.SaveOptions saveOptions = CellGraph.SaveOptions.CreateDefault();
					using PushExtendedGuidAllocator pushExtendedGuidAllocator = new PushExtendedGuidAllocator();
					using CellGraph.SaveTransaction saveTransaction = new CellGraph.SaveTransaction(genericFda.TheGraph, saveOptions);
					pushExtendedGuidAllocator.Allocator = dataElementGraphOnStore.ExtendedGuidAllocator;
					GenericFdaStream stream = genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
					Atom data2;
					Range streamRange2;
					if (isDiffGram)
					{
						DiffGram diffGram = DiffGram.DeserializeFromBinary(data.GetAsAtom());
						Atom oldData = Atom.CreateFromStream(new StreamFromBytes(stream));
						data2 = diffGram.ApplyTo(oldData);
						streamRange2 = diffGram.UpdatedDataRange;
					}
					else
					{
						data2 = data.GetAsAtom();
						streamRange2 = streamRange;
					}
					stream.AddToMultiSessionCopy(sessionId, streamRange2, data2, expectedFinalLength);
					saveTransaction.BlackBoxWriter.AddRecord(new BlackBoxStreamFragmentUpdateRecord());
					genericFda.CommitChanges(saveTransaction);
					return stream.MultiSessionLength;
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729346u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(operationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	public Task<ulong> StreamFragmentUpdateAsync(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				return StreamFragmentUpdate(streamPath, sessionId, streamRange, data, expectedFinalLength, isDiffGram, coherencyToken);
			}
		});
	}

	public void CommitUpdateSession(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult operationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					StreamStorageOperationResult streamStorageOperationResult = new StreamStorageOperationResult(StreamStorageOperationKind.CommitUpdateSession);
					streamStorageOperationResult.StreamPath = streamPath;
					operationResult = streamStorageOperationResult;
					current.AddOperationResult(operationResult);
					OnAddToOperationResult(operationResult);
				}
				try
				{
					SchemaSelector schemaSelector = SchemaSelector.Get(this, streamPath, nullIfPartitionNotSupported: false, TransactionContext.MultiSession);
					if (schemaSelector is StreamGraphSchemaSelector)
					{
						throw new NotImplementedException();
					}
					GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
					DataElementGraphOnStore dataElementGraphOnStore = (DataElementGraphOnStore)genericFda.TheGraph.TheDataElementGraph;
					CellGraph.SaveOptions saveOptions = new CellGraph.SaveOptions();
					saveOptions.StoreUpdateOptions = new StoreUpdateOptions(TransactionContext.FinalMultiSession);
					saveOptions.SessionId = sessionId;
					CellGraph.SaveOptions saveOptions2 = saveOptions;
					using PushExtendedGuidAllocator pushExtendedGuidAllocator = new PushExtendedGuidAllocator();
					using CellGraph.SaveTransaction saveTransaction = new CellGraph.SaveTransaction(genericFda.TheGraph, saveOptions2);
					pushExtendedGuidAllocator.Allocator = dataElementGraphOnStore.ExtendedGuidAllocator;
					GenericFdaStream stream = genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
					if (stream.MultiSessionId != sessionId)
					{
						if (!(sessionId == dataElementGraphOnStore.TheMasterInfo.LastModifiedSession))
						{
							throw new ErrorExceptionTag(24478610u, ErrorValue.StreamUpdateSessionNotFound);
						}
						return;
					}
					if (expectedLength.HasValue && stream.MultiSessionLength != expectedLength.Value)
					{
						throw new ErrorExceptionTag(23660551u, ErrorValue.StreamUpdateSessionIncomplete);
					}
					if (stream.MultiSessionExpectedFinalLength.HasValue)
					{
						ulong? multiSessionExpectedFinalLength = stream.MultiSessionExpectedFinalLength;
						ulong multiSessionLength = stream.MultiSessionLength;
						if (multiSessionExpectedFinalLength.GetValueOrDefault() != multiSessionLength || !multiSessionExpectedFinalLength.HasValue || stream.MultiSessionExpectedFinalLength != expectedLength)
						{
							throw new ErrorExceptionTag(23660552u, ErrorValue.StreamUpdateSessionLengthMismatch);
						}
					}
					GenericFdaShreddingMetrics metrics = new GenericFdaShreddingMetrics();
					stream.CommitMultiSessionCopy(sessionId, metrics);
					if (expectedFinalDataHash != null && genericFda.DataHashingEnabled)
					{
						bool success;
						byte[] dataHashForCommittedGraph = stream.GetDataHashForCommittedGraph(out success, DataHashComputeOption.ComputeUnhashedNodes);
						if (!success || !ByteArrayUtils.AreEqualBytes(dataHashForCommittedGraph, expectedFinalDataHash.DataHash))
						{
							Log.WriteTag(23660553u, ComponentId.FileHashing, Log.Level.Error, "Client provided file hash failed validation: possible corruption.");
							throw new ErrorExceptionTag(23660554u, ErrorValue.FileHashDoesNotMatch);
						}
					}
					saveTransaction.BlackBoxWriter.AddRecord(new BlackBoxCommitStreamUpdateRecord());
					genericFda.CommitChanges(saveTransaction);
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729347u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(operationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	public Task CommitUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				CommitUpdateSession(streamPath, sessionId, expectedLength, coherencyToken, expectedFinalDataHash);
			}
		});
	}

	public void AbortUpdateSession(StreamPath streamPath, ArrayGuid sessionId)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult operationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					StreamStorageOperationResult streamStorageOperationResult = new StreamStorageOperationResult(StreamStorageOperationKind.AbortUpdateSession);
					streamStorageOperationResult.StreamPath = streamPath;
					operationResult = streamStorageOperationResult;
					current.AddOperationResult(operationResult);
					OnAddToOperationResult(operationResult);
				}
				try
				{
					SchemaSelector schemaSelector = SchemaSelector.Get(this, streamPath, nullIfPartitionNotSupported: false, TransactionContext.MultiSession);
					if (schemaSelector is StreamGraphSchemaSelector)
					{
						throw new NotImplementedException();
					}
					GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
					DataElementGraphOnStore dataElementGraphOnStore = (DataElementGraphOnStore)genericFda.TheGraph.TheDataElementGraph;
					CellGraph.SaveOptions saveOptions = CellGraph.SaveOptions.CreateDefault();
					using PushExtendedGuidAllocator pushExtendedGuidAllocator = new PushExtendedGuidAllocator();
					using CellGraph.SaveTransaction saveTransaction = new CellGraph.SaveTransaction(genericFda.TheGraph, saveOptions);
					pushExtendedGuidAllocator.Allocator = dataElementGraphOnStore.ExtendedGuidAllocator;
					GenericFdaStream stream = genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
					stream.AbortMultiSessionCopy(sessionId);
					saveTransaction.BlackBoxWriter.AddRecord(new BlackBoxAbortStreamUpdateRecord());
					genericFda.CommitChanges(saveTransaction);
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729348u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(operationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	public Task AbortUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				AbortUpdateSession(streamPath, sessionId);
			}
		});
	}

	public UpdateSessionStatus GetUpdateSessionStatus(StreamPath streamPath, ArrayGuid sessionId)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult operationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					StreamStorageOperationResult streamStorageOperationResult = new StreamStorageOperationResult(StreamStorageOperationKind.GetUpdateSessionStatus);
					streamStorageOperationResult.StreamPath = streamPath;
					operationResult = streamStorageOperationResult;
					current.AddOperationResult(operationResult);
					OnAddToOperationResult(operationResult);
				}
				try
				{
					SchemaSelector schemaSelector = SchemaSelector.Get(this, streamPath, nullIfPartitionNotSupported: false, TransactionContext.MultiSession);
					if (schemaSelector is StreamGraphSchemaSelector)
					{
						throw new NotImplementedException();
					}
					GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
					GenericFdaStream stream = genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
					if (!stream.IsMultiSessionPending || (sessionId != ArrayGuid.Empty && sessionId != stream.MultiSessionId))
					{
						throw new ErrorExceptionTag(23660555u, ErrorValue.StreamUpdateSessionNotFound);
					}
					return GetUpdateSessionStatus(stream);
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729349u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(operationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	public Task<UpdateSessionStatus> GetUpdateSessionStatusAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				return GetUpdateSessionStatus(streamPath, sessionId);
			}
		});
	}

	public Manifest GetStreamManifest(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken = null)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult operationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					StreamStorageOperationResult streamStorageOperationResult = new StreamStorageOperationResult(StreamStorageOperationKind.GetStreamManifest);
					streamStorageOperationResult.StreamPath = streamPath;
					operationResult = streamStorageOperationResult;
					current.AddOperationResult(operationResult);
					OnAddToOperationResult(operationResult);
				}
				try
				{
					SchemaSelector schemaSelector = SchemaSelector.Get(this, streamPath, nullIfPartitionNotSupported: false);
					if (schemaSelector is StreamGraphSchemaSelector)
					{
						throw new NotImplementedException();
					}
					GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
					GenericFdaStream stream = genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
					return Manifest.Compute(stream, new DeltaSyncConfig(analysisType));
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729350u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(operationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	public Task<Manifest> GetStreamManifestAsync(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				return GetStreamManifest(streamPath, analysisType, coherencyToken);
			}
		});
	}

	public DiffGram GetStreamDiffGram(StreamPath streamPath, Manifest manifest)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.CreateIfNotPushed())
			{
				StreamStorageOperationResult operationResult = null;
				InstrumentationScope current = InstrumentationScope.Current;
				if (current != null)
				{
					StreamStorageOperationResult streamStorageOperationResult = new StreamStorageOperationResult(StreamStorageOperationKind.GetStreamDiffGram);
					streamStorageOperationResult.StreamPath = streamPath;
					operationResult = streamStorageOperationResult;
					current.AddOperationResult(operationResult);
					OnAddToOperationResult(operationResult);
				}
				try
				{
					SchemaSelector schemaSelector = SchemaSelector.Get(this, streamPath, nullIfPartitionNotSupported: false);
					if (schemaSelector is StreamGraphSchemaSelector)
					{
						throw new NotImplementedException();
					}
					GenericFda genericFda = ((GenericFdaSchemaSelector)schemaSelector).GenericFda;
					GenericFdaStream stream = genericFda.GetStream(streamPath.StreamId.AsExtendedGuid);
					return DiffGram.Compute(manifest, stream);
				}
				catch (Exception exception)
				{
					ErrorExceptionTag errorExceptionTag = new ErrorExceptionTag(36729351u, HostServices.Current.MapExceptionToCobaltError(exception));
					LogExceptionInInstrumentationScope(operationResult, errorExceptionTag);
					throw errorExceptionTag;
				}
			}
		}
	}

	public Task<DiffGram> GetStreamDiffGramAsync(StreamPath streamPath, Manifest manifest, AsyncArgs asyncArgs = null)
	{
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				return GetStreamDiffGram(streamPath, manifest);
			}
		});
	}

	protected virtual InstrumentationScope CreateInstrumentationScope()
	{
		return null;
	}

	protected virtual void OnAddToOperationResult(StreamStorageOperationResult operationResult)
	{
	}

	protected virtual CobaltEndpoint GetCobaltEndpointForNonStreamUpload()
	{
		throw new NotSupportedException();
	}

	internal static UpdateSessionStatus GetUpdateSessionStatus(GenericFdaStream genericFdaStream)
	{
		Range nextExpectedRanges = Range.CreateFromMinMax(genericFdaStream.MultiSessionLength, (ulong)(((long?)genericFdaStream.MultiSessionExpectedFinalLength) ?? (-1L)));
		return new UpdateSessionStatus(genericFdaStream.MultiSessionId, genericFdaStream.MultiSessionExpirationDateTime, nextExpectedRanges, genericFdaStream.MultiSessionExpectedFinalLength, null);
	}

	private static IDictionary<FilePartitionId, List<Cobalt.StreamStorage.Path>> SortPathsByFilePartition(IEnumerable<Cobalt.StreamStorage.Path> paths)
	{
		Dictionary<FilePartitionId, List<Cobalt.StreamStorage.Path>> dictionary = new Dictionary<FilePartitionId, List<Cobalt.StreamStorage.Path>>();
		foreach (Cobalt.StreamStorage.Path path in paths)
		{
			ScopePath scopePath = path as ScopePath;
			if (scopePath != null && scopePath == ScopePath.Root)
			{
				dictionary.Clear();
				dictionary.Add(FilePartitionId.Content, new List<Cobalt.StreamStorage.Path>(ScopePath.Content.AsEnumerable()));
				dictionary.Add(FilePartitionId.Preview, new List<Cobalt.StreamStorage.Path>(ScopePath.Preview.AsEnumerable()));
				dictionary.Add(FilePartitionId.DurableMetadata, new List<Cobalt.StreamStorage.Path>(ScopePath.DurableMetadata.AsEnumerable()));
				return dictionary;
			}
			dictionary.GetAddIfNot(path.PartitionId).Add(path);
		}
		return dictionary;
	}

	private void LogExceptionInInstrumentationScope(StreamStorageOperationResult operationResult, Exception e)
	{
		if (operationResult != null)
		{
			operationResult.TheResult = Error.FromException(e);
		}
	}
}
