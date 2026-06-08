using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Cobalt.BranchStorage;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class CopyCellStorage : CopyStorage<CobaltEndpoint>
{
	public ulong BufferSize { get; set; }

	public Filter Filter { get; set; }

	public bool AllowFragments { get; set; }

	public Knowledge KnowledgeBefore { get; set; }

	public StorageIndex CoherencyStorageIndex { get; set; }

	public bool ImplyNullExpectedIfNoMapping { get; set; }

	public bool FullFileReplacePut { get; set; }

	public VersionToken Version { get; set; }

	public bool UserContentEquivalentVersionOk { get; set; }

	public Knowledge DestKnowledgeAfter { get; private set; }

	public Knowledge SourceKnowledgeAfter { get; private set; }

	public StorageIndex StorageIndexAfter { get; private set; }

	public ulong BytesCopied { get; private set; }

	public VersionToken SourceVersionToken { get; private set; }

	public bool UserContentEquivalentVersionReturned { get; private set; }

	public VersionToken DestVersionToken { get; private set; }

	public bool NonGenericSchema { get; set; }

	public Branch.UploadOptions UploadOptions { get; set; }

	public bool HandleOutOfDateSourceKnowledge { get; set; }

	public bool CopiedOnlyExtendedCoherencyChanges { get; private set; }

	public VersionToken PreChangeVersionToken { get; private set; }

	public bool PreChangeVersionTokenIsRestorable { get; private set; }

	public ImmutableList<ContentPropertyNamespaceAndId> ContentPropertiesToReturn { get; set; }

	public ImmutableList<ContentProperty> QueriedContentProperties { get; private set; }

	public CopyCellStorage(CobaltEndpoint source, CobaltEndpoint dest)
		: base(source, dest)
	{
	}

	public override Task<bool> CopyAsync(AsyncArgs asyncArgs = null, bool throwAnyErrors = true, bool executeSynchronously = false)
	{
		return CopyAsync(asyncArgs, null, null, null, null, throwAnyErrors, executeSynchronously);
	}

	public bool Copy(Progress progress = null, Action<PutChangesRequest> beforeTargetPut = null, Action<PutChangesRequest> afterTargetPut = null, Action<QueryChangesRequest> beforeSourceQuery = null, Action<QueryChangesRequest> afterSourceQuery = null, bool throwAnyErrors = true)
	{
		return CopyAsync(new AsyncArgs(progress), beforeTargetPut, afterTargetPut, beforeSourceQuery, afterSourceQuery, throwAnyErrors, executeSynchronously: true).GetAwaiter().GetResult();
	}

	public async Task<bool> CopyAsync(AsyncArgs asyncArgs = null, Action<PutChangesRequest> beforeTargetPut = null, Action<PutChangesRequest> afterTargetPut = null, Action<QueryChangesRequest> beforeSourceQuery = null, Action<QueryChangesRequest> afterSourceQuery = null, bool throwAnyErrors = true, bool executeSynchronously = false)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		checked
		{
			using (CallContext.Set(asyncArgs))
			{
				SourceKnowledgeAfter = KnowledgeBefore;
				DestKnowledgeAfter = null;
				UploadOptions = UploadOptions ?? Branch.UploadOptions.Default;
				using (Progress.Ensure(asyncArgs.Progress, "Copying CellStorage"))
				{
					StorageIndex committedStorageIndex = null;
					int roundtripCount = 0;
					bool hadPartial = false;
					bool keepLooping;
					do
					{
						RequestBatch sourceRequestBatch = new RequestBatch();
						QueryChangesRequest query = sourceRequestBatch.QueryChanges();
						query.Input = new QueryChangesRequest.InputType
						{
							Knowledge = SourceKnowledgeAfter,
							DataElementQuotaInBytes = BufferSize,
							AllowFragments = AllowFragments,
							TheFilter = Filter,
							Version = Version,
							UserContentEquivalentVersionOk = UserContentEquivalentVersionOk,
							ContentPropertiesToReturn = ContentPropertiesToReturn
						};
						if (base.UserAgent != null)
						{
							sourceRequestBatch.CoreRequestBatchOption.Input.UserAgent = base.UserAgent;
						}
						sourceRequestBatch.CoreRequestBatchOption.Input.RoundtripClientScenario = base.RoundtripClientScenario;
						sourceRequestBatch.CellRequestBatchOption.Input.ReturnVersionIdKnowledge = true;
						beforeSourceQuery?.Invoke(query);
						if (executeSynchronously)
						{
							base.Source.ExecuteRequestBatchWithRetry(sourceRequestBatch, Progress.Nil, base.MaxTries, base.WaitTime);
						}
						else
						{
							using (CallContext.PauseForThreadSwitch())
							{
								await base.Source.ExecuteRequestBatchWithRetryAsync(sourceRequestBatch, base.MaxTries, base.WaitTime, asyncArgs.Get(default(NoWorkValue)));
							}
						}
						afterSourceQuery?.Invoke(query);
						if (query.Failed)
						{
							base.SourceError = query.Error;
							if (throwAnyErrors)
							{
								query.ThrowIfError();
							}
							return false;
						}
						DataElementCollection sourceDataElements = sourceRequestBatch.CellRequestBatchOption.Output.ResponseDataElementCollection;
						VersionTokenKnowledge versionTokenKnowledge = query.Output.LearnedKnowledge.GetContainedKnowledge<VersionTokenKnowledge>();
						if (versionTokenKnowledge != null)
						{
							SourceVersionToken = versionTokenKnowledge.VersionToken;
						}
						UserContentEquivalentVersionReturned = query.Output.UserContentEquivalentVersionReturned;
						if (query.WssCellRequestOption.Output.HaveOnlyDemotionChanges.HasValue)
						{
							CopiedOnlyExtendedCoherencyChanges |= query.WssCellRequestOption.Output.HaveOnlyDemotionChanges.Value;
						}
						QueriedContentProperties = query.Output.QueriedContentProperties;
						PutChangesRequest.Type putChangesType;
						if (query.Output.IsPartialResult)
						{
							hadPartial = true;
							putChangesType = PutChangesRequest.Type.Partial;
						}
						else
						{
							putChangesType = (hadPartial ? PutChangesRequest.Type.LastPartial : PutChangesRequest.Type.Single);
						}
						RequestBatch destRequestBatch = new RequestBatch();
						PutChangesRequest put = destRequestBatch.PutChanges();
						put.Input = new PutChangesRequest.InputType
						{
							StorageIndexId = query.Output.StorageIndexId,
							PutChangesType = putChangesType,
							ImplyNullExpectedIfNoMapping = ImplyNullExpectedIfNoMapping,
							FullFileReplacePut = FullFileReplacePut,
							FavorCoherencyFailureOverNotFound = true,
							ExtendedCoherencyUpdate = UploadOptions.RequestExtendedCoherencyWrite,
							RequestedVersioningBehavior = UploadOptions.RequestedVersioningBehavior
						};
						put.CellRequestBatchOption.Input.NonGenericSchema = NonGenericSchema;
						put.CellRequestBatchOption.Input.ReturnVersionIdKnowledge = true;
						if (UploadOptions.LastModifiedTime.HasValue)
						{
							put.RequestOptions.Option<WssCellRequestOption>().Input.LastModifiedTime = UploadOptions.LastModifiedTime;
						}
						if (UploadOptions.VectorClock != null)
						{
							put.RequestBatch.RequestBatchOptions.Option<CellRequestBatchOption>().Input.CollabVectorClockUpdates = UploadOptions.VectorClock;
						}
						if (UploadOptions.ContentPropertiesToUpdate != null && putChangesType != PutChangesRequest.Type.Partial)
						{
							put.Input.ContentPropertiesToUpdate = UploadOptions.ContentPropertiesToUpdate;
						}
						destRequestBatch.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElements(sourceDataElements);
						if (putChangesType != PutChangesRequest.Type.Partial)
						{
							if (CoherencyStorageIndex != null)
							{
								IndexEntry indexEntry = CoherencyStorageIndex.IndexEntries.FirstOrDefault((IndexEntry x) => x.IndexNodeType == IndexNodeType.CellId);
								IndexEntry indexEntry2 = CoherencyStorageIndex.IndexEntries.FirstOrDefault((IndexEntry x) => x.IndexNodeType == IndexNodeType.RevisionId);
								if (indexEntry != null && indexEntry2 != null)
								{
									CellManifest.Builder builder = new CellManifest.Builder(indexEntry.Edge.TargetNodeId, SerialNumber.New());
									builder.CurrrentRevisionId = indexEntry2.IndexNodeId.AsRevisionId();
									CellManifest.Builder builder2 = builder;
									destRequestBatch.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElement(builder2.FinishBuild());
								}
								put.Input.StorageIndexIdExpected = CoherencyStorageIndex.Id;
								destRequestBatch.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElement(CoherencyStorageIndex);
							}
							ImplyNullExpectedIfNoMapping = ImplyNullExpectedIfNoMapping;
							committedStorageIndex = destRequestBatch.CellRequestBatchOption.Input.RequestDataElementCollection.GetDataElement<StorageIndex>(put.Input.StorageIndexId);
						}
						beforeTargetPut?.Invoke(put);
						Progress progress = asyncArgs.Progress;
						int num;
						roundtripCount = (num = roundtripCount + 1);
						progress.DescriptiveProgress = $"Roundtrip {num}";
						asyncArgs.Progress.Tickle();
						if (executeSynchronously)
						{
							ExecuteDestRequestBatchAsync(destRequestBatch, asyncArgs.Get(default(NoWorkValue)), executeSynchronously: true).GetAwaiter().GetResult();
						}
						else
						{
							using (CallContext.PauseForThreadSwitch())
							{
								await ExecuteDestRequestBatchAsync(destRequestBatch, asyncArgs.Get(default(NoWorkValue)), executeSynchronously: false);
							}
						}
						afterTargetPut?.Invoke(put);
						if (put.Failed)
						{
							if (HandleOutOfDateSourceKnowledge && (put.Error.ErrorValue == ErrorValue.ReferencedDataElementNotFound || put.Error.ErrorValue == ErrorValue.ReferencedRevisionNotFound || put.Error.ErrorValue.GetErrorInfo().HasFlag(ErrorInfo.CoherencyServerResponse)) && SourceKnowledgeAfter != Knowledge.Empty)
							{
								SourceKnowledgeAfter = Knowledge.Empty;
								keepLooping = true;
								continue;
							}
							base.DestError = put.Error;
							if (throwAnyErrors)
							{
								put.ThrowIfError();
							}
							return false;
						}
						DestKnowledgeAfter = Knowledge.Merge(DestKnowledgeAfter, put.Output.ResultantKnowledge);
						VersionTokenKnowledge versionTokenKnowledge2 = put.Output.ResultantKnowledge.GetContainedKnowledge<VersionTokenKnowledge>();
						if (versionTokenKnowledge2 != null)
						{
							DestVersionToken = versionTokenKnowledge2.VersionToken;
						}
						PreChangeVersionToken = put.Output.PreChangeVersionToken;
						PreChangeVersionTokenIsRestorable = put.Output.PreChangeVersionTokenIsRestorable;
						keepLooping = query.Output.IsPartialResult;
						SourceKnowledgeAfter = Knowledge.Merge(SourceKnowledgeAfter, query.Output.LearnedKnowledge);
						BytesCopied += sourceDataElements.Aggregate(0uL, (ulong acc, DataElement dataElement) => acc + dataElement.SerializedSize);
					}
					while (keepLooping);
					StorageIndexAfter = committedStorageIndex;
				}
				return true;
			}
		}
	}
}
