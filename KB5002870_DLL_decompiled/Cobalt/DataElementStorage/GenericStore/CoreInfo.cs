using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;

namespace Cobalt.DataElementStorage.GenericStore;

public class CoreInfo
{
	public class UpdateBuilder
	{
		private readonly CoreInfo _preupdateCoreInfo;

		private readonly VersionInfo _updatedVersionInfo;

		private SerialNumberInfo _updatedSerialNumberInfo;

		private RootEdgeInfo _updatedRootEdgeInfo;

		private readonly UpdateInfo _updatedUpdateInfo;

		private readonly IdCompressionInfoRw _updatedIdCompressionInfo;

		public IdCompressionInfoRw IdCompressionInfo => _updatedIdCompressionInfo;

		public UpdateBuilder(CoreInfo preupdateCoreInfo, BxStore.Update update)
		{
			_preupdateCoreInfo = preupdateCoreInfo;
			_updatedIdCompressionInfo = new IdCompressionInfoRw(update.IdCompressionInfo);
			if (_preupdateCoreInfo.VersionInfo == null)
			{
				_updatedVersionInfo = new VersionInfo
				{
					StoreMajorVersion = 1uL,
					StoreMinorVersion = 0uL,
					CreationTime = DateTime.UtcNow,
					BuildNumberCreated = BuildNumber.CobaltBuildNumber
				};
			}
			_updatedUpdateInfo = _preupdateCoreInfo.UpdateInfo ?? new UpdateInfo();
			_updatedUpdateInfo.LastModifiedTime = DateTime.UtcNow;
			checked
			{
				_updatedUpdateInfo.WriteCount++;
				_updatedUpdateInfo.BuildNumberLastModified = BuildNumber.CobaltBuildNumber;
				if (BuildNumber.CobaltBuildNumber < _updatedUpdateInfo.BuildNumberRangeMin)
				{
					_updatedUpdateInfo.BuildNumberRangeMin = BuildNumber.CobaltBuildNumber;
				}
				if (BuildNumber.CobaltBuildNumber > _updatedUpdateInfo.BuildNumberRangeMax)
				{
					_updatedUpdateInfo.BuildNumberRangeMax = BuildNumber.CobaltBuildNumber;
				}
			}
		}

		public void SetSerialNumberInfo(SerialNumberInfo value)
		{
			if (_preupdateCoreInfo.SerialNumberInfo != null)
			{
				throw new InvalidOperationException();
			}
			_updatedSerialNumberInfo = value;
		}

		public SerialNumberInfo GetUpdatedSerialNumberInfo()
		{
			if (_updatedSerialNumberInfo == null && _preupdateCoreInfo.SerialNumberInfo != null)
			{
				_updatedSerialNumberInfo = (SerialNumberInfo)_preupdateCoreInfo.SerialNumberInfo.Clone();
			}
			return _updatedSerialNumberInfo;
		}

		public void SetUpdatedRootEdgeInfo(RootEdgeInfo value)
		{
			_updatedRootEdgeInfo = value;
		}

		public RootEdgeInfo GetUpdatedRootEdgeInfo()
		{
			if (_updatedRootEdgeInfo == null && _preupdateCoreInfo.RootEdgeInfo != null)
			{
				_updatedRootEdgeInfo = (RootEdgeInfo)_preupdateCoreInfo.RootEdgeInfo.Clone();
			}
			return _updatedRootEdgeInfo;
		}

		public void AddToUpdate(BxStore.Update storeUpdate)
		{
			if (_updatedVersionInfo != null)
			{
				storeUpdate.PutObjectAsBlobCollection(VersionInfoBlobId, _updatedVersionInfo);
			}
			if (_updatedSerialNumberInfo != null)
			{
				storeUpdate.PutObjectAsBlobCollection(SerialNumberInfoBlobId, _updatedSerialNumberInfo);
			}
			if (_updatedRootEdgeInfo != null)
			{
				storeUpdate.PutObjectAsBlobCollection(RootEdgeInfoBlobId, _updatedRootEdgeInfo);
			}
			if (_updatedUpdateInfo != null)
			{
				storeUpdate.PutObjectAsBlobCollection(UpdateInfoBlobId, _updatedUpdateInfo);
			}
			if (_updatedIdCompressionInfo.IsDirty)
			{
				storeUpdate.IdCompressionInfo = new IdCompressionInfo(_updatedIdCompressionInfo);
			}
		}

