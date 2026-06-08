using System;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class GetQueryCompletionsMethod : AbstractQueryEndpointMethod
{
	public GetQueryCompletionsMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
		: base(service, ssaId, serializer, context)
	{
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		QueryCompletionParameters val = (QueryCompletionParameters)((parameters is QueryCompletionParameters) ? parameters : null);
		if (val == null)
		{
			throw new BadRequestException("GetQueryCompletionsMethod got invalid parameters", (Exception)null);
		}
		ClaimsUtils.VerifyPartitionId(((AbstractQueryEndpointMethod)this).Context, val.Properties.PartitionId, searchScope);
		val.Properties.PartitionId = searchScope.PartitionId;
		timer.Sample("gqcm-setup");
		QueryAutoCompletionResults queryCompletions = ((AbstractQueryEndpointMethod)this).Service.GetQueryCompletions(val.Properties, val.NumberOfCompletions, val.Sources, val.CursorPosition);
		timer.Sample("gqcm");
		return queryCompletions;
	}
}
