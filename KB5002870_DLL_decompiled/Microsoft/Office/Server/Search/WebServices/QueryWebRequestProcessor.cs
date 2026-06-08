using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.WebServices;

public class QueryWebRequestProcessor : WebRequestCreator
{
	private class KnownTypesLock
	{
	}

	private static Dictionary<string, HashSet<Type>> KnownTypes = null;

	private static object knownTypesLock = new KnownTypesLock();

	private static List<Type> TransportTypes = new List<Type>
	{
		typeof(ChameleonResponse),
		typeof(ChameleonRequest),
		typeof(SearchServiceApplicationFault),
		typeof(QuerySuggestionParameters),
		typeof(QueryCompletionParameters)
	};

	protected override Type[] GetKnownTypes(string method)
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		if (KnownTypes == null)
		{
			lock (knownTypesLock)
			{
				if (KnownTypes == null)
				{
					KnownTypes = ChameleonTools.ExtractAllTypes(typeof(IImsService));
				}
			}
		}
		if (KnownTypes.Keys.Contains(method))
		{
			hashSet = KnownTypes[method];
		}
		hashSet.UnionWith(TransportTypes);
		return hashSet.ToArray();
	}

	public QueryWebRequestProcessor()
		: base("M2N_QueryClient")
	{
	}
}
