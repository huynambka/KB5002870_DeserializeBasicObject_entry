using System;
using System.Threading;

namespace AbsBlobStore;

internal abstract class TenantKeyContext : IDisposable
{
	private TenantKeyOperationResult Result;

	protected CancellationTokenSource _cts;

	public readonly CancellationToken CancellationToken;

	public Guid RequestId { get; private set; }

	protected TenantKeyContext(Guid requestId, TenantKeyOperationResult result)
	{
		RequestId = requestId;
		Result = result;
		_cts = new CancellationTokenSource();
		CancellationToken = _cts.Token;
	}

	public virtual void Dispose()
	{
		if (_cts != null)
		{
			_cts.Dispose();
			_cts = null;
		}
	}
}
