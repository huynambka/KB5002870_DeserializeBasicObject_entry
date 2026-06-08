using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.DataMacros;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Access.SharedClient.Logic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Logic;

internal class RuleAxlConverter
{
	private const string OldFieldPrefix = "Old.";

	private const string StageFieldName = "Stage";

	private const string SendEmailActionName = "SendEmail";

	private const string UpdateFunctionName = "Update";

	private const string CurrentStageKey = "CurrentStage";

	private const string CurrentStageStatusKey = "CurrentStageStatus";

	private const string NextStageKey = "NextStage";

	private const string RejectedStatusKey = "RejectedStatus";

	private const string ApprovedStatusKey = "ApprovedStatus";

	private static readonly string[] SendEmailParameters = new string[5] { "To", "Cc", "Bcc", "Subject", "Body" };

	protected readonly Rule m_rule;

	public RuleAxlConverter(Rule rule)
	{
		m_rule = rule;
	}

	public static DataMacroEventType GetDataMacroEventTypeFromRule(Rule rule)
	{
		if (rule == null || rule.Trigger == null)
		{
			ULS.SendTraceTag(6624329u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Unexpected, "Rule or trigger must not be null.");
			throw new ArgumentNullException("rule");
		}
		switch (rule.Trigger.TriggerType)
		{
		case TriggerType.ItemAdded:
			return DataMacroEventType.AfterInsert;
		case TriggerType.ItemChanged:
		case TriggerType.StageApproved:
		case TriggerType.StageRejected:
		case TriggerType.StageResubmitted:
		case TriggerType.DataValidation:
			return DataMacroEventType.AfterUpdate;
		default:
			ULS.SendTraceTag(6624330u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Unexpected, "Unexpected rule trigger type: {0}", rule.Trigger.TriggerType);
			throw new ArgumentOutOfRangeException("rule");
		}
	}

	public virtual XElement GenerateAxl()
	{
		XElement axl = GenerateActionAxl();
		axl = AddTriggerConditionsToAxl(axl);
		axl = AddApprovalConditionsToAxl(axl);
		return AddUpdateConditionToAxl(axl);
	}

	protected static bool TriggerHasConditions(RuleTrigger trigger)
	{
		if (trigger.Conditions != null)
		{
			return trigger.Conditions.Length > 0;
		}
		return false;
	}

	private XElement AddUpdateConditionToAxl(XElement axl)
	{
		if (RuleRequiresUpdateCondition())
		{
			int num = m_rule.Trigger.Conditions.Length;
			XElement xElement = CreateUpdateExpression(GetSourceField(0));
			for (int i = 1; i < num; i++)
			{
				xElement = ExpressionAxlBuilder.OrCondition(xElement, CreateUpdateExpression(GetSourceField(i)));
			}
			return CreateConditionalBlock(xElement, axl);
		}
		return axl;
	}

	private bool RuleRequiresUpdateCondition()
	{
		RuleTrigger trigger = m_rule.Trigger;
		if (trigger.TriggerType == TriggerType.ItemChanged)
		{
			return TriggerHasConditions(trigger);
		}
		return false;
	}

	protected XElement BuildTriggerConditions()
	{
		int num = m_rule.Trigger.Conditions.Length;
		XElement xElement = CreateConditionExpression(GetSourceField(0), GetSourceText(0), GetOperator(0), GetIsFieldSelectedAsRightOperand(0));
		for (int i = 1; i < num; i++)
		{
			xElement = ExpressionAxlBuilder.AndCondition(xElement, CreateConditionExpression(GetSourceField(i), GetSourceText(i), GetOperator(i), GetIsFieldSelectedAsRightOperand(i)));
		}
		return xElement;
	}

	private XElement AddTriggerConditionsToAxl(XElement axl)
	{
		if (TriggerHasConditions(m_rule.Trigger))
		{
			return CreateConditionalBlock(BuildTriggerConditions(), axl);
		}
		return axl;
	}

	private XElement AddApprovalConditionsToAxl(XElement axl)
	{
		return m_rule.Trigger.TriggerType switch
		{
			TriggerType.StageApproved => AddStageApprovedConditions(axl), 
			TriggerType.StageResubmitted => AddStageResubmittedConditions(axl), 
			TriggerType.StageRejected => AddStageRejectedConditions(axl), 
			_ => axl, 
		};
	}

