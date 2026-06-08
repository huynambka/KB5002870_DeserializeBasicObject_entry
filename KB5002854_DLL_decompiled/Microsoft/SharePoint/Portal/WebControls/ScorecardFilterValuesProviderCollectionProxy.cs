using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ScorecardFilterValuesProviderCollectionProxy
{
	private const string QueryStringParameterName = "SCFVP";

	private List<IScorecardFilterValues> filterProviders = new List<IScorecardFilterValues>();

	public bool IsEmpty => filterProviders.Count == 0;

	public IEnumerable<IScorecardFilterValues> ScorecardFilterValuesProviders => filterProviders;

	public ScorecardFilterValuesProviderCollectionProxy()
	{
	}

	protected ScorecardFilterValuesProviderCollectionProxy(IScorecardFilterValues[] providers)
	{
		filterProviders.AddRange(providers);
	}

	public void SetFilterValuesProvider(IScorecardFilterValues filterValuesProvider)
	{
		filterProviders.Add(filterValuesProvider);
	}

	public string ToQueryStringParameter()
	{
		ScorecardFilterValuesProviderProxy[] array = new ScorecardFilterValuesProviderProxy[filterProviders.Count];
		int num = 0;
		foreach (IScorecardFilterValues filterProvider in filterProviders)
		{
			array[checked(num++)] = new ScorecardFilterValuesProviderProxy(filterProvider);
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		MemoryStream memoryStream = new MemoryStream();
		binaryFormatter.Serialize(memoryStream, array);
		memoryStream.Close();
		string str = Convert.ToBase64String(memoryStream.GetBuffer());
		return "SCFVP=" + HttpUtility.UrlEncode(str);
	}

	public static ScorecardFilterValuesProviderCollectionProxy ParseQueryString()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		string value = SPRequestParameterUtility.GetValue<string>(current.Request, "SCFVP");
		ScorecardFilterValuesProviderCollectionProxy result = null;
		if (!string.IsNullOrEmpty(value))
		{
			result = ParseQueryString(SPRequestParameterUtility.GetValue<string>(current.Request, "SCFVP"));
		}
		return result;
	}

	public static ScorecardFilterValuesProviderCollectionProxy ParseQueryString(string queryString)
	{
		byte[] buffer = Convert.FromBase64String(HttpUtility.UrlDecode(queryString));
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using MemoryStream serializationStream = new MemoryStream(buffer);
		Type[] allowList = new Type[2]
		{
			typeof(ScorecardFilterValuesProviderProxy),
			typeof(string)
		};
		if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(serializationStream, allowList, allowAllEnums: false, null, "ParseQueryString"))
		{
			throw new ArgumentException("Unexpected types found in serialized blob.");
		}
		binaryFormatter.Binder = new SafeSerialization.ExplicitReferenceSerializationBinder<ScorecardFilterValuesProviderProxy[]>("SFVProviderCollectionProxy Deserialization");
		ScorecardFilterValuesProviderProxy[] array = binaryFormatter.Deserialize(serializationStream) as ScorecardFilterValuesProviderProxy[];
		ScorecardFilterValuesProviderCollectionProxy result = null;
		if (array != null)
		{
			result = new ScorecardFilterValuesProviderCollectionProxy(array);
		}
		return result;
	}
}
