using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class MutualInformationSelector : BinningBasedFeatureSelector
{
	internal MutualInformationSelector(ISearchServiceApplication searchApp, SearchObjectOwner searchObjOwner, bool runningAsProxy, Guid ModelID, bool restrictToLinear, int QuerySetId)
		: base(searchApp, searchObjOwner, runningAsProxy, ModelID, restrictToLinear, QuerySetId)
	{
	}

	internal override Dictionary<int, double> Calculate()
	{
		Dictionary<int, double> constantFeatures = null;
		Dictionary<int, Dictionary<int, List<double>>> ftrIDToLabelToVals = GetFtrIDToLabelToVals(out constantFeatures);
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		foreach (KeyValuePair<int, Dictionary<int, List<double>>> item in ftrIDToLabelToVals)
		{
			int key = item.Key;
			if (!constantFeatures.ContainsKey(key) || constantFeatures[key] != 0.0)
			{
				Dictionary<int, int> labelCounts = GetLabelCounts(item.Value);
				List<Bin> binsForVals = BinFeatureValues(item.Value, BinningMethod.EquallySpaced);
				Dictionary<int, List<Bin>> countsPerBinByLabel = BinValuesByLabel(item.Value, binsForVals);
				double value = CalculateMutualInformation(binsForVals, labelCounts, countsPerBinByLabel);
				dictionary.Add(key, value);
			}
		}
		return dictionary;
	}

	internal double CalculateMutualInformation(List<Bin> binsForVals, Dictionary<int, int> labelCounts, Dictionary<int, List<Bin>> countsPerBinByLabel)
	{
		_ = labelCounts.Count;
		double num = 0.0;
		int num2 = 0;
		for (int i = 0; i < binsForVals.Count; i++)
		{
			num2 += binsForVals[i].count;
		}
		for (int j = 0; j < binsForVals.Count; j++)
		{
			double num3 = (double)binsForVals[j].count / (double)num2;
			foreach (KeyValuePair<int, List<Bin>> item in countsPerBinByLabel)
			{
				int key = item.Key;
				double num4 = (double)item.Value[j].count / (double)num2;
				double num5 = (double)labelCounts[key] / (double)num2;
				double num6 = RankerTuningUtils.SafeLog(num4 / (num3 * num5));
				num += num4 * num6;
			}
		}
		return num;
	}
}
