using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
public class DynamicFeature
{
	public int PID;

	public string ManagedPropertyName;

	public TunableFeatureTypes FeatureType;

	public List<double> FeatureWeights;

	public Transformation Transform;

	public List<double> NormalizationParameters;

	public Dictionary<string, string> OptionalAttributes;

	public List<double> FeatureParameters;

	public string FeatureName
	{
		get
		{
			switch (FeatureType)
			{
			case TunableFeatureTypes.BM25FStream:
			case TunableFeatureTypes.GenericDynamic:
				return FeatureNameFromPropertyName(ManagedPropertyName, FeatureType);
			case TunableFeatureTypes.Proximity:
			{
				string text = FeatureNameFromPropertyName(ManagedPropertyName, FeatureType);
				if (OptionalAttributes.Count == 0)
				{
					if (FeatureParameters.Count > 2 && FeatureParameters[2] == 1.0)
					{
						text += "Exact";
					}
					if (FeatureParameters.Count > 3 && FeatureParameters[3] == 1.0)
					{
						text += "Discounted";
					}
				}
				else
				{
					switch (OptionalAttributes["Proximity"])
					{
					case "complete":
						text += "Complete";
						break;
					case "perfect":
						text += "Perfect";
						break;
					case "firstocc":
						text += "FirstOcc";
						break;
					}
				}
				return text;
			}
			default:
				throw new Exception($"Invalid dynamic feature type, PID={PID}, FriendlyName={ManagedPropertyName}");
			}
		}
	}

	public string RanklogProximityType
	{
		get
		{
			if (FeatureType != TunableFeatureTypes.Proximity)
			{
				return null;
			}
			if (OptionalAttributes.ContainsKey("Proximity"))
			{
				return OptionalAttributes["Proximity"];
			}
			if (FeatureParameters.Count < 3 || FeatureParameters.Count > 4)
			{
				return null;
			}
			if (FeatureParameters[2] == 0.0 && FeatureParameters[3] == 0.0)
			{
				return "default";
			}
			if (FeatureParameters[2] == 1.0 && FeatureParameters[3] == 0.0)
			{
				return "exact";
			}
			if (FeatureParameters[2] == 0.0 && FeatureParameters[3] == 1.0)
			{
				return "discounted";
			}
			if (FeatureParameters[2] == 1.0 && FeatureParameters[3] == 1.0)
			{
				return "exact_discounted";
			}
			return null;
		}
	}

	public DynamicFeature()
	{
		PID = int.MinValue;
		ManagedPropertyName = null;
		FeatureType = TunableFeatureTypes.UnknownGeneric;
		FeatureWeights = new List<double> { 0.0 };
		Transform = new Transformation();
		FeatureParameters = null;
		NormalizationParameters = null;
	}

	public DynamicFeature(int pId, string name, double streamWeight, double lengthNorm)
		: this(pId, name, new List<double> { 0.0 }, streamWeight, lengthNorm)
	{
	}

	public DynamicFeature(int pId, string name, List<double> featureWeights, double streamWeight, double lengthNorm)
	{
		PID = pId;
		ManagedPropertyName = name;
		FeatureType = TunableFeatureTypes.BM25FStream;
		FeatureWeights = featureWeights;
		Transform = new Transformation();
		FeatureParameters = new List<double> { streamWeight, lengthNorm };
		ThrowExceptionIfInValid();
	}

	public DynamicFeature(int pId, string name, List<double> featureWeights, List<double> featureParams, TunableFeatureTypes featureType, Transformation.TransformationTypes transformType, List<double> transformParameters)
	{
		PID = pId;
		ManagedPropertyName = name;
		FeatureType = featureType;
		FeatureWeights = featureWeights;
		Transform = new Transformation(transformType, transformParameters);
		FeatureParameters = featureParams;
		NormalizationParameters = null;
		OptionalAttributes = new Dictionary<string, string>();
		ThrowExceptionIfInValid();
	}

	public void ThrowExceptionIfInValid()
	{
		switch (FeatureType)
		{
		case TunableFeatureTypes.UnknownGeneric:
		case TunableFeatureTypes.GenericStatic:
		case TunableFeatureTypes.BucketedStaticFeature:
		case TunableFeatureTypes.SocialDistance:
			throw new Exception($"Dynamic feature not initialised correctly: PID={PID}, FriendlyName={ManagedPropertyName}");
		case TunableFeatureTypes.BM25FStream:
			if (FeatureParameters.Count != 2 || double.IsInfinity(FeatureParameters[0]) || double.IsNaN(FeatureParameters[0]) || double.IsInfinity(FeatureParameters[1]) || double.IsNaN(FeatureParameters[1]))
			{
				throw new Exception($"Parameters for BM25F stream not initialised correctly: PID={PID}, FriendlyName={ManagedPropertyName}");
			}
			break;
		case TunableFeatureTypes.Proximity:
			if (FeatureParameters.Count < 2 || FeatureParameters.Count > 4 || double.IsInfinity(FeatureParameters[0]) || double.IsNaN(FeatureParameters[0]) || double.IsInfinity(FeatureParameters[1]) || double.IsNaN(FeatureParameters[1]))
			{
				throw new Exception($"Parameters for proximity feature not initialised correctly: PID={PID}, FriendlyName={ManagedPropertyName}");
			}
			break;
		case TunableFeatureTypes.GenericDynamic:
			if (FeatureParameters.Count != 1 || double.IsInfinity(FeatureParameters[0]) || double.IsNaN(FeatureParameters[0]))
			{
				throw new Exception($"Parameters for dynamic feature not initialised correctly: PID={PID}, FriendlyName={ManagedPropertyName}");
			}
			break;
		}
		try
		{
			Transform.ThrowExceptionIfInValid();
		}
		catch (Exception ex)
		{
			throw new Exception($"Transform for Dynamic feature not initialised correctly: PID={PID}, FriendlyName={ManagedPropertyName}\n   {ex.Message}");
		}
	}

