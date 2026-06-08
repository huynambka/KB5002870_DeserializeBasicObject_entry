using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public class RetentionTableViewerData : ITableViewerData
{
	private const char Separator = '\t';

	private const int DefaultColumnIndex = 3;

	public const int PeriodMin = 0;

	public const int PeriodMax = int.MaxValue;

	private readonly List<TableViewerHeader> m_headers;

	private readonly List<TableViewerRow> m_rows = new List<TableViewerRow>();

	private string m_defaultRuleId;

	public static readonly string DisplayValueDeleteAction = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskDeleteShort;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	public static readonly string DisplayValueRecycleAction = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskRecycleShort;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	public static readonly string CreationTriggerPrefix = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskCreationDateTrigger;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	public static readonly string LastModifyTriggerPrefix = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskLastModifyTrigger;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	public static readonly string YesText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyYes;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	public static readonly string NoText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyNo;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	private Dictionary<string, Guid> clientToServerIdMap = new Dictionary<string, Guid>();

	public List<IPolicyRuleAction> Actions { get; private set; }

	public IEnumerable<TableViewerHeader> Headers => m_headers;

	public IEnumerable<ITableViewerRow> Rows => m_rows;

	public int Columns => m_headers.Count;

	public RetentionTableViewerData(List<SPPolicyRule> rules, Guid? defRule)
	{
		m_defaultRuleId = (defRule.HasValue ? defRule.ToString() : null);
		m_headers = new List<TableViewerHeader>();
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskAction;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskTrigger;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskDefault;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		if (rules != null)
		{
			foreach (SPPolicyRule rule in rules)
			{
				if (rule.Rule.Actions.Count == 1)
				{
					Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action action = rule.Rule.Actions[0];
					if (action is SPRecycleAction || action is SPDeleteAction)
					{
						string text = rule.Identity.ToString();
						m_rows.Add(CreateRow(rule.Rule, text));
						clientToServerIdMap[text] = rule.Identity;
					}
				}
			}
		}
		Actions = new List<IPolicyRuleAction>();
	}

	private TableViewerRow CreateRow(PolicyRule rule, string clientId)
	{
		if (rule.Actions.Count != 1)
		{
			throw new InvalidOperationException("Policy rule with no or multiple actions cannot be edited here");
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add(rule.Name);
		list2.Add(rule.Name);
		list.Add(rule.Actions[0].Name);
		list2.Add(GetDisplayActionName(rule));
		list.Add(CreateTrigger(rule));
		list2.Add(GetDisplayTriggerName(rule));
		bool flag = clientId == m_defaultRuleId;
		list.Add(flag.ToString());
		list2.Add(flag ? YesText : NoText);
		return new TableViewerRow(clientId, list, list2);
	}

	public static string GetDisplayActionName(PolicyRule rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		if (rule.Actions.Count != 1)
		{
			throw new InvalidOperationException("only one action expected for document deletion rules");
		}
		string name = rule.Actions[0].Name;
		if (name == "RetentionExpire")
		{
			return DisplayValueDeleteAction;
		}
		if (name == "RetentionRecycle")
		{
			return DisplayValueRecycleAction;
		}
		throw new InvalidOperationException("only delete and recycle action supported for document deletion rules");
	}

	private static string CreateTrigger(PolicyRule rule)
	{
		GreaterThanPredicate predicate = GetPredicate(rule);
		return predicate.Value.ParsedValue.ToString() + " " + predicate.Property.Name;
	}

	public static string GetDisplayTriggerName(PolicyRule rule)
	{
		GreaterThanPredicate predicate = GetPredicate(rule);
		return GetDisplayTriggerPrefix(predicate.Property.Name) + " + " + predicate.Value.ParsedValue.ToString() + " " + GetDisplayTriggerProperty(predicate.Property.Name);
	}

	private static GreaterThanPredicate GetPredicate(PolicyRule rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		if (!(rule.Condition is QueryPredicate queryPredicate))
		{
			throw new InvalidOperationException("QueryPredicate type expected as condition");
		}
		if (!(queryPredicate.SubCondition is GreaterThanPredicate result))
		{
			throw new InvalidOperationException("QueryPredicate type expected to contain GreaterThanPredicate as subcondition");
		}
		return result;
	}

	private static string GetDisplayTriggerPrefix(string valueName)
	{
		string result;
		switch (valueName)
		{
		default:
			result = LastModifyTriggerPrefix;
			break;
		case "Item.AgeInDays":
		case "Item.AgeInMonths":
		case "Item.AgeInYears":
			result = CreationTriggerPrefix;
			break;
		}
		return result;
	}

	private static string GetDisplayTriggerProperty(string valueName)
	{
		switch (valueName)
		{
		case "Item.AgeInDays":
		case "Item.ModifiedAgeInDays":
			return SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskPeriodDays;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		case "Item.AgeInMonths":
		case "Item.ModifiedAgeInMonths":
			return SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskPeriodMonths;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		case "Item.AgeInYears":
		case "Item.ModifiedAgeInYears":
			return SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionTaskPeriodYears;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		default:
			throw new InvalidOperationException("Cannot lookup display value for unknown task retention trigger name: " + valueName);
		}
	}

	private static GreaterThanPredicate ParseTrigger(string triggerStr)
	{
		string[] array = triggerStr.Split(new string[1] { " " }, StringSplitOptions.RemoveEmptyEntries);
		Property property = new Property(array[1], typeof(int));
		List<string> list = new List<string>();
		list.Add(array[0]);
		List<string> entries = list;
		return new GreaterThanPredicate(property, entries);
	}

	private PolicyRule ParseRule(List<string> rowData, string clientId)
	{
		if (rowData == null)
		{
			throw new ArgumentNullException("rowData");
		}
		PolicyRule policyRule = new PolicyRule();
		policyRule.Name = rowData[0];
		policyRule.Actions = new List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> { (rowData[1] == "RetentionExpire") ? ((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action)new SPDeleteAction()) : ((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action)new SPRecycleAction()) };
		GreaterThanPredicate subcondition = ParseTrigger(rowData[2]);
		policyRule.Condition = new QueryPredicate(subcondition);
		if (bool.Parse(rowData[3]))
		{
			m_defaultRuleId = clientId;
		}
		else if (m_defaultRuleId == clientId)
		{
			m_defaultRuleId = null;
		}
		return policyRule;
	}

	public void AddRow(string clientId, List<string> rowData)
	{
		PolicyRule rule = ParseRule(rowData, clientId);
		Guid guid = Guid.NewGuid();
		Actions.Add(new PolicyRuleAddAction(rule, guid));
		m_rows.Add(CreateRow(rule, clientId));
		clientToServerIdMap.Add(clientId, guid);
	}

	public void RemoveRow(string id)
	{
		if (!clientToServerIdMap.TryGetValue(id, out var value))
		{
			throw new ArgumentException("id is not found for delete");
		}
		Actions.Add(new PolicyRuleRemoveAction(value));
		int index = m_rows.FindIndex((TableViewerRow row) => row.Id == id);
		if (m_defaultRuleId == id)
		{
			m_defaultRuleId = null;
		}
		clientToServerIdMap.Remove(id);
		m_rows.RemoveAt(index);
	}

	public void UpdateRow(string id, List<string> rowData)
	{
		if (!clientToServerIdMap.TryGetValue(id, out var value))
		{
			throw new ArgumentException("id is not found for update");
		}
		PolicyRule rule = ParseRule(rowData, id);
		Actions.Add(new PolicyRuleUpdateAction(value, rule));
		int index = m_rows.FindIndex((TableViewerRow row) => row.Id == id);
		m_rows[index] = CreateRow(rule, id);
	}

	internal Guid? GetDefaultRuleId()
	{
		if (m_defaultRuleId == null)
		{
			return null;
		}
		if (clientToServerIdMap.TryGetValue(m_defaultRuleId, out var value))
		{
			return value;
		}
		throw new ArgumentException("cannot find default id");
	}
}
