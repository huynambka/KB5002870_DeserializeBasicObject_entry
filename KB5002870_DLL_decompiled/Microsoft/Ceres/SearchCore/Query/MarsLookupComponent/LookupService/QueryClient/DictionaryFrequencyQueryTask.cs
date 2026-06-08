using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class DictionaryFrequencyQueryTask : AbstractQueryTask<DictionaryFrequencyParameters, DictionaryFrequencyResult>
{
	private readonly DictionaryFrequencyRequest request = new DictionaryFrequencyRequest();

	public override IIndexNodeQueryRequest Request => (IIndexNodeQueryRequest)(object)request;

	public override DictionaryFrequencyParameters RequestParameters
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

	public override void Clear()
	{
		base.Clear();
		request.Parameters = null;
	}
}
