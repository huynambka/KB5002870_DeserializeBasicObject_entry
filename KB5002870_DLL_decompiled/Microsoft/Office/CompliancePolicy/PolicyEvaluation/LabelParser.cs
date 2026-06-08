using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class LabelParser : RuleParser
{
	private static readonly IPolicyParserFactory parserFactory = new SimplePolicyParserFactory();

	public LabelParser()
		: base(parserFactory, LabelSerializer.RequiredMinVersion)
	{
	}

	protected override void CreateRuleSubElements(PolicyRule rule, XmlReader reader)
	{
		base.CreateRuleSubElements(rule, reader);
		if (IsTag(reader, "labelAction"))
		{
			rule.LabelActions = new List<object>();
			while (IsTag(reader, "labelAction"))
			{
				rule.LabelActions.Add(ParseLabelAction(reader));
			}
		}
	}

	protected override Condition CreateSubCondition(string conditionName, XmlReader reader)
	{
		if ("apply".Equals(conditionName, StringComparison.OrdinalIgnoreCase))
		{
			ApplyLabelPredicate applyLabelPredicate = new ApplyLabelPredicate(reader.GetAttribute("key"), reader.GetAttribute("value"));
			ReadNext(reader);
			if (IsTag(reader, "properties"))
			{
				applyLabelPredicate.PropertyBag = ParseProperties(reader);
			}
			if (IsTag(reader, "settings"))
			{
				ReadNext(reader);
				applyLabelPredicate.ApplySettings = ParseSettings(reader);
			}
			return applyLabelPredicate;
		}
		return base.CreateSubCondition(conditionName, reader);
	}

	private IList<KeyValuePair<Property, Value>> ParseProperties(XmlReader reader)
	{
		if (IsTag(reader, "properties"))
		{
			List<KeyValuePair<Property, Value>> list = new List<KeyValuePair<Property, Value>>();
			ReadNext(reader);
			while (IsTag(reader, "property"))
			{
				list.Add(ParseProperty(reader));
				ReadNext(reader);
				if (reader.NodeType == XmlNodeType.EndElement)
				{
					if (!(reader.Name == "property"))
					{
						break;
					}
					ReadNext(reader);
				}
			}
			if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "properties")
			{
				ReadNext(reader);
			}
			return list;
		}
		return null;
	}

	private KeyValuePair<Property, Value> ParseProperty(XmlReader reader)
	{
		string propertyName = null;
		string value = null;
		string typeName = null;
		while (reader.MoveToNextAttribute())
		{
			switch (reader.Name)
			{
			case "name":
				propertyName = reader.Value;
				break;
			case "value":
				value = reader.Value;
				break;
			case "type":
				typeName = reader.Value;
				break;
			}
		}
		return new KeyValuePair<Property, Value>(Property.CreateProperty(propertyName, typeName), new Value(value));
	}

	private LabelAction ParseLabelAction(XmlReader reader)
	{
		LabelAction labelAction = null;
		if (IsTag(reader, "labelAction"))
		{
			labelAction = new LabelAction();
			while (reader.MoveToNextAttribute())
			{
				switch (reader.Name)
				{
				case "type":
					labelAction.Type = reader.Value;
					break;
				case "subType":
					labelAction.SubType = reader.Value;
					break;
				}
			}
			ReadNext(reader);
			labelAction.Settings = ParseSettings(reader);
			if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "labelAction")
			{
				ReadNext(reader);
			}
		}
		return labelAction;
	}
}
