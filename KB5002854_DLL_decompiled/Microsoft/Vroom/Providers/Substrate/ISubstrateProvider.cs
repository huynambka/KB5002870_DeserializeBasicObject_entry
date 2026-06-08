using System.Collections.Generic;

namespace Microsoft.Vroom.Providers.Substrate;

internal interface ISubstrateProvider
{
	List<SubstrateItem> GetOfficeInsights(SubstrateRequestOptions requestOptions);
}
