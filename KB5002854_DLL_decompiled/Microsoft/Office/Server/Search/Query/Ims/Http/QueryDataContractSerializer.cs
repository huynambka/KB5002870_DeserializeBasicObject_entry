using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.WebServices;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class QueryDataContractSerializer : IQuerySerializer
{
	private class KnownTypesLock
	{
	}

	private static Type[] KnownTypes = null;

	private static object knownTypesLock = new KnownTypesLock();

	private static readonly List<Type> HardcodedTypes = new List<Type>
	{
		typeof(QuerySuggestionParameters),
		typeof(QueryCompletionParameters)
	};

	public string DefaultContentType => "application/soap+xml";

	public QueryDataContractSerializer()
	{
		if (KnownTypes != null)
		{
			return;
		}
		lock (knownTypesLock)
		{
			if (KnownTypes != null)
			{
				return;
			}
			Dictionary<string, HashSet<Type>> dictionary = ChameleonTools.ExtractAllTypes(typeof(IImsService));
			HashSet<Type> hashSet = new HashSet<Type>();
			foreach (string key in dictionary.Keys)
			{
				hashSet.UnionWith(dictionary[key]);
			}
			hashSet.UnionWith(HardcodedTypes);
			KnownTypes = hashSet.ToArray();
		}
	}

	public T Deserialize<T>(byte[] data) where T : class
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return ChameleonTools.DataContractDeserialize<T>(data, KnownTypes);
		}
		catch (Exception ex)
		{
			throw new BadRequestException("Invalid DataContract content", ex);
		}
	}

	public byte[] Serialize<T>(T objectToSerialize) where T : class
	{
		return ChameleonTools.DataContractSerialize<T>(objectToSerialize, KnownTypes);
	}
}
