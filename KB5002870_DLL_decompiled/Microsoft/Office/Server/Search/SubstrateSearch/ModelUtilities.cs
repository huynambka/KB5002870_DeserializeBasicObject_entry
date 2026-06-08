using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.Office.Server.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

public static class ModelUtilities
{
	public static IEnumerable<string> ToEnumerable(StringCollection stringCollection)
	{
		if (stringCollection == null)
		{
			yield break;
		}
		StringEnumerator enumerator = stringCollection.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current;
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	public static object GetValue(this JProperty property)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected I4, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (property == null || property.Value == null)
		{
			return null;
		}
		JTokenType type = property.Value.Type;
		switch (type - 2)
		{
		case 0:
		{
			string[] array = property.Value.ToObject<string[]>();
			if (array != null)
			{
				return string.Join(";", array);
			}
			return null;
		}
		case 7:
			return property.Value.ToObject<bool>();
		case 10:
			return property.Value.ToObject<DateTime>();
		case 5:
			return property.Value.ToObject<double>();
		case 13:
			return property.Value.ToObject<Guid>();
		case 4:
			return property.Value.ToObject<long>();
		case 6:
			return property.Value.ToObject<string>();
		case 14:
			return property.Value.ToObject<string>();
		default:
			ULS.SendTraceTag(25211159u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Encountered unsupported property type: {0}", ((JToken)property).Type);
			return null;
		}
	}
}
