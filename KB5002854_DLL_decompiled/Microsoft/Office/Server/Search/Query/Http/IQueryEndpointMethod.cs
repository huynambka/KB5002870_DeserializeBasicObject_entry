using System.Collections.Generic;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.Office.Server.Search.Query.Http;

internal interface IQueryEndpointMethod
{
	object ExecuteEndpointMethod(QueryTimer timer, SearchScope searchScope);

	void ReadRequest();

	byte[] PackResult(object payload);

	object UnpackParameters(byte[] payload);

	List<Claim> ExtractClaimsFromRequest();
}
