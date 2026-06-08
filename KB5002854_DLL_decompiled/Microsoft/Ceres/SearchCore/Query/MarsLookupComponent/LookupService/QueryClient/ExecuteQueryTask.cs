using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class ExecuteQueryTask<TParameters, TResult> : AbstractQueryTask<TParameters, TResult> where TParameters : AbstractQueryParameters where TResult : AbstractQueryResult
{
	private readonly ExecuteQueryRequest<TParameters> request = new ExecuteQueryRequest<TParameters>();

	private ResourcePool<ExecuteQueryTask<TParameters, TResult>> pool;

	public override IIndexNodeQueryRequest Request => (IIndexNodeQueryRequest)(object)request;

	public override TParameters RequestParameters
	{
		get
		{
			return request.Parameters;
		}
		set
		{
			request.Parameters = value;
		}
	}

	public void RegisterPool(ResourcePool<ExecuteQueryTask<TParameters, TResult>> pool)
	{
		this.pool = pool;
	}

	public override void Clear()
	{
		base.Clear();
		request.Parameters = default(TParameters);
	}

	public override void Free()
	{
		if (pool != null)
		{
			pool.Return(this);
		}
	}
}
