using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class SingleStageRanker
{
	private XmlDocument _stageRankerXML;

	private XmlNamespaceManager _nameSpaceManager;

	private int _numHiddenNodes;

	private List<double> _secondLayerWeights;

	private List<double> _secondLayerThresholds;

	private List<StaticFeature> _staticFeatures;

	private List<DynamicFeature> _dynamicFeatures;

	private bool _hasProximity;

	internal int NumLayers
	{
		get
		{
			if (_numHiddenNodes != 1)
			{
				return 2;
			}
			return 1;
		}
	}

	internal List<double> SecondLayerWeights => _secondLayerWeights;

	internal List<double> SecondLayerThresholds => _secondLayerThresholds;

	internal bool HasProximity => _hasProximity;

	internal string RankerXMLString => _stageRankerXML.OuterXml;

	protected XmlNode FirstRankingFeatureNode => _stageRankerXML.DocumentElement.SelectNodes("descendant::rm:RankingFeatures", _nameSpaceManager).Item(0).FirstChild;

	internal SingleStageRanker(string xml, XmlNamespaceManager nsmgr, Dictionary<string, int> friendlyNameToPid)
	{
		_stageRankerXML = new XmlDocument();
		_stageRankerXML.PreserveWhitespace = true;
		XmlReaderSettings settings = new XmlReaderSettings
		{
			CloseInput = true,
			XmlResolver = null,
			ProhibitDtd = true
		};
		using (XmlReader reader = XmlReader.Create(new StringReader(xml), settings))
		{
			_stageRankerXML.Load(reader);
		}
		_nameSpaceManager = nsmgr;
		ExtractSecondLayerInfo();
		_staticFeatures = null;
		ExtractStaticFeatures(friendlyNameToPid);
		_dynamicFeatures = null;
		_hasProximity = false;
		ExtractDynamicFeatures(friendlyNameToPid);
	}

	private void ExtractSecondLayerInfo()
	{
		if (!int.TryParse(_stageRankerXML.DocumentElement.SelectSingleNode("descendant::rm:HiddenNodes", _nameSpaceManager).Attributes[0].Value, out _numHiddenNodes))
		{
			throw new InvalidDataException();
		}
		_secondLayerThresholds = new List<double>();
		double result;
		foreach (XmlNode item in _stageRankerXML.DocumentElement.SelectSingleNode("descendant::rm:Thresholds", _nameSpaceManager))
		{
			if (XmlUtils.XmlNodeHasName(item, "Threshold") && double.TryParse(item.InnerText, out result))
			{
				_secondLayerThresholds.Add(result);
			}
		}
		_secondLayerWeights = new List<double>();
		foreach (XmlNode item2 in _stageRankerXML.DocumentElement.SelectSingleNode("descendant::rm:Layer2Weights", _nameSpaceManager))
		{
			if (XmlUtils.XmlNodeHasName(item2, "Weight") && double.TryParse(item2.InnerText, out result))
			{
				_secondLayerWeights.Add(result);
			}
		}
	}

	private bool DimensionOfFeatureWeightsIsInConsistent(List<List<double>> left, List<List<double>> right)
	{
		if (left.Count != right.Count)
		{
			return true;
		}
		int num = 0;
		for (int i = 0; i < left.Count; i++)
		{
			if (i == 0)
			{
				num = left[i].Count;
			}
			else if (left[i].Count != num)
			{
				return true;
			}
			if (left[i].Count != right[i].Count)
			{
				return true;
			}
		}
		return false;
	}

	private void ExtractStaticFeatures(Dictionary<string, int> friendlyNameToPid)
	{
		_staticFeatures = new List<StaticFeature>();
		HashSet<string> hashSet = new HashSet<string>();
		for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			StaticFeature staticFeature = null;
			if (XmlUtils.XmlNodeHasName(xmlNode, "Static"))
			{
				staticFeature = StaticFeature.CreateGenericStaticFromRankerXMLNode(xmlNode, friendlyNameToPid);
			}
			else if (XmlUtils.XmlNodeHasName(xmlNode, "BucketedStatic"))
			{
				staticFeature = StaticFeature.CreateBucketedStaticFromRankerXMLNode(xmlNode, friendlyNameToPid);
			}
			else if (XmlUtils.XmlNodeHasName(xmlNode, "SocialDistance"))
			{
				staticFeature = StaticFeature.CreateSocialDistanceFromRankerXMLNode(xmlNode, friendlyNameToPid);
			}
			if (staticFeature != null)
			{
				string item = $"{staticFeature.PID.ToString()}{staticFeature.FeatureType.ToString()}";
				if (!hashSet.Contains(item))
				{
					_staticFeatures.Add(staticFeature);
					hashSet.Add(item);
				}
			}
		}
	}

	private void ExtractDynamicFeatures(Dictionary<string, int> friendlyNameToPid)
	{
		_dynamicFeatures = new List<DynamicFeature>();
		ExtractBM25FStreams(friendlyNameToPid);
		ExtractProximityFeatures(friendlyNameToPid);
		ExtractGenericDynamicFeatures(friendlyNameToPid);
	}

	private void ExtractBM25FStreams(Dictionary<string, int> friendlyNameToPid)
	{
		if (_dynamicFeatures == null)
		{
			_dynamicFeatures = new List<DynamicFeature>();
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (XmlUtils.XmlNodeHasName(xmlNode, "BM25Main"))
			{
				List<double> list = null;
				List<double> list2 = new List<double>();
				foreach (XmlNode childNode in xmlNode.ChildNodes)
				{
					if (XmlUtils.XmlNodeHasName(childNode, "Layer1Weights"))
					{
						foreach (XmlNode childNode2 in childNode.ChildNodes)
						{
							if (XmlUtils.XmlNodeHasName(childNode2, "Weight") && double.TryParse(childNode2.InnerText, out var result))
							{
								list2.Add(result);
							}
						}
					}
					else
					{
						if (!XmlUtils.XmlNodeHasName(childNode, "Normalize"))
						{
							continue;
						}
						List<double> list3 = new List<double>();
						list3.Add(0.0);
						list3.Add(1.0);
						list = list3;
						if (childNode.Attributes != null)
						{
							if (childNode.Attributes.GetNamedItem("Mean") != null && double.TryParse(childNode.Attributes.GetNamedItem("Mean").Value, out var result2))
							{
								list[0] = result2;
							}
							if (childNode.Attributes.GetNamedItem("SDev") != null && double.TryParse(childNode.Attributes.GetNamedItem("SDev").Value, out result2))
							{
								list[1] = result2;
							}
						}
					}
				}
				foreach (XmlNode childNode3 in xmlNode.ChildNodes)
				{
					if (!XmlUtils.XmlNodeHasName(childNode3, "Properties"))
					{
						continue;
					}
					foreach (XmlNode childNode4 in childNode3.ChildNodes)
					{
						if (!XmlUtils.XmlNodeHasName(childNode4, "Property"))
						{
							continue;
						}
						DynamicFeature dynamicFeature = DynamicFeature.CreateBM25FStreamFromRankerXMLNode(childNode4, friendlyNameToPid);
						if (dynamicFeature != null)
						{
							string item = $"{dynamicFeature.PID.ToString()}{dynamicFeature.FeatureType.ToString()}";
							if (!hashSet.Contains(item))
							{
								dynamicFeature.FeatureWeights = list2;
								dynamicFeature.NormalizationParameters = list;
								_dynamicFeatures.Add(dynamicFeature);
								hashSet.Add(item);
							}
						}
					}
				}
			}
		}
	}

	private void ExtractProximityFeatures(Dictionary<string, int> friendlyNameToPid)
	{
		if (_dynamicFeatures == null)
		{
			_dynamicFeatures = new List<DynamicFeature>();
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (XmlUtils.XmlNodeHasName(xmlNode, "MinSpan"))
			{
				DynamicFeature dynamicFeature = DynamicFeature.CreateProximityFeatureFromRankerXMLNode(xmlNode, friendlyNameToPid);
				if (dynamicFeature != null)
				{
					dynamicFeature.Transform = Transformation.FromRankingFeature(xmlNode);
					dynamicFeature.FeatureWeights = new List<double>();
					dynamicFeature.NormalizationParameters = null;
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (XmlUtils.XmlNodeHasName(childNode, "Layer1Weights"))
						{
							foreach (XmlNode childNode2 in childNode.ChildNodes)
							{
								if (XmlUtils.XmlNodeHasName(childNode2, "Weight") && double.TryParse(childNode2.InnerText, out var result))
								{
									dynamicFeature.FeatureWeights.Add(result);
								}
							}
						}
						else
						{
							if (!XmlUtils.XmlNodeHasName(childNode, "Normalize"))
							{
								continue;
							}
							dynamicFeature.NormalizationParameters = new List<double> { 0.0, 1.0 };
							if (childNode.Attributes != null)
							{
								if (childNode.Attributes.GetNamedItem("Mean") != null && double.TryParse(childNode.Attributes.GetNamedItem("Mean").Value, out var result2))
								{
									dynamicFeature.NormalizationParameters[0] = result2;
								}
								if (childNode.Attributes.GetNamedItem("SDev") != null && double.TryParse(childNode.Attributes.GetNamedItem("SDev").Value, out result2))
								{
									dynamicFeature.NormalizationParameters[1] = result2;
								}
							}
						}
					}
					string featureName = dynamicFeature.FeatureName;
					if (!hashSet.Contains(featureName))
					{
						_dynamicFeatures.Add(dynamicFeature);
						hashSet.Add(featureName);
						_hasProximity = true;
					}
				}
			}
		}
	}

	private void ExtractGenericDynamicFeatures(Dictionary<string, int> friendlyNameToPid)
	{
		if (_dynamicFeatures == null)
		{
			_dynamicFeatures = new List<DynamicFeature>();
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (XmlUtils.XmlNodeHasName(xmlNode, "Dynamic"))
			{
				DynamicFeature dynamicFeature = DynamicFeature.CreateGenericFeatureFromRankerXMLNode(xmlNode, friendlyNameToPid);
				if (dynamicFeature != null)
				{
					dynamicFeature.Transform = Transformation.FromRankingFeature(xmlNode);
					dynamicFeature.FeatureWeights = new List<double>();
					dynamicFeature.NormalizationParameters = null;
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (XmlUtils.XmlNodeHasName(childNode, "Layer1Weights"))
						{
							foreach (XmlNode childNode2 in childNode.ChildNodes)
							{
								if (XmlUtils.XmlNodeHasName(childNode2, "Weight") && double.TryParse(childNode2.InnerText, out var result))
								{
									dynamicFeature.FeatureWeights.Add(result);
								}
							}
						}
						else
						{
							if (!XmlUtils.XmlNodeHasName(childNode, "Normalize"))
							{
								continue;
							}
							dynamicFeature.NormalizationParameters = new List<double> { 0.0, 1.0 };
							if (childNode.Attributes != null)
							{
								if (childNode.Attributes.GetNamedItem("Mean") != null && double.TryParse(childNode.Attributes.GetNamedItem("Mean").Value, out var result2))
								{
									dynamicFeature.NormalizationParameters[0] = result2;
								}
								if (childNode.Attributes.GetNamedItem("SDev") != null && double.TryParse(childNode.Attributes.GetNamedItem("SDev").Value, out result2))
								{
									dynamicFeature.NormalizationParameters[1] = result2;
								}
							}
						}
					}
					string featureName = dynamicFeature.FeatureName;
					if (!hashSet.Contains(featureName))
					{
						_dynamicFeatures.Add(dynamicFeature);
						hashSet.Add(featureName);
					}
				}
			}
		}
	}

	internal List<StaticFeature> TunableStaticFeaturesInModel(Dictionary<int, string> allManagedProperties)
	{
		if (_staticFeatures == null)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (KeyValuePair<int, string> allManagedProperty in allManagedProperties)
			{
				if (!dictionary.ContainsKey(allManagedProperty.Value))
				{
					dictionary.Add(allManagedProperty.Value, allManagedProperty.Key);
				}
			}
			ExtractStaticFeatures(dictionary);
		}
		List<StaticFeature> list = new List<StaticFeature>();
		foreach (StaticFeature staticFeature in _staticFeatures)
		{
			int pID = staticFeature.PID;
			if (allManagedProperties.ContainsKey(pID))
			{
				staticFeature.ManagedPropertyName = allManagedProperties[pID];
				list.Add(staticFeature);
			}
		}
		return list;
	}

	internal List<DynamicFeature> TunableDynamicFeaturesInModel(Dictionary<int, string> allManagedProperties)
	{
		if (_dynamicFeatures == null)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (KeyValuePair<int, string> allManagedProperty in allManagedProperties)
			{
				if (!dictionary.ContainsKey(allManagedProperty.Value))
				{
					dictionary.Add(allManagedProperty.Value, allManagedProperty.Key);
				}
			}
			ExtractDynamicFeatures(dictionary);
		}
		List<DynamicFeature> list = new List<DynamicFeature>();
		foreach (DynamicFeature dynamicFeature in _dynamicFeatures)
		{
			int pID = dynamicFeature.PID;
			if (allManagedProperties.ContainsKey(pID))
			{
				dynamicFeature.ManagedPropertyName = allManagedProperties[pID];
				list.Add(dynamicFeature);
			}
		}
		return list;
	}

	internal List<DynamicFeature> BM25FStreamsInModel(Dictionary<int, string> allManagedProperties)
	{
		if (_dynamicFeatures == null)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (KeyValuePair<int, string> allManagedProperty in allManagedProperties)
			{
				if (!dictionary.ContainsKey(allManagedProperty.Value))
				{
					dictionary.Add(allManagedProperty.Value, allManagedProperty.Key);
				}
			}
			ExtractDynamicFeatures(dictionary);
		}
		List<DynamicFeature> list = new List<DynamicFeature>();
		foreach (DynamicFeature dynamicFeature in _dynamicFeatures)
		{
			if (dynamicFeature.FeatureType == TunableFeatureTypes.BM25FStream)
			{
				int pID = dynamicFeature.PID;
				if (allManagedProperties.ContainsKey(pID))
				{
					dynamicFeature.ManagedPropertyName = allManagedProperties[pID];
					list.Add(dynamicFeature);
				}
			}
		}
		return list;
	}

	internal List<DynamicFeature> ProximityFeaturesInModel(Dictionary<int, string> allManagedProperties)
	{
		if (_dynamicFeatures == null)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (KeyValuePair<int, string> allManagedProperty in allManagedProperties)
			{
				if (!dictionary.ContainsKey(allManagedProperty.Value))
				{
					dictionary.Add(allManagedProperty.Value, allManagedProperty.Key);
				}
			}
			ExtractDynamicFeatures(dictionary);
		}
		List<DynamicFeature> list = new List<DynamicFeature>();
		foreach (DynamicFeature dynamicFeature in _dynamicFeatures)
		{
			if (dynamicFeature.FeatureType == TunableFeatureTypes.Proximity)
			{
				int pID = dynamicFeature.PID;
				if (allManagedProperties.ContainsKey(pID))
				{
					dynamicFeature.ManagedPropertyName = allManagedProperties[pID];
					list.Add(dynamicFeature);
				}
			}
		}
		return list;
	}

	internal List<DynamicFeature> GenericDynamicFeaturesInModel(Dictionary<int, string> allManagedProperties)
	{
		if (_dynamicFeatures == null)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (KeyValuePair<int, string> allManagedProperty in allManagedProperties)
			{
				if (!dictionary.ContainsKey(allManagedProperty.Value))
				{
					dictionary.Add(allManagedProperty.Value, allManagedProperty.Key);
				}
			}
			ExtractDynamicFeatures(dictionary);
		}
		List<DynamicFeature> list = new List<DynamicFeature>();
		foreach (DynamicFeature dynamicFeature in _dynamicFeatures)
		{
			if (dynamicFeature.FeatureType == TunableFeatureTypes.GenericDynamic)
			{
				int pID = dynamicFeature.PID;
				if (allManagedProperties.ContainsKey(pID))
				{
					dynamicFeature.ManagedPropertyName = allManagedProperties[pID];
					list.Add(dynamicFeature);
				}
			}
		}
		return list;
	}

	private bool UpdateGenericStaticFeatureWeightsIfExistsAndIsConsistent(StaticFeature thisStaticFeature)
	{
		bool flag = false;
		int num = 0;
		while (!flag && num < _staticFeatures.Count)
		{
			if (_staticFeatures[num].PID == thisStaticFeature.PID && _staticFeatures[num].FeatureType == thisStaticFeature.FeatureType)
			{
				if (DimensionOfFeatureWeightsIsInConsistent(_staticFeatures[num].FeatureWeights, thisStaticFeature.FeatureWeights))
				{
					return false;
				}
				for (int i = 0; i < thisStaticFeature.FeatureWeights[0].Count; i++)
				{
					_staticFeatures[num].FeatureWeights[0][i] = thisStaticFeature.FeatureWeights[0][i];
				}
				flag = true;
			}
			else
			{
				num++;
			}
		}
		return flag;
	}

	internal string UpdateGenericStaticFeature(StaticFeature thisStaticFeature)
	{
		string managedPropertyName = thisStaticFeature.ManagedPropertyName;
		if (UpdateGenericStaticFeatureWeightsIfExistsAndIsConsistent(thisStaticFeature))
		{
			for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode, "Static") && XmlUtils.XmlNodeMatchesPropNameAttribute(xmlNode, managedPropertyName))
				{
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (XmlUtils.XmlNodeHasName(childNode, "Layer1Weights"))
						{
							int num = 0;
							foreach (XmlNode childNode2 in childNode.ChildNodes)
							{
								if (XmlUtils.XmlNodeHasName(childNode2, "Weight"))
								{
									childNode2.InnerText = thisStaticFeature.FeatureWeights[0][num].ToString();
									num++;
								}
							}
						}
						else if (XmlUtils.XmlNodeHasName(childNode, "Transform") && thisStaticFeature.Transform != null)
						{
							thisStaticFeature.Transform.ReplaceAttributesInRankerXML(childNode);
						}
						else if (XmlUtils.XmlNodeHasName(childNode, "Normalize") && thisStaticFeature.NormalizationParameters != null)
						{
							childNode.Attributes["Mean"].Value = thisStaticFeature.NormalizationParameters[0].ToString();
							childNode.Attributes["SDev"].Value = thisStaticFeature.NormalizationParameters[1].ToString();
						}
					}
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	private bool UpdateCategoricalFeatureWeightsIfExistsAndIsConsistent(StaticFeature thisStaticFeature)
	{
		bool flag = false;
		int num = 0;
		while (!flag && num < _staticFeatures.Count)
		{
			if (_staticFeatures[num].PID == thisStaticFeature.PID && _staticFeatures[num].FeatureType == thisStaticFeature.FeatureType)
			{
				if (DimensionOfFeatureWeightsIsInConsistent(_staticFeatures[num].FeatureWeights, thisStaticFeature.FeatureWeights))
				{
					return false;
				}
				for (int i = 0; i < thisStaticFeature.FeatureWeights.Count; i++)
				{
					for (int j = 0; j < thisStaticFeature.FeatureWeights[0].Count; j++)
					{
						_staticFeatures[num].FeatureWeights[i][j] = thisStaticFeature.FeatureWeights[i][j];
					}
				}
				flag = true;
			}
			else
			{
				num++;
			}
		}
		return flag;
	}

	internal string UpdateCategoricalFeature(StaticFeature thisStaticFeature)
	{
		_ = thisStaticFeature.PID;
		if (UpdateCategoricalFeatureWeightsIfExistsAndIsConsistent(thisStaticFeature))
		{
			string name = null;
			switch (thisStaticFeature.FeatureType)
			{
			case TunableFeatureTypes.BucketedStaticFeature:
				name = "BucketedStatic";
				break;
			case TunableFeatureTypes.SocialDistance:
				name = "SocialDistance";
				break;
			}
			for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode, name) && (thisStaticFeature.PID == RankerTuningConstants.SocialDistancePID || XmlUtils.XmlNodeMatchesPropNameAttribute(xmlNode, thisStaticFeature.ManagedPropertyName)))
				{
					int num = 0;
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (!XmlUtils.XmlNodeHasName(childNode, "Bucket"))
						{
							continue;
						}
						int num2 = 0;
						foreach (XmlNode childNode2 in childNode.ChildNodes)
						{
							if (!XmlUtils.XmlNodeHasName(childNode2, "HiddenNodesAdds"))
							{
								continue;
							}
							foreach (XmlNode childNode3 in childNode2.ChildNodes)
							{
								if (XmlUtils.XmlNodeHasName(childNode3, "Add"))
								{
									childNode3.InnerText = thisStaticFeature.FeatureWeights[num][num2].ToString();
									num2++;
								}
							}
							num++;
						}
					}
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	private bool UpdateProximityFeatureWeightsIfExistsAndIsConsistent(DynamicFeature thisDynamicFeature)
	{
		bool flag = false;
		int num = 0;
		while (!flag && num < _dynamicFeatures.Count)
		{
			if (_dynamicFeatures[num].PID == thisDynamicFeature.PID && _dynamicFeatures[num].FeatureType == thisDynamicFeature.FeatureType)
			{
				if (DimensionOfFeatureWeightsIsInConsistent(new List<List<double>> { _dynamicFeatures[num].FeatureWeights }, new List<List<double>> { thisDynamicFeature.FeatureWeights }))
				{
					return false;
				}
				for (int i = 0; i < _dynamicFeatures[num].FeatureWeights.Count; i++)
				{
					_dynamicFeatures[num].FeatureWeights[i] = thisDynamicFeature.FeatureWeights[i];
				}
				flag = true;
			}
			else
			{
				num++;
			}
		}
		return flag;
	}

	internal string UpdateProximityFeature(DynamicFeature thisDynamicFeature)
	{
		_ = thisDynamicFeature.PID;
		if (UpdateProximityFeatureWeightsIfExistsAndIsConsistent(thisDynamicFeature))
		{
			for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode, "MinSpan") && XmlUtils.XmlNodeMatchesPropNameAttribute(xmlNode, thisDynamicFeature.ManagedPropertyName))
				{
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (XmlUtils.XmlNodeHasName(childNode, "Layer1Weights"))
						{
							int num = 0;
							foreach (XmlNode childNode2 in childNode.ChildNodes)
							{
								if (XmlUtils.XmlNodeHasName(childNode2, "Weight"))
								{
									childNode2.InnerText = thisDynamicFeature.FeatureWeights[num].ToString();
									num++;
								}
							}
						}
						else if (XmlUtils.XmlNodeHasName(childNode, "Transform") && thisDynamicFeature.Transform != null)
						{
							thisDynamicFeature.Transform.ReplaceAttributesInRankerXML(childNode);
						}
						else if (XmlUtils.XmlNodeHasName(childNode, "Normalize") && thisDynamicFeature.NormalizationParameters != null)
						{
							childNode.Attributes["Mean"].Value = thisDynamicFeature.NormalizationParameters[0].ToString();
							childNode.Attributes["SDev"].Value = thisDynamicFeature.NormalizationParameters[1].ToString();
						}
					}
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	private bool UpdateStreamInBM25FIfExistsAndIsConsistent(DynamicFeature thisStream)
	{
		bool flag = false;
		int num = 0;
		while (!flag && num < _dynamicFeatures.Count)
		{
			if (_dynamicFeatures[num].PID == thisStream.PID && _dynamicFeatures[num].FeatureType == thisStream.FeatureType)
			{
				if (DimensionOfFeatureWeightsIsInConsistent(new List<List<double>> { _dynamicFeatures[num].FeatureWeights }, new List<List<double>> { thisStream.FeatureWeights }))
				{
					return false;
				}
				_dynamicFeatures[num].FeatureParameters[0] = thisStream.FeatureParameters[0];
				_dynamicFeatures[num].FeatureParameters[1] = thisStream.FeatureParameters[1];
				flag = true;
			}
			else
			{
				num++;
			}
		}
		return flag;
	}

	internal string UpdateStreamInBM25F(DynamicFeature thisBm25fStream)
	{
		_ = thisBm25fStream.PID;
		if (UpdateStreamInBM25FIfExistsAndIsConsistent(thisBm25fStream))
		{
			for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode, "BM25Main"))
				{
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (!XmlUtils.XmlNodeHasName(childNode, "Properties"))
						{
							continue;
						}
						foreach (XmlNode childNode2 in childNode.ChildNodes)
						{
							if (childNode2.Attributes != null && childNode2.Attributes.GetNamedItem("propertyName") != null && childNode2.Attributes.GetNamedItem("propertyName").Value == thisBm25fStream.ManagedPropertyName)
							{
								childNode2.Attributes.GetNamedItem("w").Value = thisBm25fStream.FeatureParameters[0].ToString();
								childNode2.Attributes.GetNamedItem("b").Value = thisBm25fStream.FeatureParameters[1].ToString();
							}
						}
					}
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	internal string UpdateBM25FFeature(List<double> newWeights, List<double> newNormalisationParameters)
	{
		if (UpdateBM25FWeightsIfExistsAndIsConsistent(newWeights))
		{
			for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode, "BM25Main"))
				{
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (XmlUtils.XmlNodeHasName(childNode, "Layer1Weights"))
						{
							int num = 0;
							foreach (XmlNode childNode2 in childNode.ChildNodes)
							{
								if (XmlUtils.XmlNodeHasName(childNode2, "Weight"))
								{
									childNode2.InnerText = newWeights[num].ToString();
									num++;
								}
							}
						}
						else if (XmlUtils.XmlNodeHasName(childNode, "Normalize"))
						{
							childNode.Attributes["Mean"].Value = newNormalisationParameters[0].ToString();
							childNode.Attributes["SDev"].Value = newNormalisationParameters[1].ToString();
						}
					}
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	private bool UpdateBM25FWeightsIfExistsAndIsConsistent(List<double> newWeights)
	{
		bool result = false;
		for (int i = 0; i < _dynamicFeatures.Count; i++)
		{
			if (_dynamicFeatures[i].FeatureType == TunableFeatureTypes.BM25FStream)
			{
				if (DimensionOfFeatureWeightsIsInConsistent(new List<List<double>> { _dynamicFeatures[i].FeatureWeights }, new List<List<double>> { newWeights }))
				{
					return false;
				}
				for (int j = 0; j < newWeights.Count; j++)
				{
					_dynamicFeatures[i].FeatureWeights[j] = newWeights[j];
				}
				result = true;
			}
		}
		return result;
	}

	private bool UpdateGenericDynamicFeatureWeightsIfExistsAndIsConsistent(DynamicFeature thisDynamicFeature)
	{
		bool flag = false;
		int num = 0;
		while (!flag && num < _staticFeatures.Count)
		{
			if (_dynamicFeatures[num].PID == thisDynamicFeature.PID && _dynamicFeatures[num].FeatureType == thisDynamicFeature.FeatureType)
			{
				if (DimensionOfFeatureWeightsIsInConsistent(new List<List<double>> { _dynamicFeatures[num].FeatureWeights }, new List<List<double>> { thisDynamicFeature.FeatureWeights }))
				{
					return false;
				}
				for (int i = 0; i < thisDynamicFeature.FeatureWeights.Count; i++)
				{
					_dynamicFeatures[num].FeatureWeights[i] = thisDynamicFeature.FeatureWeights[i];
				}
				flag = true;
			}
			else
			{
				num++;
			}
		}
		return flag;
	}

	internal string UpdateGenericDynamicFeature(DynamicFeature thisDynamicFeature)
	{
		string managedPropertyName = thisDynamicFeature.ManagedPropertyName;
		if (UpdateGenericDynamicFeatureWeightsIfExistsAndIsConsistent(thisDynamicFeature))
		{
			for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode, "Dynamic") && XmlUtils.XmlNodeMatchesPropNameAttribute(xmlNode, managedPropertyName))
				{
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (XmlUtils.XmlNodeHasName(childNode, "Layer1Weights"))
						{
							int num = 0;
							foreach (XmlNode childNode2 in childNode.ChildNodes)
							{
								if (XmlUtils.XmlNodeHasName(childNode2, "Weight"))
								{
									childNode2.InnerText = thisDynamicFeature.FeatureWeights[num].ToString();
									num++;
								}
							}
						}
						else if (XmlUtils.XmlNodeHasName(childNode, "Transform") && thisDynamicFeature.Transform != null)
						{
							thisDynamicFeature.Transform.ReplaceAttributesInRankerXML(childNode);
						}
						else if (XmlUtils.XmlNodeHasName(childNode, "Normalize") && thisDynamicFeature.NormalizationParameters != null)
						{
							childNode.Attributes["Mean"].Value = thisDynamicFeature.NormalizationParameters[0].ToString();
							childNode.Attributes["SDev"].Value = thisDynamicFeature.NormalizationParameters[1].ToString();
						}
					}
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	private bool DeleteStaticFeatureIfExists(StaticFeature thisStaticFeature)
	{
		bool flag = false;
		int num = 0;
		while (!flag && num < _staticFeatures.Count)
		{
			if (_staticFeatures[num].PID == thisStaticFeature.PID && _staticFeatures[num].FeatureType == thisStaticFeature.FeatureType)
			{
				flag = true;
			}
			else
			{
				num++;
			}
		}
		if (flag)
		{
			_staticFeatures.RemoveAt(num);
		}
		return flag;
	}

	private string DeleteStaticFeature(StaticFeature thisStaticFeature, string featureTag)
	{
		if (DeleteStaticFeatureIfExists(thisStaticFeature))
		{
			XmlNode xmlNode = _stageRankerXML.DocumentElement.SelectNodes("descendant::rm:RankingFeatures", _nameSpaceManager).Item(0);
			for (XmlNode xmlNode2 = FirstRankingFeatureNode; xmlNode2 != null; xmlNode2 = xmlNode2.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode2, featureTag) && (thisStaticFeature.PID == RankerTuningConstants.SocialDistancePID || XmlUtils.XmlNodeMatchesPropNameAttribute(xmlNode2, thisStaticFeature.ManagedPropertyName)))
				{
					xmlNode.RemoveChild(xmlNode2);
					return _stageRankerXML.OuterXml;
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	internal string DeleteGenericStaticFeature(StaticFeature thisStaticFeature)
	{
		return DeleteStaticFeature(thisStaticFeature, "Static");
	}

	internal string DeleteCategoricalFeature(StaticFeature thisStaticFeature)
	{
		string featureTag = null;
		switch (thisStaticFeature.FeatureType)
		{
		case TunableFeatureTypes.BucketedStaticFeature:
			featureTag = "BucketedStatic";
			break;
		case TunableFeatureTypes.SocialDistance:
			featureTag = "SocialDistance";
			break;
		}
		return DeleteStaticFeature(thisStaticFeature, featureTag);
	}

	private bool DeleteDynamicFeatureIfExists(DynamicFeature thisDynamicFeature)
	{
		bool flag = false;
		int num = 0;
		while (!flag && num < _dynamicFeatures.Count)
		{
			if (_dynamicFeatures[num].PID == thisDynamicFeature.PID && _dynamicFeatures[num].FeatureType == thisDynamicFeature.FeatureType)
			{
				flag = true;
			}
			else
			{
				num++;
			}
		}
		if (flag)
		{
			_dynamicFeatures.RemoveAt(num);
			if (thisDynamicFeature.FeatureType == TunableFeatureTypes.Proximity)
			{
				_hasProximity = false;
				foreach (DynamicFeature dynamicFeature in _dynamicFeatures)
				{
					if (dynamicFeature.FeatureType == TunableFeatureTypes.Proximity)
					{
						_hasProximity = true;
					}
				}
			}
		}
		return flag;
	}

	internal string DeleteProximityFeature(DynamicFeature thisDynamicFeature)
	{
		if (DeleteDynamicFeatureIfExists(thisDynamicFeature))
		{
			XmlNode xmlNode = _stageRankerXML.DocumentElement.SelectNodes("descendant::rm:RankingFeatures", _nameSpaceManager).Item(0);
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			dictionary.Add(thisDynamicFeature.ManagedPropertyName, thisDynamicFeature.PID);
			for (XmlNode xmlNode2 = FirstRankingFeatureNode; xmlNode2 != null; xmlNode2 = xmlNode2.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode2, "MinSpan") && XmlUtils.XmlNodeMatchesPropNameAttribute(xmlNode2, thisDynamicFeature.ManagedPropertyName))
				{
					DynamicFeature dynamicFeature = DynamicFeature.CreateProximityFeatureFromRankerXMLNode(xmlNode2, dictionary);
					bool flag = true;
					if (dynamicFeature.FeatureParameters.Count == thisDynamicFeature.FeatureParameters.Count)
					{
						int num = 0;
						while (flag && num < dynamicFeature.FeatureParameters.Count)
						{
							if (dynamicFeature.FeatureParameters[num] != thisDynamicFeature.FeatureParameters[num])
							{
								flag = false;
							}
							else
							{
								num++;
							}
						}
					}
					if (flag)
					{
						xmlNode.RemoveChild(xmlNode2);
						return _stageRankerXML.OuterXml;
					}
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	internal string DeleteBM25FStream(DynamicFeature thisBm25fStream)
	{
		if (DeleteDynamicFeatureIfExists(thisBm25fStream))
		{
			for (XmlNode xmlNode = FirstRankingFeatureNode; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode, "BM25Main"))
				{
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (!XmlUtils.XmlNodeHasName(childNode, "Properties"))
						{
							continue;
						}
						for (XmlNode xmlNode3 = childNode.FirstChild; xmlNode3 != null; xmlNode3 = xmlNode3.NextSibling)
						{
							if (XmlUtils.XmlNodeMatchesPropNameAttribute(xmlNode3, thisBm25fStream.ManagedPropertyName))
							{
								childNode.RemoveChild(xmlNode3);
								return _stageRankerXML.OuterXml;
							}
						}
					}
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	internal string DeleteGenericDynamicFeature(DynamicFeature thisDynamicFeature)
	{
		if (DeleteDynamicFeatureIfExists(thisDynamicFeature))
		{
			XmlNode xmlNode = _stageRankerXML.DocumentElement.SelectNodes("descendant::rm:RankingFeatures", _nameSpaceManager).Item(0);
			for (XmlNode xmlNode2 = FirstRankingFeatureNode; xmlNode2 != null; xmlNode2 = xmlNode2.NextSibling)
			{
				if (XmlUtils.XmlNodeHasName(xmlNode2, "Dynamic") && XmlUtils.XmlNodeMatchesPropNameAttribute(xmlNode2, thisDynamicFeature.ManagedPropertyName))
				{
					xmlNode.RemoveChild(xmlNode2);
					return _stageRankerXML.OuterXml;
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	private bool ToAddConsistentStaticFeatureIfDoesntExist(StaticFeature thisStaticFeature)
	{
		foreach (List<double> featureWeight in thisStaticFeature.FeatureWeights)
		{
			if (featureWeight.Count != _numHiddenNodes)
			{
				return false;
			}
		}
		for (int i = 0; i < _staticFeatures.Count; i++)
		{
			if (_staticFeatures[i].PID == thisStaticFeature.PID && _staticFeatures[i].FeatureType == thisStaticFeature.FeatureType)
			{
				return DimensionOfFeatureWeightsIsInConsistent(_staticFeatures[i].FeatureWeights, thisStaticFeature.FeatureWeights);
			}
		}
		_staticFeatures.Add(thisStaticFeature);
		return true;
	}

	internal string AddGenericStaticFeatureToModel(StaticFeature thisStaticFeature)
	{
		_ = thisStaticFeature.PID;
		if (!ToAddConsistentStaticFeatureIfDoesntExist(thisStaticFeature))
		{
			return _stageRankerXML.OuterXml;
		}
		XmlNode xmlNode = _stageRankerXML.CreateElement("Static", _stageRankerXML.DocumentElement.NamespaceURI);
		XmlAttribute xmlAttribute = _stageRankerXML.CreateAttribute("propertyName");
		xmlAttribute.Value = thisStaticFeature.ManagedPropertyName;
		xmlNode.Attributes.Append(xmlAttribute);
		XmlAttribute xmlAttribute2 = _stageRankerXML.CreateAttribute("name");
		xmlAttribute2.Value = thisStaticFeature.ManagedPropertyName;
		xmlNode.Attributes.Append(xmlAttribute2);
		int uintValue;
		bool flag = RankerTuningUtils.UIntIfPossible(thisStaticFeature.DefaultValue, out uintValue);
		XmlAttribute xmlAttribute3 = _stageRankerXML.CreateAttribute("default");
		xmlAttribute3.Value = (flag ? uintValue.ToString() : thisStaticFeature.DefaultValue.ToString());
		xmlNode.Attributes.Append(xmlAttribute3);
		switch (thisStaticFeature.Transform.Type)
		{
		case Transformation.TransformationTypes.InverseSaturating:
		{
			XmlNode xmlNode7 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute22 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute22.Value = "InvRational";
			xmlNode7.Attributes.Append(xmlAttribute22);
			XmlAttribute xmlAttribute23 = _stageRankerXML.CreateAttribute("k");
			xmlAttribute23.Value = thisStaticFeature.Transform.Parameters[0].ToString();
			xmlNode7.Attributes.Append(xmlAttribute23);
			xmlNode.AppendChild(xmlNode7);
			break;
		}
		case Transformation.TransformationTypes.Saturating:
		{
			XmlNode xmlNode6 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute20 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute20.Value = "Rational";
			xmlNode6.Attributes.Append(xmlAttribute20);
			XmlAttribute xmlAttribute21 = _stageRankerXML.CreateAttribute("k");
			xmlAttribute21.Value = thisStaticFeature.Transform.Parameters[0].ToString();
			xmlNode6.Attributes.Append(xmlAttribute21);
			xmlNode.AppendChild(xmlNode6);
			break;
		}
		case Transformation.TransformationTypes.Logarithmic:
		{
			XmlNode xmlNode5 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute17 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute17.Value = "Logarithmic";
			xmlNode5.Attributes.Append(xmlAttribute17);
			XmlAttribute xmlAttribute18 = _stageRankerXML.CreateAttribute("b");
			xmlAttribute18.Value = thisStaticFeature.Transform.Parameters[0].ToString();
			xmlNode5.Attributes.Append(xmlAttribute18);
			XmlAttribute xmlAttribute19 = _stageRankerXML.CreateAttribute("maxx");
			xmlAttribute19.Value = thisStaticFeature.Transform.Parameters[1].ToString();
			xmlNode5.Attributes.Append(xmlAttribute19);
			xmlNode.AppendChild(xmlNode5);
			break;
		}
		case Transformation.TransformationTypes.Linear:
		{
			XmlNode xmlNode4 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute13 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute13.Value = "Linear";
			xmlNode4.Attributes.Append(xmlAttribute13);
			XmlAttribute xmlAttribute14 = _stageRankerXML.CreateAttribute("a");
			xmlAttribute14.Value = thisStaticFeature.Transform.Parameters[0].ToString();
			xmlNode4.Attributes.Append(xmlAttribute14);
			XmlAttribute xmlAttribute15 = _stageRankerXML.CreateAttribute("b");
			xmlAttribute15.Value = thisStaticFeature.Transform.Parameters[1].ToString();
			xmlNode4.Attributes.Append(xmlAttribute15);
			XmlAttribute xmlAttribute16 = _stageRankerXML.CreateAttribute("maxx");
			xmlAttribute16.Value = thisStaticFeature.Transform.Parameters[2].ToString();
			xmlNode4.Attributes.Append(xmlAttribute16);
			xmlNode.AppendChild(xmlNode4);
			break;
		}
		case Transformation.TransformationTypes.DatetimeBoost:
		{
			XmlNode xmlNode3 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute7 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute7.Value = "DatetimeBoost";
			xmlNode3.Attributes.Append(xmlAttribute7);
			XmlAttribute xmlAttribute8 = _stageRankerXML.CreateAttribute("a");
			xmlAttribute8.Value = thisStaticFeature.Transform.Parameters[0].ToString();
			xmlNode3.Attributes.Append(xmlAttribute8);
			XmlAttribute xmlAttribute9 = _stageRankerXML.CreateAttribute("b");
			xmlAttribute9.Value = thisStaticFeature.Transform.Parameters[1].ToString();
			xmlNode3.Attributes.Append(xmlAttribute9);
			XmlAttribute xmlAttribute10 = _stageRankerXML.CreateAttribute("maxx");
			xmlAttribute10.Value = thisStaticFeature.Transform.Parameters[2].ToString();
			xmlNode3.Attributes.Append(xmlAttribute10);
			XmlAttribute xmlAttribute11 = _stageRankerXML.CreateAttribute("maxy");
			xmlAttribute11.Value = thisStaticFeature.Transform.Parameters[3].ToString();
			xmlNode3.Attributes.Append(xmlAttribute11);
			XmlAttribute xmlAttribute12 = _stageRankerXML.CreateAttribute("expiredBoost");
			xmlAttribute12.Value = thisStaticFeature.Transform.Parameters[4].ToString();
			xmlNode3.Attributes.Append(xmlAttribute12);
			xmlNode.AppendChild(xmlNode3);
			break;
		}
		case Transformation.TransformationTypes.Freshness:
		{
			XmlNode xmlNode2 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute4 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute4.Value = "Freshness";
			xmlNode2.Attributes.Append(xmlAttribute4);
			XmlAttribute xmlAttribute5 = _stageRankerXML.CreateAttribute("maxx");
			xmlAttribute5.Value = thisStaticFeature.Transform.Parameters[0].ToString();
			xmlNode2.Attributes.Append(xmlAttribute5);
			XmlAttribute xmlAttribute6 = _stageRankerXML.CreateAttribute("maxy");
			xmlAttribute6.Value = thisStaticFeature.Transform.Parameters[1].ToString();
			xmlNode2.Attributes.Append(xmlAttribute6);
			xmlNode.AppendChild(xmlNode2);
			break;
		}
		}
		if (thisStaticFeature.NormalizationParameters != null)
		{
			XmlNode xmlNode8 = _stageRankerXML.CreateElement("Normalize", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute24 = _stageRankerXML.CreateAttribute("Mean");
			xmlAttribute24.Value = thisStaticFeature.NormalizationParameters[0].ToString();
			xmlNode8.Attributes.Append(xmlAttribute24);
			XmlAttribute xmlAttribute25 = _stageRankerXML.CreateAttribute("SDev");
			xmlAttribute25.Value = thisStaticFeature.NormalizationParameters[1].ToString();
			xmlNode8.Attributes.Append(xmlAttribute25);
			xmlNode.AppendChild(xmlNode8);
		}
		XmlNode xmlNode9 = _stageRankerXML.CreateElement("Layer1Weights", _stageRankerXML.DocumentElement.NamespaceURI);
		for (int i = 0; i < _numHiddenNodes; i++)
		{
			XmlNode xmlNode10 = _stageRankerXML.CreateElement("Weight", _stageRankerXML.DocumentElement.NamespaceURI);
			xmlNode10.InnerText = thisStaticFeature.FeatureWeights[0][i].ToString();
			xmlNode9.AppendChild(xmlNode10);
		}
		xmlNode.AppendChild(xmlNode9);
		_stageRankerXML.DocumentElement.SelectNodes("descendant::rm:RankingFeatures", _nameSpaceManager).Item(0).AppendChild(xmlNode);
		return _stageRankerXML.OuterXml;
	}

	internal string AddCategoricalFeatureToModel(StaticFeature thisStaticFeature)
	{
		_ = thisStaticFeature.PID;
		if (!ToAddConsistentStaticFeatureIfDoesntExist(thisStaticFeature))
		{
			return _stageRankerXML.OuterXml;
		}
		string qualifiedName = null;
		switch (thisStaticFeature.FeatureType)
		{
		case TunableFeatureTypes.BucketedStaticFeature:
			qualifiedName = "BucketedStatic";
			break;
		case TunableFeatureTypes.SocialDistance:
			qualifiedName = "SocialDistance";
			break;
		}
		XmlNode xmlNode = _stageRankerXML.CreateElement(qualifiedName, _stageRankerXML.DocumentElement.NamespaceURI);
		XmlAttribute xmlAttribute = _stageRankerXML.CreateAttribute("name");
		xmlAttribute.Value = thisStaticFeature.ManagedPropertyName;
		xmlNode.Attributes.Append(xmlAttribute);
		if (thisStaticFeature.FeatureType != TunableFeatureTypes.SocialDistance)
		{
			XmlAttribute xmlAttribute2 = _stageRankerXML.CreateAttribute("propertyName");
			xmlAttribute2.Value = thisStaticFeature.ManagedPropertyName;
			xmlNode.Attributes.Append(xmlAttribute2);
			RankerTuningUtils.UIntIfPossible(thisStaticFeature.DefaultValue, out var uintValue);
			XmlAttribute xmlAttribute3 = _stageRankerXML.CreateAttribute("default");
			xmlAttribute3.Value = uintValue.ToString();
			xmlNode.Attributes.Append(xmlAttribute3);
		}
		for (int i = 0; i < thisStaticFeature.PermissibleValues.Count; i++)
		{
			XmlNode xmlNode2 = _stageRankerXML.CreateElement("Bucket", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute4 = _stageRankerXML.CreateAttribute("name");
			xmlAttribute4.Value = thisStaticFeature.BucketNames[i];
			xmlNode2.Attributes.Append(xmlAttribute4);
			XmlAttribute xmlAttribute5 = _stageRankerXML.CreateAttribute("value");
			xmlAttribute5.Value = thisStaticFeature.PermissibleValues[i].ToString();
			xmlNode2.Attributes.Append(xmlAttribute5);
			XmlNode xmlNode3 = _stageRankerXML.CreateElement("HiddenNodesAdds", _stageRankerXML.DocumentElement.NamespaceURI);
			for (int j = 0; j < _numHiddenNodes; j++)
			{
				XmlNode xmlNode4 = _stageRankerXML.CreateElement("Add", _stageRankerXML.DocumentElement.NamespaceURI);
				xmlNode4.InnerText = thisStaticFeature.FeatureWeights[i][j].ToString();
				xmlNode3.AppendChild(xmlNode4);
			}
			xmlNode2.AppendChild(xmlNode3);
			xmlNode.AppendChild(xmlNode2);
		}
		_stageRankerXML.DocumentElement.SelectNodes("descendant::rm:RankingFeatures", _nameSpaceManager).Item(0).AppendChild(xmlNode);
		return _stageRankerXML.OuterXml;
	}

	private void AddBm25FNodeIfDoesntExist()
	{
		XmlNode xmlNode = FirstRankingFeatureNode;
		bool flag = false;
		while (xmlNode != null && !flag)
		{
			if (XmlUtils.XmlNodeHasName(xmlNode, "BM25Main"))
			{
				flag = true;
			}
			else
			{
				xmlNode = xmlNode.NextSibling;
			}
		}
		if (!flag)
		{
			XmlNode xmlNode2 = _stageRankerXML.CreateElement("BM25Main", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlNode xmlNode3 = _stageRankerXML.CreateElement("Layer1Weights", _stageRankerXML.DocumentElement.NamespaceURI);
			for (int i = 0; i < _numHiddenNodes; i++)
			{
				XmlNode xmlNode4 = _stageRankerXML.CreateElement("Weight", _stageRankerXML.DocumentElement.NamespaceURI);
				xmlNode4.InnerText = 1.0.ToString();
				xmlNode3.AppendChild(xmlNode4);
			}
			xmlNode2.AppendChild(xmlNode3);
			XmlNode newChild = _stageRankerXML.CreateElement("Properties", _stageRankerXML.DocumentElement.NamespaceURI);
			xmlNode2.AppendChild(newChild);
			_stageRankerXML.DocumentElement.SelectNodes("descendant::rm:RankingFeatures", _nameSpaceManager).Item(0).AppendChild(xmlNode2);
		}
	}

	private bool ToAddConsistentDynamicFeatureIfDoesntExist(DynamicFeature thisDynamicFeature)
	{
		for (int i = 0; i < _dynamicFeatures.Count; i++)
		{
			if (_dynamicFeatures[i].PID == thisDynamicFeature.PID && _dynamicFeatures[i].FeatureType == thisDynamicFeature.FeatureType)
			{
				return DimensionOfFeatureWeightsIsInConsistent(new List<List<double>> { _dynamicFeatures[i].FeatureWeights }, new List<List<double>> { thisDynamicFeature.FeatureWeights });
			}
		}
		if (thisDynamicFeature.FeatureType == TunableFeatureTypes.BM25FStream)
		{
			AddBm25FNodeIfDoesntExist();
		}
		_dynamicFeatures.Add(thisDynamicFeature);
		return true;
	}

	internal string AddStreamToBM25F(DynamicFeature thisBm25fStream)
	{
		if (!ToAddConsistentDynamicFeatureIfDoesntExist(thisBm25fStream))
		{
			return _stageRankerXML.OuterXml;
		}
		XmlNode xmlNode = _stageRankerXML.CreateElement("Property", _stageRankerXML.DocumentElement.NamespaceURI);
		XmlAttribute xmlAttribute = _stageRankerXML.CreateAttribute("propertyName");
		xmlAttribute.Value = thisBm25fStream.ManagedPropertyName;
		xmlNode.Attributes.Append(xmlAttribute);
		XmlAttribute xmlAttribute2 = _stageRankerXML.CreateAttribute("name");
		xmlAttribute2.Value = thisBm25fStream.ManagedPropertyName;
		xmlNode.Attributes.Append(xmlAttribute2);
		XmlAttribute xmlAttribute3 = _stageRankerXML.CreateAttribute("w");
		xmlAttribute3.Value = thisBm25fStream.FeatureParameters[0].ToString();
		xmlNode.Attributes.Append(xmlAttribute3);
		XmlAttribute xmlAttribute4 = _stageRankerXML.CreateAttribute("b");
		xmlAttribute4.Value = thisBm25fStream.FeatureParameters[1].ToString();
		xmlNode.Attributes.Append(xmlAttribute4);
		for (XmlNode xmlNode2 = FirstRankingFeatureNode; xmlNode2 != null; xmlNode2 = xmlNode2.NextSibling)
		{
			if (XmlUtils.XmlNodeHasName(xmlNode2, "BM25Main"))
			{
				foreach (XmlNode childNode in xmlNode2.ChildNodes)
				{
					if (XmlUtils.XmlNodeHasName(childNode, "Properties"))
					{
						childNode.AppendChild(xmlNode);
					}
				}
			}
		}
		return _stageRankerXML.OuterXml;
	}

	internal string AddProximityForStream(DynamicFeature thisDynamicFeature)
	{
		if (!ToAddConsistentDynamicFeatureIfDoesntExist(thisDynamicFeature))
		{
			return _stageRankerXML.OuterXml;
		}
		XmlNode xmlNode = _stageRankerXML.CreateElement("MinSpan", _stageRankerXML.DocumentElement.NamespaceURI);
		XmlAttribute xmlAttribute = _stageRankerXML.CreateAttribute("propertyName");
		xmlAttribute.Value = thisDynamicFeature.ManagedPropertyName;
		xmlNode.Attributes.Append(xmlAttribute);
		XmlAttribute xmlAttribute2 = _stageRankerXML.CreateAttribute("name");
		xmlAttribute2.Value = thisDynamicFeature.FeatureName;
		xmlNode.Attributes.Append(xmlAttribute2);
		XmlAttribute xmlAttribute3 = _stageRankerXML.CreateAttribute("default");
		xmlAttribute3.Value = thisDynamicFeature.FeatureParameters[0].ToString();
		xmlNode.Attributes.Append(xmlAttribute3);
		XmlAttribute xmlAttribute4 = _stageRankerXML.CreateAttribute("maxMinSpan");
		xmlAttribute4.Value = thisDynamicFeature.FeatureParameters[1].ToString();
		xmlNode.Attributes.Append(xmlAttribute4);
		XmlAttribute xmlAttribute5 = _stageRankerXML.CreateAttribute("isExact");
		double num = 1.0;
		if (thisDynamicFeature.FeatureParameters.Count >= 3)
		{
			num = thisDynamicFeature.FeatureParameters[2];
		}
		xmlAttribute5.Value = ((num == 1.0) ? "1" : "0");
		xmlNode.Attributes.Append(xmlAttribute5);
		XmlAttribute xmlAttribute6 = _stageRankerXML.CreateAttribute("isDiscounted");
		double num2 = 1.0;
		if (thisDynamicFeature.FeatureParameters.Count >= 4)
		{
			num2 = thisDynamicFeature.FeatureParameters[3];
		}
		xmlAttribute6.Value = ((num2 == 1.0) ? "1" : "0");
		xmlNode.Attributes.Append(xmlAttribute6);
		if (thisDynamicFeature.OptionalAttributes.ContainsKey("Proximity"))
		{
			XmlAttribute xmlAttribute7 = _stageRankerXML.CreateAttribute("proximity");
			xmlAttribute7.Value = thisDynamicFeature.OptionalAttributes["Proximity"];
			xmlNode.Attributes.Append(xmlAttribute7);
		}
		XmlNode xmlNode2 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
		XmlAttribute xmlAttribute8 = _stageRankerXML.CreateAttribute("type");
		xmlAttribute8.Value = "Linear";
		xmlNode2.Attributes.Append(xmlAttribute8);
		XmlAttribute xmlAttribute9 = _stageRankerXML.CreateAttribute("a");
		xmlAttribute9.Value = 1.ToString();
		xmlNode2.Attributes.Append(xmlAttribute9);
		XmlAttribute xmlAttribute10 = _stageRankerXML.CreateAttribute("b");
		xmlAttribute10.Value = 0.ToString();
		xmlNode2.Attributes.Append(xmlAttribute10);
		XmlAttribute xmlAttribute11 = _stageRankerXML.CreateAttribute("maxx");
		xmlAttribute11.Value = 10000.ToString();
		xmlNode2.Attributes.Append(xmlAttribute11);
		xmlNode.AppendChild(xmlNode2);
		List<double> list;
		if (thisDynamicFeature.NormalizationParameters != null)
		{
			list = thisDynamicFeature.NormalizationParameters;
		}
		else
		{
			List<double> list2 = new List<double>();
			list2.Add(0.0);
			list2.Add(1.0);
			list = list2;
		}
		List<double> list3 = list;
		XmlNode xmlNode3 = _stageRankerXML.CreateElement("Normalize", _stageRankerXML.DocumentElement.NamespaceURI);
		XmlAttribute xmlAttribute12 = _stageRankerXML.CreateAttribute("Mean");
		xmlAttribute12.Value = list3[0].ToString();
		xmlNode3.Attributes.Append(xmlAttribute12);
		XmlAttribute xmlAttribute13 = _stageRankerXML.CreateAttribute("SDev");
		xmlAttribute13.Value = list3[1].ToString();
		xmlNode3.Attributes.Append(xmlAttribute13);
		xmlNode.AppendChild(xmlNode3);
		XmlNode xmlNode4 = _stageRankerXML.CreateElement("Layer1Weights", _stageRankerXML.DocumentElement.NamespaceURI);
		for (int i = 0; i < _numHiddenNodes; i++)
		{
			XmlNode xmlNode5 = _stageRankerXML.CreateElement("Weight", _stageRankerXML.DocumentElement.NamespaceURI);
			xmlNode5.InnerText = thisDynamicFeature.FeatureWeights[0].ToString();
			xmlNode4.AppendChild(xmlNode5);
		}
		xmlNode.AppendChild(xmlNode4);
		_stageRankerXML.DocumentElement.SelectNodes("descendant::rm:RankingFeatures", _nameSpaceManager).Item(0).AppendChild(xmlNode);
		_hasProximity = true;
		return _stageRankerXML.OuterXml;
	}

	internal string AddGenericDynamicFeatureToModel(DynamicFeature thisDynamicFeature)
	{
		_ = thisDynamicFeature.PID;
		if (!ToAddConsistentDynamicFeatureIfDoesntExist(thisDynamicFeature))
		{
			return _stageRankerXML.OuterXml;
		}
		XmlNode xmlNode = _stageRankerXML.CreateElement("Dynamic", _stageRankerXML.DocumentElement.NamespaceURI);
		XmlAttribute xmlAttribute = _stageRankerXML.CreateAttribute("propertyName");
		xmlAttribute.Value = thisDynamicFeature.ManagedPropertyName;
		xmlNode.Attributes.Append(xmlAttribute);
		XmlAttribute xmlAttribute2 = _stageRankerXML.CreateAttribute("name");
		xmlAttribute2.Value = thisDynamicFeature.FeatureName;
		xmlNode.Attributes.Append(xmlAttribute2);
		XmlAttribute xmlAttribute3 = _stageRankerXML.CreateAttribute("default");
		xmlAttribute3.Value = thisDynamicFeature.FeatureParameters[0].ToString();
		xmlNode.Attributes.Append(xmlAttribute3);
		switch (thisDynamicFeature.Transform.Type)
		{
		case Transformation.TransformationTypes.InverseSaturating:
		{
			XmlNode xmlNode5 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute13 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute13.Value = "InvRational";
			xmlNode5.Attributes.Append(xmlAttribute13);
			XmlAttribute xmlAttribute14 = _stageRankerXML.CreateAttribute("k");
			xmlAttribute14.Value = thisDynamicFeature.Transform.Parameters[0].ToString();
			xmlNode5.Attributes.Append(xmlAttribute14);
			xmlNode.AppendChild(xmlNode5);
			break;
		}
		case Transformation.TransformationTypes.Saturating:
		{
			XmlNode xmlNode4 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute11 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute11.Value = "Rational";
			xmlNode4.Attributes.Append(xmlAttribute11);
			XmlAttribute xmlAttribute12 = _stageRankerXML.CreateAttribute("k");
			xmlAttribute12.Value = thisDynamicFeature.Transform.Parameters[0].ToString();
			xmlNode4.Attributes.Append(xmlAttribute12);
			xmlNode.AppendChild(xmlNode4);
			break;
		}
		case Transformation.TransformationTypes.Logarithmic:
		{
			XmlNode xmlNode3 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute8 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute8.Value = "Logarithmic";
			xmlNode3.Attributes.Append(xmlAttribute8);
			XmlAttribute xmlAttribute9 = _stageRankerXML.CreateAttribute("b");
			xmlAttribute9.Value = thisDynamicFeature.Transform.Parameters[0].ToString();
			xmlNode3.Attributes.Append(xmlAttribute9);
			XmlAttribute xmlAttribute10 = _stageRankerXML.CreateAttribute("maxx");
			xmlAttribute10.Value = thisDynamicFeature.Transform.Parameters[1].ToString();
			xmlNode3.Attributes.Append(xmlAttribute10);
			xmlNode.AppendChild(xmlNode3);
			break;
		}
		case Transformation.TransformationTypes.Linear:
		{
			XmlNode xmlNode2 = _stageRankerXML.CreateElement("Transform", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute4 = _stageRankerXML.CreateAttribute("type");
			xmlAttribute4.Value = "Linear";
			xmlNode2.Attributes.Append(xmlAttribute4);
			XmlAttribute xmlAttribute5 = _stageRankerXML.CreateAttribute("a");
			xmlAttribute5.Value = thisDynamicFeature.Transform.Parameters[0].ToString();
			xmlNode2.Attributes.Append(xmlAttribute5);
			XmlAttribute xmlAttribute6 = _stageRankerXML.CreateAttribute("b");
			xmlAttribute6.Value = thisDynamicFeature.Transform.Parameters[1].ToString();
			xmlNode2.Attributes.Append(xmlAttribute6);
			XmlAttribute xmlAttribute7 = _stageRankerXML.CreateAttribute("maxx");
			xmlAttribute7.Value = thisDynamicFeature.Transform.Parameters[2].ToString();
			xmlNode2.Attributes.Append(xmlAttribute7);
			xmlNode.AppendChild(xmlNode2);
			break;
		}
		}
		if (thisDynamicFeature.NormalizationParameters != null)
		{
			XmlNode xmlNode6 = _stageRankerXML.CreateElement("Normalize", _stageRankerXML.DocumentElement.NamespaceURI);
			XmlAttribute xmlAttribute15 = _stageRankerXML.CreateAttribute("Mean");
			xmlAttribute15.Value = thisDynamicFeature.NormalizationParameters[0].ToString();
			xmlNode6.Attributes.Append(xmlAttribute15);
			XmlAttribute xmlAttribute16 = _stageRankerXML.CreateAttribute("SDev");
			xmlAttribute16.Value = thisDynamicFeature.NormalizationParameters[1].ToString();
			xmlNode6.Attributes.Append(xmlAttribute16);
			xmlNode.AppendChild(xmlNode6);
		}
		XmlNode xmlNode7 = _stageRankerXML.CreateElement("Layer1Weights", _stageRankerXML.DocumentElement.NamespaceURI);
		for (int i = 0; i < _numHiddenNodes; i++)
		{
			XmlNode xmlNode8 = _stageRankerXML.CreateElement("Weight", _stageRankerXML.DocumentElement.NamespaceURI);
			xmlNode8.InnerText = thisDynamicFeature.FeatureWeights[0].ToString();
			xmlNode7.AppendChild(xmlNode8);
		}
		xmlNode.AppendChild(xmlNode7);
		_stageRankerXML.DocumentElement.SelectNodes("descendant::rm:RankingFeatures", _nameSpaceManager).Item(0).AppendChild(xmlNode);
		return _stageRankerXML.OuterXml;
	}

	internal string UpdateSecondLayerParameters(List<double> Weights, List<double> Thresholds)
	{
		if (_secondLayerThresholds.Count != Thresholds.Count || _secondLayerWeights.Count != Weights.Count || Weights.Count != Thresholds.Count)
		{
			return _stageRankerXML.OuterXml;
		}
		int i;
		for (i = 0; i < Weights.Count; i++)
		{
			_secondLayerThresholds[i] = Thresholds[i];
			_secondLayerWeights[i] = Weights[i];
		}
		i = 0;
		foreach (XmlNode item in _stageRankerXML.DocumentElement.SelectSingleNode("descendant::rm:Thresholds", _nameSpaceManager))
		{
			if (XmlUtils.XmlNodeHasName(item, "Threshold"))
			{
				item.InnerText = Thresholds[i].ToString();
				i++;
			}
		}
		i = 0;
		foreach (XmlNode item2 in _stageRankerXML.DocumentElement.SelectSingleNode("descendant::rm:Layer2Weights", _nameSpaceManager))
		{
			if (XmlUtils.XmlNodeHasName(item2, "Weight"))
			{
				item2.InnerText = Weights[i].ToString();
				i++;
			}
		}
		return _stageRankerXML.OuterXml;
	}

	internal SingleStageRanker CreateFirstStageClone(XmlNamespaceManager nsmgr)
	{
		if (_numHiddenNodes > 1)
		{
			throw new Exception(ExceptionsStrings.CannotCreateFirstStageClone);
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.ProhibitDtd = true;
		XmlReaderSettings settings = xmlReaderSettings;
		using (XmlReader reader = XmlReader.Create(new StringReader(RankerXMLString), settings))
		{
			xmlDocument.Load(reader);
		}
		xmlDocument.DocumentElement.Attributes.GetNamedItem("id").Value = Guid.NewGuid().ToString();
		xmlDocument.DocumentElement.Attributes.RemoveNamedItem("maxStageWidCount");
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (StaticFeature staticFeature in _staticFeatures)
		{
			if (!dictionary.ContainsKey(staticFeature.ManagedPropertyName))
			{
				dictionary.Add(staticFeature.ManagedPropertyName, staticFeature.PID);
			}
		}
		foreach (DynamicFeature dynamicFeature in _dynamicFeatures)
		{
			if (!dictionary.ContainsKey(dynamicFeature.ManagedPropertyName))
			{
				dictionary.Add(dynamicFeature.ManagedPropertyName, dynamicFeature.PID);
			}
		}
		SingleStageRanker singleStageRanker = new SingleStageRanker(xmlDocument.OuterXml, nsmgr, dictionary);
		foreach (DynamicFeature dynamicFeature2 in _dynamicFeatures)
		{
			if (dynamicFeature2.FeatureType == TunableFeatureTypes.Proximity)
			{
				singleStageRanker.DeleteProximityFeature(dynamicFeature2);
			}
		}
		return singleStageRanker;
	}

	internal void AddSecondStageAttributes()
	{
		XmlAttribute xmlAttribute = _stageRankerXML.CreateAttribute("maxStageWidCount");
		xmlAttribute.Value = "1000";
		_stageRankerXML.DocumentElement.Attributes.Append(xmlAttribute);
	}

	private Dictionary<string, bool> FeaturesToUnPin(TunableRankingModel modelTuningDetails, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		if (RankerTuningConstants.DefaultTrainAll)
		{
			foreach (StaticFeature staticFeature in staticFeatures)
			{
				if (staticFeature.FeatureType == TunableFeatureTypes.GenericStatic)
				{
					string featureName = staticFeature.FeatureName;
					if (!dictionary.ContainsKey(featureName))
					{
						dictionary.Add(featureName, value: true);
					}
					break;
				}
				if (!StaticFeature.IsCategoricalStaticFeature(staticFeature))
				{
					continue;
				}
				for (int i = 0; i < staticFeature.PermissibleValues.Count; i++)
				{
					string key = staticFeature.BucketFeatureName(i);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, value: true);
					}
				}
			}
			foreach (DynamicFeature dynamicFeature in dynamicFeatures)
			{
				string featureName2 = dynamicFeature.FeatureName;
				if (!dictionary.ContainsKey(featureName2))
				{
					dictionary.Add(featureName2, value: true);
				}
			}
		}
		else
		{
			foreach (StaticFeature staticFeature2 in staticFeatures)
			{
				for (int j = 0; j < modelTuningDetails.StaticFeaturesToTune.Length; j++)
				{
					if (staticFeature2.FeatureType == TunableFeatureTypes.GenericStatic && staticFeature2.FeatureName == modelTuningDetails.StaticFeaturesToTune[j])
					{
						string featureName3 = staticFeature2.FeatureName;
						if (!dictionary.ContainsKey(featureName3))
						{
							dictionary.Add(featureName3, value: true);
						}
						break;
					}
					if (!StaticFeature.IsCategoricalStaticFeature(staticFeature2))
					{
						continue;
					}
					for (int k = 0; k < staticFeature2.PermissibleValues.Count; k++)
					{
						string text = staticFeature2.BucketFeatureName(staticFeature2.PermissibleValues[k]);
						if (text == modelTuningDetails.StaticFeaturesToTune[j])
						{
							if (!dictionary.ContainsKey(text))
							{
								dictionary.Add(text, value: true);
							}
							break;
						}
					}
				}
			}
			foreach (DynamicFeature dynamicFeature2 in dynamicFeatures)
			{
				string featureName4 = dynamicFeature2.FeatureName;
				for (int l = 0; l < modelTuningDetails.DynamicFeaturesToTune.Length; l++)
				{
					if (featureName4 == modelTuningDetails.DynamicFeaturesToTune[l])
					{
						if (!dictionary.ContainsKey(featureName4))
						{
							dictionary.Add(featureName4, value: true);
						}
						break;
					}
				}
			}
		}
		return dictionary;
	}

	private string GetWeightsStringForCrank(List<List<double>> featureWeights)
	{
		int count = featureWeights.Count;
		int count2 = featureWeights[0].Count;
		for (int i = 1; i < featureWeights.Count; i++)
		{
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = 0; j < count2; j++)
		{
			stringBuilder.Append(featureWeights[0][j]);
			for (int k = 1; k < count; k++)
			{
				stringBuilder.AppendFormat("\t{0}", featureWeights[k][j]);
			}
			stringBuilder.Append("\n");
		}
		return stringBuilder.ToString().Trim();
	}

	private List<XAttribute> GetNormalisationAttributes(List<double> normalisationParameters)
	{
		if (normalisationParameters == null)
		{
			List<XAttribute> list = new List<XAttribute>();
			list.Add(new XAttribute("normalization", "None"));
			return list;
		}
		List<XAttribute> list2 = new List<XAttribute>();
		list2.Add(new XAttribute("normalization", "MinMax"));
		RankerTuningUtils.GetMinMaxFromMeanStdDev(normalisationParameters, out var min, out var max);
		list2.Add(new XAttribute("min", min));
		list2.Add(new XAttribute("max", max));
		return list2;
	}

	private void HasClickSkipPairedFeatures(List<StaticFeature> staticFeatures, Dictionary<string, bool> featureNameToUnPinFlag, out StaticFeature clicksSkips, out StaticFeature siteClicksSkips)
	{
		clicksSkips = null;
		siteClicksSkips = null;
		StaticFeature staticFeature = null;
		StaticFeature staticFeature2 = null;
		for (int i = 0; i < staticFeatures.Count; i++)
		{
			switch (staticFeatures[i].PID)
			{
			case 306:
				staticFeature = staticFeatures[i];
				break;
			case 307:
				clicksSkips = staticFeatures[i];
				break;
			case 651:
				staticFeature2 = staticFeatures[i];
				break;
			case 652:
				siteClicksSkips = staticFeatures[i];
				break;
			}
		}
		if (clicksSkips != null && staticFeature != null)
		{
			bool flag = true;
			int num = 0;
			while (num < staticFeature.FeatureWeights.Count && flag)
			{
				if (Math.Abs(staticFeature.FeatureWeights[0][num] + clicksSkips.FeatureWeights[0][num]) > 0.0001)
				{
					flag = false;
				}
				else
				{
					num++;
				}
			}
			bool flag2 = staticFeature.Transform.Type == Transformation.TransformationTypes.Logarithmic && clicksSkips.Transform.Type == Transformation.TransformationTypes.Logarithmic;
			bool flag3 = (featureNameToUnPinFlag.ContainsKey(staticFeature.FeatureName) && featureNameToUnPinFlag.ContainsKey(clicksSkips.FeatureName)) || (!featureNameToUnPinFlag.ContainsKey(staticFeature.FeatureName) && !featureNameToUnPinFlag.ContainsKey(clicksSkips.FeatureName));
			if (!flag || !flag2 || !flag3)
			{
				clicksSkips = null;
			}
			else
			{
				staticFeatures.Remove(clicksSkips);
			}
		}
		if (siteClicksSkips == null || staticFeature2 == null)
		{
			return;
		}
		bool flag4 = true;
		int num2 = 0;
		while (num2 < staticFeature2.FeatureWeights.Count && flag4)
		{
			if (Math.Abs(staticFeature2.FeatureWeights[0][num2] + siteClicksSkips.FeatureWeights[0][num2]) > 0.0001)
			{
				flag4 = false;
			}
			else
			{
				num2++;
			}
		}
		bool flag5 = staticFeature2.Transform.Type == Transformation.TransformationTypes.Logarithmic && siteClicksSkips.Transform.Type == Transformation.TransformationTypes.Logarithmic;
		bool flag6 = (featureNameToUnPinFlag.ContainsKey(staticFeature2.FeatureName) && featureNameToUnPinFlag.ContainsKey(siteClicksSkips.FeatureName)) || (!featureNameToUnPinFlag.ContainsKey(staticFeature2.FeatureName) && !featureNameToUnPinFlag.ContainsKey(siteClicksSkips.FeatureName));
		if (!flag4 || !flag5 || !flag6)
		{
			siteClicksSkips = null;
		}
		else
		{
			staticFeatures.Remove(siteClicksSkips);
		}
	}

	internal XElement ToCrankRanker(Dictionary<int, string> allManagedProperties, TunableRankingModel modelTuningDetails)
	{
		XElement xElement = new XElement("Ranker");
		XElement xElement2 = new XElement("Layers");
		XElement xElement3 = new XElement("Layer", new XAttribute("name", "Final"), new XAttribute("type", "Microsoft.Office.Server.Search.RankerTuning.LinearLayer"));
		XElement content = new XElement("Output", new XAttribute("name", 0), new XAttribute("observed", true), new XAttribute("bias", true));
		XElement xElement4 = new XElement("Outputs");
		xElement4.Add(content);
		xElement3.Add(xElement4);
		XElement xElement5 = null;
		if (_numHiddenNodes > 1)
		{
			xElement5 = new XElement("Layer", new XAttribute("name", "Hidden"), new XAttribute("type", "Microsoft.Office.Server.Search.RankerTuning.LogisticLinearLayer"));
		}
		XElement xElement6 = new XElement("Inputs");
		List<List<double>> list = new List<List<double>>();
		List<StaticFeature> list2 = TunableStaticFeaturesInModel(allManagedProperties);
		List<DynamicFeature> list3 = TunableDynamicFeaturesInModel(allManagedProperties);
		Dictionary<string, bool> dictionary = FeaturesToUnPin(modelTuningDetails, list2, list3);
		HasClickSkipPairedFeatures(list2, dictionary, out var clicksSkips, out var siteClicksSkips);
		for (int i = 0; i < list2.Count; i++)
		{
			StaticFeature staticFeature = list2[i];
			List<XAttribute> normalisationAttributes = GetNormalisationAttributes(staticFeature.NormalizationParameters);
			if (staticFeature.FeatureType == TunableFeatureTypes.GenericStatic)
			{
				if ((staticFeature.PID == 306 && clicksSkips != null) || (staticFeature.PID == 651 && siteClicksSkips != null))
				{
					StaticFeature staticFeature2 = staticFeature;
					StaticFeature staticFeature3 = ((staticFeature.PID == 306) ? clicksSkips : siteClicksSkips);
					string featureName = staticFeature2.FeatureName;
					string featureName2 = staticFeature3.FeatureName;
					bool flag = dictionary.ContainsKey(featureName);
					XAttribute xAttribute = new XAttribute("pinned", flag ? "false" : "true");
					bool flag2 = dictionary.ContainsKey(featureName2);
					XAttribute xAttribute2 = new XAttribute("pinned", flag2 ? "false" : "true");
					string value = featureName + featureName2;
					bool flag3 = flag && flag2;
					XAttribute xAttribute3 = new XAttribute("pinned", flag3 ? "false" : "true");
					XElement xElement7 = new XElement("Parameters", new XAttribute("mean", 0), new XAttribute("prec", 0), xAttribute3);
					XElement content2 = new XElement("Parameter", new XAttribute("name", "C0"), new XAttribute("mean", RankerTuningUtils.InvSoftPlus(staticFeature2.Transform.Parameters[0]).ToString()), xAttribute);
					xElement7.Add(content2);
					XElement content3 = new XElement("Parameter", new XAttribute("name", "S0"), new XAttribute("mean", RankerTuningUtils.InvSoftPlus(staticFeature3.Transform.Parameters[0]).ToString()), xAttribute2);
					xElement7.Add(content3);
					XElement content4 = new XElement("Parameter", new XAttribute("name", "Maxx"), new XAttribute("mean", Math.Max(staticFeature2.Transform.Parameters[1], staticFeature3.Transform.Parameters[1]).ToString()));
					xElement7.Add(content4);
					XElement xElement8 = new XElement("Layer", new XAttribute("name", value), new XAttribute("type", "Microsoft.Office.Server.Search.RankerTuning.LogOddsClickLayer"));
					XElement xElement9 = new XElement("Inputs");
					bool flag4 = RankerTuningUtils.UIntIfPossible(staticFeature2.DefaultValue, out var uintValue);
					XElement content5 = new XElement("Input", new XAttribute("feature", featureName), new XAttribute("pid", staticFeature2.PID), new XAttribute("default", flag4 ? ((double)uintValue) : staticFeature2.DefaultValue));
					xElement9.Add(content5);
					flag4 = RankerTuningUtils.UIntIfPossible(staticFeature3.DefaultValue, out uintValue);
					XElement content6 = new XElement("Input", new XAttribute("feature", featureName2), new XAttribute("pid", staticFeature3.PID), new XAttribute("default", flag4 ? ((double)uintValue) : staticFeature3.DefaultValue));
					xElement9.Add(content6);
					XElement content7 = new XElement("Output", new XAttribute("name", 1), new XAttribute("observed", false));
					XElement xElement10 = new XElement("Outputs");
					xElement10.Add(content7);
					xElement8.Add(xElement9);
					xElement8.Add(xElement10);
					xElement8.Add(xElement7);
					xElement2.Add(xElement8);
					XElement xElement11 = new XElement("Input", new XAttribute("layer", value), new XAttribute("output", 1), xAttribute3);
					for (int j = 0; j < normalisationAttributes.Count; j++)
					{
						xElement11.Add(normalisationAttributes[j]);
					}
					xElement6.Add(xElement11);
				}
				else
				{
					string featureName3 = staticFeature.FeatureName;
					bool flag5 = dictionary.ContainsKey(featureName3);
					XAttribute xAttribute4 = new XAttribute("pinned", flag5 ? "false" : "true");
					string crankLayerTypeString = staticFeature.GetCrankLayerTypeString();
					XElement crankLayerParamsXML = staticFeature.GetCrankLayerParamsXML(flag5);
					if (crankLayerTypeString != null && crankLayerParamsXML != null)
					{
						XElement xElement12 = new XElement("Layer", new XAttribute("name", featureName3), new XAttribute("type", crankLayerTypeString));
						int uintValue2;
						bool flag6 = RankerTuningUtils.UIntIfPossible(staticFeature.DefaultValue, out uintValue2);
						XElement content8 = new XElement("Input", new XAttribute("feature", featureName3), new XAttribute("pid", staticFeature.PID), new XAttribute("default", flag6 ? ((double)uintValue2) : staticFeature.DefaultValue));
						XElement xElement13 = new XElement("Inputs");
						xElement13.Add(content8);
						XElement content9 = new XElement("Output", new XAttribute("name", 1), new XAttribute("observed", false));
						XElement xElement14 = new XElement("Outputs");
						xElement14.Add(content9);
						xElement12.Add(xElement13);
						xElement12.Add(xElement14);
						xElement12.Add(crankLayerParamsXML);
						if (staticFeature.OptionalAttributes.Count > 0)
						{
							XElement xElement15 = new XElement("Attributes");
							foreach (KeyValuePair<string, string> optionalAttribute in staticFeature.OptionalAttributes)
							{
								XElement content10 = new XElement("Attribute", new XAttribute("name", optionalAttribute.Key), new XAttribute("value", optionalAttribute.Value));
								xElement15.Add(content10);
							}
							xElement12.Add(xElement15);
						}
						xElement2.Add(xElement12);
						XElement xElement16 = new XElement("Input", new XAttribute("layer", featureName3), new XAttribute("output", 1), xAttribute4);
						for (int k = 0; k < normalisationAttributes.Count; k++)
						{
							xElement16.Add(normalisationAttributes[k]);
						}
						xElement6.Add(xElement16);
					}
					else
					{
						int uintValue3;
						bool flag7 = RankerTuningUtils.UIntIfPossible(staticFeature.DefaultValue, out uintValue3);
						XElement xElement17 = new XElement("Input", new XAttribute("feature", featureName3), new XAttribute("pid", staticFeature.PID), new XAttribute("default", flag7 ? ((double)uintValue3) : staticFeature.DefaultValue), xAttribute4);
						for (int l = 0; l < normalisationAttributes.Count; l++)
						{
							xElement17.Add(normalisationAttributes[l]);
						}
						xElement6.Add(xElement17);
					}
				}
				list.Add(staticFeature.FeatureWeights[0]);
			}
			else
			{
				if (!StaticFeature.IsCategoricalStaticFeature(staticFeature))
				{
					continue;
				}
				for (int m = 0; m < staticFeature.PermissibleValues.Count; m++)
				{
					int num = staticFeature.PermissibleValues[m];
					string key = staticFeature.BucketFeatureName(num);
					bool flag8 = dictionary.ContainsKey(key);
					XAttribute xAttribute5 = new XAttribute("pinned", flag8 ? "false" : "true");
					int uintValue4;
					bool flag9 = RankerTuningUtils.UIntIfPossible(staticFeature.DefaultValue, out uintValue4);
					XElement xElement18 = new XElement("Input", new XAttribute("feature", staticFeature.FeatureName), new XAttribute("pid", staticFeature.PID), new XAttribute("type", "Categorical"), new XAttribute("default", flag9 ? ((double)uintValue4) : staticFeature.DefaultValue), new XAttribute("fireOnCategory", num), new XAttribute("categoryName", staticFeature.BucketNames[m]), xAttribute5);
					if (staticFeature.OptionalAttributes.Count > 0)
					{
						foreach (KeyValuePair<string, string> optionalAttribute2 in staticFeature.OptionalAttributes)
						{
							xElement18.Add(new XAttribute(optionalAttribute2.Key, optionalAttribute2.Value));
						}
					}
					for (int n = 0; n < normalisationAttributes.Count; n++)
					{
						xElement18.Add(normalisationAttributes[n]);
					}
					xElement6.Add(xElement18);
					list.Add(staticFeature.FeatureWeights[m]);
				}
			}
		}
		List<DynamicFeature> list4 = new List<DynamicFeature>();
		for (int num2 = 0; num2 < list3.Count; num2++)
		{
			DynamicFeature dynamicFeature = list3[num2];
			if (!allManagedProperties.ContainsKey(dynamicFeature.PID))
			{
				continue;
			}
			if (dynamicFeature.FeatureType == TunableFeatureTypes.BM25FStream)
			{
				list4.Add(dynamicFeature);
			}
			else if (dynamicFeature.FeatureType == TunableFeatureTypes.Proximity)
			{
				string featureName4 = dynamicFeature.FeatureName;
				bool flag10 = dictionary.ContainsKey(featureName4);
				XAttribute xAttribute6 = new XAttribute("pinned", flag10 ? "false" : "true");
				XElement xElement19 = new XElement("Layer", new XAttribute("name", featureName4), new XAttribute("type", "Microsoft.Office.Server.Search.RankerTuning.MinSpanLayer"));
				XElement xElement20 = new XElement("Inputs");
				XElement content11 = new XElement("Input", new XAttribute("feature", featureName4), new XAttribute("pid", dynamicFeature.PID), new XAttribute("type", "Real"), new XAttribute("normalization", "None"), new XAttribute("default", dynamicFeature.FeatureParameters[0]));
				xElement20.Add(content11);
				XElement content12 = new XElement("Input", new XAttribute("feature", RankerTuningUtils.GetNumQTermsFeatureName()), new XAttribute("pid", RankerTuningConstants.NotApplicablePID), new XAttribute("type", "Real"), new XAttribute("normalization", "None"), new XAttribute("default", 0.0));
				xElement20.Add(content12);
				XElement content13 = new XElement("Input", new XAttribute("feature", RankerTuningUtils.GetNumOccsFeatureNames(dynamicFeature.ManagedPropertyName, RankerTuningConstants.MaxNumQueryTerms)[0]), new XAttribute("pid", dynamicFeature.PID), new XAttribute("type", "Real"), new XAttribute("normalization", "None"), new XAttribute("default", 0.0));
				xElement20.Add(content13);
				xElement19.Add(xElement20);
				XElement xElement21 = new XElement("Parameters", new XAttribute("mean", 0), new XAttribute("prec", 0), xAttribute6);
				double num3 = ((Math.Abs(dynamicFeature.FeatureParameters[0]) < 0.0001) ? 0.0 : RankerTuningUtils.InvSigmoid(dynamicFeature.FeatureParameters[0]));
				XElement content14 = new XElement("Parameter", new XAttribute("name", "MS0"), new XAttribute("mean", num3), new XAttribute("prec", "0"), xAttribute6);
				xElement21.Add(content14);
				XElement content15 = new XElement("Parameter", new XAttribute("name", "Maxx"), new XAttribute("mean", dynamicFeature.FeatureParameters[1]));
				xElement21.Add(content15);
				double num4 = ((dynamicFeature.FeatureParameters.Count >= 3) ? dynamicFeature.FeatureParameters[2] : 1.0);
				XElement content16 = new XElement("Parameter", new XAttribute("name", "IsExact"), new XAttribute("flag", num4));
				xElement21.Add(content16);
				double num5 = ((dynamicFeature.FeatureParameters.Count >= 4) ? dynamicFeature.FeatureParameters[3] : 1.0);
				XElement content17 = new XElement("Parameter", new XAttribute("name", "IsDiscounted"), new XAttribute("flag", num5));
				xElement21.Add(content17);
				xElement19.Add(xElement21);
				XElement content18 = new XElement("Output", new XAttribute("name", 1), new XAttribute("observed", false));
				XElement xElement22 = new XElement("Outputs");
				xElement22.Add(content18);
				xElement19.Add(xElement22);
				if (dynamicFeature.OptionalAttributes.ContainsKey("Proximity"))
				{
					XElement content19 = new XElement("Attribute", new XAttribute("name", "proximity"), new XAttribute("value", dynamicFeature.OptionalAttributes["Proximity"]));
					XElement xElement23 = new XElement("Attributes");
					xElement23.Add(content19);
					xElement19.Add(xElement23);
				}
				xElement2.Add(xElement19);
				string value2 = dynamicFeature.FeatureName + "Transform";
				XElement xElement24 = new XElement("Layer", new XAttribute("name", value2), new XAttribute("type", dynamicFeature.Transform.GetCrankLayerTypeString()));
				XElement xElement25 = new XElement("Inputs");
				XElement content20 = new XElement("Input", new XAttribute("layer", dynamicFeature.FeatureName), new XAttribute("output", 1), new XAttribute("normalization", "None"));
				xElement25.Add(content20);
				xElement24.Add(xElement25);
				XElement xElement26 = new XElement("Outputs");
				XElement content21 = new XElement("Output", new XAttribute("name", 1), new XAttribute("observed", false));
				xElement26.Add(content21);
				xElement24.Add(xElement26);
				XElement crankLayerParamsXML2 = dynamicFeature.Transform.GetCrankLayerParamsXML(toTune: false);
				xElement24.Add(crankLayerParamsXML2);
				xElement2.Add(xElement24);
				XElement xElement27 = new XElement("Input", new XAttribute("layer", value2), new XAttribute("output", 1), xAttribute6);
				List<XAttribute> normalisationAttributes2 = GetNormalisationAttributes(dynamicFeature.NormalizationParameters);
				for (int num6 = 0; num6 < normalisationAttributes2.Count; num6++)
				{
					xElement27.Add(normalisationAttributes2[num6]);
				}
				xElement6.Add(xElement27);
				list.Add(dynamicFeature.FeatureWeights);
			}
			else if (dynamicFeature.FeatureType == TunableFeatureTypes.GenericDynamic)
			{
				string featureName5 = dynamicFeature.FeatureName;
				bool flag11 = dictionary.ContainsKey(featureName5);
				XAttribute xAttribute7 = new XAttribute("pinned", flag11 ? "false" : "true");
				string crankLayerTypeString2 = dynamicFeature.GetCrankLayerTypeString();
				XElement crankLayerParamsXML3 = dynamicFeature.GetCrankLayerParamsXML(flag11);
				XElement xElement28 = new XElement("Layer", new XAttribute("name", featureName5), new XAttribute("type", crankLayerTypeString2));
				XElement content22 = new XElement("Input", new XAttribute("feature", featureName5), new XAttribute("pid", dynamicFeature.PID), new XAttribute("default", dynamicFeature.FeatureParameters[0]));
				XElement xElement29 = new XElement("Inputs");
				xElement29.Add(content22);
				XElement content23 = new XElement("Output", new XAttribute("name", 1), new XAttribute("observed", false));
				XElement xElement30 = new XElement("Outputs");
				xElement30.Add(content23);
				XElement content24 = new XElement("Attribute", new XAttribute("name", "property"), new XAttribute("value", dynamicFeature.OptionalAttributes["Property"]));
				XElement xElement31 = new XElement("Attributes");
				xElement31.Add(content24);
				xElement28.Add(xElement29);
				xElement28.Add(xElement30);
				xElement28.Add(crankLayerParamsXML3);
				xElement28.Add(xElement31);
				xElement2.Add(xElement28);
				XElement xElement32 = new XElement("Input", new XAttribute("layer", featureName5), new XAttribute("output", 1), xAttribute7);
				List<XAttribute> normalisationAttributes3 = GetNormalisationAttributes(dynamicFeature.NormalizationParameters);
				for (int num7 = 0; num7 < normalisationAttributes3.Count; num7++)
				{
					xElement32.Add(normalisationAttributes3[num7]);
				}
				xElement6.Add(xElement32);
				list.Add(dynamicFeature.FeatureWeights);
			}
		}
		if (list4.Count > 0)
		{
			XElement xElement33 = new XElement("Layer", new XAttribute("name", "BM25F"), new XAttribute("type", "Microsoft.Office.Server.Search.RankerTuning.BM25FLayer"));
			XElement content25 = new XElement("Inputs");
			XElement content26 = new XElement("Output", new XAttribute("name", 1), new XAttribute("observed", false));
			XElement xElement34 = new XElement("Outputs");
			xElement34.Add(content26);
			xElement33.Add(content25);
			xElement33.Add(xElement34);
			List<double> featureWeights = list4[0].FeatureWeights;
			List<XAttribute> normalisationAttributes4 = GetNormalisationAttributes(list4[0].NormalizationParameters);
			bool flag12 = false;
			XElement xElement35 = new XElement("Parameters", new XAttribute("mean", 0), new XAttribute("prec", 0));
			bool flag13 = true;
			for (int num8 = 0; num8 < list4.Count; num8++)
			{
				string featureName6 = list4[num8].FeatureName;
				bool flag14 = dictionary.ContainsKey(featureName6);
				flag13 = flag13 && !flag14;
				XAttribute xAttribute8 = new XAttribute("pinned", flag14 ? "false" : "true");
				double num9 = ((Math.Abs(list4[num8].FeatureParameters[0]) < 0.0001) ? (-5.0) : RankerTuningUtils.SafeLog(list4[num8].FeatureParameters[0]));
				double num10 = ((Math.Abs(list4[num8].FeatureParameters[1]) < 0.0001) ? 0.5 : RankerTuningUtils.InvSigmoid(list4[num8].FeatureParameters[1]));
				XElement content27 = new XElement("Parameter", new XAttribute("name", "w"), new XAttribute("pid", list4[num8].PID), new XAttribute("field", list4[num8].ManagedPropertyName), new XAttribute("mean", num9), xAttribute8);
				xElement35.Add(content27);
				XElement content28 = new XElement("Parameter", new XAttribute("name", "b"), new XAttribute("pid", list4[num8].PID), new XAttribute("field", list4[num8].ManagedPropertyName), new XAttribute("mean", num10), xAttribute8);
				xElement35.Add(content28);
				if (num8 <= 0)
				{
					continue;
				}
				for (int num11 = 0; num11 < featureWeights.Count; num11++)
				{
					if (Math.Abs(featureWeights[num11] - list4[num8].FeatureWeights[num11]) > 0.0001)
					{
						flag12 = true;
					}
				}
			}
			if (flag12)
			{
				for (int num12 = 0; num12 < featureWeights.Count; num12++)
				{
					featureWeights[num12] = 1.0;
				}
			}
			xElement33.Add(xElement35);
			xElement2.Add(xElement33);
			XAttribute xAttribute9 = new XAttribute("pinned", (!flag13) ? "false" : "true");
			XElement xElement36 = new XElement("Input", new XAttribute("layer", "BM25F"), new XAttribute("output", 1), xAttribute9);
			for (int num13 = 0; num13 < normalisationAttributes4.Count; num13++)
			{
				xElement36.Add(normalisationAttributes4[num13]);
			}
			xElement6.Add(xElement36);
			list.Add(featureWeights);
		}
		if (_numHiddenNodes == 1)
		{
			xElement3.Add(xElement6);
		}
		else
		{
			xElement5.Add(xElement6);
			XElement xElement37 = new XElement("Inputs");
			for (int num14 = 0; num14 < _numHiddenNodes; num14++)
			{
				XElement content29 = new XElement("Input", new XAttribute("layer", "Hidden"), new XAttribute("output", num14), new XAttribute("type", "Real"), new XAttribute("normalization", "None"), new XAttribute("pinned", "false"));
				xElement37.Add(content29);
			}
			xElement3.Add(xElement37);
		}
		List<double> list5 = new List<double>();
		List<double> list6 = new List<double>();
		foreach (XmlNode childNode in _stageRankerXML.DocumentElement.SelectSingleNode("descendant::rm:HiddenNodes", _nameSpaceManager).ChildNodes)
		{
			double result;
			if (XmlUtils.XmlNodeHasName(childNode, "Thresholds"))
			{
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (XmlUtils.XmlNodeHasName(childNode2, "Threshold"))
					{
						list5.Add(double.TryParse(childNode2.InnerText, out result) ? result : 0.0);
					}
				}
			}
			else
			{
				if (!XmlUtils.XmlNodeHasName(childNode, "Layer2Weights"))
				{
					continue;
				}
				foreach (XmlNode childNode3 in childNode.ChildNodes)
				{
					if (XmlUtils.XmlNodeHasName(childNode3, "Weight"))
					{
						list6.Add(double.TryParse(childNode3.InnerText, out result) ? result : 0.0);
					}
				}
			}
		}
		list.Add(list5);
		XElement xElement38 = new XElement("Parameters", new XAttribute("mean", 0), new XAttribute("prec", 0));
		if (list.Count > 0)
		{
			xElement38.Value = GetWeightsStringForCrank(list);
		}
		if (_numHiddenNodes == 1)
		{
			xElement3.Add(xElement38);
		}
		else
		{
			XElement xElement39 = new XElement("Outputs");
			for (int num15 = 0; num15 < _numHiddenNodes; num15++)
			{
				XElement content30 = new XElement("Output", new XAttribute("name", num15), new XAttribute("observed", false), new XAttribute("bias", true));
				xElement39.Add(content30);
			}
			xElement5.Add(xElement39);
			xElement5.Add(xElement38);
			xElement2.Add(xElement5);
			XElement xElement40 = new XElement("Parameters", new XAttribute("mean", 0), new XAttribute("prec", 0));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(list6[0]);
			for (int num16 = 1; num16 < _numHiddenNodes; num16++)
			{
				stringBuilder.AppendFormat("\t{0}", list6[num16]);
			}
			stringBuilder.Append("\t0");
			xElement40.Value = stringBuilder.ToString().Trim();
			xElement3.Add(xElement40);
		}
		xElement2.Add(xElement3);
		xElement.Add(xElement2);
		return xElement;
	}

	internal static XmlDocument SingleStageRankerXMLFromCrankRanker(XElement crankRanker, List<StaticFeature> knownStaticFeatures, List<DynamicFeature> knownDynamicFeatures)
	{
		if (crankRanker == null)
		{
			return null;
		}
		Dictionary<int, StaticFeature> dictionary = new Dictionary<int, StaticFeature>();
		foreach (StaticFeature knownStaticFeature in knownStaticFeatures)
		{
			if (!dictionary.ContainsKey(knownStaticFeature.PID))
			{
				dictionary.Add(knownStaticFeature.PID, knownStaticFeature);
			}
		}
		Dictionary<int, DynamicFeature> dictionary2 = new Dictionary<int, DynamicFeature>();
		Dictionary<int, Dictionary<string, DynamicFeature>> dictionary3 = new Dictionary<int, Dictionary<string, DynamicFeature>>();
		Dictionary<int, DynamicFeature> dictionary4 = new Dictionary<int, DynamicFeature>();
		Dictionary<int, string> dictionary5 = new Dictionary<int, string>();
		foreach (DynamicFeature knownDynamicFeature in knownDynamicFeatures)
		{
			if (knownDynamicFeature.FeatureType == TunableFeatureTypes.BM25FStream && !dictionary2.ContainsKey(knownDynamicFeature.PID))
			{
				dictionary2.Add(knownDynamicFeature.PID, knownDynamicFeature);
			}
			else if (knownDynamicFeature.FeatureType == TunableFeatureTypes.Proximity)
			{
				if (!dictionary3.ContainsKey(knownDynamicFeature.PID))
				{
					dictionary3.Add(knownDynamicFeature.PID, new Dictionary<string, DynamicFeature>());
				}
				if (!dictionary3[knownDynamicFeature.PID].ContainsKey(knownDynamicFeature.FeatureName))
				{
					dictionary3[knownDynamicFeature.PID].Add(knownDynamicFeature.FeatureName, knownDynamicFeature);
				}
			}
			else if (knownDynamicFeature.FeatureType == TunableFeatureTypes.GenericDynamic && !dictionary4.ContainsKey(knownDynamicFeature.PID))
			{
				dictionary4.Add(knownDynamicFeature.PID, knownDynamicFeature);
			}
			if (!dictionary5.ContainsKey(knownDynamicFeature.PID))
			{
				dictionary5.Add(knownDynamicFeature.PID, knownDynamicFeature.ManagedPropertyName);
			}
		}
		Dictionary<string, XElement> dictionary6 = new Dictionary<string, XElement>();
		Dictionary<int, StaticFeature> dictionary7 = new Dictionary<int, StaticFeature>();
		Dictionary<int, DynamicFeature> dictionary8 = new Dictionary<int, DynamicFeature>();
		Dictionary<int, Dictionary<string, DynamicFeature>> dictionary9 = new Dictionary<int, Dictionary<string, DynamicFeature>>();
		Dictionary<int, DynamicFeature> dictionary10 = new Dictionary<int, DynamicFeature>();
		Dictionary<string, List<double>> dictionary11 = new Dictionary<string, List<double>>();
		Dictionary<string, List<double>> dictionary12 = new Dictionary<string, List<double>>();
		int num = 0;
		int num2 = 0;
		double[][] array = null;
		bool flag = false;
		double[] array2 = null;
		bool flag2 = false;
		string text = null;
		foreach (XElement item4 in crankRanker.Element("Layers").Elements("Layer"))
		{
			if (item4.Attribute("name") == null)
			{
				continue;
			}
			string text2 = item4.Attribute("name").Value.Trim();
			dictionary6.Add(text2, item4);
			if (string.Compare(text2, "Final", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(text2, "Hidden", StringComparison.OrdinalIgnoreCase) != 0)
			{
				continue;
			}
			Type.GetType(item4.Attribute("type").Value, throwOnError: true);
			int num3 = 0;
			int num4 = 0;
			List<string[]> list = new List<string[]>();
			StringReader stringReader = new StringReader(item4.Element("Parameters").Value);
			for (string text3 = stringReader.ReadLine(); text3 != null; text3 = stringReader.ReadLine())
			{
				string[] array3 = text3.Split('\t');
				if (num3 == 0)
				{
					num3 = array3.Length;
				}
				list.Add(array3);
			}
			List<XElement> list2 = item4.Element("Outputs").Elements("Output").ToList();
			bool flag3 = false;
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2[i].Attribute("bias") != null && string.Compare(list2[i].Attribute("bias").Value, "true", StringComparison.OrdinalIgnoreCase) == 0 && i == 0)
				{
					flag3 = true;
				}
			}
			num4 = list.Count;
			double[][] array4 = new double[num3][];
			for (int j = 0; j < num3; j++)
			{
				array4[j] = new double[num4];
			}
			for (int k = 0; k < num4; k++)
			{
				string[] array5 = list[k];
				for (int l = 0; l < num3; l++)
				{
					array4[l][k] = (double.TryParse(array5[l], out var result) ? result : double.Epsilon);
				}
			}
			int num5 = -1;
			foreach (XElement item5 in item4.Element("Inputs").Elements("Input"))
			{
				num5++;
				List<double> list3 = new List<double>();
				for (int m = 0; m < num4; m++)
				{
					list3.Add(array4[num5][m]);
				}
				List<double> list4 = null;
				if (item5.Attribute("normalization") != null && string.Compare(item5.Attribute("normalization").Value, "MinMax", StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					double item = -3.0;
					double item2 = 3.0;
					if (item5.Attribute("min") != null && double.TryParse(item5.Attribute("min").Value, out var result2))
					{
						item = result2;
					}
					if (item5.Attribute("max") != null && double.TryParse(item5.Attribute("max").Value, out result2))
					{
						item2 = result2;
					}
					List<double> list5 = new List<double>();
					list5.Add(item);
					list5.Add(item2);
					RankerTuningUtils.GetMeanStdDevFromMinMax(list5, out var mean, out var std_dev);
					List<double> list6 = new List<double>();
					list6.Add(mean);
					list6.Add(std_dev);
					list4 = list6;
				}
				List<XAttribute> optionalAttributesForInput = GetOptionalAttributesForInput(item5);
				if (item5.Attribute("layer") != null && item5.Attribute("output") != null)
				{
					string value = item5.Attribute("layer").Value;
					string value2 = item5.Attribute("output").Value;
					string key = $"{value}{value2}";
					dictionary11.Add(key, list3);
					if (list4 != null)
					{
						dictionary12.Add(key, list4);
					}
				}
				else
				{
					if (item5.Attribute("feature") == null)
					{
						continue;
					}
					if (!int.TryParse(item5.Attribute("pid").Value, out var result3))
					{
						throw new InvalidDataException();
					}
					int num6 = 0;
					if (item5.Attribute("default") != null && int.TryParse(item5.Attribute("default").Value, out var result4))
					{
						num6 = result4;
					}
					if (item5.Attribute("type") == null)
					{
						continue;
					}
					string text4 = item5.Attribute("type").Value.Trim().ToLower();
					if (!(text4 == "categorical"))
					{
						continue;
					}
					if (!int.TryParse(item5.Attribute("fireOnCategory").Value, out var result5))
					{
						throw new InvalidDataException();
					}
					string value3 = item5.Attribute("categoryName").Value;
					if (!dictionary.ContainsKey(result3))
					{
						continue;
					}
					if (!dictionary7.ContainsKey(result3))
					{
						TunableFeatureTypes featureType = ((result3 == RankerTuningConstants.SocialDistancePID) ? TunableFeatureTypes.SocialDistance : TunableFeatureTypes.BucketedStaticFeature);
						dictionary7.Add(result3, new StaticFeature(result3, dictionary[result3].ManagedPropertyName, num6, featureType, Transformation.TransformationTypes.DoNothing, null, new List<int>(), new List<string>(), new List<int>(), new List<List<double>>()));
						dictionary7[result3].NormalizationParameters = list4;
						if (optionalAttributesForInput.Count > 0)
						{
							foreach (XAttribute item6 in optionalAttributesForInput)
							{
								if (!dictionary7[result3].OptionalAttributes.ContainsKey(item6.Name.LocalName))
								{
									dictionary7[result3].OptionalAttributes.Add(item6.Name.LocalName, item6.Value);
								}
							}
						}
					}
					dictionary7[result3].PermissibleValues.Add(result5);
					dictionary7[result3].BucketNames.Add(value3);
					dictionary7[result3].FeatureWeights.Add(list3);
				}
			}
			if (string.Compare(text2, "Final", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (num2 == 0)
				{
					num2 = num3;
				}
				array2 = new double[num3];
				for (int n = 0; n < num3; n++)
				{
					array2[n] = array4[n][0];
				}
				flag2 = flag3;
			}
			else if (string.Compare(text2, "Hidden", StringComparison.OrdinalIgnoreCase) == 0)
			{
				num2 = num3;
				array = array4;
				flag = flag3;
			}
		}
		if (array == null)
		{
			num = 1;
		}
		else
		{
			for (int num7 = 0; num7 < array.Length; num7++)
			{
				if (num7 == 0)
				{
					num = array[num7].Length;
				}
			}
		}
		foreach (XElement item7 in crankRanker.Element("Layers").Elements("Layer"))
		{
			if (item7.Attribute("name") == null || item7.Attribute("type") == null)
			{
				continue;
			}
			string value4 = item7.Attribute("type").Value;
			Type type = Type.GetType(value4, throwOnError: true);
			if (string.Compare(type.FullName, "Microsoft.Office.Server.Search.RankerTuning.BM25FLayer", StringComparison.OrdinalIgnoreCase) != 0)
			{
				continue;
			}
			string value5 = item7.Attribute("name").Value;
			string value6 = item7.Element("Outputs").Elements("Output").First()
				.Attribute("name")
				.Value;
			text = $"{value5}{value6}";
			int num8 = ((num <= 1) ? 1 : num);
			List<double> list7 = new List<double>();
			for (int num9 = 0; num9 < num8; num9++)
			{
				list7.Add(double.Epsilon);
			}
			foreach (XElement item8 in item7.Element("Parameters").Elements("Parameter"))
			{
				if (!int.TryParse(item8.Attribute("pid").Value, out var result6))
				{
					throw new InvalidDataException();
				}
				if (!dictionary2.ContainsKey(result6))
				{
					continue;
				}
				if (!dictionary8.ContainsKey(result6))
				{
					dictionary8.Add(result6, new DynamicFeature(result6, dictionary2[result6].ManagedPropertyName, list7, double.Epsilon, 0.5));
				}
				double result7;
				switch (item8.Attribute("name").Value)
				{
				case "w":
					if (double.TryParse(item8.Attribute("mean").Value, out result7))
					{
						dictionary8[result6].FeatureParameters[0] = ((Math.Abs(result7) < 0.0001) ? 0.0 : Math.Exp(result7));
					}
					break;
				case "b":
					if (double.TryParse(item8.Attribute("mean").Value, out result7))
					{
						dictionary8[result6].FeatureParameters[1] = RankerTuningUtils.Bound01(result7);
					}
					break;
				default:
					throw new Exception("Unknown parameter in BM25F Crank layer");
				}
			}
		}
		foreach (XElement item9 in crankRanker.Element("Layers").Elements("Layer"))
		{
			if (item9.Attribute("name") == null)
			{
				continue;
			}
			string text5 = item9.Attribute("name").Value.Trim();
			Type type2 = Type.GetType(item9.Attribute("type").Value, throwOnError: true);
			if (string.Compare(text5, "Final", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text5, "Hidden", StringComparison.OrdinalIgnoreCase) == 0)
			{
				continue;
			}
			string value7 = item9.Element("Outputs").Elements("Output").First()
				.Attribute("name")
				.Value;
			if (item9.Element("Inputs") == null)
			{
				continue;
			}
			foreach (XElement item10 in item9.Element("Inputs").Elements("Input"))
			{
				if (item10.Attribute("pid") == null)
				{
					continue;
				}
				if (!int.TryParse(item10.Attribute("pid").Value, out var result8))
				{
					throw new InvalidDataException();
				}
				if (dictionary.ContainsKey(result8) && !dictionary7.ContainsKey(result8))
				{
					if (string.Compare(type2.FullName, "Microsoft.Office.Server.Search.RankerTuning.LogOddsClickLayer", StringComparison.OrdinalIgnoreCase) != 0)
					{
						string managedPropertyName = dictionary[result8].ManagedPropertyName;
						if (!double.TryParse(item10.Attribute("default").Value, out var result9))
						{
							result9 = 0.0;
						}
						Transformation transformation = Transformation.FromCrankLayer(item9);
						string key2 = $"{text5}{value7}";
						StaticFeature staticFeature = new StaticFeature(result8, managedPropertyName, result9, transformation.Type, transformation.Parameters, new List<List<double>> { dictionary11[key2] });
						if (item9.Element("Attributes") != null)
						{
							foreach (XElement item11 in item9.Element("Attributes").Elements("Attribute"))
							{
								string value8 = item11.Attribute("name").Value;
								string value9 = item11.Attribute("value").Value;
								staticFeature.OptionalAttributes.Add(value8, value9);
							}
						}
						if (dictionary12.ContainsKey(key2))
						{
							staticFeature.NormalizationParameters = dictionary12[key2];
						}
						dictionary7.Add(result8, staticFeature);
						continue;
					}
					List<int> list8 = new List<int>();
					List<int> list9 = new List<int>();
					foreach (XElement item12 in item9.Element("Inputs").Elements("Input"))
					{
						if (int.TryParse(item12.Attribute("pid").Value, out var result10))
						{
							list8.Add(result10);
						}
						if (int.TryParse(item12.Attribute("default").Value, out result10))
						{
							list9.Add(result10);
						}
					}
					List<double> list10 = new List<double>();
					list10.Add(1.0);
					list10.Add(1.0);
					List<double> list11 = list10;
					double item3 = 10000.0;
					foreach (XElement item13 in item9.Element("Parameters").Elements("Parameter"))
					{
						string text6 = item13.Attribute("name").Value.Trim().ToLower();
						if (double.TryParse(item13.Attribute("mean").Value, out var result11))
						{
							switch (text6)
							{
							case "c0":
								list11[0] = RankerTuningUtils.SoftPlus(result11);
								break;
							case "s0":
								list11[1] = RankerTuningUtils.SoftPlus(result11);
								break;
							case "maxx":
								item3 = result11;
								break;
							}
						}
					}
					string key3 = $"{text5}{value7}";
					List<double> list12 = dictionary11[key3];
					List<double> list13 = new List<double>();
					for (int num10 = 0; num10 < list12.Count; num10++)
					{
						list13.Add(-1.0 * list12[num10]);
					}
					StaticFeature staticFeature2 = new StaticFeature(list8[0], dictionary[list8[0]].ManagedPropertyName, list9[0], Transformation.TransformationTypes.Logarithmic, new List<double>
					{
						list11[0],
						item3
					}, new List<List<double>> { list12 });
					StaticFeature staticFeature3 = new StaticFeature(list8[1], dictionary[list8[1]].ManagedPropertyName, list9[1], Transformation.TransformationTypes.Logarithmic, new List<double>
					{
						list11[1],
						item3
					}, new List<List<double>> { list13 });
					if (dictionary12.ContainsKey(key3))
					{
						staticFeature2.NormalizationParameters = dictionary12[key3];
						staticFeature3.NormalizationParameters = dictionary12[key3];
					}
					if (!dictionary7.ContainsKey(list8[0]) && !dictionary7.ContainsKey(list8[1]))
					{
						dictionary7.Add(list8[0], staticFeature2);
						dictionary7.Add(list8[1], staticFeature3);
					}
				}
				else if (dictionary3.ContainsKey(result8) && dictionary5.ContainsKey(result8) && string.Compare(type2.FullName, "Microsoft.Office.Server.Search.RankerTuning.MinSpanLayer", StringComparison.OrdinalIgnoreCase) == 0)
				{
					string name = dictionary5[result8];
					List<double> list14 = new List<double>();
					list14.Add(0.0);
					list14.Add(1.0);
					list14.Add(1.0);
					list14.Add(1.0);
					Transformation transformation2 = new Transformation();
					foreach (XElement item14 in item9.Element("Parameters").Elements("Parameter"))
					{
						if (item14.Attribute("name") == null)
						{
							continue;
						}
						double result12;
						switch (item14.Attribute("name").Value.Trim().ToLower())
						{
						case "ms0":
							if (double.TryParse(item14.Attribute("mean").Value, out result12))
							{
								list14[0] = ((Math.Abs(result12) < 0.0001) ? result12 : RankerTuningUtils.Bound01(result12));
							}
							break;
						case "maxx":
							if (double.TryParse(item14.Attribute("mean").Value, out result12))
							{
								list14[1] = result12;
							}
							break;
						case "isexact":
							if (double.TryParse(item14.Attribute("flag").Value, out result12))
							{
								list14[2] = result12;
							}
							break;
						case "isdiscounted":
							if (double.TryParse(item14.Attribute("flag").Value, out result12))
							{
								list14[3] = result12;
							}
							break;
						}
					}
					string value10 = null;
					if (item9.Element("Attributes") != null)
					{
						XElement xElement = item9.Element("Attributes").Element("Attribute");
						if (xElement.Attribute("name") != null && xElement.Attribute("value") != null && string.Compare(xElement.Attribute("name").Value, "proximity") == 0)
						{
							value10 = xElement.Attribute("value").Value;
						}
					}
					DynamicFeature dynamicFeature = new DynamicFeature(result8, name, new List<double>(), list14, TunableFeatureTypes.Proximity, transformation2.Type, transformation2.Parameters);
					if (!string.IsNullOrEmpty(value10))
					{
						dynamicFeature.OptionalAttributes.Add("Proximity", value10);
					}
					string featureName = dynamicFeature.FeatureName;
					if (!dictionary3[result8].ContainsKey(featureName))
					{
						dictionary3[result8].Add(featureName, dynamicFeature);
					}
					string arg = text5;
					string text7 = featureName + "Transform";
					if (dictionary6.ContainsKey(text7))
					{
						XElement layer = dictionary6[text7];
						dynamicFeature.Transform = Transformation.FromCrankLayer(layer);
						arg = text7;
					}
					string key4 = $"{arg}{value7}";
					dynamicFeature.FeatureWeights = dictionary11[key4];
					if (dictionary12.ContainsKey(key4))
					{
						dynamicFeature.NormalizationParameters = dictionary12[key4];
					}
					else
					{
						dynamicFeature.NormalizationParameters = new List<double> { 0.0, 1.0 };
					}
					dictionary3[result8][featureName].FeatureParameters = list14;
					if (!dictionary9.ContainsKey(result8))
					{
						dictionary9.Add(result8, new Dictionary<string, DynamicFeature>());
					}
					if (!dictionary9[result8].ContainsKey(featureName))
					{
						dictionary9[result8].Add(featureName, dynamicFeature);
					}
				}
				else
				{
					if (!dictionary4.ContainsKey(result8) || dictionary10.ContainsKey(result8) || string.Compare(type2.FullName, "Microsoft.Office.Server.Search.RankerTuning.MinSpanLayer", StringComparison.OrdinalIgnoreCase) == 0)
					{
						continue;
					}
					string managedPropertyName2 = dictionary4[result8].ManagedPropertyName;
					if (!double.TryParse(item10.Attribute("default").Value, out var result13))
					{
						result13 = 0.0;
					}
					string value11 = null;
					foreach (XElement item15 in item9.Element("Attributes").Elements("Attribute"))
					{
						string text8 = item15.Attribute("name").Value.Trim();
						if (text8 == "property")
						{
							value11 = item15.Attribute("value").Value.Trim();
						}
					}
					Transformation transformation3 = Transformation.FromCrankLayer(item9);
					string key5 = $"{text5}{value7}";
					DynamicFeature dynamicFeature2 = new DynamicFeature(result8, managedPropertyName2, dictionary11[key5], new List<double> { result13 }, TunableFeatureTypes.GenericDynamic, transformation3.Type, transformation3.Parameters);
					if (dictionary12.ContainsKey(key5))
					{
						dynamicFeature2.NormalizationParameters = dictionary12[key5];
					}
					dynamicFeature2.OptionalAttributes.Add("Property", value11);
					dictionary10.Add(result8, dynamicFeature2);
				}
			}
		}
		XElement xElement2 = new XElement("RankingModel2NN", new XAttribute("id", Guid.NewGuid()));
		XElement xElement3 = new XElement("HiddenNodes", new XAttribute("count", num));
		XElement xElement4 = new XElement("Thresholds");
		XElement xElement5 = new XElement("Layer2Weights");
		if (num > 1)
		{
			for (int num11 = 0; num11 < num; num11++)
			{
				XElement xElement6 = new XElement("Threshold");
				xElement6.Value = (flag ? array[num2 - 1][num11].ToString() : "0");
				xElement4.Add(xElement6);
				XElement xElement7 = new XElement("Weight");
				xElement7.Value = array2[num11].ToString();
				xElement5.Add(xElement7);
			}
		}
		else
		{
			XElement xElement8 = new XElement("Threshold");
			xElement8.Value = (flag2 ? array2[num2 - 1].ToString() : "0");
			xElement4.Add(xElement8);
			XElement xElement9 = new XElement("Weight");
			xElement9.Value = "1";
			xElement5.Add(xElement9);
		}
		xElement3.Add(xElement4);
		xElement3.Add(xElement5);
		xElement2.Add(xElement3);
		XElement xElement10 = new XElement("RankingFeatures");
		XElement xElement11 = null;
		XElement xElement12 = null;
		if (text != null)
		{
			xElement11 = new XElement("BM25Main", new XAttribute("name", "ContentRank"), new XAttribute("k1", 1));
			if (dictionary12.ContainsKey(text))
			{
				XElement content = new XElement("Normalize", new XAttribute("SDev", dictionary12[text][1]), new XAttribute("Mean", dictionary12[text][0]));
				xElement11.Add(content);
			}
			XElement xElement13 = new XElement("Layer1Weights");
			for (int num12 = 0; num12 < num; num12++)
			{
				XElement xElement14 = new XElement("Weight");
				xElement14.Value = dictionary11[text][num12].ToString();
				xElement13.Add(xElement14);
			}
			xElement11.Add(xElement13);
		}
		foreach (DynamicFeature value12 in dictionary8.Values)
		{
			value12.ThrowExceptionIfInValid();
			if (xElement12 == null)
			{
				xElement12 = new XElement("Properties");
			}
			XElement content2 = new XElement("Property", new XAttribute("name", value12.ManagedPropertyName), new XAttribute("propertyName", value12.ManagedPropertyName), new XAttribute("w", value12.FeatureParameters[0]), new XAttribute("b", value12.FeatureParameters[1]));
			xElement12.Add(content2);
		}
		if (xElement12 != null)
		{
			xElement11.Add(xElement12);
			xElement10.Add(xElement11);
		}
		foreach (StaticFeature value13 in dictionary7.Values)
		{
			value13.ThrowExceptionIfInValid();
			if (value13.FeatureType == TunableFeatureTypes.GenericStatic)
			{
				int uintValue;
				bool flag4 = RankerTuningUtils.UIntIfPossible(value13.DefaultValue, out uintValue);
				XElement xElement15 = new XElement("Static", new XAttribute("name", value13.FeatureName), new XAttribute("propertyName", value13.ManagedPropertyName), flag4 ? new XAttribute("default", uintValue) : new XAttribute("default", value13.DefaultValue));
				xElement15.Add(value13.Transform.GetTransformElementXML());
				if (value13.OptionalAttributes.Count > 0)
				{
					foreach (KeyValuePair<string, string> optionalAttribute in value13.OptionalAttributes)
					{
						XAttribute content3 = new XAttribute(optionalAttribute.Key, optionalAttribute.Value);
						xElement15.Add(content3);
					}
				}
				if (value13.NormalizationParameters != null)
				{
					XElement content4 = new XElement("Normalize", new XAttribute("SDev", value13.NormalizationParameters[1]), new XAttribute("Mean", value13.NormalizationParameters[0]));
					xElement15.Add(content4);
				}
				XElement xElement16 = new XElement("Layer1Weights");
				for (int num13 = 0; num13 < num; num13++)
				{
					XElement xElement17 = new XElement("Weight");
					xElement17.Value = value13.FeatureWeights[0][num13].ToString();
					xElement16.Add(xElement17);
				}
				xElement15.Add(xElement16);
				xElement10.Add(xElement15);
			}
			else
			{
				if (!StaticFeature.IsCategoricalStaticFeature(value13))
				{
					continue;
				}
				List<List<double>> list15 = new List<List<double>>();
				for (int num14 = 0; num14 < value13.PermissibleValues.Count; num14++)
				{
					list15.Add(value13.FeatureWeights[num14]);
				}
				List<List<double>> list16 = RankerTuningUtils.BucketedStaticWeightsRoll(list15);
				string text9 = null;
				switch (value13.FeatureType)
				{
				case TunableFeatureTypes.BucketedStaticFeature:
					text9 = "BucketedStatic";
					break;
				case TunableFeatureTypes.SocialDistance:
					text9 = "SocialDistance";
					break;
				}
				XElement xElement18 = null;
				if (value13.FeatureType == TunableFeatureTypes.SocialDistance)
				{
					xElement18 = new XElement(text9, new XAttribute("name", value13.FeatureName));
				}
				else
				{
					RankerTuningUtils.UIntIfPossible(value13.DefaultValue, out var uintValue2);
					xElement18 = new XElement(text9, new XAttribute("name", value13.FeatureName), new XAttribute("propertyName", value13.ManagedPropertyName), new XAttribute("default", uintValue2));
				}
				if (value13.OptionalAttributes.Count > 0)
				{
					foreach (KeyValuePair<string, string> optionalAttribute2 in value13.OptionalAttributes)
					{
						XAttribute content5 = new XAttribute(optionalAttribute2.Key, optionalAttribute2.Value);
						xElement18.Add(content5);
					}
				}
				for (int num15 = 0; num15 < value13.PermissibleValues.Count; num15++)
				{
					XElement xElement19 = new XElement("Bucket", new XAttribute("name", value13.BucketNames[num15]), new XAttribute("value", value13.PermissibleValues[num15]));
					XElement xElement20 = new XElement("HiddenNodesAdds");
					for (int num16 = 0; num16 < num; num16++)
					{
						XElement xElement21 = new XElement("Add");
						xElement21.Value = list16[num15][num16].ToString();
						xElement20.Add(xElement21);
					}
					xElement19.Add(xElement20);
					xElement18.Add(xElement19);
				}
				xElement10.Add(xElement18);
			}
		}
		foreach (Dictionary<string, DynamicFeature> value14 in dictionary9.Values)
		{
			foreach (DynamicFeature value15 in value14.Values)
			{
				value15.ThrowExceptionIfInValid();
				XElement xElement22 = null;
				if (value15.OptionalAttributes.ContainsKey("Proximity"))
				{
					xElement22 = new XElement("MinSpan", new XAttribute("name", value15.FeatureName), new XAttribute("propertyName", value15.ManagedPropertyName), new XAttribute("default", 0), new XAttribute("maxMinSpan", value15.FeatureParameters[1]), new XAttribute("isExact", value15.FeatureParameters[2]), new XAttribute("isDiscounted", value15.FeatureParameters[3]));
					xElement22.Add(new XAttribute("proximity", value15.OptionalAttributes["Proximity"]));
					if (string.Compare(value15.OptionalAttributes["Proximity"], "firstocc") == 0)
					{
						double d = RankerTuningUtils.InvSigmoid(value15.FeatureParameters[0]);
						XElement content6 = new XElement("Transform2", new XAttribute("type", "InvRational"), new XAttribute("k", Math.Exp(d)));
						xElement22.Add(content6);
					}
				}
				else
				{
					xElement22 = new XElement("MinSpan", new XAttribute("name", value15.FeatureName), new XAttribute("propertyName", value15.ManagedPropertyName), new XAttribute("default", value15.FeatureParameters[0]), new XAttribute("maxMinSpan", value15.FeatureParameters[1]), new XAttribute("isExact", value15.FeatureParameters[2]), new XAttribute("isDiscounted", value15.FeatureParameters[3]));
				}
				if (value15.NormalizationParameters != null)
				{
					XElement content7 = new XElement("Normalize", new XAttribute("SDev", value15.NormalizationParameters[1]), new XAttribute("Mean", value15.NormalizationParameters[0]));
					xElement22.Add(content7);
				}
				xElement22.Add(value15.Transform.GetTransformElementXML());
				XElement xElement23 = new XElement("Layer1Weights");
				for (int num17 = 0; num17 < num; num17++)
				{
					XElement xElement24 = new XElement("Weight");
					xElement24.Value = value15.FeatureWeights[num17].ToString();
					xElement23.Add(xElement24);
				}
				xElement22.Add(xElement23);
				xElement10.Add(xElement22);
			}
		}
		foreach (DynamicFeature value16 in dictionary10.Values)
		{
			value16.ThrowExceptionIfInValid();
			XElement xElement25 = new XElement("Dynamic", new XAttribute("name", value16.FeatureName), new XAttribute("propertyName", value16.ManagedPropertyName), new XAttribute("default", value16.FeatureParameters[0]), new XAttribute("property", value16.OptionalAttributes["Property"]));
			xElement25.Add(value16.Transform.GetTransformElementXML());
			if (value16.NormalizationParameters != null)
			{
				XElement content8 = new XElement("Normalize", new XAttribute("SDev", value16.NormalizationParameters[1]), new XAttribute("Mean", value16.NormalizationParameters[0]));
				xElement25.Add(content8);
			}
			XElement xElement26 = new XElement("Layer1Weights");
			for (int num18 = 0; num18 < num; num18++)
			{
				XElement xElement27 = new XElement("Weight");
				xElement27.Value = value16.FeatureWeights[num18].ToString();
				xElement26.Add(xElement27);
			}
			xElement25.Add(xElement26);
			xElement10.Add(xElement25);
		}
		xElement2.Add(xElement10);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.ProhibitDtd = true;
		XmlReaderSettings settings = xmlReaderSettings;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		using XmlReader reader = XmlReader.Create(new StringReader(xElement2.ToString()), settings);
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	private static List<XAttribute> GetOptionalAttributesForInput(XElement xe)
	{
		List<XAttribute> list = new List<XAttribute>();
		foreach (XAttribute item in xe.Attributes())
		{
			string localName = item.Name.LocalName;
			string value = item.Value;
			if (!string.IsNullOrEmpty(localName) && !string.IsNullOrEmpty(value))
			{
				switch (localName)
				{
				case "feature":
				case "pid":
				case "type":
				case "default":
				case "fireOnCategory":
				case "categoryName":
				case "pinned":
				case "normalization":
				case "layer":
				case "output":
				case "min":
				case "max":
					continue;
				}
				list.Add(new XAttribute(localName, value));
			}
		}
		return list;
	}
}
