using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
public class Transformation
{
	public enum TransformationTypes
	{
		DoNothing,
		Linear,
		Logarithmic,
		Saturating,
		InverseSaturating,
		Freshness,
		DatetimeBoost
	}

	public TransformationTypes Type;

	public List<double> Parameters;

	public Transformation()
	{
		Type = TransformationTypes.DoNothing;
		Parameters = null;
	}

	public Transformation(TransformationTypes type, List<double> parameters)
	{
		Type = type;
		Parameters = parameters;
	}

	public XElement GetCrankLayerParamsXML(bool toTune)
	{
		XAttribute xAttribute = new XAttribute("pinned", toTune ? "false" : "true");
		XElement xElement = new XElement("Parameters", new XAttribute("mean", 0), new XAttribute("prec", 0), xAttribute);
		switch (Type)
		{
		case TransformationTypes.DoNothing:
			return xElement;
		case TransformationTypes.InverseSaturating:
		{
			XElement content14 = new XElement("Parameter", new XAttribute("mean", RankerTuningUtils.SafeLog(Parameters[0]).ToString()), xAttribute);
			xElement.Add(content14);
			break;
		}
		case TransformationTypes.Saturating:
		{
			XElement content13 = new XElement("Parameter", new XAttribute("mean", RankerTuningUtils.SafeLog(Parameters[0]).ToString()), xAttribute);
			xElement.Add(content13);
			break;
		}
		case TransformationTypes.Logarithmic:
		{
			XElement content11 = new XElement("Parameter", new XAttribute("name", "X0"), new XAttribute("mean", RankerTuningUtils.InvSoftPlus(Parameters[0]).ToString()), xAttribute);
			xElement.Add(content11);
			XElement content12 = new XElement("Parameter", new XAttribute("name", "Maxx"), new XAttribute("mean", Parameters[1].ToString()), xAttribute);
			xElement.Add(content12);
			break;
		}
		case TransformationTypes.Linear:
		{
			XElement content8 = new XElement("Parameter", new XAttribute("name", "A0"), new XAttribute("mean", Parameters[0].ToString()), xAttribute);
			xElement.Add(content8);
			XElement content9 = new XElement("Parameter", new XAttribute("name", "B0"), new XAttribute("mean", Parameters[1].ToString()), xAttribute);
			xElement.Add(content9);
			XElement content10 = new XElement("Parameter", new XAttribute("name", "Maxx"), new XAttribute("mean", Parameters[2].ToString()));
			xElement.Add(content10);
			break;
		}
		case TransformationTypes.DatetimeBoost:
		{
			XElement content3 = new XElement("Parameter", new XAttribute("name", "A0"), new XAttribute("mean", Parameters[0].ToString()), xAttribute);
			xElement.Add(content3);
			XElement content4 = new XElement("Parameter", new XAttribute("name", "B0"), new XAttribute("mean", Parameters[1].ToString()), xAttribute);
			xElement.Add(content4);
			XElement content5 = new XElement("Parameter", new XAttribute("name", "Maxx"), new XAttribute("mean", Parameters[2].ToString()), xAttribute);
			xElement.Add(content5);
			XElement content6 = new XElement("Parameter", new XAttribute("name", "Maxy"), new XAttribute("mean", Parameters[3].ToString()), xAttribute);
			xElement.Add(content6);
			XElement content7 = new XElement("Parameter", new XAttribute("name", "E0"), new XAttribute("mean", Parameters[4].ToString()), xAttribute);
			xElement.Add(content7);
			break;
		}
		case TransformationTypes.Freshness:
		{
			XElement content = new XElement("Parameter", new XAttribute("name", "constant"), new XAttribute("mean", Parameters[0].ToString()), xAttribute);
			xElement.Add(content);
			XElement content2 = new XElement("Parameter", new XAttribute("name", "futureValue"), new XAttribute("mean", Parameters[1].ToString()), xAttribute);
			xElement.Add(content2);
			break;
		}
		}
		return xElement;
	}

