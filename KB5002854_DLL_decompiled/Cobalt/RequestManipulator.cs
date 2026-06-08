namespace Cobalt;

public abstract class RequestManipulator : RequestRouter
{
	private readonly RequestProcessor _next;

	private readonly bool _unique;

	public virtual bool Unique => _unique;

	protected RequestManipulator(RequestProcessor next, bool unique = true)
	{
		_next = next;
		_unique = unique;
	}

	public virtual void OnBeforeExecuteRequest(Request request)
	{
	}

	public virtual void OnAfterExecuteRequest(Request request)
	{
	}

	public sealed override bool HandlesRequest(Request request)
	{
		return _next.HandlesRequest(request);
	}

	protected sealed override RequestProcessor RouteRequest(Request request)
	{
		return _next;
	}
}