	public XElement GetCrankLayerParamsXML(bool toTune)
	{
		if (FeatureType == TunableFeatureTypes.BM25FStream || FeatureType == TunableFeatureTypes.Proximity)
		{
			return null;
		}
		return Transform.GetCrankLayerParamsXML(toTune);
	}

	public string GetCrankLayerTypeString()
	{
		return FeatureType switch
		{
			TunableFeatureTypes.BM25FStream => "Microsoft.Office.Server.Search.RankerTuning.BM25FLayer", 
			TunableFeatureTypes.Proximity => "Microsoft.Office.Server.Search.RankerTuning.MinSpanLayer", 
			TunableFeatureTypes.GenericDynamic => Transform.GetCrankLayerTypeString(), 
			_ => throw new Exception("Unknown dynamic feature type"), 
		};
	}

	public static DynamicFeature CreateBM25FStreamFromRankerXMLNode(XmlNode propertyNode, Dictionary<string, int> friendlyNameToPid)
	{
		int pid = int.MinValue;
		double streamWeight = double.Epsilon;
		double lengthNorm = 0.5;
		string text = null;
		foreach (XmlAttribute attribute in propertyNode.Attributes)
		{
			switch (attribute.Name.Trim().ToLower())
			{
			case "pid":
				pid = int.Parse(attribute.Value);
				break;
			case "w":
			{
				if (double.TryParse(attribute.Value, out var result))
				{
					streamWeight = result;
				}
				break;
			}
			case "b":
			{
				if (double.TryParse(attribute.Value, out var result2))
				{
					lengthNorm = result2;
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
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = (from KeyValuePair<string, int> mP in friendlyNameToPid
				where mP.Value.Equals(pid)
				select mP.Key).First();
		}
		return new DynamicFeature(pid, text, new List<double> { double.Epsilon }, streamWeight, lengthNorm);
	}

	public static DynamicFeature CreateProximityFeatureFromRankerXMLNode(XmlNode rankingFeatureXML, Dictionary<string, int> friendlyNameToPid)
	{
		int pid = int.MinValue;
		double item = 0.0;
		double item2 = 1.0;
		string text = null;
		double item3 = 0.0;
		double item4 = 0.0;
		string value = null;
		foreach (XmlAttribute attribute in rankingFeatureXML.Attributes)
		{
			string value2 = attribute.Value;
			double result;
			switch (attribute.Name.Trim().ToLower())
			{
			case "pid":
			{
				if (int.TryParse(value2, out var result2))
				{
					pid = result2;
				}
				break;
			}
			case "default":
				if (double.TryParse(value2, out result))
				{
					item = result;
				}
				break;
			case "maxminspan":
				if (double.TryParse(value2, out result))
				{
					item2 = result;
				}
				break;
			case "isexact":
				if (double.TryParse(value2, out result))
				{
					item3 = result;
				}
				break;
			case "isdiscounted":
				if (double.TryParse(value2, out result))
				{
					item4 = result;
				}
				break;
			case "proximity":
				value = value2;
				break;
			case "propertyname":
			{
				text = attribute.Value;
				if (friendlyNameToPid.TryGetValue(text, out var value3))
				{
					pid = value3;
				}
				break;
			}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = (from KeyValuePair<string, int> mP in friendlyNameToPid
				where mP.Value.Equals(pid)
				select mP.Key).First();
		}
		DynamicFeature dynamicFeature = new DynamicFeature(pid, text, new List<double> { double.Epsilon }, new List<double> { item, item2, item3, item4 }, TunableFeatureTypes.Proximity, Transformation.TransformationTypes.DoNothing, null);
		if (!string.IsNullOrEmpty(value))
		{
			dynamicFeature.OptionalAttributes.Add("Proximity", value);
		}
		return dynamicFeature;
	}

	public static DynamicFeature CreateGenericFeatureFromRankerXMLNode(XmlNode rankingFeatureXML, Dictionary<string, int> friendlyNameToPid)
	{
		int pid = int.MinValue;
		string text = null;
		double item = 0.0;
		string value = null;
		foreach (XmlAttribute attribute in rankingFeatureXML.Attributes)
		{
			switch (attribute.Name.Trim().ToLower())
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
					item = result2;
				}
				break;
			}
			case "property":
				value = attribute.Value;
				break;
			case "propertyname":
			{
				text = attribute.Value;
				if (friendlyNameToPid.TryGetValue(text, out var value2))
				{
					pid = value2;
				}
				break;
			}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = (from KeyValuePair<string, int> mP in friendlyNameToPid
				where mP.Value.Equals(pid)
				select mP.Key).First();
		}
		DynamicFeature dynamicFeature = new DynamicFeature(pid, text, new List<double> { double.Epsilon }, new List<double> { item }, TunableFeatureTypes.GenericDynamic, Transformation.TransformationTypes.DoNothing, null);
		dynamicFeature.OptionalAttributes.Add("Property", value);
		return dynamicFeature;
	}

	private string FeatureNameFromPropertyName(string managedPropertyName, TunableFeatureTypes featureType)
	{
		return featureType switch
		{
			TunableFeatureTypes.BM25FStream => $"{managedPropertyName}_BM25FStream", 
			TunableFeatureTypes.Proximity => $"{managedPropertyName}_MinSpan", 
			TunableFeatureTypes.GenericDynamic => managedPropertyName, 
			_ => managedPropertyName, 
		};
	}
}
