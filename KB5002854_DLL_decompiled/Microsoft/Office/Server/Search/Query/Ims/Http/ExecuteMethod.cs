using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class ExecuteMethod : AbstractQueryEndpointMethod
{
	public ExecuteMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
		: base(service, ssaId, serializer, context)
	{
	}

	public override object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object properties)
	{
		ULS.SendTraceTag(25261962u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ExecuteMethod : Received HTTP request");
		KeywordQueryProperties val = (KeywordQueryProperties)((properties is KeywordQueryProperties) ? properties : null);
		ClaimsUtils.VerifyPartitionId(((AbstractQueryEndpointMethod)this).Context, ((QueryProperties)val).PartitionId, searchScope);
		((QueryProperties)val).CorrelationId = Guid.Parse(((AbstractQueryEndpointMethod)this).Context.Request.Headers["SPResponseGuid"]);
		((QueryProperties)val).PartitionId = searchScope.PartitionId;
		((QueryProperties)val)[ImsQueryInternalMonitoringConstants.ImsHttpQueryEndpoint] = true;
		((QueryProperties)val).SiteId = searchScope.SiteId;
		((QueryProperties)val).WebId = searchScope.WebId;
		timer.Sample("execute-setup");
		ResultTableCollection val2 = ((AbstractQueryEndpointMethod)this).Service.Execute((QueryProperties)(object)val, ((AbstractQueryEndpointMethod)this).SsaId);
		((AbstractQueryEndpointMethod)this).Context.Response.AddHeader("SPResponseGuid", GetCorrelationId(val2));
		timer.Sample("execute");
		ULS.SendTraceTag(25261963u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ExecuteMethod : Finished successfully");
		return val2;
	}

	public override List<Claim> ExtractClaimsFromRequest()
	{
		List<Claim> list = new List<Claim>();
		base.Properties.TryGetValue("GroupIdClaims", out var value);
		if (value is List<Guid> source)
		{
			list.AddRange(ClaimsUtils.GetGroupIdClaims(source.Select((Guid c) => c.ToString()).ToList()));
		}
		list.AddRange(((AbstractQueryEndpointMethod)this).ExtractClaimsFromRequest());
		return list;
	}

	public override byte[] PackResult(object payload)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (((AbstractQueryEndpointMethod)this).IsSpoRequest())
		{
			return ((AbstractQueryEndpointMethod)this).PackResult(payload);
		}
		if (payload is ResultTableCollection)
		{
			return ((AbstractQueryEndpointMethod)this).Serializer.Serialize<ResultTableCollection>((ResultTableCollection)((payload is ResultTableCollection) ? payload : null));
		}
		if (payload is SearchServiceApplicationFault)
		{
			return ((AbstractQueryEndpointMethod)this).Serializer.Serialize<SearchServiceApplicationFault>((SearchServiceApplicationFault)((payload is SearchServiceApplicationFault) ? payload : null));
		}
		throw new BadRequestException("3S shouldn't return any results except ResultTableCollection or SearchServiceApplicationFault", (Exception)null);
	}

	public override object UnpackParameters(byte[] payload)
	{
		if (((AbstractQueryEndpointMethod)this).IsSpoRequest())
		{
			return ((AbstractQueryEndpointMethod)this).UnpackParameters(payload);
		}
		KeywordQueryProperties val = ((AbstractQueryEndpointMethod)this).Serializer.Deserialize<KeywordQueryProperties>(payload);
		if (((QueryProperties)val).ContainsKey("GroupIdClaims"))
		{
			base.Properties["GroupIdClaims"] = ((QueryProperties)val)["GroupIdClaims"] as List<Guid>;
			((QueryProperties)val)["GroupIdClaims"] = null;
		}
		return val;
	}

	private string GetCorrelationId(ResultTableCollection resultCollection)
	{
		try
		{
			if (resultCollection.Properties_Client.ContainsKey("CorrelationId"))
			{
				return resultCollection.Properties_Client["CorrelationId"].ToString();
			}
		}
		catch
		{
		}
		return Guid.Empty.ToString();
	}
}
