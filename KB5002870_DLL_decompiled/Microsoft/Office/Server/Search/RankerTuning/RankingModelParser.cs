using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class RankingModelParser
{
	private XmlDocument _origRankerXML;

	private Guid _originalModelID;

	private string _modelName;

	private string _modelDescription;

	private bool _restrictToLinear;

	private XmlNamespaceManager _nameSpaceManager;

	private SingleStageRanker _firstStage;

	private SingleStageRanker _secondStage;

	internal int NumStagesInRanker
	{
		get
		{
			if (_secondStage == null)
			{
				if (_firstStage != null)
				{
					return 1;
				}
				return 0;
			}
			return 2;
		}
	}

	internal bool HasManuallyTunableModel
	{
		get
		{
			if (NumStagesInRanker == 1)
			{
				return NumLayersInStage(1) == 1;
			}
			if (NumLayersInStage(1) != 1)
			{
				return NumLayersInStage(2) == 1;
			}
			return true;
		}
	}

	internal SingleStageRanker ManuallyTunableComponent
	{
		get
		{
			SingleStageRanker singleStageRanker = null;
			if (NumStagesInRanker == 1 || NumLayersInStage(2) > 1)
			{
				return _firstStage;
			}
			return _secondStage;
		}
	}

	internal SingleStageRanker TargetComponent
	{
		get
		{
			if (!_restrictToLinear && _secondStage != null)
			{
				return _secondStage;
			}
			return ManuallyTunableComponent;
		}
	}

	internal XmlNamespaceManager NameSpaceManager => _nameSpaceManager;

	internal RankingModelParser(string rankerXML, Dictionary<string, int> friendlyNameToPid, bool restrictToLinear)
	{
		_firstStage = null;
		_secondStage = null;
		_origRankerXML = new XmlDocument();
		_origRankerXML.PreserveWhitespace = true;
		XmlReaderSettings settings = new XmlReaderSettings
		{
			CloseInput = true,
			XmlResolver = null,
			ProhibitDtd = true
		};
		using (XmlReader reader = XmlReader.Create(new StringReader(rankerXML), settings))
		{
			_origRankerXML.Load(reader);
		}
		_nameSpaceManager = new XmlNamespaceManager(_origRankerXML.NameTable);
		_nameSpaceManager.AddNamespace("rm", "urn:Microsoft.Search.Ranking.Model.2NN");
		XmlElement documentElement = _origRankerXML.DocumentElement;
		if (!Guid.TryParse(documentElement.GetAttribute("id"), out _originalModelID))
		{
			throw new InvalidDataException();
		}
		_modelName = documentElement.GetAttribute("name");
		_modelDescription = documentElement.GetAttribute("description");
		XmlNodeList xmlNodeList = documentElement.SelectNodes("descendant::rm:RankingModel2NN", _nameSpaceManager);
		_firstStage = new SingleStageRanker(xmlNodeList.Item(0).OuterXml, _nameSpaceManager, friendlyNameToPid);
		if (xmlNodeList.Count == 2)
		{
			_secondStage = new SingleStageRanker(xmlNodeList.Item(1).OuterXml, _nameSpaceManager, friendlyNameToPid);
		}
		_restrictToLinear = restrictToLinear;
		if (_restrictToLinear && !HasManuallyTunableModel)
		{
			throw new NoLinearStageException(_originalModelID);
		}
	}

	internal int NumLayersInStage(int stage)
	{
		switch (stage)
		{
		case 1:
			if (_firstStage == null)
			{
				return 0;
			}
			return _firstStage.NumLayers;
		case 2:
			if (_secondStage == null)
			{
				return 0;
			}
			return _secondStage.NumLayers;
		default:
			return 0;
		}
	}

	internal List<StaticFeature> TunableStaticFeaturesInModel(Dictionary<int, string> allManagedProperties)
	{
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return new List<StaticFeature>();
		}
		return TargetComponent.TunableStaticFeaturesInModel(allManagedProperties);
	}

	internal List<DynamicFeature> TunableDynamicFeaturesInModel(Dictionary<int, string> allManagedProperties)
	{
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return new List<DynamicFeature>();
		}
		return TargetComponent.TunableDynamicFeaturesInModel(allManagedProperties);
	}

	internal string AddGenericStaticFeatureToModel(StaticFeature thisStaticFeature)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.AddGenericStaticFeatureToModel(thisStaticFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string UpdateGenericStaticFeature(StaticFeature thisStaticFeature)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.UpdateGenericStaticFeature(thisStaticFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string DeleteGenericStaticFeature(StaticFeature thisStaticFeature)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.DeleteGenericStaticFeature(thisStaticFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string AddCategoricalFeatureToModel(StaticFeature thisStaticFeature)
	{
		if (_restrictToLinear)
		{
			foreach (List<double> featureWeight in thisStaticFeature.FeatureWeights)
			{
				_ = featureWeight;
			}
		}
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.AddCategoricalFeatureToModel(thisStaticFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string UpdateCategoricalFeature(StaticFeature thisStaticFeature)
	{
		if (_restrictToLinear)
		{
			foreach (List<double> featureWeight in thisStaticFeature.FeatureWeights)
			{
				_ = featureWeight;
			}
		}
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.UpdateCategoricalFeature(thisStaticFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string DeleteCategoricalFeature(StaticFeature thisStaticFeature)
	{
		if (_restrictToLinear)
		{
			foreach (List<double> featureWeight in thisStaticFeature.FeatureWeights)
			{
				_ = featureWeight;
			}
		}
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.DeleteCategoricalFeature(thisStaticFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string AddStreamToBM25F(DynamicFeature thisBm25fStream)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.AddStreamToBM25F(thisBm25fStream);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string AddProximityForStream(DynamicFeature thisDynamicFeature)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.AddProximityForStream(thisDynamicFeature);
		if (targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string UpdateStreamInBM25F(DynamicFeature thisBm25fStream)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.UpdateStreamInBM25F(thisBm25fStream);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string UpdateBM25FFeature(List<double> newWeights, List<double> newNormalisationParameters)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.UpdateBM25FFeature(newWeights, newNormalisationParameters);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string UpdateProximityFeature(DynamicFeature thisDynamicFeature)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.UpdateProximityFeature(thisDynamicFeature);
		if (targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string DeleteBM25FStream(DynamicFeature thisStream)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.DeleteBM25FStream(thisStream);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string DeleteProximityFeature(DynamicFeature thisDynamicFeature)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.DeleteProximityFeature(thisDynamicFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string AddGenericDynamicFeatureToModel(DynamicFeature thisDynamicFeature)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.AddGenericDynamicFeatureToModel(thisDynamicFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string UpdateGenericDynamicFeature(DynamicFeature thisDynamicFeature)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.UpdateGenericDynamicFeature(thisDynamicFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string DeleteGenericDynamicFeature(DynamicFeature thisDynamicFeature)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.DeleteGenericDynamicFeature(thisDynamicFeature);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string UpdateSecondLayerParameters(List<double> Weights, List<double> Thresholds)
	{
		_ = _restrictToLinear;
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		string efficientFirstStage = targetComponent.UpdateSecondLayerParameters(Weights, Thresholds);
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(_originalModelID, _modelName, _modelDescription, efficientFirstStage, null);
	}

	internal string NewTunableModelFromRanker(Guid newModelID)
	{
		SingleStageRanker targetComponent = TargetComponent;
		if (targetComponent == null)
		{
			return null;
		}
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.ProhibitDtd = true;
		XmlReaderSettings settings = xmlReaderSettings;
		string rankerXMLString = targetComponent.RankerXMLString;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		using (XmlReader reader = XmlReader.Create(new StringReader(rankerXMLString.Replace("xmlns=\"urn:Microsoft.Search.Ranking.Model.2NN\"", "")), settings))
		{
			xmlDocument.Load(reader);
		}
		xmlDocument.DocumentElement.Attributes.GetNamedItem("id").Value = Guid.NewGuid().ToString();
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent;
			SingleStageRanker singleStageRanker2 = targetComponent.CreateFirstStageClone(_nameSpaceManager);
			singleStageRanker.AddSecondStageAttributes();
			return MakeTwoStageModelString(newModelID, newModelID.ToString(), newModelID.ToString(), singleStageRanker2.RankerXMLString, xmlDocument.OuterXml);
		}
		if (targetComponent.HasProximity && targetComponent.NumLayers == 2)
		{
			SingleStageRanker singleStageRanker3 = targetComponent;
			singleStageRanker3.AddSecondStageAttributes();
			XmlDocument xmlDocument2 = new XmlDocument();
			xmlDocument2.PreserveWhitespace = true;
			using (XmlReader reader2 = XmlReader.Create(new StringReader(_firstStage.RankerXMLString.Replace("xmlns=\"urn:Microsoft.Search.Ranking.Model.2NN\"", "")), settings))
			{
				xmlDocument2.Load(reader2);
			}
			xmlDocument2.DocumentElement.Attributes.GetNamedItem("id").Value = Guid.NewGuid().ToString();
			return MakeTwoStageModelString(newModelID, newModelID.ToString(), newModelID.ToString(), xmlDocument2.OuterXml, xmlDocument.OuterXml);
		}
		return MakeTwoStageModelString(newModelID, newModelID.ToString(), newModelID.ToString(), xmlDocument.OuterXml, null);
	}

	internal XElement ToCrankRanker(Dictionary<int, string> allManagedProperties, TunableRankingModel modelTuningDetails)
	{
		if (_restrictToLinear && !HasManuallyTunableModel)
		{
			return null;
		}
		SingleStageRanker targetComponent = TargetComponent;
		return targetComponent.ToCrankRanker(allManagedProperties, modelTuningDetails);
	}

	internal static string UpdateRankingModelNameAndDescription(string internalModelXML, string rankingModelName, string rankingModelDescription)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.ProhibitDtd = true;
		XmlReaderSettings settings = xmlReaderSettings;
		using (XmlReader reader = XmlReader.Create(new StringReader(internalModelXML), settings))
		{
			xmlDocument.Load(reader);
		}
		if (xmlDocument.DocumentElement.Attributes.GetNamedItem("name") != null)
		{
			xmlDocument.DocumentElement.SetAttribute("name", rankingModelName);
		}
		if (xmlDocument.DocumentElement.Attributes.GetNamedItem("description") != null)
		{
			xmlDocument.DocumentElement.SetAttribute("description", rankingModelDescription);
		}
		return xmlDocument.OuterXml;
	}

	internal static string CreateModelFromFeatures(Guid newModelId, string newModelName, string newModelDescription, List<StaticFeature> allStaticFeatures, List<DynamicFeature> allDynamicFeatures, List<double> secondLayerWeights, List<double> secondLayerThresholds, double defaultWeight)
	{
		bool flag = secondLayerWeights.Count == secondLayerThresholds.Count;
		int num = secondLayerWeights.Count;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (StaticFeature allStaticFeature in allStaticFeatures)
		{
			if (!dictionary.ContainsKey(allStaticFeature.ManagedPropertyName))
			{
				dictionary.Add(allStaticFeature.ManagedPropertyName, allStaticFeature.PID);
			}
			if (StaticFeature.IsCategoricalStaticFeature(allStaticFeature))
			{
				for (int i = 0; i < allStaticFeature.FeatureWeights.Count; i++)
				{
					flag = flag && allStaticFeature.FeatureWeights[i].Count == num;
				}
			}
			else if (allStaticFeature.FeatureType == TunableFeatureTypes.GenericStatic)
			{
				flag = flag && allStaticFeature.FeatureWeights[0].Count == num;
			}
		}
		foreach (DynamicFeature allDynamicFeature in allDynamicFeatures)
		{
			if (!dictionary.ContainsKey(allDynamicFeature.ManagedPropertyName))
			{
				dictionary.Add(allDynamicFeature.ManagedPropertyName, allDynamicFeature.PID);
			}
			flag = flag && allDynamicFeature.FeatureWeights.Count == num;
		}
		bool flag2 = false;
		List<double> list = new List<double>();
		for (int j = 0; j < allDynamicFeatures.Count; j++)
		{
			if (allDynamicFeatures[j].FeatureType != TunableFeatureTypes.BM25FStream)
			{
				continue;
			}
			if (flag)
			{
				if (!flag2)
				{
					list = allDynamicFeatures[j].FeatureWeights;
				}
				else
				{
					for (int k = 0; k < num; k++)
					{
						if (Math.Abs(list[k] - allDynamicFeatures[j].FeatureWeights[k]) > 0.0001)
						{
							flag = false;
						}
					}
				}
			}
			flag2 = true;
		}
		bool restrictToLinear = false;
		if (!flag)
		{
			restrictToLinear = true;
			num = 1;
			List<double> list2 = new List<double>();
			list2.Add(defaultWeight);
			secondLayerWeights = list2;
			List<double> list3 = new List<double>();
			list3.Add(0.0);
			secondLayerThresholds = list3;
			List<double> list4 = new List<double>();
			list4.Add(defaultWeight);
			list = list4;
		}
		Guid guid = Guid.NewGuid();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<RankingModel2NN id=\"{0}\">\r\n            <HiddenNodes count=\"{1}\">\r\n      <Thresholds>", guid, num);
		for (int l = 0; l < num; l++)
		{
			stringBuilder.AppendFormat("<Threshold>{0}</Threshold>\n", secondLayerThresholds[l]);
		}
		stringBuilder.AppendLine("</Thresholds>\n<Layer2Weights>");
		for (int m = 0; m < num; m++)
		{
			stringBuilder.AppendFormat("<Weight>{0}</Weight>\n", secondLayerWeights[m]);
		}
		stringBuilder.AppendLine("</Layer2Weights>\n</HiddenNodes>\n<RankingFeatures>");
		if (flag2)
		{
			stringBuilder.AppendLine("<BM25Main name=\"ContentRank\" k1=\"1.0000000000\">\r\n        <Layer1Weights>");
			for (int n = 0; n < num; n++)
			{
				stringBuilder.AppendFormat("<Weight>{0}</Weight>\n", list[n]);
			}
			stringBuilder.AppendLine("</Layer1Weights>\n<Properties>\n</Properties>\n</BM25Main>\n</RankingFeatures>\n</RankingModel2NN>");
		}
		else
		{
			stringBuilder.AppendLine("</RankingFeatures>\n</RankingModel2NN>");
		}
		string efficientFirstStage = stringBuilder.ToString();
		RankingModelParser rankingModelParser = new RankingModelParser(MakeTwoStageModelString(newModelId, newModelName, newModelDescription, efficientFirstStage, null), dictionary, restrictToLinear);
		SingleStageRanker targetComponent = rankingModelParser.TargetComponent;
		foreach (DynamicFeature allDynamicFeature2 in allDynamicFeatures)
		{
			switch (allDynamicFeature2.FeatureType)
			{
			case TunableFeatureTypes.BM25FStream:
				targetComponent.AddStreamToBM25F(allDynamicFeature2);
				break;
			case TunableFeatureTypes.Proximity:
				targetComponent.AddProximityForStream(allDynamicFeature2);
				break;
			}
		}
		foreach (StaticFeature allStaticFeature2 in allStaticFeatures)
		{
			if (StaticFeature.IsCategoricalStaticFeature(allStaticFeature2))
			{
				targetComponent.AddCategoricalFeatureToModel(allStaticFeature2);
			}
			else
			{
				targetComponent.AddGenericStaticFeatureToModel(allStaticFeature2);
			}
		}
		if (targetComponent.HasProximity && targetComponent.NumLayers == 1)
		{
			SingleStageRanker singleStageRanker = targetComponent.CreateFirstStageClone(rankingModelParser.NameSpaceManager);
			targetComponent.AddSecondStageAttributes();
			return MakeTwoStageModelString(newModelId, newModelName, newModelDescription, singleStageRanker.RankerXMLString, targetComponent.RankerXMLString);
		}
		return MakeTwoStageModelString(newModelId, newModelName, newModelDescription, targetComponent.RankerXMLString, null);
	}

	private static string MakeTwoStageModelString(Guid modelId, string modelName, string modelDescription, string efficientFirstStage, string possiblyInefficientSecondStage)
	{
		if (possiblyInefficientSecondStage == null)
		{
			return $"<?xml version=\"1.0\"?> \r\n <RankingModel2Stage id=\"{modelId}\" name=\"{modelName}\" description=\"{modelDescription}\" xmlns=\"urn:Microsoft.Search.Ranking.Model.2NN\">\r\n    {efficientFirstStage}    \r\n</RankingModel2Stage>";
		}
		return $"<?xml version=\"1.0\"?> \r\n <RankingModel2Stage id=\"{modelId}\" name=\"{modelName}\" description=\"{modelDescription}\" xmlns=\"urn:Microsoft.Search.Ranking.Model.2NN\">\r\n    {efficientFirstStage}\r\n    {possiblyInefficientSecondStage}\r\n</RankingModel2Stage>";
	}

	internal static string ModelFromCrankRanker(XElement crankRanker, Guid newModelId, List<StaticFeature> knownStaticFeatures, List<DynamicFeature> knownDynamicFeatures)
	{
		XmlDocument xmlDocument = SingleStageRanker.SingleStageRankerXMLFromCrankRanker(crankRanker, knownStaticFeatures, knownDynamicFeatures);
		if (xmlDocument == null)
		{
			return null;
		}
		return MakeTwoStageModelString(newModelId, newModelId.ToString(), newModelId.ToString(), xmlDocument.OuterXml, null);
	}
}
