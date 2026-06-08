using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CoffinHelper
{
	protected SearchServiceApplication mSearchApplication;

	protected SearchObjectOwner mSearchObjectOwner;

	internal CoffinHelper(SearchServiceApplication searchApplication, SearchObjectOwner searchObjectOwner)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("app");
		}
		if (searchObjectOwner == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchObjectAccessChecker.CheckParentFarmRights(searchApplication, searchObjectOwner.Level, SearchObjectRight.Manage, throwException: true);
		mSearchApplication = searchApplication;
		mSearchObjectOwner = searchObjectOwner;
	}

	internal Features SetupRequiredTuningFeatures(List<StaticFeature> sFtrs, List<DynamicFeature> dFtrs)
	{
		Features features = new Features();
		RankingTuner rankingTuner = new RankingTuner(mSearchApplication, mSearchObjectOwner);
		bool isStatic = true;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (StaticFeature sFtr in sFtrs)
		{
			if (!hashSet.Contains(sFtr.PID))
			{
				string featureName = sFtr.FeatureName;
				double num = sFtr.DefaultValue;
				int num2 = rankingTuner.SetTuningFeatureID(featureName, isStatic, sFtr.PID, num);
				if (num2 != -1)
				{
					features.Add(new Feature(featureName, num2, isStatic, num, sFtr.PID));
				}
				hashSet.Add(sFtr.PID);
			}
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		HashSet<string> hashSet3 = new HashSet<string>();
		HashSet<int> hashSet4 = new HashSet<int>();
		isStatic = false;
		bool flag = false;
		bool flag2 = false;
		foreach (DynamicFeature dFtr in dFtrs)
		{
			int pID = dFtr.PID;
			string managedPropertyName = dFtr.ManagedPropertyName;
			string featureName2 = dFtr.FeatureName;
			if (dFtr.FeatureType == TunableFeatureTypes.BM25FStream && !hashSet2.Contains(pID))
			{
				flag = true;
				double num;
				int num2;
				foreach (string documentCountsFeatureName in RankerTuningUtils.GetDocumentCountsFeatureNames(managedPropertyName, RankerTuningConstants.MaxNumQueryTerms))
				{
					num = 1.0;
					num2 = rankingTuner.SetTuningFeatureID(documentCountsFeatureName, isStatic, pID, num);
					if (num2 != -1)
					{
						features.Add(new Feature(documentCountsFeatureName, num2, isStatic: false, num, pID));
					}
				}
				foreach (string numOccsFeatureName in RankerTuningUtils.GetNumOccsFeatureNames(managedPropertyName, RankerTuningConstants.MaxNumQueryTerms))
				{
					num = 0.0;
					num2 = rankingTuner.SetTuningFeatureID(numOccsFeatureName, isStatic, pID, num);
					if (num2 != -1)
					{
						features.Add(new Feature(numOccsFeatureName, num2, isStatic: false, num, pID));
					}
				}
				string streamLengthFeatureName = RankerTuningUtils.GetStreamLengthFeatureName(managedPropertyName);
				num = 1.0;
				num2 = rankingTuner.SetTuningFeatureID(streamLengthFeatureName, isStatic: true, pID, num);
				if (num2 != -1)
				{
					features.Add(new Feature(streamLengthFeatureName, num2, isStatic: true, num, pID));
				}
				string aVDLFeatureName = RankerTuningUtils.GetAVDLFeatureName(managedPropertyName);
				num = 1.0;
				num2 = rankingTuner.SetTuningFeatureID(aVDLFeatureName, isStatic: true, RankerTuningConstants.NotApplicablePID, num);
				if (num2 != -1)
				{
					features.Add(new Feature(aVDLFeatureName, num2, isStatic: true, num, RankerTuningConstants.NotApplicablePID));
				}
				hashSet2.Add(pID);
			}
			else if (dFtr.FeatureType == TunableFeatureTypes.Proximity && !hashSet3.Contains(featureName2))
			{
				flag2 = true;
				double num3 = 0.0;
				int num2 = rankingTuner.SetTuningFeatureID(featureName2, isStatic, pID, num3);
				if (num2 != -1)
				{
					features.Add(new Feature(featureName2, num2, isStatic: false, num3, pID));
				}
				featureName2 = RankerTuningUtils.GetNumOccsFeatureNames(managedPropertyName, RankerTuningConstants.MaxNumQueryTerms)[0];
				if (!features.Contains(featureName2))
				{
					num3 = 0.0;
					num2 = rankingTuner.SetTuningFeatureID(featureName2, isStatic, pID, num3);
					if (num2 != -1)
					{
						features.Add(new Feature(featureName2, num2, isStatic, num3, pID));
					}
				}
				hashSet3.Add(featureName2);
			}
			else if (dFtr.FeatureType == TunableFeatureTypes.GenericDynamic && !hashSet4.Contains(dFtr.PID))
			{
				string featureName3 = dFtr.FeatureName;
				double num = dFtr.FeatureParameters[0];
				int num2 = rankingTuner.SetTuningFeatureID(featureName3, isStatic: false, dFtr.PID, num);
				if (num2 != -1)
				{
					features.Add(new Feature(featureName3, num2, isStatic, num, dFtr.PID));
				}
				hashSet4.Add(dFtr.PID);
			}
		}
		if (flag)
		{
			string numDocsFeatureName = RankerTuningUtils.GetNumDocsFeatureName();
			double num = 0.0;
			int num2 = rankingTuner.SetTuningFeatureID(numDocsFeatureName, isStatic: true, RankerTuningConstants.NotApplicablePID, num);
			if (num2 != -1)
			{
				features.Add(new Feature(numDocsFeatureName, num2, isStatic: true, num, RankerTuningConstants.NotApplicablePID));
			}
		}
		if (flag || flag2)
		{
			string numQTermsFeatureName = RankerTuningUtils.GetNumQTermsFeatureName();
			double num = 0.0;
			int num2 = rankingTuner.SetTuningFeatureID(numQTermsFeatureName, isStatic, RankerTuningConstants.NotApplicablePID, num);
			if (num2 != -1)
			{
				features.Add(new Feature(numQTermsFeatureName, num2, isStatic, num, RankerTuningConstants.NotApplicablePID));
			}
		}
		return features;
	}

	internal Features SetupRequiredTuningFeaturesForModel(Guid ModelId, bool RestrictToLinear)
	{
		RankingTuner rankingTuner = new RankingTuner(mSearchApplication, mSearchObjectOwner);
		List<StaticFeature> sFtrs = rankingTuner.TunableStaticFeaturesInModel(ModelId, RestrictToLinear);
		List<DynamicFeature> dFtrs = rankingTuner.TunableDynamicFeaturesInModel(ModelId, RestrictToLinear);
		return SetupRequiredTuningFeatures(sFtrs, dFtrs);
	}

	internal Features GetFeaturesFromDB()
	{
		RankingTuner rankingTuner = new RankingTuner(mSearchApplication, mSearchObjectOwner);
		return rankingTuner.GetTuningFeatures();
	}

	internal Fields GetFieldsFromDB()
	{
		RankingTuner rankingTuner = new RankingTuner(mSearchApplication, mSearchObjectOwner);
		List<DynamicFeature> dynamicFeatures = rankingTuner.TunableDynamicFeaturesInDB(includeExotic: true);
		return SetupRequiredTuningFields(dynamicFeatures);
	}

	internal Fields SetupRequiredTuningFields(List<DynamicFeature> dynamicFeatures)
	{
		Fields fields = new Fields();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DynamicFeature dynamicFeature in dynamicFeatures)
		{
			if (dynamicFeature.FeatureType == TunableFeatureTypes.BM25FStream && !hashSet.Contains(dynamicFeature.PID))
			{
				fields.Add(new Field(dynamicFeature.ManagedPropertyName, dynamicFeature.PID, 1.0));
				hashSet.Add(dynamicFeature.PID);
			}
		}
		return fields;
	}

	internal void DecodeFeatureVectorForQDoc(List<RankingFeature> ftrVec, Features coffinFeatures, List<StaticFeature> staticFeaturesBeingExtracted, List<DynamicFeature> dynamicFeaturesBeingExtracted, ref Dictionary<int, double> StaticFeatures, ref Dictionary<int, double> DynamicFeatures)
	{
		if (ftrVec == null || ftrVec.Count == 0)
		{
			return;
		}
		Dictionary<int, List<StaticFeature>> dictionary = new Dictionary<int, List<StaticFeature>>();
		foreach (StaticFeature item in staticFeaturesBeingExtracted)
		{
			int pID = item.PID;
			if (!dictionary.ContainsKey(pID))
			{
				dictionary.Add(pID, new List<StaticFeature> { item });
			}
			else
			{
				dictionary[pID].Add(item);
			}
		}
		Dictionary<int, List<DynamicFeature>> dictionary2 = new Dictionary<int, List<DynamicFeature>>();
		foreach (DynamicFeature item2 in dynamicFeaturesBeingExtracted)
		{
			int pID2 = item2.PID;
			if (!dictionary2.ContainsKey(pID2))
			{
				dictionary2.Add(pID2, new List<DynamicFeature> { item2 });
			}
			else
			{
				dictionary2[pID2].Add(item2);
			}
		}
		List<RankingFeature> list = new List<RankingFeature>();
		RankingFeature rankingFeature = null;
		foreach (RankingFeature item3 in ftrVec)
		{
			if (item3 is BM25)
			{
				rankingFeature = item3;
				DecodeBM25FFeature(item3, dictionary2, coffinFeatures, ref StaticFeatures, ref DynamicFeatures);
			}
			else if (item3 is BucketedStatic)
			{
				DecodeStaticFeature(item3, TunableFeatureTypes.BucketedStaticFeature, dictionary, coffinFeatures, ref StaticFeatures, ref DynamicFeatures);
			}
			else if (item3 is Dynamic)
			{
				DecodeGenericDynamicFeature(item3, dictionary2, coffinFeatures, ref StaticFeatures, ref DynamicFeatures);
			}
			else if (item3 is StaticRank)
			{
				DecodeStaticFeature(item3, TunableFeatureTypes.GenericStatic, dictionary, coffinFeatures, ref StaticFeatures, ref DynamicFeatures);
			}
			else if (item3 is MinSpan)
			{
				list.Add(item3);
			}
			else if (item3 is SocialDistance)
			{
				DecodeStaticFeature(item3, TunableFeatureTypes.SocialDistance, dictionary, coffinFeatures, ref StaticFeatures, ref DynamicFeatures);
			}
		}
		if (rankingFeature != null && list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				DecodeMinSpanFeature(list[i], rankingFeature, dictionary2, coffinFeatures, ref StaticFeatures, ref DynamicFeatures);
			}
		}
	}

	private void AddRowToFtrDataTable(int FeatureID, double value, ref Dictionary<int, double> ftrDict)
	{
		if (!ftrDict.ContainsKey(FeatureID))
		{
			ftrDict.Add(FeatureID, value);
		}
		else
		{
			ftrDict[FeatureID] = Math.Max(ftrDict[FeatureID], value);
		}
	}

	private void DecodeBM25FFeature(RankingFeature rankingFeature, Dictionary<int, List<DynamicFeature>> pidToDF, Features coffinFeatures, ref Dictionary<int, double> StaticFeatures, ref Dictionary<int, double> DynamicFeatures)
	{
		BM25 bM = (BM25)rankingFeature;
		int num = int.MinValue;
		Dictionary<int, List<string>> dictionary = new Dictionary<int, List<string>>();
		Dictionary<int, List<string>> dictionary2 = new Dictionary<int, List<string>>();
		string numQTermsFeatureName = RankerTuningUtils.GetNumQTermsFeatureName();
		if (coffinFeatures.Contains(numQTermsFeatureName))
		{
			int iD = coffinFeatures.ByName(numQTermsFeatureName).ID;
			AddRowToFtrDataTable(iD, bM.Terms.Count, ref DynamicFeatures);
		}
		int num2 = 0;
		foreach (QueryTerm term in bM.Terms)
		{
			if (num == int.MinValue)
			{
				num = term.N;
			}
			int n = term.n;
			foreach (Pid pid in term.Pids)
			{
				if (!pidToDF.ContainsKey(pid.PID))
				{
					continue;
				}
				string text = null;
				foreach (DynamicFeature item in pidToDF[pid.PID])
				{
					if (item.FeatureType == TunableFeatureTypes.BM25FStream)
					{
						text = item.ManagedPropertyName;
						break;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					if (!dictionary2.ContainsKey(pid.PID))
					{
						dictionary2.Add(pid.PID, RankerTuningUtils.GetDocumentCountsFeatureNames(text, RankerTuningConstants.MaxNumQueryTerms));
						dictionary.Add(pid.PID, RankerTuningUtils.GetNumOccsFeatureNames(text, RankerTuningConstants.MaxNumQueryTerms));
					}
					string name = dictionary2[pid.PID][num2];
					if (coffinFeatures.Contains(name))
					{
						int iD2 = coffinFeatures.ByName(name).ID;
						AddRowToFtrDataTable(iD2, n, ref DynamicFeatures);
					}
					double value = pid.AVDL;
					string aVDLFeatureName = RankerTuningUtils.GetAVDLFeatureName(text);
					if (coffinFeatures.Contains(aVDLFeatureName))
					{
						int iD3 = coffinFeatures.ByName(aVDLFeatureName).ID;
						AddRowToFtrDataTable(iD3, value, ref StaticFeatures);
					}
					double value2 = pid.DL;
					string streamLengthFeatureName = RankerTuningUtils.GetStreamLengthFeatureName(text);
					if (coffinFeatures.Contains(streamLengthFeatureName))
					{
						int iD4 = coffinFeatures.ByName(streamLengthFeatureName).ID;
						AddRowToFtrDataTable(iD4, value2, ref StaticFeatures);
					}
					double value3 = pid.TF;
					string name2 = dictionary[pid.PID][num2];
					if (coffinFeatures.Contains(name2))
					{
						int iD5 = coffinFeatures.ByName(name2).ID;
						AddRowToFtrDataTable(iD5, value3, ref DynamicFeatures);
					}
				}
			}
			num2++;
		}
		string numDocsFeatureName = RankerTuningUtils.GetNumDocsFeatureName();
		if (coffinFeatures.Contains(numDocsFeatureName))
		{
			int iD6 = coffinFeatures.ByName(numDocsFeatureName).ID;
			AddRowToFtrDataTable(iD6, num, ref StaticFeatures);
		}
	}

	private void DecodeMinSpanFeature(RankingFeature rankingFeature, RankingFeature bm25F, Dictionary<int, List<DynamicFeature>> pidToDF, Features coffinFeatures, ref Dictionary<int, double> StaticFeatures, ref Dictionary<int, double> DynamicFeatures)
	{
		MinSpan minSpan = (MinSpan)rankingFeature;
		int pID = minSpan.Property.PID;
		double num = minSpan.Value;
		if (!pidToDF.ContainsKey(pID))
		{
			return;
		}
		string text = null;
		string text2 = null;
		string strB = minSpan.Type.Trim().ToLowerInvariant();
		foreach (DynamicFeature item in pidToDF[pID])
		{
			if (item.FeatureType == TunableFeatureTypes.Proximity && string.Compare(item.RanklogProximityType, strB) == 0)
			{
				text = item.ManagedPropertyName;
				text2 = item.FeatureName;
				break;
			}
		}
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || !coffinFeatures.Contains(text2))
		{
			return;
		}
		Feature feature = coffinFeatures.ByName(text2);
		BM25 bM = (BM25)bm25F;
		string numQTermsFeatureName = RankerTuningUtils.GetNumQTermsFeatureName();
		if (coffinFeatures.Contains(numQTermsFeatureName))
		{
			int iD = coffinFeatures.ByName(numQTermsFeatureName).ID;
			AddRowToFtrDataTable(iD, bM.Terms.Count, ref DynamicFeatures);
		}
		double value = 0.0;
		foreach (Pid pid in bM.Terms[0].Pids)
		{
			if (pid.PID == pID)
			{
				value = pid.TF;
			}
		}
		string name = RankerTuningUtils.GetNumOccsFeatureNames(text, RankerTuningConstants.MaxNumQueryTerms)[0];
		if (coffinFeatures.Contains(name))
		{
			int iD2 = coffinFeatures.ByName(name).ID;
			AddRowToFtrDataTable(iD2, value, ref DynamicFeatures);
		}
		double defaultValue = feature.DefaultValue;
		if (!(Math.Abs(defaultValue - num) <= 0.0001))
		{
			int iD3 = feature.ID;
			AddRowToFtrDataTable(iD3, num, ref DynamicFeatures);
		}
	}

	private void DecodeStaticFeature(RankingFeature rankingFeature, TunableFeatureTypes featureType, Dictionary<int, List<StaticFeature>> pidToSF, Features coffinFeatures, ref Dictionary<int, double> StaticFeatures, ref Dictionary<int, double> DynamicFeatures)
	{
		int key;
		double num;
		switch (featureType)
		{
		case TunableFeatureTypes.GenericStatic:
		{
			StaticRank staticRank = (StaticRank)rankingFeature;
			key = staticRank.Property.PID;
			num = staticRank.ValRT;
			break;
		}
		case TunableFeatureTypes.BucketedStaticFeature:
		{
			BucketedStatic bucketedStatic = (BucketedStatic)rankingFeature;
			key = bucketedStatic.Property.PID;
			num = bucketedStatic.Val;
			break;
		}
		case TunableFeatureTypes.SocialDistance:
		{
			SocialDistance socialDistance = (SocialDistance)rankingFeature;
			key = RankerTuningConstants.SocialDistancePID;
			num = socialDistance.Value;
			break;
		}
		default:
			throw new Exception("Unknown feature claiming to be static");
		}
		if (!pidToSF.ContainsKey(key))
		{
			return;
		}
		string text = null;
		foreach (StaticFeature item in pidToSF[key])
		{
			if (item.FeatureType == featureType)
			{
				text = item.FeatureName;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text) && coffinFeatures.Contains(text))
		{
			Feature feature = coffinFeatures.ByName(text);
			double defaultValue = feature.DefaultValue;
			if (!(Math.Abs(defaultValue - num) <= 0.0001))
			{
				int iD = feature.ID;
				AddRowToFtrDataTable(iD, num, ref StaticFeatures);
			}
		}
	}

	private void DecodeGenericDynamicFeature(RankingFeature rankingFeature, Dictionary<int, List<DynamicFeature>> pidToDF, Features coffinFeatures, ref Dictionary<int, double> StaticFeatures, ref Dictionary<int, double> DynamicFeatures)
	{
		Dynamic dynamic = (Dynamic)rankingFeature;
		int pID = dynamic.Property.PID;
		double num = dynamic.Val;
		if (!pidToDF.ContainsKey(pID) || pidToDF[pID].Count > 1)
		{
			return;
		}
		string featureName = pidToDF[pID][0].FeatureName;
		if (coffinFeatures.Contains(featureName))
		{
			Feature feature = coffinFeatures.ByName(featureName);
			double defaultValue = feature.DefaultValue;
			if (!(Math.Abs(defaultValue - num) <= 0.0001))
			{
				int iD = feature.ID;
				AddRowToFtrDataTable(iD, num, ref DynamicFeatures);
			}
		}
	}
}
