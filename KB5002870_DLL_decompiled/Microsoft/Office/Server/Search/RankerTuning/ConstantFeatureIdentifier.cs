using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class ConstantFeatureIdentifier : FeatureSelector
{
	internal ConstantFeatureIdentifier(ISearchServiceApplication searchApp, SearchObjectOwner searchObjOwner, bool runningAsProxy, Guid ModelID, bool restrictToLinear, int QuerySetId)
		: base(searchApp, searchObjOwner, runningAsProxy, ModelID, restrictToLinear, QuerySetId)
	{
		mHigherIsBetter = true;
	}

	private bool FeatureToGetSpecialTreatment(Feature feature)
	{
		string name = feature.Name;
		if (name.StartsWith(RankerTuningConstants.DocCountsFeatureNamePrefix, StringComparison.InvariantCulture) || name.StartsWith(RankerTuningConstants.StreamLengthFeatureNamePrefix, StringComparison.InvariantCulture) || name.StartsWith(RankerTuningConstants.NumDocsFeatureName, StringComparison.InvariantCulture) || name.StartsWith(RankerTuningConstants.AVDLFeatureName, StringComparison.InvariantCulture))
		{
			return true;
		}
		return false;
	}

	protected bool FeatureIsConstantForAllTheseQDocs(QueryDataFeatures qdf, int featureID)
	{
		if (qdf.QDocData.Count == 0 || !qdf.CoffinData.ExtFeatures.ContainsID(featureID))
		{
			return true;
		}
		int num = qdf.CoffinData.ExtFeatures.OffsetByID(featureID);
		double num2 = qdf.QDocData[0].ExtFeatureVector[num];
		for (int i = 1; i < qdf.QDocData.Count; i++)
		{
			QueryDocData queryDocData = qdf.QDocData[i];
			double[] extFeatureVector = queryDocData.ExtFeatureVector;
			double num3 = extFeatureVector[num];
			if (Math.Abs(num2 - num3) > 0.0001)
			{
				return false;
			}
		}
		return true;
	}

	internal override Dictionary<int, double> Calculate()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (Feature extFeature in base.CoffinData.ExtFeatures)
		{
			hashSet.Add(extFeature.ID);
		}
		using (CoffinLiteQuerySet coffinLiteQuerySet = new CoffinLiteQuerySet(mSearchApplication, mSearchObjectOwner, mRunningAsProxy, mModelId, mQuerySetId, mFeatureSrc))
		{
			foreach (QueryData item in coffinLiteQuerySet)
			{
				QueryDataFeatures queryDataFeatures = (QueryDataFeatures)item;
				if (queryDataFeatures.QDocData.Count == 0)
				{
					continue;
				}
				foreach (Feature extFeature2 in item.CoffinData.ExtFeatures)
				{
					if (!FeatureToGetSpecialTreatment(extFeature2))
					{
						int iD = extFeature2.ID;
						if (hashSet.Contains(iD) && !FeatureIsConstantForAllTheseQDocs(queryDataFeatures, iD))
						{
							hashSet.Remove(iD);
						}
					}
				}
			}
		}
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		foreach (Feature extFeature3 in base.CoffinData.ExtFeatures)
		{
			int iD2 = extFeature3.ID;
			if (FeatureToGetSpecialTreatment(extFeature3))
			{
				dictionary.Add(iD2, 1.0);
			}
			else if (hashSet.Contains(iD2))
			{
				dictionary.Add(iD2, 0.0);
			}
			else
			{
				dictionary.Add(iD2, 1.0);
			}
		}
		return dictionary;
	}
}
