using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RuleParser
{
	private readonly IPolicyParserFactory policyParserFactory;

	private readonly Version workloadVersion;

	public IPolicyParserFactory PolicyParserFactory => policyParserFactory;

	public RuleParser(IPolicyParserFactory policyParserFactory, Version workloadVersion)
	{
		ArgumentValidator.ThrowIfNull("policyParserFactory", policyParserFactory);
		ArgumentValidator.ThrowIfNull("workloadVersion", workloadVersion);
		this.policyParserFactory = policyParserFactory;
		this.workloadVersion = workloadVersion;
	}

	public RuleParser(IPolicyParserFactory policyParserFactory)
		: this(policyParserFactory, PolicyEngine.HighestHonoredVersion)
	{
	}

	protected RuleParser(Version workloadVersion)
	{
		ArgumentValidator.ThrowIfNull("workloadVersion", workloadVersion);
		this.workloadVersion = workloadVersion;
	}

	public static string GetDisabledRuleXml(string inputRule)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			StringReader input = new StringReader(inputRule);
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
			xmlTextReader.XmlResolver = null;
			XmlTextReader reader = xmlTextReader;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.DtdProcessing = DtdProcessing.Ignore;
			xmlReaderSettings.XmlResolver = null;
			XmlReaderSettings settings = xmlReaderSettings;
			XmlReader reader2 = XmlReader.Create(reader, settings);
			xmlDocument.Load(reader2);
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("enabled");
			xmlAttribute.Value = RuleConstants.StringFromRuleState(RuleState.Disabled);
			XmlAttributeCollection attributes = xmlDocument.DocumentElement.Attributes;
			XmlAttribute refNode = (XmlAttribute)attributes.GetNamedItem("name");
			attributes.Remove(attributes["enabled"]);
			attributes.InsertAfter(xmlAttribute, refNode);
			return xmlDocument.OuterXml;
		}
		catch (XmlException innerException)
		{
			throw new CompliancePolicyParserException("Compliance policy parsing error", innerException);
		}
	}

	public PolicyRule GetRule(string ruleString)
	{
		PolicyRule policyRule = null;
		using StringReader input = new StringReader(ruleString);
		try
		{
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
			ReadNext(reader);
			VerifyTag(reader, "rule");
			return ParseRule(reader);
		}
		catch (XmlException innerException)
		{
			throw new CompliancePolicyParserException("Error parsing rule", innerException);
		}
		catch (CompliancePolicyException innerException2)
		{
			throw new CompliancePolicyParserException("Error creating rule from XML", innerException2);
		}
	}

	public IList<PolicyRule> LoadStream(Stream stream)
	{
		IList<PolicyRule> list = null;
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(stream);
			xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
			xmlTextReader.XmlResolver = null;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.DtdProcessing = DtdProcessing.Ignore;
			xmlReaderSettings.XmlResolver = null;
			XmlReaderSettings settings = xmlReaderSettings;
			using XmlReader xmlReader = XmlReader.Create(xmlTextReader, settings);
			ReadNext(xmlReader);
			if (xmlReader.NodeType == XmlNodeType.XmlDeclaration)
			{
				ReadNext(xmlReader);
			}
			VerifyTag(xmlReader, "rules");
			return ParseRules(xmlReader);
		}
		catch (XmlException innerException)
		{
			throw new CompliancePolicyParserException("Error parsing rule", innerException);
		}
		catch (CompliancePolicyValidationException innerException2)
		{
			throw new CompliancePolicyParserException("Error creating rule from XML", innerException2);
		}
	}

	public Action CreateAction(string actionName, string externalName)
	{
		List<Argument> arguments = new List<Argument>(0);
		return CreateAction(actionName, arguments, externalName);
	}

	public virtual Action CreateAction(string actionName, List<Argument> arguments, string externalName)
	{
		Action action = policyParserFactory.CreateAction(actionName, arguments, externalName);
		if (action != null)
		{
			return action;
		}
		return new NoOpAction(arguments, actionName, externalName);
	}

	public virtual Property CreateProperty(string propertyName, string typeName)
	{
		Property property = policyParserFactory.CreateProperty(propertyName, typeName) ?? Property.CreateProperty(propertyName, typeName);
		if (property == null)
		{
			throw new CompliancePolicyParserException($"No suitable factory for the property '{propertyName}' found. ");
		}
		return property;
	}

	public virtual PolicyRule CreateRule(string ruleName)
	{
		PolicyRule policyRule = new PolicyRule();
		policyRule.Name = ruleName;
		return policyRule;
	}

	public virtual IList<PolicyRule> CreateRuleCollection()
	{
		return new List<PolicyRule>(4);
	}

	public virtual PredicateCondition CreatePredicate(string name, Property property, List<List<KeyValuePair<string, string>>> valueEntries)
	{
		PredicateCondition predicateCondition = policyParserFactory.CreatePredicate(name, property, valueEntries);
		if (predicateCondition != null)
		{
			return predicateCondition;
		}
		if (name.Equals("containsDataClassification", StringComparison.OrdinalIgnoreCase))
		{
			return new ContentContainsSensitiveInformationPredicate(property, valueEntries);
		}
		if ("containsClassification".Equals(name, StringComparison.OrdinalIgnoreCase))
		{
			return new ContainsClassificationPredicate(name, property, valueEntries);
		}
		throw new UnsupportedConditionException("Invalid condition " + name);
	}

	public virtual PredicateCondition CreatePredicate(string name, Property property, List<string> valueEntries)
	{
		PredicateCondition predicateCondition = policyParserFactory.CreatePredicate(name, property, valueEntries);
		if (predicateCondition != null)
		{
			return predicateCondition;
		}
		return name switch
		{
			"equal" => new EqualPredicate(property, valueEntries), 
			"exists" => new ExistsPredicate(property, valueEntries), 
			"greaterThan" => new GreaterThanPredicate(property, valueEntries), 
			"greaterThanOrEqual" => new GreaterThanOrEqualPredicate(property, valueEntries), 
			"is" => new IsPredicate(property, valueEntries), 
			"lessThan" => new LessThanPredicate(property, valueEntries), 
			"lessThanOrEqual" => new LessThanOrEqualPredicate(property, valueEntries), 
			"notEqual" => new NotEqualPredicate(property, valueEntries), 
			"notExists" => new NotExistsPredicate(property, valueEntries), 
			"textQueryMatch" => new TextQueryPredicate(property, valueEntries), 
			"auditOperations" => new AuditOperationsPredicate(property, valueEntries), 
			"NameValuesPairConfiguration" => new NameValuesPairConfigurationPredicate(property, valueEntries), 
			"contentMetadataContains" => new ContentMetadataContainsPredicate(valueEntries), 
			"isMemberOf" => new IsMemberOfPredicate(property, valueEntries), 
			_ => throw new UnsupportedConditionException("Invalid condition " + name), 
		};
	}

	internal static Version ParseVersion(string versionString)
	{
		try
		{
			return new Version(versionString);
		}
		catch (ArgumentException innerException)
		{
			throw new CompliancePolicyParserException("Error parsing rule", innerException);
		}
		catch (FormatException innerException2)
		{
			throw new CompliancePolicyParserException("Error parsing rule", innerException2);
		}
	}

	internal static bool IsRuleCompatible(Version ruleVersionMin, Version ruleVersionMax, Version workloadVersion)
	{
		if (workloadVersion >= ruleVersionMin)
		{
			return workloadVersion <= ruleVersionMax;
		}
		return false;
	}

	internal Argument ParseArgument(XmlReader reader)
	{
		string attribute = reader.GetAttribute("value");
		string attribute2 = reader.GetAttribute("property");
		if (attribute != null && attribute2 != null)
		{
			throw new CompliancePolicyParserException("Argument is incorrect");
		}
		Argument argument = null;
		if (attribute != null)
		{
			argument = new Value(attribute);
		}
		else if (attribute2 != null)
		{
			argument = CreateProperty(attribute2, reader.GetAttribute("type"));
		}
		if (!reader.IsEmptyElement)
		{
			ReadNext(reader);
			if (IsTag(reader, "value") && reader.NodeType == XmlNodeType.Element)
			{
				if (argument != null)
				{
					throw new CompliancePolicyParserException("Argument is incorrect. The argument tag should not have any children tags if it has the value attribute.");
				}
				List<string> list = new List<string>(8);
				while (IsTag(reader, "value") && reader.NodeType == XmlNodeType.Element)
				{
					list.Add(ParseSimpleValue(reader));
					ReadNext(reader);
				}
				if (!list.Any())
				{
					throw new CompliancePolicyParserException("Argument is incorrect. There must be children tags under the argument tag if the argument tag does not have the value attribute.");
				}
				argument = new Value(list);
			}
			VerifyEndTag(reader, "argument");
		}
		return argument;
	}

	internal bool ParseMinMaxVersions(XmlReader reader)
	{
		bool flag = true;
		VerifyTag(reader, "version");
		string requiredAttribute = GetRequiredAttribute(reader, "requiredMinVersion");
		Version ruleVersionMin = ParseVersion(requiredAttribute);
		Version ruleVersionMax = new Version(int.MaxValue, int.MaxValue);
		string attribute = reader.GetAttribute("requiredMaxVersion");
		if (!string.IsNullOrWhiteSpace(attribute))
		{
			ruleVersionMax = ParseVersion(attribute);
		}
		flag = IsRuleCompatible(ruleVersionMin, ruleVersionMax, workloadVersion);
		if (!flag)
		{
			Skip(reader);
		}
		else
		{
			ReadNext(reader);
		}
		return flag;
	}

	protected virtual void CreateRuleSubElements(PolicyRule rule, XmlReader reader)
	{
		if (IsTag(reader, "settings"))
		{
			ReadNext(reader);
			rule.Settings = ParseSettings(reader);
		}
	}

	protected virtual PolicyRule ParseRuleAttributes(XmlReader reader)
	{
		VerifyTag(reader, "rule");
		string requiredAttribute = GetRequiredAttribute(reader, "name");
		string attribute = reader.GetAttribute("comments");
		string attribute2 = reader.GetAttribute("enabled");
		string attribute3 = reader.GetAttribute("id");
		Guid result = Guid.Empty;
		if (attribute3 != null && !Guid.TryParse(attribute3, out result))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid Attribute {0} {1}", "rule", attribute3), reader);
		}
		RuleState state;
		if (string.IsNullOrEmpty(attribute2))
		{
			state = RuleState.Enabled;
		}
		else if (!RuleConstants.TryParseEnabled(attribute2, out state))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid Attribute {0} {1} {2}", "enabled", "rule", attribute2), reader);
		}
		string attribute4 = reader.GetAttribute("expiryDate");
		if (!PolicyUtils.TryParseNullableDateTimeUtc(attribute4, out var outputDate))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid Attribute {0} {1} {2}", "expiryDate", "rule", attribute4), reader);
		}
		string attribute5 = reader.GetAttribute("activationDate");
		if (!PolicyUtils.TryParseNullableDateTimeUtc(attribute5, out var outputDate2))
		{
			throw new CompliancePolicyParserException(string.Format("Invalid Attribute {0} {1} {2}", "activationDate", "rule", attribute5), reader);
		}
		string attribute6 = reader.GetAttribute("severity");
		RuleSeverity reportSeverityLevel = RuleConstants.TryParseEnum(attribute6, RuleSeverity.Low);
		string attribute7 = reader.GetAttribute("mode");
		RuleMode mode = RuleConstants.TryParseEnum(attribute7, RuleMode.Enforce);
		string attribute8 = reader.GetAttribute("errorAction");
		PolicyRuleErrorAction? ruleErrorAction = RuleConstants.ParseRuleErrorAction(attribute8);
		PolicyRule policyRule = CreateRule(requiredAttribute);
		policyRule.IsCompatibleVersion = true;
		policyRule.Comments = attribute;
		policyRule.Enabled = state;
		policyRule.ExpiryDate = outputDate;
		policyRule.ActivationDate = outputDate2;
		policyRule.Mode = mode;
		policyRule.ImmutableId = result;
		policyRule.ReportSeverityLevel = reportSeverityLevel;
		policyRule.RuleErrorAction = ruleErrorAction;
		return policyRule;
	}

	protected virtual Condition CreateSubCondition(string conditionName, XmlReader reader)
	{
		Property property = ParseProperty(reader);
		List<string> list = new List<string>(4);
		List<List<KeyValuePair<string, string>>> list2 = new List<List<KeyValuePair<string, string>>>(4);
		bool flag = false;
		if (!reader.IsEmptyElement)
		{
			ReadNext(reader);
			while (IsTag(reader, "keyValues") && reader.NodeType == XmlNodeType.Element)
			{
				flag = true;
				ReadNext(reader);
				List<KeyValuePair<string, string>> list3 = new List<KeyValuePair<string, string>>(4);
				while (IsTag(reader, "keyValue") && reader.NodeType == XmlNodeType.Element)
				{
					list3.Add(new KeyValuePair<string, string>(reader.GetAttribute("key"), reader.GetAttribute("value")));
					ReadNext(reader);
				}
				if (list3.Count == 0)
				{
					throw new CompliancePolicyParserException("Inconsistent value types in condition properties");
				}
				list2.Add(list3);
				VerifyEndTag(reader, "keyValues");
				ReadNext(reader);
			}
			if (!flag)
			{
				while (IsTag(reader, "value") && reader.NodeType == XmlNodeType.Element)
				{
					list.Add(ParseSimpleValue(reader));
					flag = false;
					ReadNext(reader);
				}
			}
			VerifyEndTag(reader, conditionName);
		}
		if (flag)
		{
			return CreatePredicate(conditionName, property, list2);
		}
		return CreatePredicate(conditionName, property, list);
	}

	protected void ReadNext(XmlReader reader)
	{
		ReadNext(reader, ignoreWhiteSpace: true);
	}

	protected void Skip(XmlReader reader)
	{
		reader.Skip();
		while (reader.NodeType == XmlNodeType.Whitespace)
		{
			if (!reader.Read())
			{
				throw new CompliancePolicyParserException("End of stream reached", reader);
			}
		}
	}

	protected void ReadNext(XmlReader reader, bool ignoreWhiteSpace)
	{
		if (!reader.Read())
		{
			throw new CompliancePolicyParserException("End of stream reached", reader);
		}
		while (ignoreWhiteSpace && reader.NodeType == XmlNodeType.Whitespace)
		{
			if (!reader.Read())
			{
				throw new CompliancePolicyParserException("End of stream reached", reader);
			}
		}
	}

	protected void VerifyEndTag(XmlReader reader, string tagName)
	{
		if (reader.NodeType != XmlNodeType.EndElement || !reader.Name.Equals(tagName))
		{
			throw new CompliancePolicyParserException($"End tag not found '{tagName}'");
		}
	}

	protected void VerifyTag(XmlReader reader, string tagName)
	{
		if (reader.NodeType != XmlNodeType.Element || !reader.Name.Equals(tagName))
		{
			throw new CompliancePolicyParserException($"Tag not found '{tagName}'");
		}
	}

	protected bool IsTag(XmlReader reader, string tagName)
	{
		if (reader.NodeType != XmlNodeType.Element || !reader.Name.Equals(tagName))
		{
			return false;
		}
		return true;
	}

	protected bool IsEndTag(XmlReader reader, string tagName)
	{
		if (reader.NodeType == XmlNodeType.EndElement)
		{
			return reader.Name.Equals(tagName);
		}
		return false;
	}

	protected void VerifyNotEmptyTag(XmlReader reader)
	{
		if (reader.IsEmptyElement)
		{
			throw new CompliancePolicyParserException($"Tag '{reader.Name}' is empty");
		}
	}

	protected string GetRequiredAttribute(XmlReader reader, string attributeName)
	{
		string attribute = reader.GetAttribute(attributeName);
		if (attribute == null)
		{
			throw new CompliancePolicyParserException($"Attribute not found '{attributeName}' '{reader.Name}'");
		}
		return attribute;
	}

	protected void VerifyAttributeValue(XmlReader reader, string attributeName, string attributeValue)
	{
		if (string.IsNullOrWhiteSpace(attributeValue))
		{
			throw new CompliancePolicyParserException($"Attribute not found '{attributeName}' '{reader.Name}'");
		}
	}

	protected IList<KeyValuePair<string, string>> ParseSettings(XmlReader reader)
	{
		if (IsTag(reader, "setting"))
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			while (IsTag(reader, "setting"))
			{
				list.Add(ParseSetting(reader));
				ReadNext(reader);
				if (reader.NodeType == XmlNodeType.EndElement)
				{
					if (!(reader.Name == "setting"))
					{
						break;
					}
					ReadNext(reader);
				}
			}
			if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "settings")
			{
				ReadNext(reader);
			}
			return list;
		}
		return null;
	}

	protected KeyValuePair<string, string> ParseSetting(XmlReader reader)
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

	private Property ParseProperty(XmlReader reader)
	{
		string requiredAttribute = GetRequiredAttribute(reader, "property");
		string attribute = reader.GetAttribute("type");
		string attribute2 = reader.GetAttribute("suppl");
		if (requiredAttribute.Equals(string.Empty))
		{
			return null;
		}
		Property property = CreateProperty(requiredAttribute, attribute);
		property.SupplementalInfo = attribute2;
		return property;
	}

	private IList<PolicyRule> ParseRules(XmlReader reader)
	{
		GetRequiredAttribute(reader, "name");
		IList<PolicyRule> list = CreateRuleCollection();
		if (reader.IsEmptyElement)
		{
			return list;
		}
		ReadNext(reader);
		while (IsTag(reader, "rule"))
		{
			PolicyRule rule = ParseRule(reader);
			if (list.Any((PolicyRule r) => string.Compare(r.Name, rule.Name, StringComparison.OrdinalIgnoreCase) == 0))
			{
				throw new CompliancePolicyParserException($"Rule '{rule.Name}' already exists. No duplicate names allowed");
			}
			list.Add(rule);
			ReadNext(reader);
		}
		VerifyEndTag(reader, "rules");
		return list;
	}

	private PolicyRule ParseRule(XmlReader reader)
	{
		VerifyNotEmptyTag(reader);
		PolicyRule policyRule = ParseRuleAttributes(reader);
		ReadNext(reader);
		bool flag = IsTag(reader, "version");
		if (flag)
		{
			policyRule.IsCompatibleVersion = ParseMinMaxVersions(reader);
		}
		if (policyRule.IsCompatibleVersion)
		{
			CreateRuleSubElements(policyRule, reader);
			if (IsTag(reader, "tags"))
			{
				ParseRuleTags(reader, policyRule);
			}
			VerifyTag(reader, "condition");
			try
			{
				policyRule.Condition = ParseCondition(reader);
			}
			catch (UnsupportedConditionException)
			{
				policyRule.IsCompatibleVersion = false;
				while (!IsEndTag(reader, "condition"))
				{
					Skip(reader);
				}
				VerifyEndTag(reader, "condition");
			}
			ReadNext(reader);
			if (!policyRule.IsCompatibleVersion)
			{
				VerifyTag(reader, "action");
				Skip(reader);
			}
			else
			{
				while (IsTag(reader, "action"))
				{
					Action item = ParseAction(reader);
					policyRule.Actions.Add(item);
					ReadNext(reader);
				}
			}
			if (flag)
			{
				VerifyEndTag(reader, "version");
				ReadNext(reader);
			}
		}
		if (flag)
		{
			while (IsTag(reader, "version"))
			{
				Skip(reader);
			}
		}
		VerifyEndTag(reader, "rule");
		return policyRule;
	}

	private void ParseRuleTags(XmlReader reader, PolicyRule rule)
	{
		ReadNext(reader);
		while (IsTag(reader, "tag"))
		{
			rule.AddTag(ParseRuleTag(reader));
			ReadNext(reader);
			if (reader.NodeType == XmlNodeType.EndElement)
			{
				if (!(reader.Name == "tag"))
				{
					break;
				}
				ReadNext(reader);
			}
		}
		VerifyEndTag(reader, "tags");
		ReadNext(reader);
	}

	private RuleTag ParseRuleTag(XmlReader reader)
	{
		string text = null;
		string text2 = null;
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>(8);
		while (reader.MoveToNextAttribute())
		{
			switch (reader.Name)
			{
			case "name":
				text = reader.Value;
				break;
			case "type":
				text2 = reader.Value;
				break;
			default:
				list.Add(new KeyValuePair<string, string>(reader.Name, reader.Value));
				break;
			}
		}
		VerifyAttributeValue(reader, "name", text);
		VerifyAttributeValue(reader, "type", text2);
		RuleTag result = new RuleTag(text, text2);
		list.ForEach(delegate(KeyValuePair<string, string> item)
		{
			result.Data.Add(item.Key, item.Value);
		});
		return result;
	}

	private Action ParseAction(XmlReader reader)
	{
		string requiredAttribute = GetRequiredAttribute(reader, "name");
		string attribute = reader.GetAttribute("externalName");
		List<Argument> list = new List<Argument>(8);
		if (!reader.IsEmptyElement)
		{
			ReadNext(reader);
			while (IsTag(reader, "argument"))
			{
				list.Add(ParseArgument(reader));
				ReadNext(reader);
			}
			VerifyEndTag(reader, "action");
		}
		return CreateAction(requiredAttribute, list, attribute);
	}

	private Condition ParseCondition(XmlReader reader)
	{
		VerifyNotEmptyTag(reader);
		ReadNext(reader);
		Condition result = ParseSubCondition(reader);
		ReadNext(reader);
		VerifyEndTag(reader, "condition");
		return result;
	}

	private Condition ParseSubCondition(XmlReader reader)
	{
		if (reader.NodeType != XmlNodeType.Element)
		{
			throw new CompliancePolicyParserException("No Condition tag found");
		}
		string name = reader.Name;
		switch (name)
		{
		case "true":
			if (!reader.IsEmptyElement)
			{
				ReadNext(reader);
				VerifyEndTag(reader, name);
			}
			return Condition.True;
		case "false":
			if (!reader.IsEmptyElement)
			{
				ReadNext(reader);
				VerifyEndTag(reader, name);
			}
			return Condition.False;
		case "not":
		{
			VerifyNotEmptyTag(reader);
			ReadNext(reader);
			NotCondition result2 = new NotCondition(ParseSubCondition(reader));
			ReadNext(reader);
			VerifyEndTag(reader, name);
			return result2;
		}
		case "and":
		{
			VerifyNotEmptyTag(reader);
			AndCondition andCondition = new AndCondition();
			ReadNext(reader);
			do
			{
				andCondition.SubConditions.Add(ParseSubCondition(reader));
				ReadNext(reader);
			}
			while (reader.NodeType == XmlNodeType.Element);
			VerifyEndTag(reader, name);
			return andCondition;
		}
		case "or":
		{
			VerifyNotEmptyTag(reader);
			OrCondition orCondition = new OrCondition();
			ReadNext(reader);
			do
			{
				orCondition.SubConditions.Add(ParseSubCondition(reader));
				ReadNext(reader);
			}
			while (reader.NodeType == XmlNodeType.Element);
			VerifyEndTag(reader, name);
			return orCondition;
		}
		case "queryMatch":
		{
			VerifyNotEmptyTag(reader);
			ReadNext(reader);
			QueryPredicate result = new QueryPredicate(ParseSubCondition(reader));
			ReadNext(reader);
			VerifyEndTag(reader, name);
			return result;
		}
		default:
			return CreateSubCondition(name, reader);
		}
	}

	private string ParseSimpleValue(XmlReader reader)
	{
		ReadNext(reader, ignoreWhiteSpace: false);
		if (reader.NodeType != XmlNodeType.Text && reader.NodeType != XmlNodeType.Whitespace)
		{
			throw new CompliancePolicyParserException("Value tag not found");
		}
		string value = reader.Value;
		ReadNext(reader);
		VerifyEndTag(reader, "value");
		return value;
	}
}
