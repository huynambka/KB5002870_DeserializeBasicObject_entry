using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PropertyRuleCollection
{
	private static string DefaultRule = "1=1";

	private List<PropertyRule> _PropertyRules;

	[DataMember]
	public List<PropertyRule> PropertyRules
	{
		get
		{
			return _PropertyRules;
		}
		set
		{
			_PropertyRules = value;
		}
	}

	public PropertyRuleCollection()
	{
		_PropertyRules = new List<PropertyRule>();
	}

	public PropertyRuleCollection(List<PropertyRule> rules)
	{
		_PropertyRules = rules;
	}

	public void Add(PropertyRule rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		_PropertyRules.Add(rule);
	}

	public bool AlwaysMatches()
	{
		return _PropertyRules.Count == 0;
	}

	public override string ToString()
	{
		return ToExpression();
	}

	public string ToExpression()
	{
		if (AlwaysMatches())
		{
			return DefaultRule;
		}
		string text = string.Empty;
		List<PropertyRule> list = new List<PropertyRule>();
		List<PropertyRule> list2 = new List<PropertyRule>();
		foreach (PropertyRule propertyRule in PropertyRules)
		{
			if (propertyRule.RuleNameLSID.HasValue)
			{
				list.Add(propertyRule);
			}
			else
			{
				list2.Add(propertyRule);
			}
		}
		bool flag = true;
		foreach (PropertyRule item in list)
		{
			if (!flag)
			{
				text += " OR ";
			}
			else
			{
				text = "(";
				flag = false;
			}
			text += "(";
			text += item.ToString();
			text += ")";
		}
		if (!flag)
		{
			text += ")";
		}
		flag = true;
		foreach (PropertyRule item2 in list2)
		{
			if (!flag || list.Count > 0)
			{
				text += " AND ";
			}
			text += "(";
			text += item2.ToString();
			text += ")";
			flag = false;
		}
		return text;
	}

	public string ToXml()
	{
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter();
		using XmlTextWriter writer = new XmlTextWriter(stringWriter);
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(PropertyRuleCollection));
		dataContractSerializer.WriteObject(writer, this);
		return stringWriter.ToString();
	}

	internal bool Validate()
	{
		foreach (PropertyRule propertyRule in PropertyRules)
		{
			if (!propertyRule.Validate())
			{
				return false;
			}
		}
		return true;
	}
}