		public CoreInfo ToStoreInfo()
		{
			return new CoreInfo(_updatedVersionInfo ?? _preupdateCoreInfo.VersionInfo, _updatedSerialNumberInfo ?? _preupdateCoreInfo.SerialNumberInfo, _updatedRootEdgeInfo ?? _preupdateCoreInfo.RootEdgeInfo, _updatedUpdateInfo ?? _preupdateCoreInfo.UpdateInfo, _updatedIdCompressionInfo.IsDirty ? new IdCompressionInfo(_updatedIdCompressionInfo) : _preupdateCoreInfo.IdCompressionInfo);
		}
	}

	internal static BinaryId VersionInfoBlobId = new BinaryId(new ExtendedGuid("{{D88AD3B1-8E0D-40C2-8700-317F76FE3777},1}"));

	internal static BinaryId SerialNumberInfoBlobId = new BinaryId(new ExtendedGuid("{{D88AD3B1-8E0D-40C2-8700-317F76FE3777},2}"));

	internal static BinaryId UpdateInfoBlobId = new BinaryId(new ExtendedGuid("{{D88AD3B1-8E0D-40C2-8700-317F76FE3777},3}"));

	internal static BinaryId RootEdgeInfoBlobId = new BinaryId(new ExtendedGuid("{{D88AD3B1-8E0D-40C2-8700-317F76FE3777},4}"));

	public VersionInfo VersionInfo { get; private set; }

	public SerialNumberInfo SerialNumberInfo { get; private set; }

	public RootEdgeInfo RootEdgeInfo { get; private set; }

	public UpdateInfo UpdateInfo { get; private set; }

	public IdCompressionInfo IdCompressionInfo { get; private set; }

	public CoreInfo(BxStore bxStore, TransactionContext transactionContext, IEnumerable<StoreQuery> additionalQueries = null)
	{
		using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, new VerbosityMessage(Log.Level.Verbose, "Requesting core info"), ".ctor", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 744))
		{
			BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery
			{
				BlobCollectionId = VersionInfoBlobId
			};
			BxStore.BlobCollectionQuery blobCollectionQuery2 = new BxStore.BlobCollectionQuery
			{
				BlobCollectionId = SerialNumberInfoBlobId
			};
			BxStore.BlobCollectionQuery blobCollectionQuery3 = new BxStore.BlobCollectionQuery
			{
				BlobCollectionId = RootEdgeInfoBlobId
			};
			BxStore.BlobCollectionQuery blobCollectionQuery4 = new BxStore.BlobCollectionQuery
			{
				BlobCollectionId = UpdateInfoBlobId
			};
			IdCompressionInfoQuery idCompressionInfoQuery = new IdCompressionInfoQuery();
			StoreQuery[] array = new StoreQuery[5] { blobCollectionQuery, blobCollectionQuery2, blobCollectionQuery3, blobCollectionQuery4, idCompressionInfoQuery };
			if (additionalQueries == null)
			{
				bxStore.Reader.ExecuteQuery(array, transactionContext);
			}
			else
			{
				bxStore.Reader.ExecuteQuery(array.Concat(additionalQueries), transactionContext);
			}
			VersionInfo = blobCollectionQuery.QueriedBlobCollectionAsObject<VersionInfo>();
			SerialNumberInfo = blobCollectionQuery2.QueriedBlobCollectionAsObject<SerialNumberInfo>();
			RootEdgeInfo = blobCollectionQuery3.QueriedBlobCollectionAsObject<RootEdgeInfo>();
			UpdateInfo = blobCollectionQuery4.QueriedBlobCollectionAsObject<UpdateInfo>();
			IdCompressionInfo = idCompressionInfoQuery.IdCompressionInfo ?? new IdCompressionInfo();
		}
	}

	private CoreInfo(VersionInfo versionInfo, SerialNumberInfo serialNumberInfo, RootEdgeInfo rootEdgeInfo, UpdateInfo updateInfo, IdCompressionInfo idCompressionInfo)
	{
		VersionInfo = versionInfo;
		SerialNumberInfo = serialNumberInfo;
		RootEdgeInfo = rootEdgeInfo;
		UpdateInfo = updateInfo;
		IdCompressionInfo = idCompressionInfo;
	}
}
