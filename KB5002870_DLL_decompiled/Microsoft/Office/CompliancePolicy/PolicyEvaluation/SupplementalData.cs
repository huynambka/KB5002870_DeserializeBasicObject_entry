using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class SupplementalData
{
	private readonly Dictionary<string, Dictionary<string, string>> data;

	public SupplementalData()
	{
		data = new Dictionary<string, Dictionary<string, string>>();
	}

	public void Add(string dataType, KeyValuePair<string, string> supplementalData)
	{
		if (data.TryGetValue(dataType, out var value))
		{
			if (!value.ContainsKey(supplementalData.Key))
			{
				value.Add(supplementalData.Key, supplementalData.Value);
			}
		}
		else
		{
			value = new Dictionary<string, string>(1);
			value.Add(supplementalData.Key, supplementalData.Value);
			data[dataType] = value;
		}
	}

	public Dictionary<string, string> Get(string dataType)
	{
		if (data.TryGetValue(dataType, out var value))
		{
			return value;
		}
		return new Dictionary<string, string>();
	}
}
