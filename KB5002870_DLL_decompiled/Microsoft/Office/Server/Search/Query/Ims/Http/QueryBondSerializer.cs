using System;
using System.Text;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class QueryBondSerializer : IQuerySerializer
{
	public string DefaultContentType => "application/bond-compact-serialized";

	public T Deserialize<T>(byte[] data) where T : class
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (typeof(T) == typeof(KeywordQueryProperties))
			{
				KeywordQueryProperties val = BondPropertyMapper.MapSpoKeywordQueryProperties(data);
				return val as T;
			}
			throw BadRequestException.WrapNewInvalidOperationException($"Bond deserialization for type {typeof(T)} is not supported.");
		}
		catch (Exception ex)
		{
			throw new BadRequestException("Invalid Bond content", ex);
		}
	}

	public byte[] Serialize<T>(T objectToSerialize) where T : class
	{
		if (objectToSerialize.GetType() == typeof(ResultTableCollection))
		{
			return BondResultMapper.Serialize((ResultTableCollection)(object)((objectToSerialize is ResultTableCollection) ? objectToSerialize : null));
		}
		if (objectToSerialize.GetType() == typeof(SearchServiceApplicationFault))
		{
			return Encoding.UTF8.GetBytes(((SearchServiceApplicationFault)((objectToSerialize is SearchServiceApplicationFault) ? objectToSerialize : null)).Message);
		}
		throw new InvalidOperationException($"Bond serialization for type {objectToSerialize.GetType()} is not supported.");
	}
}
