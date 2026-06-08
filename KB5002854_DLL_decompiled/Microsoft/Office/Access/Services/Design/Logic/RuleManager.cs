using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.DataMacros;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Access.SharedClient.Logic;

namespace Microsoft.Office.Access.Services.Design.Logic;

internal static class RuleManager
{
	private static readonly DataMacroEventType[] SupportedEventTypes = new DataMacroEventType[3]
	{
		DataMacroEventType.AfterInsert,
		DataMacroEventType.AfterUpdate,
		DataMacroEventType.AfterDelete
	};

	public static IEnumerable<Rule> GetRules(XElement tableDefinition)
	{
		return SupportedEventTypes.SelectMany((DataMacroEventType eventType) => GetRules(tableDefinition, eventType));
	}

	public static UpdateResult InsertRules(IAccessObjectUpdater objectUpdater, IEnumerable<Rule> ruleSet)
	{
		XElement definition = objectUpdater.GetDefinition();
		DataMacroEventType[] supportedEventTypes = SupportedEventTypes;
		foreach (DataMacroEventType eventType in supportedEventTypes)
		{
			RegenerateRulesIntoTable(eventType, ruleSet, definition);
		}
		return objectUpdater.UpdateDefinition(definition);
	}

	public static IEnumerable<Rule> AddIdsToRules(IEnumerable<Rule> rules)
	{
		foreach (Rule rule in rules)
		{
			rule.Id = Guid.NewGuid().ToString();
			yield return rule;
		}
	}

	private static IEnumerable<Rule> GetRulesCollectionOfEventType(IEnumerable<Rule> rules, DataMacroEventType eventType)
	{
		return rules.Where((Rule rule) => RuleAxlConverter.GetDataMacroEventTypeFromRule(rule) == eventType);
	}

	private static void RegenerateRulesIntoTable(DataMacroEventType eventType, IEnumerable<Rule> allRules, XElement tableDefinition)
	{
		bool flag = false;
		RemoveMacrosFromTable(eventType, tableDefinition);
		IEnumerable<Rule> rulesCollectionOfEventType = GetRulesCollectionOfEventType(allRules, eventType);
		if (!rulesCollectionOfEventType.Any())
		{
			return;
		}
		XElement macroStatements = FindMacroStatementsElement(tableDefinition, eventType);
		foreach (Rule item in rulesCollectionOfEventType)
		{
			if (ActionType.ShowErrorMessage == item.Action.ActionType)
			{
				if (eventType == DataMacroEventType.AfterUpdate)
				{
					XElement ruleStatement = CreateValidationStatements(item);
					AddSerializedRuleToMacroStatements(item, Guid.Parse(item.Id), macroStatements);
					Table.AddCheckConstraintToTableDefinition(tableDefinition, ruleStatement);
					flag = true;
				}
			}
			else
			{
				AddActionToMacroStatements(item, macroStatements);
				AddSerializedRuleToMacroStatements(item, Guid.Parse(item.Id), macroStatements);
				flag = true;
			}
		}
		if (flag)
		{
			XElement macroDefinition = WrapMacroStatementsInEventDataMacroAxl(eventType, macroStatements);
			Table.AddDataMacroToTableDefinition(tableDefinition, macroDefinition);
		}
	}

	private static void RemoveMacrosFromTable(DataMacroEventType eventType, XContainer tableDefinition)
	{
		XElement xElement = FindDataMacroElementByEventType(tableDefinition, eventType);
		xElement.ReplaceNodes(null);
		if (DataMacroEventType.AfterUpdate == eventType)
		{
			RemoveDataValidationFromTable(tableDefinition);
		}
	}

	private static void RemoveDataValidationFromTable(XContainer tableDefinition)
	{
		IEnumerable<XElement> source = tableDefinition.Descendants(TableDefinition.CheckConstraintElement);
		source.Remove();
	}

