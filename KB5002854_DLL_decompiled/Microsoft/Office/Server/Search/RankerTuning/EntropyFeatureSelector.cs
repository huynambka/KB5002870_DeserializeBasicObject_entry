using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class EntropyFeatureSelector : BinningBasedFeatureSelector
{
	internal EntropyFeatureSelector(ISearchServiceApplication searchApp, SearchObjectOwner searchObjOwner, bool runningAsProxy, Guid ModelID, bool restrictToLinear, int QuerySetId)
		: base(searchApp, searchObjOwner, runningAsProxy, ModelID, restrictToLinear, QuerySetId)
	{
	}

	internal override Dictionary<int, double> Calculate()
	{
		Dictionary<int, double> constantFeatures = null;
		Dictionary<int, Dictionary<int, List<double>>> ftrIDToLabelToVals = GetFtrIDToLabelToVals(out constantFeatures);
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		int num = 0;
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (KeyValuePair<int, Dictionary<int, List<double>>> item in ftrIDToLabelToVals)
		{
			Dictionary<int, int> labelCounts = GetLabelCounts(item.Value);
			foreach (KeyValuePair<int, int> item2 in labelCounts)
			{
				if (!dictionary2.ContainsKey(item2.Key))
				{
					dictionary2.Add(item2.Key, item2.Value);
				}
				else
				{
					dictionary2[item2.Key] += item2.Value;
				}
				num += item2.Value;
			}
		}
		double entropyOfSet = Entropy(dictionary2, num);
		foreach (KeyValuePair<int, Dictionary<int, List<double>>> item3 in ftrIDToLabelToVals)
		{
			int key = item3.Key;
			if (!constantFeatures.ContainsKey(key) || constantFeatures[key] != 0.0)
			{
				GetLabelCounts(item3.Value);
				List<Bin> binsForVals = BinFeatureValues(item3.Value, BinningMethod.EquallySpaced);
				Dictionary<int, List<Bin>> countsPerBinByLabel = BinValuesByLabel(item3.Value, binsForVals);
				double value = CalculateInformationGain(entropyOfSet, num, binsForVals, countsPerBinByLabel);
				dictionary.Add(key, value);
			}
		}
		return dictionary;
	}

	internal double Entropy(Dictionary<int, int> labelToCount, int totalCount)
	{
		double num = 0.0;
		foreach (KeyValuePair<int, int> item in labelToCount)
		{
			double num2 = (double)item.Value / (double)totalCount;
			if (num2 > 0.0)
			{
				num += num2 * Math.Log(num2, 2.0);
			}
		}
		return 0.0 - num;
	}

	internal double CalculateInformationGain(double EntropyOfSet, int totalCount, List<Bin> binsForVals, Dictionary<int, List<Bin>> countsPerBinByLabel)
	{
		Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>();
		foreach (KeyValuePair<int, List<Bin>> item in countsPerBinByLabel)
		{
			int key = item.Key;
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (!dictionary.ContainsKey(i))
				{
					dictionary.Add(i, new Dictionary<int, int>());
				}
				if (!dictionary[i].ContainsKey(key))
				{
					dictionary[i].Add(key, item.Value[i].count);
				}
				else
				{
					dictionary[i][key] += item.Value[i].count;
				}
			}
		}
		double num = 0.0;
		for (int j = 0; j < binsForVals.Count; j++)
		{
			double num2 = (double)binsForVals[j].count / (double)totalCount;
			Dictionary<int, int> labelToCount = dictionary[j];
			double num3 = Entropy(labelToCount, totalCount);
			num += num2 * num3;
		}
		return EntropyOfSet - num;
	}
}
