using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.Search.Administration.CommandLine;

internal class ParameterCollection : Dictionary<string, Parameter>
{
	private static StringDictionary m_ParameterMap = MakeParameterMap();

	internal new Parameter this[string key]
	{
		get
		{
			string key2 = key;
			if (m_ParameterMap.ContainsKey(key))
			{
				key2 = m_ParameterMap[key];
			}
			return base[key2];
		}
		set
		{
			string key2 = key;
			if (m_ParameterMap.ContainsKey(key))
			{
				key2 = m_ParameterMap[key];
			}
			base[key2] = value;
		}
	}

	private static StringDictionary MakeParameterMap()
	{
		StringDictionary stringDictionary = new StringDictionary();
		stringDictionary.Add("databaseserver", "database");
		stringDictionary.Add("databasename", "database");
		stringDictionary.Add("sqlauthlogin", "database");
		stringDictionary.Add("sqlauthpassword", "database");
		return stringDictionary;
	}
}
