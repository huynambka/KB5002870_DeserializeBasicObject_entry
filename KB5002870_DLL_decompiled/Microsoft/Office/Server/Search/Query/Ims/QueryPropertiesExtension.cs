using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Ims;

public static class QueryPropertiesExtension
{
	private static string componentName = typeof(QueryPropertiesExtension).FullName;

	public static string SerializeToStringField(this QueryProperties properties)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(((object)properties).GetType());
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject((Stream)memoryStream, (object)properties);
		byte[] array = new byte[memoryStream.Length];
		Array.Copy(memoryStream.GetBuffer(), array, array.Length);
		return Encoding.UTF8.GetString(array);
	}

	public static QueryProperties DeserializeFromStringField(string propertiesString)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(KeywordQueryProperties));
		byte[] bytes = Encoding.UTF8.GetBytes(propertiesString);
		using MemoryStream stream = new MemoryStream(bytes);
		return (QueryProperties)dataContractSerializer.ReadObject((Stream)stream);
	}

	public static List<string> ConvertStringCollectionToList(StringCollection collection)
	{
		List<string> list = new List<string>(collection.Count);
		StringEnumerator enumerator = collection.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				list.Add(current);
			}
			return list;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	public static List<string> ConvertSortCollectionToList(SortCollection collection)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		List<string> list = new List<string>(collection.Count);
		foreach (Sort item in collection)
		{
			Sort val = item;
			switch ((int)val.Direction)
			{
			case 0:
				list.Add("+" + val.Property);
				break;
			case 1:
				list.Add("-" + val.Property);
				break;
			default:
				ULS.SendTraceTag(2199763u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Invalid sort direction specified. Using descending sort direction.");
				list.Add("-" + val.Property);
				break;
			}
		}
		return list;
	}

	public static List<string> ConvertReorderingRuleCollectionToList(ReorderingRuleCollection collection)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		List<string> list = new List<string>(collection.Count);
		foreach (ReorderingRule item2 in collection)
		{
			ReorderingRule val = item2;
			string item = ((object)val).ToString();
			list.Add(item);
		}
		return list;
	}
}
