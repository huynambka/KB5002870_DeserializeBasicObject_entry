using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class LabelSerializer : RuleSerializer
{
	private static LabelSerializer labelSerializerInstance = new LabelSerializer();

	private static RuleSerializer complianceTagSerializerInstance = new RuleSerializer();

	internal static Version RequiredMinVersion => ApplyLabelPredicate.RequiredMinVersion;

	private LabelSerializer()
	{
	}

	public static RuleSerializer GetSerializer(PolicyRule rule)
	{
		if (rule.MinimumVersion < RequiredMinVersion && rule.Settings != null && rule.Settings.Any())
		{
			throw new ArgumentException($"label rule version {rule.MinimumVersion} is lower than required minimum version {RequiredMinVersion}");
		}
		if (!(rule.MinimumVersion < RequiredMinVersion))
		{
			return labelSerializerInstance;
		}
		return complianceTagSerializerInstance;
	}

	protected override void SaveRuleSubElements(XmlWriter xmlWriter, PolicyRule rule)
	{
		base.SaveRuleSubElements(xmlWriter, rule);
		if (rule.LabelActions == null || !rule.LabelActions.Any())
		{
			return;
		}
		foreach (object labelAction in rule.LabelActions)
		{
			SaveLabelAction(xmlWriter, labelAction);
		}
	}

	protected override void SaveSubCondition(XmlWriter xmlWriter, Condition condition)
	{
		if (condition is ApplyLabelPredicate)
		{
			ApplyLabelPredicate applyLabelPredicate = (ApplyLabelPredicate)condition;
			xmlWriter.WriteStartElement(applyLabelPredicate.Name);
			xmlWriter.WriteAttributeString("key", applyLabelPredicate.Property.Name);
			xmlWriter.WriteAttributeString("value", applyLabelPredicate.Value.ParsedValue.ToString());
			if (applyLabelPredicate.PropertyBag != null && applyLabelPredicate.PropertyBag.Any())
			{
				xmlWriter.WriteStartElement("properties");
				foreach (KeyValuePair<Property, Value> item in applyLabelPredicate.PropertyBag)
				{
					xmlWriter.WriteStartElement("property");
					xmlWriter.WriteAttributeString("name", item.Key.Name);
					xmlWriter.WriteAttributeString("value", item.Value.ParsedValue.ToString());
					xmlWriter.WriteAttributeString("type", item.Key.Type.ToString());
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
			SaveSettings(xmlWriter, applyLabelPredicate.ApplySettings);
			xmlWriter.WriteEndElement();
		}
		else
		{
			base.SaveSubCondition(xmlWriter, condition);
		}
	}

	private void SaveLabelAction(XmlWriter xmlWriter, object labelAction)
	{
		ArgumentValidator.ThrowIfWrongType("labelAction", labelAction, typeof(LabelAction));
		LabelAction labelAction2 = (LabelAction)labelAction;
		xmlWriter.WriteStartElement("labelAction");
		if (!string.IsNullOrWhiteSpace(labelAction2.Type))
		{
			xmlWriter.WriteAttributeString("type", labelAction2.Type.ToLower());
		}
		if (!string.IsNullOrWhiteSpace(labelAction2.SubType))
		{
			xmlWriter.WriteAttributeString("subType", labelAction2.SubType.ToLower());
		}
		if (labelAction2.Settings != null && labelAction2.Settings.Any())
		{
			foreach (KeyValuePair<string, string> setting in labelAction2.Settings)
			{
				SaveSetting(xmlWriter, setting);
			}
		}
		xmlWriter.WriteEndElement();
	}
}