	private XElement AddStageApprovedConditions(XElement axl)
	{
		string triggerParameterValue = GetTriggerParameterValue("CurrentStage");
		string triggerParameterValue2 = GetTriggerParameterValue("CurrentStageStatus");
		string triggerParameterValue3 = GetTriggerParameterValue("NextStage");
		return CreateConditionalBlock(ExpressionAxlBuilder.AndCondition(ExpressionAxlBuilder.AndCondition(ExpressionAxlBuilder.EqualityTest("Old.Stage", triggerParameterValue), ExpressionAxlBuilder.EqualityTest("Stage", triggerParameterValue3)), ExpressionAxlBuilder.EqualityTest("Old." + triggerParameterValue2, GetTriggerParameterValue("ApprovedStatus"))), axl);
	}

	private XElement AddStageRejectedConditions(XElement axl)
	{
		string triggerParameterValue = GetTriggerParameterValue("CurrentStageStatus");
		return CreateConditionalBlock(ExpressionAxlBuilder.AndCondition(ExpressionAxlBuilder.EqualityTest("Old." + triggerParameterValue, ""), ExpressionAxlBuilder.EqualityTest(triggerParameterValue, GetTriggerParameterValue("RejectedStatus"))), axl);
	}

	private XElement AddStageResubmittedConditions(XElement axl)
	{
		string triggerParameterValue = GetTriggerParameterValue("CurrentStageStatus");
		return CreateConditionalBlock(ExpressionAxlBuilder.AndCondition(ExpressionAxlBuilder.EqualityTest("Old." + triggerParameterValue, GetTriggerParameterValue("RejectedStatus")), ExpressionAxlBuilder.EqualityTest(triggerParameterValue, "")), axl);
	}

	private string GetTriggerParameterValue(string key)
	{
		return (string)m_rule.Trigger.ParameterValues.Single((ParameterValue parameter) => string.Equals(parameter.Name, key, StringComparison.OrdinalIgnoreCase)).Value;
	}

	private XElement GenerateActionAxl()
	{
		return GetActionType() switch
		{
			ActionType.EditRecord => GenerateEditRecordActionAxl(), 
			ActionType.SendEmail => GenerateSendEmailActionAxl(), 
			_ => throw new NotImplementedException(), 
		};
	}

	private static XElement CreateUpdateExpression(string fieldName)
	{
		return ExpressionAxlBuilder.FunctionCall("Update", ExpressionAxlBuilder.Identifier(fieldName));
	}

	protected static XElement CreateConditionExpression(string identifier, string rightOperand, OperatorType operatorType, bool isFieldSelectedAsRightOperand)
	{
		XElement left = ExpressionAxlBuilder.OperandXElement(identifier, isField: true);
		if (string.IsNullOrEmpty(rightOperand) && operatorType != OperatorType.Equal && operatorType != OperatorType.NotEqual && operatorType != OperatorType.IsChanged)
		{
			throw new ArgumentNullException("rightOperand");
		}
		XElement right = (string.IsNullOrEmpty(rightOperand) ? null : ExpressionAxlBuilder.OperandXElement(rightOperand, isFieldSelectedAsRightOperand));
		switch (operatorType)
		{
		case OperatorType.Equal:
			if (!string.IsNullOrEmpty(rightOperand))
			{
				return ExpressionAxlBuilder.NonNullEqualityTest(left, right);
			}
			return ExpressionAxlBuilder.IsNullOrEmptyTest(left);
		case OperatorType.NotEqual:
			if (!string.IsNullOrEmpty(rightOperand))
			{
				return ExpressionAxlBuilder.NonNullNonEqualityTest(left, right);
			}
			return ExpressionAxlBuilder.IsNonNullNorEmptyTest(left);
		case OperatorType.GreaterThan:
			return ExpressionAxlBuilder.GreaterThanTest(left, right);
		case OperatorType.LessThan:
			return ExpressionAxlBuilder.LessThanTest(left, right);
		case OperatorType.IsBefore:
			return ExpressionAxlBuilder.IsBeforeTest(left, right);
		case OperatorType.IsAfter:
			return ExpressionAxlBuilder.IsAfterTest(left, right);
		case OperatorType.Contains:
			right = (isFieldSelectedAsRightOperand ? ExpressionAxlBuilder.IdentifierWithWildcard(rightOperand) : ExpressionAxlBuilder.OperandXElement("%" + rightOperand + "%", isField: false));
			return ExpressionAxlBuilder.ContainsTest(left, right);
		case OperatorType.NotContains:
			right = (isFieldSelectedAsRightOperand ? ExpressionAxlBuilder.IdentifierWithWildcard(rightOperand) : ExpressionAxlBuilder.OperandXElement("%" + rightOperand + "%", isField: false));
			return ExpressionAxlBuilder.NotContainsTest(left, right);
		case OperatorType.IsChanged:
			return ExpressionAxlBuilder.IsChangedTest(left);
		default:
			throw new ArgumentException("Invalid Operator Type for Rules");
		}
	}