	public string GetCrankLayerTypeString()
	{
		return Type switch
		{
			TransformationTypes.DoNothing => null, 
			TransformationTypes.InverseSaturating => "Microsoft.Office.Server.Search.RankerTuning.InvSatLayer", 
			TransformationTypes.Saturating => "Microsoft.Office.Server.Search.RankerTuning.SatLayer", 
			TransformationTypes.Logarithmic => "Microsoft.Office.Server.Search.RankerTuning.LogLayer", 
			TransformationTypes.Linear => "Microsoft.Office.Server.Search.RankerTuning.LinearTransLayer", 
			TransformationTypes.DatetimeBoost => "Microsoft.Office.Server.Search.RankerTuning.DateTimeBoostLayer", 
			TransformationTypes.Freshness => "Microsoft.Office.Server.Search.RankerTuning.FreshnessLayer", 
			_ => null, 
		};
	}

	public XElement GetTransformElementXML()
	{
		XElement result = null;
		switch (Type)
		{
		case TransformationTypes.DoNothing:
			result = new XElement("Transform", new XAttribute("type", "Linear"), new XAttribute("a", 1), new XAttribute("b", 0), new XAttribute("maxx", 10000));
			break;
		case TransformationTypes.InverseSaturating:
			result = new XElement("Transform", new XAttribute("type", "InvRational"), new XAttribute("k", Parameters[0]));
			break;
		case TransformationTypes.Saturating:
			result = new XElement("Transform", new XAttribute("type", "Rational"), new XAttribute("k", Parameters[0]));
			break;
		case TransformationTypes.Logarithmic:
			result = new XElement("Transform", new XAttribute("type", "Logarithmic"), new XAttribute("b", Parameters[0]), new XAttribute("maxx", Parameters[1]));
			break;
		case TransformationTypes.Linear:
			result = new XElement("Transform", new XAttribute("type", "Linear"), new XAttribute("a", Parameters[0]), new XAttribute("b", Parameters[1]), new XAttribute("maxx", Parameters[2]));
			break;
		case TransformationTypes.DatetimeBoost:
			result = new XElement("Transform", new XAttribute("type", "DatetimeBoost"), new XAttribute("a", Parameters[0]), new XAttribute("b", Parameters[1]), new XAttribute("maxx", Parameters[2]), new XAttribute("maxy", Parameters[3]), new XAttribute("expiredBoost", Parameters[4]));
			break;
		case TransformationTypes.Freshness:
			result = new XElement("Transform", new XAttribute("type", "Freshness"), new XAttribute("constant", Parameters[0]), new XAttribute("futureValue", Parameters[1]));
			break;
		}
		return result;
	}

	public string GetTransformTypeString()
	{
		return Type switch
		{
			TransformationTypes.DoNothing => null, 
			TransformationTypes.InverseSaturating => "InvRational", 
			TransformationTypes.Saturating => "Rational", 
			TransformationTypes.Logarithmic => "Logarithmic", 
			TransformationTypes.Linear => "Linear", 
			TransformationTypes.DatetimeBoost => "DatetimeBoost", 
			TransformationTypes.Freshness => "Freshness", 
			_ => null, 
		};
	}

	public void ThrowExceptionIfInValid()
	{
		switch (Type)
		{
		case TransformationTypes.Saturating:
		case TransformationTypes.InverseSaturating:
			if (Parameters.Count != 1 || double.IsInfinity(Parameters[0]) || double.IsNaN(Parameters[0]))
			{
				throw new Exception($"Transform not initialised correctly: TransformType={Type}");
			}
			break;
		case TransformationTypes.Logarithmic:
			if (Parameters.Count != 2 || double.IsInfinity(Parameters[0]) || double.IsNaN(Parameters[0]) || double.IsInfinity(Parameters[1]) || double.IsNaN(Parameters[1]))
			{
				throw new Exception($"Transform not initialised correctly: TransformType={Type}");
			}
			break;
		case TransformationTypes.Linear:
			if (Parameters.Count != 3 || double.IsInfinity(Parameters[0]) || double.IsNaN(Parameters[0]) || double.IsInfinity(Parameters[1]) || double.IsNaN(Parameters[1]) || double.IsInfinity(Parameters[2]) || double.IsNaN(Parameters[2]))
			{
				throw new Exception($"Transform not initialised correctly: TransformType={Type}");
			}
			break;
		case TransformationTypes.DoNothing:
			break;
		}
	}

