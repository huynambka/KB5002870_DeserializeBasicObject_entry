using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class DeferredSchemaHandler : SchemaHandler
{
	private readonly Dictionary<ExtendedGuid, Bytes> _deferredStreams = new Dictionary<ExtendedGuid, Bytes>();

	public override bool SupportsCobalt => false;

	public override RequestProcessor CobaltEndpoint
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override bool HasPendingChanges => _deferredStreams.Any();

	public override ArrayGuid? CellSchemaId
	{
		get
		{
			throw new NotSupportedException("CellSchemaId is not supported on the deferred schema");
		}
	}

	public override bool? CellSchemaIsGenericFda
	{
		get
		{
			throw new NotSupportedException("CellSchemaIsGenericFda is not supported on the deferred schema");
		}
	}

	public ICollection<KeyValuePair<ExtendedGuid, Bytes>> FullWrites => _deferredStreams;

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
		if (!_deferredStreams.TryGetValue(streamId, out var value))
		{
			throw new NotSupportedException("Unable to read stream data while in deferred mode");
		}
		return value;
	}

	public override void SetStream(ExtendedGuid streamId, Atom source, out Metrics metrics)
	{
		throw new NotSupportedException("SetStream using atom is not currently supported");
	}

	public override void SetStream(ExtendedGuid streamId, Bytes source, out Metrics metrics)
	{
		_deferredStreams[streamId] = source;
		metrics = null;
	}

	public override void StartExtendedCoherencyMode(bool okIfNotSupported)
	{
		if (!okIfNotSupported)
		{
			throw new NotSupportedException("StartExtendedCoherencyMode is not supported on the deferred schema");
		}
	}

	public override void FinishExtendedCoherencyMode(bool okIfNotSupported)
	{
		if (!okIfNotSupported)
		{
			throw new NotSupportedException("FinishExtendedCoherencyMode is not supported on the deferred schema");
		}
	}

	public override void Commit()
	{
		throw new NotSupportedException("Commit is not supported on the deferred schema");
	}

	public override void Abort()
	{
		throw new NotSupportedException("Abort is not supported on the deferred schema");
	}
}
