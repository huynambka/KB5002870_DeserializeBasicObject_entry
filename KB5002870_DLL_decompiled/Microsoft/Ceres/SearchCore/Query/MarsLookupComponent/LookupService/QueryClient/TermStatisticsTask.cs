using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class TermStatisticsTask : AbstractQueryTask<TermStatisticsParameters, TermStatisticsResult>
{
	private readonly TermStatisticsRequest request = new TermStatisticsRequest();

	public override IIndexNodeQueryRequest Request => (IIndexNodeQueryRequest)(object)request;

	public override TermStatisticsParameters RequestParameters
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
}
