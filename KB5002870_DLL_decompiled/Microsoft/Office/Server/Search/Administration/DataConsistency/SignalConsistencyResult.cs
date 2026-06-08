using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public class SignalConsistencyResult
{
	public string SourceA;

	public string SourceB;

	public IDictionary<Guid, long[]> ExtrasInSourceA = new Dictionary<Guid, long[]>();

	public long ExtraIdCountInA;

	public long TotalCountInA;

	public string ExtraPercentage;

	public SignalConsistencyResult(string sourceA, string sourceB, IDictionary<Guid, long[]> extrasInSourceA, long totalCountInA)
	{
		SourceA = sourceA;
		SourceB = sourceB;
		ExtrasInSourceA = extrasInSourceA;
		TotalCountInA = totalCountInA;
		ExtraIdCountInA = DataConsistencyUtils.TotalIdCount(extrasInSourceA);
		ExtraPercentage = "0.00000 % ";
		if (totalCountInA != 0)
		{
			ExtraPercentage = $"{(double)ExtraIdCountInA / (double)totalCountInA:P5}";
		}
	}

	public override string ToString()
	{
		return $"[ {ExtraIdCountInA} extras in {SourceA} vs {SourceB} [Total Count : {TotalCountInA} ] [ Extra Percentage : {ExtraPercentage} ] [ {PrintExtrasInSourceA(ExtrasInSourceA)} ] ]";
	}

	private string PrintExtrasInSourceA(IEnumerable<KeyValuePair<Guid, long[]>> dict)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<Guid, long[]> item in dict)
		{
			stringBuilder.Append(string.Format(" [ Tenant : {0}  -  Ids : {1} ] ", item.Key, string.Join(",", item.Value)));
		}
		return stringBuilder.ToString();
	}
}