	public void Reset()
	{
		switch (Type)
		{
		case TransformationTypes.Saturating:
		case TransformationTypes.InverseSaturating:
			Parameters = new List<double> { 1.0 };
			break;
		case TransformationTypes.Logarithmic:
			Parameters = new List<double> { 1.0, 10000.0 };
			break;
		case TransformationTypes.Linear:
			Parameters = new List<double> { 1.0, 0.0, 10000.0 };
			break;
		case TransformationTypes.DoNothing:
		case TransformationTypes.Freshness:
		case TransformationTypes.DatetimeBoost:
			break;
		}
	}

	public void ReplaceAttributesInRankerXML(XmlNode transformElement)
	{
		switch (Type)
		{
		case TransformationTypes.DoNothing:
		case TransformationTypes.Saturating:
		case TransformationTypes.InverseSaturating:
			transformElement.Attributes.GetNamedItem("k").Value = Parameters[0].ToString();
			break;
		case TransformationTypes.Logarithmic:
			transformElement.Attributes.GetNamedItem("b").Value = Parameters[0].ToString();
			transformElement.Attributes.GetNamedItem("maxx").Value = Parameters[1].ToString();
			break;
		case TransformationTypes.Linear:
			transformElement.Attributes.GetNamedItem("a").Value = Parameters[0].ToString();
			transformElement.Attributes.GetNamedItem("b").Value = Parameters[1].ToString();
			transformElement.Attributes.GetNamedItem("maxx").Value = Parameters[2].ToString();
			break;
		case TransformationTypes.DatetimeBoost:
			transformElement.Attributes.GetNamedItem("a").Value = Parameters[0].ToString();
			transformElement.Attributes.GetNamedItem("b").Value = Parameters[1].ToString();
			transformElement.Attributes.GetNamedItem("maxx").Value = Parameters[2].ToString();
			transformElement.Attributes.GetNamedItem("maxy").Value = Parameters[3].ToString();
			transformElement.Attributes.GetNamedItem("expiredBoost").Value = Parameters[4].ToString();
			break;
		case TransformationTypes.Freshness:
			transformElement.Attributes.GetNamedItem("constant").Value = Parameters[0].ToString();
			transformElement.Attributes.GetNamedItem("futureValue").Value = Parameters[1].ToString();
			break;
		}
	}

