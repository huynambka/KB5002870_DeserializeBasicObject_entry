using System;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class GetSearchTermsMethod : AbstractQueryEndpointMethod
{
	public GetSearchTermsMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
		: base(service, ssaId, serializer, context)
	{
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		KeywordQueryProperties val = (KeywordQueryProperties)((parameters is KeywordQueryProperties) ? parameters : null);
		if (val == null)
		{
			throw new BadRequestException("GetSearchTermsMethod got invalid queryProperties", (Exception)null);
		}
		ClaimsUtils.VerifyPartitionId(((AbstractQueryEndpointMethod)this).Context, ((QueryProperties)val).PartitionId, searchScope);
		((QueryProperties)val).PartitionId = searchScope.PartitionId;
		timer.Sample("gstm-setup");
		string searchTerms = ((AbstractQueryEndpointMethod)this).Service.GetSearchTerms(val);
		timer.Sample("gstm");
		return searchTerms;
	}
}
