using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class DescribeResultsTask : AbstractQueryTask<DescribeResultsParameters, DescribeResultsResults>
{
	private readonly DescribeResultsRequest request = new DescribeResultsRequest();

	private ResourcePool<DescribeResultsTask> pool;

	public override IIndexNodeQueryRequest Request => (IIndexNodeQueryRequest)(object)request;

	public override DescribeResultsParameters RequestParameters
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

	public void SetAggregationSpecification(string specification)
	{
		request.AggregationSpecification = specification;
	}

	public void RegisterPool(ResourcePool<DescribeResultsTask> pool)
	{
		this.pool = pool;
	}

	public override void Clear()
	{
		base.Clear();
		request.Parameters = null;
		request.AggregationSpecification = null;
	}

	public override void Free()
	{
		if (pool != null)
		{
			pool.Return(this);
		}
	}
}
