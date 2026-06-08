using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class RuleAction : IBinarySerializable
{
	protected ParsedXPath _condition;

	protected RulesType _type;

	protected RulesRuleSet _rulesSet;

	protected string _ruleCaption;

	internal RulesRuleSet RulesSet => _rulesSet;

	internal ParsedXPath Condition => _condition;

	internal RulesType Type => _type;

	internal string RuleCaption => _ruleCaption;

	internal RuleAction(ParsedXPath condition, RulesType type, RulesRuleSet rulesSet, string ruleCaption)
	{
		_condition = condition;
		_type = type;
		_rulesSet = rulesSet;
		_ruleCaption = ruleCaption;
	}

	protected RuleAction()
	{
	}

	internal static RuleAction Deserialize(EnhancedBinaryReader reader, Solution solution, RulesRuleSet ruleSet)
	{
		RuleAction ruleAction = null;
		return (RulesType)reader.ReadUInt32() switch
		{
			RulesType.RulesAssignmentAction => new RulesAssignmentAction(reader, solution, ruleSet), 
			RulesType.RulesCloseDocAction => new RulesCloseDocAction(reader, solution, ruleSet), 
			RulesType.RulesQueryAction => new RulesQueryAction(reader, solution, ruleSet), 
			RulesType.RulesSubmitAction => new RulesSubmitAction(reader, solution, ruleSet), 
			RulesType.RulesSwitchViewAction => new RulesSwitchViewAction(reader, solution, ruleSet), 
			RulesType.RulesActionQueryListItem => new RulesActionQueryListItem(reader, solution, ruleSet), 
			RulesType.RulesExitRuleSet => new RulesExitRuleSetAction(reader, solution, ruleSet), 
			RulesType.RulesWebPartConnectionAction => new RulesWebPartConnectionAction(reader, solution, ruleSet), 
			RulesType.RulesChangeAdapterPropertyAction => new RulesChangeAdapterPropertyAction(reader, solution, ruleSet), 
			_ => throw new InvalidOperationException(), 
		};
	}

	internal static void EvaluateCustomControlForRuntimeUpdate(View view, string expressionString)
	{
		IEnumerator<CustomControlData> enumerator = view.CustomControlsCollection.GetEnumerator();
		if (string.IsNullOrEmpty(expressionString))
		{
			return;
		}
		while (enumerator.MoveNext())
		{
			if (expressionString.Contains(enumerator.Current.Snippet.BindingXPath.ExpressionString))
			{
				((CustomControl)enumerator.Current.Snippet.BaseControl).UseXmlDomToUpdateControl = true;
			}
		}
	}

	private static string EvaluateXPathExpression(XPathNavigator currentTarget, XPathExpression expr)
	{
		object obj = currentTarget.Evaluate(expr);
		string result = string.Empty;
		if (obj is XPathNodeIterator xPathNodeIterator)
		{
			if (xPathNodeIterator.MoveNext())
			{
				XPathNavigator current = xPathNodeIterator.Current;
				result = current.Value;
			}
		}
		else if (obj is bool)
		{
			result = (((bool)obj) ? "true" : "false");
		}
		else
		{
			using (ThreadCultureManager.TemporaryChangeTo(CultureInfo.InvariantCulture, CultureInfo.InvariantCulture))
			{
				result = obj.ToString();
			}
		}
		return result;
	}

	internal void EvaluateExpression(Document document, XPathNavigator currentTarget)
	{
		if (document.RulesState.ExitRuleSet)
		{
			return;
		}
		if (document.RulesState.ExceededMaximumStackDepth)
		{
			if (!document.RulesState.AddedWarning)
			{
				document.UserMessages.AddWarningMessage(UserMessages.GenericWarningMessage, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataActionsMaxDepthExceeded));
				document.RulesState.AddedWarning = true;
				Monitoring.LogEventTag(1831953463u, MonitoringEvent.IpfsRulesExceededStackDepth, document.Solution);
			}
			return;
		}
		switch (_type)
		{
		case RulesType.RulesAssignmentAction:
		{
			RulesAssignmentAction rulesAssignmentAction = this as RulesAssignmentAction;
			string newValue = EvaluateXPathExpression(currentTarget, rulesAssignmentAction.AssignmentExpression.GetExpression(currentTarget, ProcessorObject.ExecutionMode.Calculations));
			XPathNodeIterator xPathNodeIterator = currentTarget.Select(rulesAssignmentAction.TargetField.ExpressionClone);
			while (xPathNodeIterator.MoveNext())
			{
				document.RulesState.CurrentStackDepth++;
				if (RichTextBox.ContainsRichText(xPathNodeIterator.Current))
				{
					EventRichTextChange.SetValue(xPathNodeIterator.Current, newValue);
				}
				else
				{
					EventChange.SetValue(xPathNodeIterator.Current, newValue);
				}
				document.RulesState.CurrentStackDepth--;
			}
			break;
		}
		case RulesType.RulesCloseDocAction:
			document.UserMessages.AddCloseDocumentServerMessage(document);
			break;
		case RulesType.RulesQueryAction:
		{
			RulesQueryAction rulesQueryAction = this as RulesQueryAction;
			document.RulesState.CurrentStackDepth++;
			rulesQueryAction.ExecuteRule(document);
			document.RulesState.CurrentStackDepth--;
			break;
		}
		case RulesType.RulesSubmitAction:
		{
			RulesSubmitAction rulesSubmitAction = this as RulesSubmitAction;
			document.RulesState.CurrentStackDepth++;
			Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter dataAdapter = ((document.Solution.DataAdapters[rulesSubmitAction.SubmitAdapter] != document.Solution.DataAdapters.MainQueryAdapter) ? document.DataAdapters[rulesSubmitAction.SubmitAdapter] : document.DataAdapters[document.Solution.DataAdapters.MainQueryPairedSubmitName]);
			dataAdapter.Execute();
			document.RulesState.CurrentStackDepth--;
			break;
		}
		case RulesType.RulesSwitchViewAction:
		{
			RulesSwitchViewAction rulesSwitchViewAction = this as RulesSwitchViewAction;
			document.RulesState.CurrentStackDepth++;
			if (document.Solution.Views.TryGetValue(rulesSwitchViewAction.View, out var value))
			{
				document.CurrentView = value;
				document.RulesState.CurrentStackDepth--;
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSVIEWSWITCHRULE);
			}
			else
			{
				document.UserMessages.AddWarningMessage(new InfoPathLocalizedException(InfoPathResourceManager.Ids.ViewSwitchNoSuchView, rulesSwitchViewAction.View));
			}
			break;
		}
		case RulesType.RulesExitRuleSet:
			document.RulesState.ExitRuleSet = true;
			break;
		case RulesType.RulesActionQueryListItem:
			RulesActionQueryListItem.ExecuteRule(document);
			break;
		case RulesType.RulesWebPartConnectionAction:
			document.RoundtripFromWebPartConnection = true;
			break;
		case RulesType.RulesChangeAdapterPropertyAction:
		{
			RulesChangeAdapterPropertyAction rulesChangeAdapterPropertyAction = this as RulesChangeAdapterPropertyAction;
			document.RulesState.CurrentStackDepth++;
			if (document.DataAdapters[rulesChangeAdapterPropertyAction.Adapter] is Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterXmlFile dataAdapterXmlFile)
			{
				string fileUrl = EvaluateXPathExpression(currentTarget, rulesChangeAdapterPropertyAction.Expression.GetExpression(currentTarget, ProcessorObject.ExecutionMode.Calculations));
				dataAdapterXmlFile.FileUrl = fileUrl;
				dataAdapterXmlFile.UrlModifiedByRule = true;
			}
			document.RulesState.CurrentStackDepth--;
			break;
		}
		}
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
	}
}
