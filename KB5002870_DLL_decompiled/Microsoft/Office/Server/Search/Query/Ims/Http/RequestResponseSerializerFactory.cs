using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal static class RequestResponseSerializerFactory
{
	public static IQuerySerializer CreateMixedSerializer(HttpListenerContextBase context)
	{
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		bool inputIsCompressed = false;
		bool outputIsCompressed = false;
		string text = context.Request.Headers.Get("Content-Encoding");
		if (!string.IsNullOrEmpty(text))
		{
			text.ToLowerInvariant().Trim();
			if (text.Contains("gzip"))
			{
				inputIsCompressed = true;
			}
		}
		string text2 = context.Request.Headers.Get("Accept-Encoding");
		if (!string.IsNullOrEmpty(text2))
		{
			text2.ToLowerInvariant().Trim();
			if (text2.Contains("gzip"))
			{
				outputIsCompressed = true;
				context.Response.AddHeader("Content-Encoding", "gzip");
			}
		}
		string text3 = context.Request.Headers.Get("Query-Serialization");
		if (!string.IsNullOrEmpty(text3))
		{
			text3 = text3.ToLowerInvariant().Trim();
			if (!"bond".Equals(text3) && !"datacontract".Equals(text3) && !"json".Equals(text3))
			{
				throw BadRequestException.WrapNewInvalidOperationException(string.Format("Unrecognized value of {0} header: {1}", "Query-Serialization", text3));
			}
		}
		IQuerySerializer inputSerializer = (IQuerySerializer)((!(context.Request.ContentType == "application/bond-compact-serialized") && !(context.Request.ContentType == "application/bond-simple-serialized") && (!(context.Request.ContentType == "application/octet-stream") || !"bond".Equals(text3))) ? ((object)((!(context.Request.ContentType == "application/json") && !"json".Equals(text3)) ? new QueryDataContractSerializer() : ((QueryDataContractSerializer)new QueryJsonSerializer()))) : ((object)new QueryBondSerializer()));
		string text4 = context.Request.Headers.Get("Accept");
		if (!string.IsNullOrEmpty(text4))
		{
			text4 = text4.ToLowerInvariant().Trim();
			if (text4.Contains("application/bond-compact-serialized") || text4.Contains("application/bond-simple-serialized") || (text4.Contains("application/octet-stream") && "bond".Equals(text3)))
			{
				return (IQuerySerializer)(object)new QueryMixedSerializer(inputSerializer, (IQuerySerializer)(object)new QueryBondSerializer(), inputIsCompressed, outputIsCompressed);
			}
			if (text4.Contains("application/json"))
			{
				return (IQuerySerializer)(object)new QueryMixedSerializer(inputSerializer, (IQuerySerializer)new QueryJsonSerializer(), inputIsCompressed, outputIsCompressed);
			}
		}
		if ("json".Equals(text3))
		{
			return (IQuerySerializer)(object)new QueryMixedSerializer(inputSerializer, (IQuerySerializer)new QueryJsonSerializer(), inputIsCompressed, outputIsCompressed);
		}
		return (IQuerySerializer)(object)new QueryMixedSerializer(inputSerializer, (IQuerySerializer)(object)new QueryDataContractSerializer(), inputIsCompressed, outputIsCompressed);
	}

	public static IQuerySerializer CreateSerializer(string serializerType)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		string text = serializerType;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.ToLowerInvariant().Trim();
		}
		if ("datacontract".Equals(text))
		{
			return (IQuerySerializer)(object)new QueryDataContractSerializer();
		}
		if ("bond".Equals(text))
		{
			return (IQuerySerializer)(object)new QueryBondSerializer();
		}
		if ("json".Equals(text))
		{
			return (IQuerySerializer)new QueryJsonSerializer();
		}
		throw BadRequestException.WrapNewInvalidOperationException(string.Format("Unrecognized value of {0} header: {1}", "Query-Serialization", serializerType));
	}
}
