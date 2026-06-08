using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class RuleDataParser
{
	private readonly Version workloadVersion;

	public RuleDataParser(Version workloadVersion)
	{
		this.workloadVersion = workloadVersion;
	}

	public static List<Dictionary<string, string>> ParseRuleTags(XmlReader reader)
	{
		XmlReaderUtils.VerifyTag(reader, "tags");
		XmlReaderUtils.ReadNext(reader);
		List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
		while (XmlReaderUtils.IsTag(reader, "tag"))
		{
			Dictionary<string, string> attributes = XmlReaderUtils.GetAttributes(reader);
			VerifyAttributeValue(reader.Name, attributes, "name");
			VerifyAttributeValue(reader.Name, attributes, "type");
			list.Add(attributes);
			XmlReaderUtils.ReadNext(reader);
			if (reader.NodeType == XmlNodeType.EndElement)
			{
				if (!(reader.Name == "tag"))
				{
					break;
				}
				XmlReaderUtils.ReadNext(reader);
			}
		}
		XmlReaderUtils.VerifyEndTag(reader, "tags");
		return list;
	}

	public static List<KeyValuePair<string, string>> ParseRuleSettings(XmlReader reader)
	{
		if (XmlReaderUtils.IsTag(reader, "settings"))
		{
			XmlReaderUtils.ReadNext(reader);
			return ParseSettings(reader);
		}
		return null;
	}

	public static List<KeyValuePair<string, string>> ParseSettings(XmlReader reader)
	{
		if (XmlReaderUtils.IsTag(reader, "setting"))
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			while (XmlReaderUtils.IsTag(reader, "setting"))
			{
				list.Add(ParseSetting(reader));
				XmlReaderUtils.ReadNext(reader);
				if (reader.NodeType == XmlNodeType.EndElement)
				{
					if (!(reader.Name == "setting"))
					{
						break;
					}
					XmlReaderUtils.ReadNext(reader);
				}
			}
			if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "settings")
			{
				XmlReaderUtils.ReadNext(reader);
			}
			return list;
		}
		return null;
	}

	public static KeyValuePair<string, string> ParseSetting(XmlReader reader)
	{
		string key = null;
		string value = null;
		while (reader.MoveToNextAttribute())
		{
			switch (reader.Name)
			{
			case "key":
				key = reader.Value;
				break;
			case "value":
				value = reader.Value;
				break;
			}
		}
		return new KeyValuePair<string, string>(key, value);
	}

	public static ConditionData ParseConditionData(XmlReader reader)
	{
		XmlReaderUtils.VerifyTag(reader, "condition");
		XmlReaderUtils.VerifyNotEmptyTag(reader);
		XmlReaderUtils.ReadNext(reader);
		ConditionData result = ParseSubCondition(reader);
		XmlReaderUtils.ReadNext(reader);
		XmlReaderUtils.VerifyEndTag(reader, "condition");
		return result;
	}

	public static ActionData ParseActionData(XmlReader reader)
	{
		ActionData actionData = new ActionData();
		actionData.Name = XmlReaderUtils.GetRequiredAttribute(reader, "name");
		actionData.Properties = XmlReaderUtils.GetAttributes(reader);
		actionData.Properties.Remove("name");
		actionData.Arguments = new List<ArgumentData>(8);
		if (!reader.IsEmptyElement)
		{
			XmlReaderUtils.ReadNext(reader);
			while (XmlReaderUtils.IsTag(reader, "argument"))
			{
				actionData.Arguments.Add(ParseArgument(reader));
				XmlReaderUtils.ReadNext(reader);
			}
			XmlReaderUtils.VerifyEndTag(reader, "action");
		}
		return actionData;
	}

	public static PropertiesPackageData ParsePropertiesData(XmlReader reader)
	{
		XmlReaderUtils.VerifyTag(reader, "properties");
		XmlReaderUtils.ReadNext(reader);
		PropertiesPackageData propertiesPackageData = new PropertiesPackageData();
		while (!XmlReaderUtils.IsEndTag(reader, "properties"))
		{
			string requiredAttribute = XmlReaderUtils.GetRequiredAttribute(reader, "id");
			string requiredAttribute2 = XmlReaderUtils.GetRequiredAttribute(reader, "extractor");
			Dictionary<string, string> attributes = XmlReaderUtils.GetAttributes(reader);
			attributes.Remove("id");
			attributes.Remove("extractor");
			switch (reader.Name)
			{
			case "numericProperty":
				propertiesPackageData.NumericPropertiesData.Add(new NumericFeatureExtractorData
				{
					Name = requiredAttribute2,
					Id = requiredAttribute,
					Properties = attributes
				});
				break;
			case "textProperty":
				propertiesPackageData.TextPropertiesData.Add(new TextFeatureExtractorData
				{
					Name = requiredAttribute2,
					Id = requiredAttribute,
					Properties = attributes
				});
				break;
			case "functionalProperty":
				propertiesPackageData.FunctionalPropertiesData.Add(new FunctionalProcessorData
				{
					Name = requiredAttribute2,
					Id = requiredAttribute,
					Properties = attributes
				});
				break;
			case "textScanProperty":
				propertiesPackageData.TextScanPropertiesData.Add(new TextScanProcessorData
				{
					Name = requiredAttribute2,
					Id = requiredAttribute,
					Properties = attributes,
					Value = ParsePropertyValue(reader)
				});
				break;
			default:
				throw new CompliancePolicyParserException($"Invalid property type {reader.Name} for {requiredAttribute}.");
			}
			XmlReaderUtils.ReadNext(reader);
		}
		return propertiesPackageData;
	}

	public static void VerifyAttributeValue(string elementName, Dictionary<string, string> attributes, string attributeName)
	{
		if (!attributes.ContainsKey(attributeName) || string.IsNullOrWhiteSpace(attributes[attributeName]))
		{
			throw new CompliancePolicyParserException($"Attribute '{attributeName}' not found in '{elementName}'");
		}
	}

	public RulePackageData GetRulePackage(string ruleString)
	{
		RulePackageData rulePackageData = null;
		try
		{
			using StringReader input = new StringReader(ruleString);
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
			xmlTextReader.XmlResolver = null;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.DtdProcessing = DtdProcessing.Ignore;
			xmlReaderSettings.XmlResolver = null;
			XmlReaderSettings settings = xmlReaderSettings;
			using XmlReader reader = XmlReader.Create(xmlTextReader, settings);
			return ParseRule(reader);
		}
		catch (XmlException innerException)
		{
			throw new CompliancePolicyParserException("Error parsing rule", innerException);
		}
	}

	internal static bool IsRuleCompatible(XmlReader reader, Version workloadVersion)
	{
		bool flag = true;
		XmlReaderUtils.VerifyTag(reader, "version");
		string requiredAttribute = XmlReaderUtils.GetRequiredAttribute(reader, "requiredMinVersion");
		Version ruleVersionMin = RuleParser.ParseVersion(requiredAttribute);
		Version ruleVersionMax = new Version(int.MaxValue, int.MaxValue);
		string attribute = reader.GetAttribute("requiredMaxVersion");
		if (!string.IsNullOrWhiteSpace(attribute))
		{
			ruleVersionMax = RuleParser.ParseVersion(attribute);
		}
		flag = RuleParser.IsRuleCompatible(ruleVersionMin, ruleVersionMax, workloadVersion);
		if (!flag)
		{
			XmlReaderUtils.Skip(reader);
		}
		else
		{
			XmlReaderUtils.ReadNext(reader);
		}
		return flag;
	}

	private static ConditionData ParseSubCondition(XmlReader reader)
	{
		if (reader.NodeType != XmlNodeType.Element)
		{
			throw new CompliancePolicyParserException("No Condition tag found");
		}
		string name = reader.Name;
		ConditionData conditionData = new ConditionData();
		conditionData.Name = name;
		conditionData.Properties = XmlReaderUtils.GetAttributes(reader);
		switch (name)
		{
		case "true":
		case "false":
			if (!reader.IsEmptyElement)
			{
				XmlReaderUtils.ReadNext(reader);
				XmlReaderUtils.VerifyEndTag(reader, name);
			}
			conditionData.SubConditionsData = new List<ConditionData>(0);
			break;
		case "not":
		case "queryMatch":
			XmlReaderUtils.VerifyNotEmptyTag(reader);
			XmlReaderUtils.ReadNext(reader);
			conditionData.SubConditionsData = new List<ConditionData>(1);
			conditionData.SubConditionsData.Add(ParseSubCondition(reader));
			XmlReaderUtils.ReadNext(reader);
			XmlReaderUtils.VerifyEndTag(reader, name);
			break;
		case "and":
		case "or":
			XmlReaderUtils.VerifyNotEmptyTag(reader);
			XmlReaderUtils.ReadNext(reader);
			conditionData.SubConditionsData = new List<ConditionData>(4);
			do
			{
				conditionData.SubConditionsData.Add(ParseSubCondition(reader));
				XmlReaderUtils.ReadNext(reader);
			}
			while (reader.NodeType == XmlNodeType.Element);
			XmlReaderUtils.VerifyEndTag(reader, name);
			break;
		default:
			conditionData.SubConditionsData = new List<ConditionData>(4);
			ParseConditionValues(reader, conditionData);
			XmlReaderUtils.VerifyEndTag(reader, name);
			break;
		}
		return conditionData;
	}

	private static void ParseConditionValues(XmlReader reader, ConditionData conditionData)
	{
		conditionData.TextEntries = new List<string>(4);
		conditionData.KeyValueEntries = new List<List<KeyValuePair<string, string>>>(4);
		bool flag = false;
		if (reader.IsEmptyElement)
		{
			return;
		}
		XmlReaderUtils.ReadNext(reader);
		while (XmlReaderUtils.IsTag(reader, "keyValues") && reader.NodeType == XmlNodeType.Element)
		{
			flag = true;
			XmlReaderUtils.ReadNext(reader);
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>(4);
			while (XmlReaderUtils.IsTag(reader, "keyValue") && reader.NodeType == XmlNodeType.Element)
			{
				list.Add(new KeyValuePair<string, string>(reader.GetAttribute("key"), reader.GetAttribute("value")));
				XmlReaderUtils.ReadNext(reader);
			}
			if (list.Count == 0)
			{
				throw new CompliancePolicyParserException("Inconsistent value types in condition properties");
			}
			conditionData.KeyValueEntries.Add(list);
			XmlReaderUtils.VerifyEndTag(reader, "keyValues");
			XmlReaderUtils.ReadNext(reader);
		}
		if (flag && XmlReaderUtils.IsTag(reader, "value") && reader.NodeType == XmlNodeType.Element)
		{
			throw new CompliancePolicyParserException("Cannot have both key values and values types present in condition properties");
		}
		if (!flag)
		{
			while (XmlReaderUtils.IsTag(reader, "value") && reader.NodeType == XmlNodeType.Element)
			{
				conditionData.TextEntries.Add(ParseSimpleValue(reader));
				flag = false;
				XmlReaderUtils.ReadNext(reader);
			}
		}
	}

	private static string ParseSimpleValue(XmlReader reader)
	{
		XmlReaderUtils.VerifyTag(reader, "value");
		XmlReaderUtils.ReadNext(reader, ignoreWhiteSpace: false);
		if (reader.NodeType != XmlNodeType.Text && reader.NodeType != XmlNodeType.Whitespace)
		{
			throw new CompliancePolicyParserException("Value tag is empty");
		}
		string value = reader.Value;
		XmlReaderUtils.ReadNext(reader);
		XmlReaderUtils.VerifyEndTag(reader, "value");
		return value;
	}

	private static ArgumentData ParseArgument(XmlReader reader)
	{
		string attribute = reader.GetAttribute("value");
		ArgumentData argumentData = new ArgumentData();
		if (attribute != null)
		{
			argumentData.Value = attribute;
		}
		if (!reader.IsEmptyElement)
		{
			XmlReaderUtils.ReadNext(reader);
			if (XmlReaderUtils.IsTag(reader, "value") && reader.NodeType == XmlNodeType.Element)
			{
				if (argumentData.Value != null)
				{
					throw new CompliancePolicyParserException("Argument is incorrect. The argument tag should not have any children tags if it has the value attribute.");
				}
				List<string> list = new List<string>(8);
				while (XmlReaderUtils.IsTag(reader, "value") && reader.NodeType == XmlNodeType.Element)
				{
					list.Add(ParseSimpleValue(reader));
					XmlReaderUtils.ReadNext(reader);
				}
				argumentData.Values = list;
			}
			XmlReaderUtils.VerifyEndTag(reader, "argument");
		}
		if (argumentData.Value == null && argumentData.Values == null)
		{
			throw new CompliancePolicyParserException("Argument is incorrect. There must be children tags under the argument tag if the argument tag does not have the value attribute.");
		}
		return argumentData;
	}

	private static string ParsePropertyValue(XmlReader reader)
	{
		if (reader.IsEmptyElement)
		{
			return string.Empty;
		}
		XmlReaderUtils.ReadNext(reader);
		string text = ParseSimpleValue(reader);
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new CompliancePolicyParserException("Value tag is empty");
		}
		XmlReaderUtils.ReadNext(reader);
		return text;
	}

	private RulePackageData ParseRule(XmlReader reader)
	{
		XmlReaderUtils.ReadNext(reader);
		XmlReaderUtils.VerifyTag(reader, "rule");
		XmlReaderUtils.VerifyNotEmptyTag(reader);
		PolicyRuleData policyRuleData = new PolicyRuleData();
		policyRuleData.Name = XmlReaderUtils.GetRequiredAttribute(reader, "name");
		policyRuleData.AttributeData = XmlReaderUtils.GetAttributes(reader);
		PolicyRuleData policyRuleData2 = policyRuleData;
		policyRuleData2.AttributeData.Remove("name");
		policyRuleData2.ActionsData = new List<ActionData>(2);
		PropertiesPackageData propertiesData = null;
		XmlReaderUtils.ReadNext(reader);
		if (!XmlReaderUtils.IsTag(reader, "version"))
		{
			throw new CompliancePolicyParserException($"Rule '{policyRuleData2.Name}' is missing required Version tag.");
		}
		policyRuleData2.IsCompatibleVersion = IsRuleCompatible(reader, workloadVersion);
		if (policyRuleData2.IsCompatibleVersion)
		{
			if (XmlReaderUtils.IsTag(reader, "settings"))
			{
				policyRuleData2.Settings = ParseRuleSettings(reader);
			}
			if (XmlReaderUtils.IsTag(reader, "tags"))
			{
				policyRuleData2.RuleTags = ParseRuleTags(reader);
				XmlReaderUtils.ReadNext(reader);
			}
			policyRuleData2.ConditionData = ParseConditionData(reader);
			XmlReaderUtils.ReadNext(reader);
			while (XmlReaderUtils.IsTag(reader, "action"))
			{
				ActionData item = ParseActionData(reader);
				policyRuleData2.ActionsData.Add(item);
				XmlReaderUtils.ReadNext(reader);
			}
			if (XmlReaderUtils.IsTag(reader, "properties"))
			{
				propertiesData = ParsePropertiesData(reader);
				XmlReaderUtils.ReadNext(reader);
			}
			XmlReaderUtils.VerifyEndTag(reader, "version");
			XmlReaderUtils.ReadNext(reader);
		}
		while (XmlReaderUtils.IsTag(reader, "version"))
		{
			XmlReaderUtils.Skip(reader);
		}
		XmlReaderUtils.VerifyEndTag(reader, "rule");
		RulePackageData rulePackageData = new RulePackageData();
		rulePackageData.Rule = policyRuleData2;
		rulePackageData.PropertiesData = propertiesData;
		return rulePackageData;
	}
}
