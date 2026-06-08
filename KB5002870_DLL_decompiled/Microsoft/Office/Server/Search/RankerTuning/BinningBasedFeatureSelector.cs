using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class BinningBasedFeatureSelector : ConstantFeatureIdentifier
{
	internal BinningBasedFeatureSelector(ISearchServiceApplication searchApp, SearchObjectOwner searchObjOwner, bool runningAsProxy, Guid ModelID, bool restrictToLinear, int QuerySetId)
		: base(searchApp, searchObjOwner, runningAsProxy, ModelID, restrictToLinear, QuerySetId)
	{
	}

	protected void GetFeatureValuesByLabel(Dictionary<int, Dictionary<int, List<double>>> ftrIDToLabelToVals, QueryDataFeatures qdf, int featureID)
	{
		if (!ftrIDToLabelToVals.ContainsKey(featureID))
		{
			ftrIDToLabelToVals.Add(featureID, new Dictionary<int, List<double>>());
		}
		if (qdf.QDocData.Count == 0)
		{
			return;
		}
		int num = qdf.CoffinData.ExtFeatures.OffsetByID(featureID);
		foreach (QueryDocData qDocDatum in qdf.QDocData)
		{
			double[] extFeatureVector = qDocDatum.ExtFeatureVector;
			int docID = qDocDatum.DocID;
			int key = (int)qdf.JudgementsByDocID[docID];
			if (!ftrIDToLabelToVals[featureID].ContainsKey(key))
			{
				ftrIDToLabelToVals[featureID].Add(key, new List<double>());
			}
			double item = extFeatureVector[num];
			ftrIDToLabelToVals[featureID][key].Add(item);
		}
	}

	internal Dictionary<int, int> GetLabelCounts(Dictionary<int, List<double>> ftrValsByLabel)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, List<double>> item in ftrValsByLabel)
		{
			dictionary.Add(item.Key, item.Value.Count);
		}
		return dictionary;
	}

	internal List<Bin> BinFeatureValues(Dictionary<int, List<double>> ftrValsByLabel, BinningMethod method, int maxNumBins = 10)
	{
		return method switch
		{
			BinningMethod.EquallySpaced => GetEquallySpacedBins(ftrValsByLabel, maxNumBins), 
			BinningMethod.EquallyPopulated => GetEquallyPopulatedBins(ftrValsByLabel, maxNumBins), 
			BinningMethod.CountBasedMerging => GetBinsByMultiPassMerging(ftrValsByLabel, maxNumBins), 
			_ => throw new InvalidDataException(), 
		};
	}

	internal List<Bin> GetBinsByMultiPassMerging(Dictionary<int, List<double>> ftrValsByLabel, int numBins)
	{
		Dictionary<double, int> dictionary = new Dictionary<double, int>();
		foreach (KeyValuePair<int, List<double>> item2 in ftrValsByLabel)
		{
			foreach (double item3 in item2.Value)
			{
				double key = item3;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, 1);
				}
				else
				{
					dictionary[key]++;
				}
			}
		}
		List<double> list = dictionary.Keys.ToList();
		list.Sort();
		Dictionary<int, HashSet<double>> dictionary2 = new Dictionary<int, HashSet<double>>();
		Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
		int num = 0;
		foreach (double item4 in list)
		{
			double num2 = item4;
			dictionary2.Add(num, new HashSet<double> { num2 });
			dictionary3.Add(num, dictionary[num2]);
			num++;
		}
		if (dictionary3.Count > 10 * numBins)
		{
			return GetEquallyPopulatedBins(ftrValsByLabel, numBins);
		}
		while (dictionary3.Count > numBins)
		{
			int num3 = -1;
			int num4 = int.MaxValue;
			foreach (KeyValuePair<int, int> item5 in dictionary3)
			{
				if (item5.Value < num4)
				{
					num4 = item5.Value;
					num3 = item5.Key;
				}
			}
			int num5 = -1;
			num5 = ((num3 != 0) ? ((num3 != dictionary3.Count - 1) ? ((dictionary3[num3 - 1] > dictionary3[num3 + 1]) ? num3 : (num3 - 1)) : (num3 - 1)) : 0);
			int num6 = num5 + 1;
			int value = dictionary3[num5] + dictionary3[num6];
			HashSet<double> hashSet = dictionary2[num5];
			foreach (double item6 in dictionary2[num6])
			{
				double item = item6;
				hashSet.Add(item);
			}
			Dictionary<int, HashSet<double>> dictionary4 = new Dictionary<int, HashSet<double>>();
			Dictionary<int, int> dictionary5 = new Dictionary<int, int>();
			for (int i = 0; i < num5; i++)
			{
				dictionary4.Add(i, dictionary2[i]);
				dictionary5.Add(i, dictionary3[i]);
			}
			dictionary4.Add(num5, hashSet);
			dictionary5.Add(num5, value);
			for (int j = num6; j < dictionary2.Count - 1; j++)
			{
				dictionary4.Add(j, dictionary2[j + 1]);
				dictionary5.Add(j, dictionary3[j + 1]);
			}
			dictionary2 = dictionary4;
			dictionary3 = dictionary5;
		}
		List<Bin> list2 = new List<Bin>();
		foreach (KeyValuePair<int, HashSet<double>> item7 in dictionary2)
		{
			List<double> list3 = item7.Value.ToList();
			list3.Sort();
			list2.Add(new Bin(list3[0], list3[list3.Count - 1]));
			double num7 = list2[list2.Count - 1].meanValue * (double)list2[list2.Count - 1].count;
			foreach (double item8 in list3)
			{
				double num8 = item8;
				int num9 = dictionary[num8];
				num7 += (double)num9 * num8;
				list2[list2.Count - 1].count += num9;
			}
		}
		for (int k = 0; k < list2.Count - 1; k++)
		{
			double maxThresh = list2[k].maxThresh;
			double num10 = list2[k].count;
			double minThresh = list2[k + 1].minThresh;
			double num11 = list2[k + 1].count;
			double num12 = minThresh - maxThresh;
			double num13 = num10 + num11;
			double num14 = (1.0 - num10 / num13) * num12;
			double num15 = num12 - num14;
			list2[k].maxThresh += num14;
			list2[k + 1].minThresh -= num15;
			list2[k].meanValue = (list2[k].minThresh + list2[k].maxThresh) / 2.0;
		}
		list2[0].minThresh = double.NegativeInfinity;
		list2[list2.Count - 1].maxThresh = double.PositiveInfinity;
		return list2;
	}

	protected List<Bin> GetEquallyPopulatedBins(Dictionary<int, List<double>> ftrValsByLabel, int numBins)
	{
		List<double> list = new List<double>();
		HashSet<double> hashSet = new HashSet<double>();
		foreach (KeyValuePair<int, List<double>> item2 in ftrValsByLabel)
		{
			foreach (double item3 in item2.Value)
			{
				double item = item3;
				list.Add(item);
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
				}
			}
		}
		list.Sort();
		int num = Math.Min(hashSet.Count, numBins);
		int num2 = (int)Math.Ceiling((double)list.Count / (double)num);
		int num3 = 0;
		double[] array = new double[num];
		array[0] = list[0];
		int num4 = 0;
		for (int i = 0; i < list.Count; i++)
		{
			num3++;
			if (num3 >= num2)
			{
				num4++;
				if (num4 < num)
				{
					array[num4] = list[i];
				}
				num3 = 0;
			}
		}
		List<double> list2 = new List<double>();
		for (num4 = 0; num4 < num; num4++)
		{
			_ = array[num4];
			for (; num4 < num - 1 && array[num4] == array[num4 + 1]; num4++)
			{
			}
			list2.Add(array[num4]);
		}
		List<Bin> list3 = new List<Bin>();
		if (list2.Count > 1)
		{
			for (num4 = 0; num4 < list2.Count - 1; num4++)
			{
				list3.Add(new Bin(list2[num4], list2[num4 + 1] - double.Epsilon));
			}
			list3[0].minThresh = double.NegativeInfinity;
			list3.Add(new Bin(list2[list2.Count - 1], double.PositiveInfinity));
		}
		else
		{
			list3.Add(new Bin(double.NegativeInfinity, double.PositiveInfinity));
		}
		return list3;
	}

	protected List<Bin> GetEquallySpacedBins(Dictionary<int, List<double>> ftrValsByLabel, int numBins)
	{
		List<Bin> list = new List<Bin>();
		double num = double.MaxValue;
		double num2 = double.MinValue;
		foreach (KeyValuePair<int, List<double>> item in ftrValsByLabel)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (num > item.Value[i])
				{
					num = item.Value[i];
				}
				if (num2 < item.Value[i])
				{
					num2 = item.Value[i];
				}
			}
		}
		double num3 = (num2 - num) / (double)numBins;
		for (int j = 0; j < numBins; j++)
		{
			double min = (double)j * num3;
			double max = (double)(j + 1) * num3;
			list.Add(new Bin(min, max));
		}
		list[0].minThresh = double.NegativeInfinity;
		list[numBins - 1].maxThresh = double.PositiveInfinity;
		return list;
	}

	internal Dictionary<int, List<Bin>> BinValuesByLabel(Dictionary<int, List<double>> ftrValsByLabel, List<Bin> binsForVals)
	{
		Dictionary<int, List<Bin>> dictionary = new Dictionary<int, List<Bin>>();
		int[] array = ftrValsByLabel.Keys.ToArray();
		Array.Sort(array);
		foreach (int key in array)
		{
			dictionary.Add(key, new List<Bin>());
			for (int j = 0; j < binsForVals.Count; j++)
			{
				dictionary[key].Add(new Bin(binsForVals[j]));
				dictionary[key][j].count = 0;
				dictionary[key][j].meanValue = 0.0;
			}
		}
		foreach (KeyValuePair<int, List<double>> item in ftrValsByLabel)
		{
			int key2 = item.Key;
			for (int k = 0; k < item.Value.Count; k++)
			{
				double num = item.Value[k];
				for (int l = 0; l < dictionary[key2].Count; l++)
				{
					if (dictionary[key2][l].FallsInBin(num))
					{
						dictionary[key2][l].count++;
						dictionary[key2][l].meanValue = (dictionary[key2][l].meanValue * (double)(dictionary[key2][l].count - 1) + num) / (double)dictionary[key2][l].count;
					}
				}
			}
		}
		return dictionary;
	}

	internal Dictionary<int, Dictionary<int, List<double>>> GetFtrIDToLabelToVals(out Dictionary<int, double> constantFeatures)
	{
		Dictionary<int, Dictionary<int, List<double>>> dictionary = new Dictionary<int, Dictionary<int, List<double>>>();
		constantFeatures = new Dictionary<int, double>();
		foreach (Feature extFeature in base.CoffinData.ExtFeatures)
		{
			int iD = extFeature.ID;
			constantFeatures.Add(iD, 0.0);
		}
		using CoffinLiteQuerySet coffinLiteQuerySet = new CoffinLiteQuerySet(mSearchApplication, mSearchObjectOwner, mRunningAsProxy, mModelId, mQuerySetId, mFeatureSrc);
		foreach (QueryData item in coffinLiteQuerySet)
		{
			QueryDataFeatures qdf = (QueryDataFeatures)item;
			foreach (Feature extFeature2 in base.CoffinData.ExtFeatures)
			{
				int iD2 = extFeature2.ID;
				GetFeatureValuesByLabel(dictionary, qdf, iD2);
				if (!FeatureIsConstantForAllTheseQDocs(qdf, iD2))
				{
					constantFeatures[iD2] = 1.0;
				}
			}
		}
		return dictionary;
	}
}