	public static Transformation FromRankingFeature(XmlNode rankingFeature)
	{
		Transformation transformation = new Transformation();
		foreach (XmlNode childNode in rankingFeature.ChildNodes)
		{
			if (!XmlUtils.XmlNodeHasName(childNode, "Transform") || childNode.Attributes["type"] == null)
			{
				continue;
			}
			double result;
			switch (childNode.Attributes["type"].Value.Trim())
			{
			case "Linear":
			{
				transformation.Type = TransformationTypes.Linear;
				double item12 = 1.0;
				if (childNode.Attributes["a"] != null && double.TryParse(childNode.Attributes["a"].Value, out result))
				{
					item12 = result;
				}
				double item13 = 0.0;
				if (childNode.Attributes["b"] != null && double.TryParse(childNode.Attributes["b"].Value, out result))
				{
					item13 = result;
				}
				double item14 = 10000.0;
				if (childNode.Attributes["maxx"].Value != null && double.TryParse(childNode.Attributes["maxx"].Value, out result))
				{
					item14 = result;
				}
				transformation.Parameters = new List<double> { item12, item13, item14 };
				break;
			}
			case "Rational":
			{
				transformation.Type = TransformationTypes.Saturating;
				double item6 = 1.0;
				if (childNode.Attributes["k"] != null && double.TryParse(childNode.Attributes["k"].Value, out result))
				{
					item6 = result;
				}
				transformation.Parameters = new List<double> { item6 };
				break;
			}
			case "InvRational":
			{
				transformation.Type = TransformationTypes.InverseSaturating;
				double item7 = 1.0;
				if (childNode.Attributes["k"] != null && double.TryParse(childNode.Attributes["k"].Value, out result))
				{
					item7 = result;
				}
				transformation.Parameters = new List<double> { item7 };
				break;
			}
			case "Logarithmic":
			{
				transformation.Type = TransformationTypes.Logarithmic;
				double item8 = 1.0;
				if (childNode.Attributes["b"] != null && double.TryParse(childNode.Attributes["b"].Value, out result))
				{
					item8 = result;
				}
				double item9 = 10000.0;
				if (childNode.Attributes["maxx"].Value != null && double.TryParse(childNode.Attributes["maxx"].Value, out result))
				{
					item9 = result;
				}
				transformation.Parameters = new List<double> { item8, item9 };
				break;
			}
			case "Freshness":
			{
				transformation.Type = TransformationTypes.Freshness;
				double item10 = 0.2;
				if (childNode.Attributes["constant"].Value != null && double.TryParse(childNode.Attributes["constant"].Value, out result))
				{
					item10 = result;
				}
				double item11 = 0.0;
				if (childNode.Attributes["futureValue"].Value != null && double.TryParse(childNode.Attributes["futureValue"].Value, out result))
				{
					item11 = result;
				}
				transformation.Parameters = new List<double> { item10, item11 };
				break;
			}
			case "DatetimeBoost":
			{
				transformation.Type = TransformationTypes.DatetimeBoost;
				double item = 1.0;
				if (childNode.Attributes["a"] != null && double.TryParse(childNode.Attributes["a"].Value, out result))
				{
					item = result;
				}
				double item2 = 1.0;
				if (childNode.Attributes["b"] != null && double.TryParse(childNode.Attributes["b"].Value, out result))
				{
					item2 = result;
				}
				double item3 = 10000.0;
				if (childNode.Attributes["maxx"].Value != null && double.TryParse(childNode.Attributes["maxx"].Value, out result))
				{
					item3 = result;
				}
				double item4 = 100.0;
				if (childNode.Attributes["maxy"].Value != null && double.TryParse(childNode.Attributes["maxy"].Value, out result))
				{
					item4 = result;
				}
				double item5 = -1.0;
				if (childNode.Attributes["expiredBoost"].Value != null && double.TryParse(childNode.Attributes["expiredBoost"].Value, out result))
				{
					item5 = result;
				}
				transformation.Parameters = new List<double> { item, item2, item3, item4, item5 };
				break;
			}
			}
		}
		return transformation;
	}

