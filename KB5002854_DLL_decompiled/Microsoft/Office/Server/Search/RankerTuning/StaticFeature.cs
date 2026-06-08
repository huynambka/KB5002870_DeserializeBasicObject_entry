using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
public class StaticFeature
{
	public int PID;

	public string ManagedPropertyName;

	public double DefaultValue;

	public TunableFeatureTypes FeatureType;

	public List<int> PermissibleValues;

	public List<string> BucketNames;

	public List<int> ValuesToTuneIndices;

	public List<List<double>> FeatureWeights;

	public Transformation Transform;

	public List<double> NormalizationParameters;

	public Dictionary<string, string> OptionalAttributes;

	public string FeatureName => FeatureNameFromPropertyName(ManagedPropertyName, FeatureType);

	public string BucketFeatureName(int b)
	{
		for (int i = 0; i < PermissibleValues.Count; i++)
		{
			if (PermissibleValues[i] == b)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
				{
					FeatureName,
					BucketNames[i]
				});
			}
		}
		return null;
	}

	public StaticFeature()
	{
		PID = int.MinValue;
		ManagedPropertyName = null;
		DefaultValue = -2147483648.0;
		FeatureType = TunableFeatureTypes.UnknownGeneric;
		PermissibleValues = null;
		BucketNames = null;
		FeatureWeights = null;
		Transform = new Transformation();
		NormalizationParameters = null;
	}

	public StaticFeature(int pId, string name, double defaultVal)
		: this(pId, name, defaultVal, TunableFeatureTypes.GenericStatic, Transformation.TransformationTypes.Saturating, new List<double> { 1.0 }, null, null, null, new List<List<double>>
		{
			new List<double> { double.Epsilon }
		})
	{
	}

	public StaticFeature(int pId, string name, double defaultVal, Transformation.TransformationTypes transformType, List<double> transformParameters, List<List<double>> ftrWeights)
		: this(pId, name, defaultVal, TunableFeatureTypes.GenericStatic, transformType, transformParameters, null, null, null, ftrWeights)
	{
	}

	public StaticFeature(int pId, string name, double defaultVal, TunableFeatureTypes featureType, Transformation.TransformationTypes transformType, List<double> transformParameters, List<int> permissibleVals, List<string> bucketNames, List<int> ValsToTune, List<List<double>> ftrWeights)
	{
		PID = pId;
		ManagedPropertyName = name;
		DefaultValue = defaultVal;
		FeatureType = featureType;
		PermissibleValues = permissibleVals;
		BucketNames = bucketNames;
		Transform = new Transformation(transformType, transformParameters);
		FeatureWeights = ftrWeights;
		if (featureType == TunableFeatureTypes.BucketedStaticFeature || featureType == TunableFeatureTypes.SocialDistance)
		{
			ValuesToTuneIndices = new List<int>();
			if (ValsToTune != null)
			{
				for (int i = 0; i < PermissibleValues.Count; i++)
				{
					if (ValsToTune.Contains(PermissibleValues[i]))
					{
						ValuesToTuneIndices.Add(i);
					}
				}
			}
		}
		else
		{
			ValuesToTuneIndices = null;
		}
		NormalizationParameters = null;
		OptionalAttributes = new Dictionary<string, string>();
		ThrowExceptionIfInValid();
	}

	public void ThrowExceptionIfInValid()
	{
		switch (FeatureType)
		{
		case TunableFeatureTypes.UnknownGeneric:
		case TunableFeatureTypes.BM25FStream:
		case TunableFeatureTypes.Proximity:
			throw new Exception($"Static feature not initialised correctly: PID={PID}, FriendlyName={ManagedPropertyName}");
		case TunableFeatureTypes.GenericStatic:
			if (FeatureWeights.Count > 1)
			{
				throw new Exception($"Static feature in a linear model can have only one weight: PID={PID}, FriendlyName={ManagedPropertyName}");
			}
			break;
		case TunableFeatureTypes.BucketedStaticFeature:
		{
			string message2 = $"Bucketed static feature has inconsistent number of permissible values, names and weights: PID={PID}, FriendlyName={ManagedPropertyName}";
			if (PermissibleValues.Count != BucketNames.Count || FeatureWeights.Count != PermissibleValues.Count || ValuesToTuneIndices == null)
			{
				throw new Exception(message2);
			}
			HashSet<int> hashSet = new HashSet<int>();
			for (int j = 0; j < PermissibleValues.Count; j++)
			{
				if (hashSet.Contains(PermissibleValues[j]))
				{
					throw new Exception($"Bucketed static feature given duplicate values: PID={PID}, FriendlyName={ManagedPropertyName}");
				}
				hashSet.Add(PermissibleValues[j]);
			}
			break;
		}
		case TunableFeatureTypes.SocialDistance:
		{
			if (PermissibleValues.Count != BucketNames.Count || PermissibleValues.Count != FeatureWeights.Count || ValuesToTuneIndices == null)
			{
				throw new Exception("SocialDistance feature has inconsistent number of permissible values, names and weights");
			}
			string message = "SocialDistance feature can only take on three values: 0, 1 or 2";
			if (PermissibleValues.Count > 3 || FeatureWeights.Count > 3)
			{
				throw new Exception(message);
			}
			for (int i = 0; i < PermissibleValues.Count; i++)
			{
				if (PermissibleValues[i] != 0 && PermissibleValues[i] != 1 && PermissibleValues[i] != 2)
				{
					throw new Exception(message);
				}
			}
			break;
		}
		}
		try
		{
			Transform.ThrowExceptionIfInValid();
		}
		catch (Exception ex)
		{
			throw new Exception($"Transform for Static feature not initialised correctly: PID={PID}, FriendlyName={ManagedPropertyName}\n   {ex.Message}");
		}
	}

	public XElement GetCrankLayerParamsXML(bool toTune)
	{
		return Transform.GetCrankLayerParamsXML(toTune);
	}

	public string GetCrankLayerTypeString()
	{
		return Transform.GetCrankLayerTypeString();
	}

	private static StaticFeature CreateStaticFeatureFromRankerXMLNode(XmlNode rankingFeatureXML, Dictionary<string, int> friendlyNameToPid, double defDefaultVal)
	{
		int pid = int.MinValue;
		string text = null;
		double defaultVal = defDefaultVal;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (XmlAttribute attribute in rankingFeatureXML.Attributes)
		{
			string text2 = attribute.Name.Trim();
			switch (text2.ToLower())
			{
			case "pid":
			{
				if (int.TryParse(attribute.Value, out var result))
				{
					pid = result;
				}
				break;
			}
			case "default":
			{
				if (double.TryParse(attribute.Value, out var result2))
				{
					defaultVal = result2;
				}
				break;
			}
			case "propertyname":
			{
				text = attribute.Value;
				if (friendlyNameToPid.TryGetValue(text, out var value))
				{
					pid = value;
				}
				break;
			}
			default:
				dictionary.Add(text2, attribute.Value);
				break;
			case "name":
				break;
			}
		}
		if (pid == int.MinValue && text != null && text == RankerTuningConstants.SocialDistanceFriendlyName)
		{
			pid = RankerTuningConstants.SocialDistancePID;
		}
		else if (string.IsNullOrEmpty(text))
		{
			text = (from KeyValuePair<string, int> mP in friendlyNameToPid
				where mP.Value.Equals(pid)
				select mP.Key).First();
		}
		StaticFeature staticFeature = new StaticFeature(pid, text, defaultVal);
		staticFeature.OptionalAttributes = dictionary;
		return staticFeature;
	}

	public static StaticFeature CreateGenericStaticFromRankerXMLNode(XmlNode rankingFeatureXML, Dictionary<string, int> friendlyNameToPid)
	{
		StaticFeature staticFeature = CreateStaticFeatureFromRankerXMLNode(rankingFeatureXML, friendlyNameToPid, 0.0);
		staticFeature.FeatureType = TunableFeatureTypes.GenericStatic;
		double result = double.Epsilon;
		staticFeature.Transform = Transformation.FromRankingFeature(rankingFeatureXML);
		staticFeature.FeatureWeights = new List<List<double>>();
		foreach (XmlNode childNode in rankingFeatureXML.ChildNodes)
		{
			if (XmlUtils.XmlNodeHasName(childNode, "Layer1Weights"))
			{
				staticFeature.FeatureWeights.Add(new List<double>());
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (XmlUtils.XmlNodeHasName(childNode2, "Weight"))
					{
						if (double.TryParse(childNode2.InnerText, out result))
						{
							staticFeature.FeatureWeights[0].Add(result);
						}
						else
						{
							staticFeature.FeatureWeights[0].Add(double.Epsilon);
						}
					}
				}
			}
			else
			{
				if (!XmlUtils.XmlNodeHasName(childNode, "Normalize"))
				{
					continue;
				}
				staticFeature.NormalizationParameters = new List<double>(2) { 0.0, 1.0 };
				if (childNode.Attributes != null)
				{
					if (childNode.Attributes.GetNamedItem("Mean") != null && double.TryParse(childNode.Attributes.GetNamedItem("Mean").Value, out var result2))
					{
						staticFeature.NormalizationParameters[0] = result2;
					}
					if (childNode.Attributes.GetNamedItem("SDev") != null && double.TryParse(childNode.Attributes.GetNamedItem("SDev").Value, out result2))
					{
						staticFeature.NormalizationParameters[1] = result2;
					}
				}
			}
		}
		staticFeature.ThrowExceptionIfInValid();
		return staticFeature;
	}

	private static void SetDetailsForCategoricalFeature(XmlNode rankingFeatureXML, StaticFeature staticFeature)
	{
		List<int> list = new List<int>();
		List<string> list2 = new List<string>();
		List<List<double>> list3 = new List<List<double>>();
		int num = 0;
		foreach (XmlNode childNode in rankingFeatureXML.ChildNodes)
		{
			if (!XmlUtils.XmlNodeHasName(childNode, "Bucket"))
			{
				continue;
			}
			string text = null;
			int item = 0;
			foreach (XmlAttribute attribute in childNode.Attributes)
			{
				int result;
				if (attribute.Name.Trim().ToLower() == "name")
				{
					text = attribute.Value;
				}
				else if (attribute.Name.Trim().ToLower() == "value" && int.TryParse(attribute.Value, out result))
				{
					item = result;
				}
			}
			if (text == null)
			{
				text = item.ToString();
			}
			list.Add(item);
			list2.Add(text);
			List<double> list4 = new List<double>();
			double result2 = double.Epsilon;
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
						if (double.TryParse(childNode3.InnerText, out result2))
						{
							list4.Add(result2);
						}
						else
						{
							list4.Add(double.Epsilon);
						}
					}
				}
			}
			num = list4.Count;
			list3.Add(list4);
		}
		if (list.Count > 0)
		{
			staticFeature.Transform.Type = Transformation.TransformationTypes.DoNothing;
			staticFeature.Transform.Parameters = null;
			staticFeature.PermissibleValues = list;
			staticFeature.BucketNames = list2;
			staticFeature.FeatureWeights = RankerTuningUtils.BucketedStaticWeightsUnroll(list3);
			staticFeature.ValuesToTuneIndices = new List<int>();
			if (num > 1)
			{
				List<double> list5 = new List<double>(2);
				list5.Add(0.0);
				list5.Add(1.0);
				RankerTuningUtils.GetMeanStdDevFromMinMax(list5, out var mean, out var std_dev);
				staticFeature.NormalizationParameters = new List<double>(2) { mean, std_dev };
			}
		}
	}

	public static StaticFeature CreateBucketedStaticFromRankerXMLNode(XmlNode rankingFeatureXML, Dictionary<string, int> friendlyNameToPid)
	{
		StaticFeature staticFeature = CreateStaticFeatureFromRankerXMLNode(rankingFeatureXML, friendlyNameToPid, 0.0);
		staticFeature.FeatureType = TunableFeatureTypes.BucketedStaticFeature;
		SetDetailsForCategoricalFeature(rankingFeatureXML, staticFeature);
		staticFeature.ThrowExceptionIfInValid();
		return staticFeature;
	}

	public static StaticFeature CreateSocialDistanceFromRankerXMLNode(XmlNode rankingFeatureXML, Dictionary<string, int> friendlyNameToPid)
	{
		StaticFeature staticFeature = CreateStaticFeatureFromRankerXMLNode(rankingFeatureXML, friendlyNameToPid, 0.0);
		staticFeature.FeatureType = TunableFeatureTypes.SocialDistance;
		SetDetailsForCategoricalFeature(rankingFeatureXML, staticFeature);
		staticFeature.ThrowExceptionIfInValid();
		return staticFeature;
	}

	public static bool IsCategoricalStaticFeature(StaticFeature thisStaticFeature)
	{
		if (thisStaticFeature.FeatureType != TunableFeatureTypes.BucketedStaticFeature)
		{
			return thisStaticFeature.FeatureType == TunableFeatureTypes.SocialDistance;
		}
		return true;
	}

	private static string FeatureNameFromPropertyName(string managedPropertyName, TunableFeatureTypes featureType)
	{
		return managedPropertyName;
	}

	private static string PropertyNameFromFeatureName(string featureName, TunableFeatureTypes featureType)
	{
		return featureName;
	}
}