	private static XElement CreateCondition(XElement expression)
	{
		return MacroElement("Condition", ExpressionAxlBuilder.CreateTopLevelExpressionElement(expression));
	}

	public static XElement GetChildElement(XElement element, string macroElementLocalName)
	{
		return element.Element(Axl.AxlNamespace + macroElementLocalName);
	}

	public static XElement MacroElement(string macroElementLocalName, params object[] content)
	{
		return new XElement(Axl.AxlNamespace + macroElementLocalName, content);
	}

	public static XAttribute MacroAttribute(string macroAttributeName, object value)
	{
		return new XAttribute(macroAttributeName, value);
	}

	private static XElement CreateConditionalBlock(XElement condition, XElement action)
	{
		return MacroElement("ConditionalBlock", MacroElement("If", CreateCondition(condition), MacroElement("Statements", action)));
	}

	private string GetEmailActionArgument(string argumentName)
	{
		ParameterValue[] parameterValues = m_rule.Action.ParameterValues;
		foreach (ParameterValue parameterValue in parameterValues)
		{
			if (string.Equals(parameterValue.Name, argumentName, StringComparison.Ordinal))
			{
				return (string)parameterValue.Value;
			}
		}
		return null;
	}

	private XElement GenerateEditRecordActionAxl()
	{
		int targetCount = GetTargetCount();
		XElement[] array = new XElement[targetCount];
		for (int i = 0; i < targetCount; i++)
		{
			array[i] = MacroElement("Action", MacroAttribute("Name", "SetField"), MacroElement("Argument", MacroAttribute("Name", "Field"), GetTargetField(i)), MacroElement("ExpressionArgument", MacroAttribute("Name", "Value"), ExpressionAxlBuilder.CreateTopLevelExpressionElement(CreateTargetTextLiteral(GetTargetText(i)))));
		}
		return MacroElement("EditRecord", MacroElement("Data"), MacroElement("Statements", array));
	}

	private static XElement CreateTargetTextLiteral(string targetText)
	{
		if (!string.IsNullOrEmpty(targetText))
		{
			return ExpressionAxlBuilder.StringLiteral(targetText);
		}
		return ExpressionAxlBuilder.NullLiteral();
	}

	private XElement GenerateSendEmailActionAxl()
	{
		XElement xElement = MacroElement("Action", MacroAttribute("Name", "SendEmail"));
		string[] sendEmailParameters = SendEmailParameters;
		foreach (string text in sendEmailParameters)
		{
			string emailActionArgument = GetEmailActionArgument(text);
			if (!string.IsNullOrEmpty(emailActionArgument))
			{
				XElement xElement2 = ExpressionAxlBuilder.CreateTopLevelExpressionElement(RuleExpressionParser.Parse(emailActionArgument));
				XElement content = MacroElement("ExpressionArgument", MacroAttribute("Name", text), xElement2);
				xElement.Add(content);
			}
		}
		return xElement;
	}

	private ActionType GetActionType()
	{
		return m_rule.Action.ActionType;
	}

	protected string GetSourceField(int triggerId)
	{
		return m_rule.Trigger.Conditions[triggerId].Left;
	}

	protected string GetSourceText(int triggerId)
	{
		return m_rule.Trigger.Conditions[triggerId].Right;
	}

	protected OperatorType GetOperator(int triggerId)
	{
		return m_rule.Trigger.Conditions[triggerId].Operator;
	}

	protected bool GetIsFieldSelectedAsRightOperand(int triggerId)
	{
		return m_rule.Trigger.Conditions[triggerId].IsFieldSelectedAsRightOperand;
	}

	private object GetTargetField(int actionId)
	{
		return m_rule.Action.ParameterValues[actionId].Name;
	}

	private string GetTargetText(int actionId)
	{
		return Convert.ToString(m_rule.Action.ParameterValues[actionId].Value, CultureInfo.InvariantCulture);
	}

	private int GetTargetCount()
	{
		return m_rule.Action.ParameterValues.Length;
	}
}