	public static Transformation FromCrankLayer(XElement layer)
	{
		Transformation transformation = new Transformation();
		Type type = System.Type.GetType(layer.Attribute("type").Value, throwOnError: true);
		double result;
		switch (type.FullName)
		{
		case "Microsoft.Office.Server.Search.RankerTuning.InvSatLayer":
			transformation.Type = TransformationTypes.InverseSaturating;
			if (layer.Element("Parameters") != null && layer.Element("Parameters").Element("Parameter") != null && layer.Element("Parameters").Element("Parameter").Attribute("mean") != null)
			{
				double item12 = 1.0;
				if (double.TryParse(layer.Element("Parameters").Element("Parameter").Attribute("mean")
					.Value, out result))
					{
						item12 = Math.Exp(result);
					}
					transformation.Parameters = new List<double> { item12 };
				}
				break;
			case "Microsoft.Office.Server.Search.RankerTuning.SatLayer":
				transformation.Type = TransformationTypes.Saturating;
				if (layer.Element("Parameters") != null && layer.Element("Parameters").Element("Parameter") != null && layer.Element("Parameters").Element("Parameter").Attribute("mean") != null)
				{
					double item6 = 1.0;
					if (double.TryParse(layer.Element("Parameters").Element("Parameter").Attribute("mean")
						.Value, out result))
						{
							item6 = Math.Exp(result);
						}
						transformation.Parameters = new List<double> { item6 };
					}
					break;
				case "Microsoft.Office.Server.Search.RankerTuning.LogLayer":
				{
					transformation.Type = TransformationTypes.Logarithmic;
					if (layer.Element("Parameters") == null)
					{
						break;
					}
					double item13 = 1.0;
					double item14 = 10000.0;
					foreach (XElement item15 in layer.Element("Parameters").Elements("Parameter"))
					{
						if (double.TryParse(item15.Attribute("mean").Value, out result))
						{
							if (item15.Attribute("name").Value == "X0")
							{
								item13 = RankerTuningUtils.SoftPlus(result);
							}
							else if (item15.Attribute("name").Value == "Maxx")
							{
								item14 = result;
							}
						}
					}
					transformation.Parameters = new List<double> { item13, item14 };
					break;
				}
				case "Microsoft.Office.Server.Search.RankerTuning.LinearTransLayer":
				{
					transformation.Type = TransformationTypes.Linear;
					if (layer.Element("Parameters") == null)
					{
						break;
					}
					double item3 = 1.0;
					double item4 = 0.0;
					double item5 = 10000.0;
					foreach (XElement item16 in layer.Element("Parameters").Elements("Parameter"))
					{
						if (double.TryParse(item16.Attribute("mean").Value, out result))
						{
							if (item16.Attribute("name").Value == "A0")
							{
								item3 = result;
							}
							else if (item16.Attribute("name").Value == "B0")
							{
								item4 = result;
							}
							else if (item16.Attribute("name").Value == "Maxx")
							{
								item5 = result;
							}
						}
					}
					transformation.Parameters = new List<double> { item3, item4, item5 };
					break;
				}
				case "Microsoft.Office.Server.Search.RankerTuning.DateTimeBoostLayer":
				{
					transformation.Type = TransformationTypes.DatetimeBoost;
					if (layer.Element("Parameters") == null)
					{
						break;
					}
					double item7 = 1.0;
					double item8 = 1.0;
					double item9 = 10000.0;
					double item10 = 100.0;
					double item11 = -1.0;
					foreach (XElement item17 in layer.Element("Parameters").Elements("Parameter"))
					{
						if (double.TryParse(item17.Attribute("mean").Value, out result))
						{
							if (item17.Attribute("name").Value == "A0")
							{
								item7 = result;
							}
							else if (item17.Attribute("name").Value == "B0")
							{
								item8 = result;
							}
							else if (item17.Attribute("name").Value == "Maxx")
							{
								item9 = result;
							}
							else if (item17.Attribute("name").Value == "Maxy")
							{
								item10 = result;
							}
							else if (item17.Attribute("name").Value == "E0")
							{
								item11 = result;
							}
						}
					}
					transformation.Parameters = new List<double> { item7, item8, item9, item10, item11 };
					break;
				}
				case "Microsoft.Office.Server.Search.RankerTuning.FreshnessLayer":
				{
					transformation.Type = TransformationTypes.Freshness;
					if (layer.Element("Parameters") == null)
					{
						break;
					}
					double item = 0.2;
					double item2 = 0.0;
					foreach (XElement item18 in layer.Element("Parameters").Elements("Parameter"))
					{
						if (double.TryParse(item18.Attribute("mean").Value, out result))
						{
							if (item18.Attribute("name").Value == "constant")
							{
								item = result;
							}
							else if (item18.Attribute("name").Value == "futureValue")
							{
								item2 = result;
							}
						}
					}
					transformation.Parameters = new List<double> { item, item2 };
					break;
				}
				default:
					throw new Exception("Unknown transform");
				case "Microsoft.Office.Server.Search.RankerTuning.LinearLayer":
				case "Microsoft.Office.Server.Search.RankerTuning.BM25FLayer":
				case "Microsoft.Office.Server.Search.RankerTuning.MinSpanLayer":
					break;
				}
				transformation.ThrowExceptionIfInValid();
				return transformation;
			}
		}
