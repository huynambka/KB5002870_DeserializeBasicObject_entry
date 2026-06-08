using System;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class StreamBlobSchemaHandler : SchemaHandler
{
	private readonly HostBlobStore _hostBlobStore;

	private AtomBuilderFromExistingAtom _atomBuilder;

	public override bool SupportsCobalt => false;

	public override RequestProcessor CobaltEndpoint
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override bool HasPendingChanges => _atomBuilder != null;

	public override ArrayGuid? CellSchemaId => GenericFda.SchemaId;

	public override bool? CellSchemaIsGenericFda => true;

	public StreamBlobSchemaHandler(HostBlobStore hostBlobStore)
	{
		_hostBlobStore = hostBlobStore;
	}

	public override bool HandlesRequest(Request request)
	{
		throw new NotSupportedException();
	}

	protected override void OnExecuteRequest(Request request)
	{
		throw new NotSupportedException();
	}

	public override Bytes GetStream(ExtendedGuid streamId)
	{
		if (streamId != GenericFda.ContentStreamId)
		{
			throw new NotSupportedException("StreamBlobSchemaHandler only supports the content stream");
		}
		EnsureReadSingleBlob();
		return _atomBuilder.Bytes;
	}

	public override void SetStream(ExtendedGuid streamId, Atom source, out Metrics metrics)
	{
		if (streamId != GenericFda.ContentStreamId)
		{
			throw new NotSupportedException("StreamBlobSchemaHandler only supports the content stream");
		}
		_atomBuilder = new AtomBuilderFromExistingAtom(source);
		metrics = null;
		OnChangeEvent();
	}

	public override void SetStream(ExtendedGuid streamId, Bytes source, out Metrics metrics)
	{
		SetStream(streamId, Atom.CreateFromStream(new StreamFromBytes(source)), out metrics);
	}

	public override void StartExtendedCoherencyMode(bool okIfNotSupported)
	{
		if (!okIfNotSupported)
		{
			throw new NotImplementedException();
		}
	}

	public override void FinishExtendedCoherencyMode(bool okIfNotSupported)
	{
		if (!okIfNotSupported)
		{
			throw new NotImplementedException();
		}
	}

	public override void Commit()
	{
		if (_atomBuilder != null)
		{
			Atom data = _atomBuilder.FinishBuild();
			HostBlobStore.Update update = _hostBlobStore.CreateUpdate();
			update.DeleteAllExistingState();
			update.PutBlob(update.IdAllocator.AllocateHostBlobId(), data, BlobChangeFrequency.Frequent);
			update.Commit();
			_atomBuilder = null;
		}
	}

	public override void Abort()
	{
		_atomBuilder = null;
	}

	private void EnsureReadSingleBlob()
	{
		if (_atomBuilder == null)
		{
			HostBlobStore.ChangesQuery changesQuery = new HostBlobStore.ChangesQuery();
			_hostBlobStore.ExecuteQuery(changesQuery);
			if (changesQuery.QueriedBlobs.Count > 1)
			{
				throw new ErrorExceptionTag(19174218u, ErrorValue.CobaltFileCorruptSingleBlobSchemaMoreThanOneBlobDetected);
			}
			Atom initialState = ((changesQuery.QueriedBlobs.Count > 0) ? changesQuery.QueriedBlobs.First().Data : null);
			_atomBuilder = new AtomBuilderFromExistingAtom(initialState);
		}
	}
}
