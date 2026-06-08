using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class LocalBranchStore
{
	private sealed class RoundtripAgainstProtocolEndpoint : Roundtrip
	{
		private delegate Atom CobaltProtocolEndpoint(Atom input);

		private readonly CobaltProtocolEndpoint _endpoint;

		private readonly ProtocolVersion _version;

		public RoundtripAgainstProtocolEndpoint(Func<Stream, Stream> endpoint, ProtocolVersion version)
		{
			CobaltProtocolEndpoint endpoint2 = (Atom input) => Atom.CreateFromStream(endpoint(new StreamFromBytes(input)));
			_endpoint = endpoint2;
			_version = version;
		}

		protected override void OnExecuteRoundtrip()
		{
			object context;
			Atom input = base.RequestBatch.SerializeInputToProtocol(_version, out context);
			Atom data = _endpoint(input);
			base.RequestBatch.DeserializeOutputFromProtocol(data, context);
		}
	}

	public class Branch
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct BranchStates
		{
			public const int Idle = 0;

			public const int UploadPending = 1;

			public const int DownloadPending = 2;
		}

		private readonly DisposalEscrow _disposal;

		private readonly ExtendedGuid _branchId;

		private readonly string _filepathToLocalFolder;

		private CobaltEndpoint _cobaltStorage;

		private GenericFda _genericFda;

		private int _branchStatus;

		private Knowledge _knowledge;

		public CobaltEndpoint CobaltEndpoint
		{
			get
			{
				if (_cobaltStorage == null)
				{
					FilePath folder = FilePath.GetFolder(Path.Combine(_filepathToLocalFolder, string.Format(CultureInfo.InvariantCulture, "FSHS-{0}", new object[1] { Guid.NewGuid() })));
					if (!Directory.Exists(folder))
					{
						Directory.CreateDirectory(folder);
					}
					LocalHostBlobStore.Config config = new LocalHostBlobStore.Config();
					config.TargetBlobSize = 65536uL;
					config.DisposeFileAtomData = true;
					config.TryDeleteFolderWhenDisposed = true;
					LocalHostBlobStore localHostBlobStore = new LocalHostBlobStore(config, folder);
					_disposal.Add(localHostBlobStore);
					_cobaltStorage = EndpointUtils.CreateCobaltEndpoint(_disposal, localHostBlobStore, new CellStorageConfig
					{
						WaterlineGuid = ArrayGuid.NewGuid(),
						AssignStoreSerialNumbers = false
					});
				}
				return _cobaltStorage;
			}
		}

		public Knowledge Knowledge
		{
			get
			{
				if (_knowledge == null)
				{
					_knowledge = new Knowledge();
				}
				return _knowledge;
			}
		}

		public Branch(ExtendedGuid branchId, string filepathToLocalFolder, DisposalEscrow disposal)
		{
			_branchId = branchId;
			_filepathToLocalFolder = filepathToLocalFolder;
			_disposal = disposal;
		}

		public GenericFdaStream GetGenericFdaStream(ExtendedGuid streamId)
		{
			if (_genericFda == null)
			{
				_genericFda = new GenericFda(CobaltEndpoint);
			}
			return _genericFda.GetStream(streamId);
		}

		public Stream GetStream(ExtendedGuid streamId)
		{
			return new StreamFromBytes(GetGenericFdaStream(streamId));
		}

		public void Refresh()
		{
			if (_genericFda != null)
			{
				_genericFda.Refresh();
			}
		}

		public void CommitChanges()
		{
			if (_genericFda != null)
			{
				_genericFda.CommitChanges();
			}
		}

		public void MergeKnowledge(Knowledge k)
		{
			Knowledge.Builder builder = new Knowledge.Builder();
			builder.MergeKnowledge(Knowledge);
			builder.MergeKnowledge(k);
			_knowledge = builder.FinishBuild();
		}

		public void SetDownloadPending()
		{
			if (Interlocked.CompareExchange(ref _branchStatus, 2, 0) != 0)
			{
				throw new InvalidOperationException("Upload or Download already pending.");
			}
		}

		public void SetDownloadFinished()
		{
			if (2 != Interlocked.CompareExchange(ref _branchStatus, 0, 2))
			{
				throw new InvalidOperationException("No download in progress. Did you specify the right branch?");
			}
		}

		public void SetUploadPending()
		{
			if (Interlocked.CompareExchange(ref _branchStatus, 1, 0) != 0)
			{
				throw new InvalidOperationException("Upload or Download already pending.");
			}
		}

		public void SetUploadFinished()
		{
			if (1 != Interlocked.CompareExchange(ref _branchStatus, 0, 1))
			{
				throw new InvalidOperationException("No Upload in progress. Did you specify the right branch?");
			}
		}
	}

	private readonly Dictionary<ExtendedGuid, Branch> _branches;

	private readonly string _filepathToLocalFolder;

	private readonly DisposalEscrow _disposal;

	private ulong _dataElementQuotaInBytes;

	public LocalBranchStore(string filepathToLocalFolder, DisposalEscrow disposal, ulong dataElementQuotaInBytes = 4294967295uL)
	{
		if (disposal == null)
		{
			throw new ArgumentNullException("disposal");
		}
		_filepathToLocalFolder = filepathToLocalFolder;
		_disposal = disposal;
		_branches = new Dictionary<ExtendedGuid, Branch>();
		_dataElementQuotaInBytes = dataElementQuotaInBytes;
	}

	public Branch GetBranch(ExtendedGuid branchId)
	{
		if (!_branches.TryGetValue(branchId, out var value))
		{
			value = new Branch(branchId, _filepathToLocalFolder, _disposal);
			_branches.Add(branchId, value);
		}
		return value;
	}

	public void Download(ExtendedGuid branchIdDestination, Func<Stream, Stream> endpoint, ExtendedGuid branchIdBase)
	{
		Roundtrip roundtrip = GetBranch(branchIdBase).CobaltEndpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			Knowledge = Knowledge.Empty
		};
		roundtrip.Execute();
		RoundtripAgainstProtocolEndpoint roundtripAgainstProtocolEndpoint = new RoundtripAgainstProtocolEndpoint(endpoint, ProtocolVersion.FssHttp);
		QueryChangesRequest queryChangesRequest2 = roundtripAgainstProtocolEndpoint.QueryChanges();
		queryChangesRequest2.Input = new QueryChangesRequest.InputType
		{
			Knowledge = queryChangesRequest.Output.LearnedKnowledge
		};
		roundtripAgainstProtocolEndpoint.Execute();
		if (!queryChangesRequest2.Output.StorageIndexId.IsNil)
		{
			DataElementId storageIndexId = queryChangesRequest.Output.StorageIndexId;
			StorageIndex dataElement = (storageIndexId.IsNil ? StorageIndex.Empty : roundtrip.ResponseDataElementCollection.GetDataElement<StorageIndex>(storageIndexId));
			Roundtrip roundtrip2 = GetBranch(branchIdDestination).CobaltEndpoint.CreateRoundtrip();
			PutChangesRequest putChangesRequest = roundtrip2.PutChanges();
			putChangesRequest.Input = new PutChangesRequest.InputType
			{
				StorageIndexIdExpected = storageIndexId,
				StorageIndexId = queryChangesRequest2.Output.StorageIndexId,
				CoherencyCheckOnlyAppliedIndexEntries = true
			};
			roundtrip2.RequestDataElementCollection.AddDataElement(dataElement);
			roundtrip2.RequestDataElementCollection.AddDataElements(roundtripAgainstProtocolEndpoint.ResponseDataElementCollection);
			roundtrip2.Execute();
			roundtrip2.ThrowIfAnyError();
		}
	}

	public QueryChangesRequest CreateDownloadRequest(Roundtrip serverRoundtrip, ExtendedGuid branchIdDestination, ExtendedGuid branchIdBase, bool isMrt = false, Knowledge mrtKnowledge = null, bool allowFragments = false)
	{
		QueryChangesRequest queryChangesRequest = serverRoundtrip.QueryChanges();
		if (_dataElementQuotaInBytes < uint.MaxValue)
		{
			if (isMrt)
			{
				mrtKnowledge = ((mrtKnowledge == null) ? Knowledge.Empty : mrtKnowledge);
				queryChangesRequest.Input = new QueryChangesRequest.InputType
				{
					Knowledge = mrtKnowledge,
					DataElementQuotaInBytes = _dataElementQuotaInBytes,
					AllowFragments = allowFragments
				};
			}
			else
			{
				queryChangesRequest.Input = new QueryChangesRequest.InputType
				{
					Knowledge = GetBranch(branchIdBase).Knowledge,
					DataElementQuotaInBytes = _dataElementQuotaInBytes,
					AllowFragments = allowFragments
				};
			}
		}
		else
		{
			queryChangesRequest.Input = new QueryChangesRequest.InputType
			{
				Knowledge = GetBranch(branchIdBase).Knowledge
			};
		}
		GetBranch(branchIdBase).SetDownloadPending();
		GetBranch(branchIdDestination).SetDownloadPending();
		return queryChangesRequest;
	}

	public void CompleteDownloadRequest(QueryChangesRequest queryChangesServer, ExtendedGuid branchIdDestination, ExtendedGuid branchIdBase, bool isMrt = false)
	{
		GetBranch(branchIdBase).SetDownloadFinished();
		GetBranch(branchIdDestination).SetDownloadFinished();
		if (queryChangesServer.Output == null)
		{
			return;
		}
		if (_dataElementQuotaInBytes == uint.MaxValue || !queryChangesServer.Output.IsPartialResult)
		{
			bool flag = false;
			if (queryChangesServer.Output.StorageIndexId.IsNil)
			{
				flag = true;
			}
			else
			{
				StorageIndex dataElement = queryChangesServer.ResponseDataElementCollection.GetDataElement<StorageIndex>(queryChangesServer.Output.StorageIndexId);
				if (dataElement.Count < 1)
				{
					flag = true;
				}
			}
			if (flag)
			{
				GetBranch(branchIdDestination).MergeKnowledge(queryChangesServer.Output.LearnedKnowledge);
				return;
			}
		}
		Roundtrip roundtrip = GetBranch(branchIdBase).CobaltEndpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			Knowledge = Knowledge.Empty,
			TheFilter = new FilterNot(new FilterDataElementType(DataElementType.ObjectGroup))
		};
		roundtrip.Execute();
		DataElementId storageIndexId = queryChangesRequest.Output.StorageIndexId;
		StorageIndex dataElement2 = (storageIndexId.IsNil ? StorageIndex.Empty : roundtrip.ResponseDataElementCollection.GetDataElement<StorageIndex>(storageIndexId));
		Roundtrip roundtrip2 = GetBranch(branchIdDestination).CobaltEndpoint.CreateRoundtrip();
		PutChangesRequest putChangesRequest = roundtrip2.PutChanges();
		PutChangesRequest.Type putChangesType = PutChangesRequest.Type.Single;
		if (queryChangesServer.Output.IsPartialResult)
		{
			putChangesType = PutChangesRequest.Type.Partial;
		}
		else if (isMrt)
		{
			putChangesType = PutChangesRequest.Type.LastPartial;
		}
		putChangesRequest.Input = new PutChangesRequest.InputType
		{
			StorageIndexIdExpected = storageIndexId,
			StorageIndexId = queryChangesServer.Output.StorageIndexId,
			PutChangesType = putChangesType,
			CoherencyCheckOnlyAppliedIndexEntries = true
		};
		roundtrip2.RequestDataElementCollection.AddDataElement(dataElement2);
		roundtrip2.RequestDataElementCollection.AddDataElements(queryChangesServer.ResponseDataElementCollection);
		roundtrip2.Execute();
		roundtrip2.ThrowIfAnyError();
		GetBranch(branchIdDestination).MergeKnowledge(queryChangesServer.Output.LearnedKnowledge);
	}

	public void Upload(ExtendedGuid branchIdSource, Func<Stream, Stream> endpointDestination, ExtendedGuid branchIdBase)
	{
		RoundtripAgainstProtocolEndpoint roundtripAgainstProtocolEndpoint = new RoundtripAgainstProtocolEndpoint(endpointDestination, ProtocolVersion.FssHttp);
		PutChangesRequest putChangesRequest = PopulateUploadRoundtrip(roundtripAgainstProtocolEndpoint, branchIdSource, branchIdBase);
		if (putChangesRequest != null)
		{
			roundtripAgainstProtocolEndpoint.Execute();
			roundtripAgainstProtocolEndpoint.ThrowIfAnyError();
		}
	}

	public PutChangesRequest CreateUploadRequest(Roundtrip serverRoundtrip, ExtendedGuid branchIdSource, ExtendedGuid branchIdBase)
	{
		Knowledge outMrtKnowledge = Knowledge.Empty;
		return CreateUploadRequest(serverRoundtrip, branchIdSource, branchIdBase, out outMrtKnowledge);
	}

	public PutChangesRequest CreateUploadRequest(Roundtrip serverRoundtrip, ExtendedGuid branchIdSource, ExtendedGuid branchIdBase, out Knowledge outMrtKnowledge, bool isMrt = false, Knowledge mrtKnowledge = null, bool allowFragments = false)
	{
		PutChangesRequest putChangesRequest = PopulateUploadRoundtrip(serverRoundtrip, branchIdSource, branchIdBase, out outMrtKnowledge, isMrt, mrtKnowledge, allowFragments);
		if (putChangesRequest != null)
		{
			GetBranch(branchIdBase).SetUploadPending();
			GetBranch(branchIdSource).SetUploadPending();
		}
		return putChangesRequest;
	}

	public void CompleteUploadRequest(PutChangesRequest putChangesRequest, ExtendedGuid branchIdSource, ExtendedGuid branchIdBase)
	{
		if (putChangesRequest != null && putChangesRequest.Output != null && putChangesRequest.Output.ResultantKnowledge != null)
		{
			GetBranch(branchIdSource).MergeKnowledge(putChangesRequest.Output.ResultantKnowledge);
		}
		GetBranch(branchIdBase).SetUploadFinished();
		GetBranch(branchIdSource).SetUploadFinished();
	}

	private PutChangesRequest PopulateUploadRoundtrip(Roundtrip serverRoundtrip, ExtendedGuid branchIdSource, ExtendedGuid branchIdBase)
	{
		Knowledge outMrtKnowledge;
		return PopulateUploadRoundtrip(serverRoundtrip, branchIdSource, branchIdBase, out outMrtKnowledge);
	}

	private PutChangesRequest PopulateUploadRoundtrip(Roundtrip serverRoundtrip, ExtendedGuid branchIdSource, ExtendedGuid branchIdBase, out Knowledge outMrtKnowledge, bool isMrt = false, Knowledge mrtKnowledge = null, bool allowFragments = false)
	{
		mrtKnowledge = ((mrtKnowledge == null) ? Knowledge.Empty : mrtKnowledge);
		outMrtKnowledge = Knowledge.Empty;
		Roundtrip roundtrip = GetBranch(branchIdBase).CobaltEndpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			Knowledge = Knowledge.Empty,
			TheFilter = new FilterNot(new FilterDataElementType(DataElementType.ObjectGroup))
		};
		roundtrip.Execute();
		DataElementId storageIndexId = queryChangesRequest.Output.StorageIndexId;
		Roundtrip roundtrip2 = GetBranch(branchIdSource).CobaltEndpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest2 = roundtrip2.QueryChanges();
		if (_dataElementQuotaInBytes < uint.MaxValue)
		{
			if (isMrt)
			{
				queryChangesRequest2.Input = new QueryChangesRequest.InputType
				{
					Knowledge = mrtKnowledge,
					DataElementQuotaInBytes = _dataElementQuotaInBytes,
					AllowFragments = allowFragments
				};
			}
			else
			{
				queryChangesRequest2.Input = new QueryChangesRequest.InputType
				{
					Knowledge = GetBranch(branchIdBase).Knowledge,
					DataElementQuotaInBytes = _dataElementQuotaInBytes,
					AllowFragments = allowFragments
				};
			}
		}
		else
		{
			queryChangesRequest2.Input = new QueryChangesRequest.InputType
			{
				Knowledge = GetBranch(branchIdBase).Knowledge
			};
		}
		roundtrip2.Execute();
		DataElementId storageIndexId2 = queryChangesRequest2.Output.StorageIndexId;
		if (!queryChangesRequest2.Output.IsPartialResult && storageIndexId2.IsNil)
		{
			return null;
		}
		if (!storageIndexId.IsNil)
		{
			StorageIndex dataElement = roundtrip.ResponseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId);
			serverRoundtrip.RequestDataElementCollection.AddDataElement(dataElement);
			foreach (IndexEntry indexEntry in dataElement.IndexEntries)
			{
				dataElement.TryGetEdge(indexEntry.Edge.SourceNodeId, BinaryId.Nil, out var edge);
				DataElement dataElement2 = roundtrip.ResponseDataElementCollection.GetDataElement<DataElement>(edge.TargetNodeId);
				serverRoundtrip.RequestDataElementCollection.AddDataElement(dataElement2);
			}
		}
		serverRoundtrip.RequestDataElementCollection.AddDataElements(roundtrip2.ResponseDataElementCollection);
		PutChangesRequest putChangesRequest = serverRoundtrip.PutChanges();
		PutChangesRequest.Type putChangesType = PutChangesRequest.Type.Single;
		if (_dataElementQuotaInBytes < uint.MaxValue)
		{
			if (queryChangesRequest2.Output.IsPartialResult)
			{
				putChangesType = PutChangesRequest.Type.Partial;
				outMrtKnowledge = queryChangesRequest2.Output.LearnedKnowledge;
			}
			else if (isMrt)
			{
				putChangesType = PutChangesRequest.Type.LastPartial;
				outMrtKnowledge = Knowledge.Empty;
			}
		}
		putChangesRequest.Input = new PutChangesRequest.InputType
		{
			StorageIndexIdExpected = queryChangesRequest.Output.StorageIndexId,
			StorageIndexId = storageIndexId2,
			PutChangesType = putChangesType,
			CoherencyCheckOnlyAppliedIndexEntries = true
		};
		return putChangesRequest;
	}

	public void CopyBranch(ExtendedGuid branchIdSource, ExtendedGuid branchIdDest)
	{
		CellStorageUtils.CopyBranch(GetBranch(branchIdSource).CobaltEndpoint, GetBranch(branchIdDest).CobaltEndpoint, out var sourceKnowledge, out var destinationKnowledge);
		GetBranch(branchIdDest).MergeKnowledge(sourceKnowledge);
		GetBranch(branchIdSource).MergeKnowledge(destinationKnowledge);
		GetBranch(branchIdDest).MergeKnowledge(GetBranch(branchIdSource).Knowledge);
		GetBranch(branchIdSource).MergeKnowledge(GetBranch(branchIdDest).Knowledge);
	}
}
