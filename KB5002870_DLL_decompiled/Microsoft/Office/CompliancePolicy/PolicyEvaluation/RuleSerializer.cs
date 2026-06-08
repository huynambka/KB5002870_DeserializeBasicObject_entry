using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RuleSerializer
{
	private static Type[] podTypes = new Type[8]
	{
		typeof(int),
		typeof(long),
		typeof(uint),
		typeof(ulong),
		typeof(bool),
		typeof(DateTime),
		typeof(Guid),
		typeof(AccessScope)
	};

	public void SaveRulesToStream(IEnumerable<PolicyRule> rules, Stream stream)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.CloseOutput = false;
		xmlWriterSettings.Indent = false;
		XmlWriterSettings settings = xmlWriterSettings;
		if (stream.CanSeek)
		{
			stream.Seek(0L, SeekOrigin.Begin);
		}
		XmlWriter xmlWriter = XmlWriter.Create(stream, settings);
		SaveRules(xmlWriter, rules);
	}

	public string SaveRuleToString(PolicyRule rule)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.Indent = false;
		XmlWriterSettings settings = xmlWriterSettings;
		using StringWriter stringWriter = new StringWriter();
		XmlWriter xmlWriter = XmlWriter.Create(stringWriter, settings);
		SaveRule(xmlWriter, rule);
		xmlWriter.Close();
		return stringWriter.ToString();
	}

	public void SaveRules(XmlWriter xmlWriter, IEnumerable<PolicyRule> rules)
	{
		xmlWriter.WriteStartElement("rules");
		xmlWriter.WriteAttributeString("name", "rulesVersioned");
		foreach (PolicyRule rule in rules)
		{
			SaveRule(xmlWriter, rule);
		}
		xmlWriter.WriteEndElement();
		xmlWriter.Close();
	}

	public void SaveRule(XmlWriter xmlWriter, PolicyRule rule)
	{
		xmlWriter.WriteStartElement("rule");
		xmlWriter.WriteAttributeString("name", rule.Name);
		SaveRuleAttributes(xmlWriter, rule);
		xmlWriter.WriteStartElement("version");
		xmlWriter.WriteAttributeString("requiredMinVersion", rule.MinimumVersion.ToString());
		SaveRuleSubElements(xmlWriter, rule);
		SaveTags(xmlWriter, rule.GetTags());
		SaveCondition(xmlWriter, rule.Condition);
		foreach (Action action in rule.Actions)
		{
			SaveAction(xmlWriter, action);
		}
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	internal void SaveActionArgument(XmlWriter xmlWriter, Argument argument)
	{
		if (argument is Value)
		{
			Value value = argument as Value;
			xmlWriter.WriteStartElement("argument");
			if (value.RawValues.Count > 1 || (value.RawValues.Count == 1 && PolicyUtils.IsTypeCollection(value.ParsedValue.GetType())))
			{
				foreach (string rawValue in value.RawValues)
				{
					xmlWriter.WriteStartElement("value");
					xmlWriter.WriteValue(rawValue);
					xmlWriter.WriteEndElement();
				}
			}
			else
			{
				xmlWriter.WriteAttributeString("value", value.RawValues[0]);
			}
			xmlWriter.WriteEndElement();
		}
		else if (argument is Property)
		{
			xmlWriter.WriteStartElement("argument");
			SaveProperty(xmlWriter, argument as Property);
			xmlWriter.WriteEndElement();
		}
	}

	protected virtual void SaveRuleSubElements(XmlWriter writer, PolicyRule rule)
	{
		if (rule.Settings != null && rule.Settings.Any())
		{
			SaveSettings(writer, rule.Settings);
		}
	}

	protected virtual void SaveProperty(XmlWriter xmlWriter, Property property)
	{
		xmlWriter.WriteAttributeString("property", property.Name);
		if (podTypes.Contains(property.Type))
		{
			xmlWriter.WriteAttributeString("type", property.Type.ToString());
		}
		if (!string.IsNullOrWhiteSpace(property.SupplementalInfo))
		{
			xmlWriter.WriteAttributeString("suppl", property.SupplementalInfo);
		}
	}

	protected virtual void SaveValue(XmlWriter xmlWriter, Value value)
	{
		if (value == null)
		{
			return;
		}
		if (value.ParsedValue is List<List<KeyValuePair<string, string>>>)
		{
			List<List<KeyValuePair<string, string>>> list = (List<List<KeyValuePair<string, string>>>)value.ParsedValue;
			{
				foreach (List<KeyValuePair<string, string>> item in list)
				{
					xmlWriter.WriteStartElement("keyValues");
					foreach (KeyValuePair<string, string> item2 in item)
					{
						xmlWriter.WriteStartElement("keyValue");
						xmlWriter.WriteAttributeString("key", item2.Key);
						xmlWriter.WriteAttributeString("value", item2.Value);
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
				}
				return;
			}
		}
		foreach (string rawValue in value.RawValues)
		{
			xmlWriter.WriteStartElement("value");
			xmlWriter.WriteValue(rawValue);
			xmlWriter.WriteEndElement();
		}
	}

	protected virtual void SaveRuleAttributes(XmlWriter xmlWriter, PolicyRule rule)
	{
		if (!string.IsNullOrEmpty(rule.Comments))
		{
			xmlWriter.WriteAttributeString("comments", rule.Comments);
		}
		if (rule.Enabled != RuleState.Enabled)
		{
			xmlWriter.WriteAttributeString("enabled", RuleConstants.StringFromRuleState(rule.Enabled));
		}
		if (rule.ExpiryDate.HasValue)
		{
			xmlWriter.WriteAttributeString("expiryDate", PolicyUtils.DateTimeToUtcString(rule.ExpiryDate.Value));
		}
		if (rule.ActivationDate.HasValue)
		{
			xmlWriter.WriteAttributeString("activationDate", PolicyUtils.DateTimeToUtcString(rule.ActivationDate.Value));
		}
		if (rule.ImmutableId != Guid.Empty)
		{
			xmlWriter.WriteAttributeString("id", rule.ImmutableId.ToString());
		}
		if (rule.ReportSeverityLevel != RuleSeverity.Low)
		{
			xmlWriter.WriteAttributeString("severity", rule.ReportSeverityLevel.ToString());
		}
		if (rule.Mode != RuleMode.Enforce)
		{
			xmlWriter.WriteAttributeString("mode", Enum.GetName(typeof(RuleMode), rule.Mode));
		}
		if (rule.RuleErrorAction.HasValue)
		{
			xmlWriter.WriteAttributeString("errorAction", Enum.GetName(typeof(PolicyRuleErrorAction), rule.RuleErrorAction.Value));
		}
	}

	protected virtual void SaveSubCondition(XmlWriter xmlWriter, Condition condition)
	{
		switch (condition.ConditionType)
		{
		case ConditionType.True:
			xmlWriter.WriteStartElement("true");
			break;
		case ConditionType.False:
			xmlWriter.WriteStartElement("false");
			break;
		case ConditionType.Not:
			xmlWriter.WriteStartElement("not");
			SaveSubCondition(xmlWriter, ((NotCondition)condition).SubCondition);
			break;
		case ConditionType.And:
			xmlWriter.WriteStartElement("and");
			foreach (Condition subCondition in ((AndCondition)condition).SubConditions)
			{
				SaveSubCondition(xmlWriter, subCondition);
			}
			break;
		case ConditionType.Or:
			xmlWriter.WriteStartElement("or");
			foreach (Condition subCondition2 in ((OrCondition)condition).SubConditions)
			{
				SaveSubCondition(xmlWriter, subCondition2);
			}
			break;
		case ConditionType.DynamicQuery:
			xmlWriter.WriteStartElement("queryMatch");
			SaveSubCondition(xmlWriter, ((QueryPredicate)condition).SubCondition);
			break;
		case ConditionType.Predicate:
		{
			PredicateCondition predicateCondition = (PredicateCondition)condition;
			xmlWriter.WriteStartElement(predicateCondition.Name);
			SaveProperty(xmlWriter, predicateCondition.Property);
			SaveValue(xmlWriter, predicateCondition.Value);
			break;
		}
		default:
			throw new NotSupportedException();
		}
		xmlWriter.WriteEndElement();
	}

	protected void SaveSettings(XmlWriter xmlWriter, IEnumerable<KeyValuePair<string, string>> settings)
	{
		xmlWriter.WriteStartElement("settings");
		if (settings != null && settings.Any())
		{
			foreach (KeyValuePair<string, string> setting in settings)
			{
				SaveSetting(xmlWriter, setting);
			}
		}
		xmlWriter.WriteEndElement();
	}

	protected void SaveSetting(XmlWriter xmlWriter, KeyValuePair<string, string> setting)
	{
		xmlWriter.WriteStartElement("setting");
		xmlWriter.WriteAttributeString("key", setting.Key.ToLower());
		xmlWriter.WriteAttributeString("value", setting.Value);
		xmlWriter.WriteEndElement();
	}

	private void SaveTags(XmlWriter xmlWriter, IEnumerable<RuleTag> ruleTags)
	{
		if (!ruleTags.Any())
		{
			return;
		}
		xmlWriter.WriteStartElement("tags");
		foreach (RuleTag ruleTag in ruleTags)
		{
			xmlWriter.WriteStartElement("tag");
			xmlWriter.WriteAttributeString("name", ruleTag.Name);
			xmlWriter.WriteAttributeString("type", ruleTag.TagType);
			foreach (KeyValuePair<string, string> datum in ruleTag.Data)
			{
				xmlWriter.WriteAttributeString(datum.Key, datum.Value);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	private void SaveCondition(XmlWriter xmlWriter, Condition condition)
	{
		xmlWriter.WriteStartElement("condition");
		SaveSubCondition(xmlWriter, condition);
		xmlWriter.WriteEndElement();
	}

	private void SaveAction(XmlWriter xmlWriter, Action action)
	{
		xmlWriter.WriteStartElement("action");
		xmlWriter.WriteAttributeString("name", action.Name);
		if (action.HasExternalName)
		{
			xmlWriter.WriteAttributeString("externalName", action.ExternalName);
		}
		foreach (Argument argument in action.Arguments)
		{
			SaveActionArgument(xmlWriter, argument);
		}
		xmlWriter.WriteEndElement();
	}
}
