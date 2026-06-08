using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class FilterValuesProviderCollectionProxy
{
	private const string QueryStringParameterName = "FVP";

	private List<IFilterValues> filterProviders = new List<IFilterValues>();

	public bool IsEmpty => filterProviders.Count == 0;

	public IEnumerable<IFilterValues> FilterValuesProviders => filterProviders;

	public FilterValuesProviderCollectionProxy()
	{
	}

	protected FilterValuesProviderCollectionProxy(IFilterValues[] providers)
	{
		filterProviders.AddRange(providers);
	}

	public void SetFilterValuesProvider(IFilterValues filterValuesProvider)
	{
		filterProviders.Add(filterValuesProvider);
	}

	public string ToQueryStringParameter()
	{
		FilterValuesProviderProxy[] array = new FilterValuesProviderProxy[filterProviders.Count];
		int num = 0;
		foreach (IFilterValues filterProvider in filterProviders)
		{
			array[checked(num++)] = new FilterValuesProviderProxy(filterProvider);
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		MemoryStream memoryStream = new MemoryStream();
		binaryFormatter.Serialize(memoryStream, array);
		memoryStream.Close();
		string str = Convert.ToBase64String(memoryStream.GetBuffer());
		return "FVP=" + HttpUtility.UrlEncode(str);
	}

	public static FilterValuesProviderCollectionProxy ParseQueryString()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		string value = SPRequestParameterUtility.GetValue<string>(current.Request, "FVP");
		FilterValuesProviderCollectionProxy result = null;
		if (!string.IsNullOrEmpty(value))
		{
			result = ParseQueryString(value);
		}
		return result;
	}

	public static FilterValuesProviderCollectionProxy ParseQueryString(string queryString)
	{
		byte[] buffer = Convert.FromBase64String(HttpUtility.UrlDecode(queryString));
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using MemoryStream serializationStream = new MemoryStream(buffer);
		Type[] allowList = new Type[2]
		{
			typeof(FilterValuesProviderProxy),
			typeof(string)
		};
		if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(serializationStream, allowList, allowAllEnums: false, null, "ParseQueryString"))
		{
			throw new ArgumentException("Unexpected types found in serialized blob.");
		}
		binaryFormatter.Binder = new SafeSerialization.ExplicitReferenceSerializationBinder<FilterValuesProviderProxy[]>("FVProviderCollectionProxy Deserialization");
		FilterValuesProviderProxy[] array = binaryFormatter.Deserialize(serializationStream) as FilterValuesProviderProxy[];
		FilterValuesProviderCollectionProxy result = null;
		if (array != null)
		{
			result = new FilterValuesProviderCollectionProxy((IFilterValues[])(object)array);
		}
		return result;
	}
}