	private static XElement WrapMacroStatementsInEventDataMacroAxl(DataMacroEventType eventType, XElement macroStatements)
	{
		return RuleAxlConverter.MacroElement("DataMacro", RuleAxlConverter.MacroAttribute("Event", eventType), macroStatements);
	}

	private static void AddActionToMacroStatements(Rule rule, XContainer macroStatements)
	{
		XElement content = new RuleAxlConverter(rule).GenerateAxl();
		macroStatements.Add(content);
	}

	private static XElement CreateValidationStatements(Rule rule)
	{
		return new RuleAxlConverterDataValidation(rule).GenerateAxl();
	}

	private static void AddSerializedRuleToMacroStatements(Rule rule, Guid ruleId, XContainer macroStatements)
	{
		XElement content = SerializeRuleToStatementGroup(rule, ruleId);
		macroStatements.Add(content);
	}

	private static XElement FindDataMacroElementByEventType(XContainer tableDefinition, DataMacroEventType eventType)
	{
		foreach (XElement item in tableDefinition.Descendants(Axl.AxlNamespace + "DataMacro"))
		{
			if (ElementHasSpecifiedEventTypeAttribute(item, eventType))
			{
				return item;
			}
		}
		throw new InvalidOperationException();
	}

	private static XElement FindMacroStatementsElement(XContainer tableDefinition, DataMacroEventType eventType)
	{
		XElement xElement = FindDataMacroElementByEventType(tableDefinition, eventType);
		XElement xElement2 = xElement.Element(Axl.AxlNamespace + "Statements");
		if (xElement2 == null)
		{
			xElement2 = RuleAxlConverter.MacroElement("Statements");
			xElement.Add(xElement2);
		}
		return xElement2;
	}

	private static bool ElementHasSpecifiedEventTypeAttribute(XElement element, DataMacroEventType eventType)
	{
		string a = (string)element.Attribute("Event");
		return string.Equals(a, eventType.ToString(), StringComparison.Ordinal);
	}

	private static IEnumerable<Rule> GetRules(XElement tableDefinition, DataMacroEventType eventType)
	{
		if (!Table.TryGetDataMacroDefinition(tableDefinition, eventType, out var macroAxl))
		{
			yield break;
		}
		RuleSerializer serializer = new RuleSerializer();
		foreach (XElement ruleBlock in GetRuleStatementGroups(macroAxl))
		{
			string serializedRule = AssembleCommentBlocksIntoSingleString(ruleBlock);
			yield return serializer.Deserialize(serializedRule);
		}
	}

	private static string AssembleCommentBlocksIntoSingleString(XContainer ruleBlock)
	{
		StringBuilder stringBuilder = new StringBuilder(8192);
		foreach (XElement item in ruleBlock.Descendants(Axl.AxlNamespace + "Comment"))
		{
			stringBuilder.Append(item.Value);
		}
		return stringBuilder.ToString();
	}

	private static IEnumerable<XElement> GetRuleStatementGroups(XContainer macroAxl)
	{
		foreach (XElement ruleBlock in macroAxl.Descendants(Axl.AxlNamespace + "StatementGroup"))
		{
			string description = (string)ruleBlock.Attribute("Description");
			if (RuleIdHelper.IsValidRuleId(description))
			{
				yield return ruleBlock;
			}
		}
	}

	private static XElement SerializeRuleToStatementGroup(Rule rule, Guid ruleId)
	{
		RuleSerializer ruleSerializer = new RuleSerializer();
		XElement xElement = RuleAxlConverter.MacroElement("Statements");
		foreach (string item in ruleSerializer.Serialize(rule).SplitIntoChunks(1024))
		{
			xElement.Add(RuleAxlConverter.MacroElement("Comment", item));
		}
		return RuleAxlConverter.MacroElement("StatementGroup", RuleAxlConverter.MacroAttribute("Collapsed", true), RuleAxlConverter.MacroAttribute("Description", RuleIdHelper.GenerateRuleIdString(ruleId)), xElement);
	}
}
