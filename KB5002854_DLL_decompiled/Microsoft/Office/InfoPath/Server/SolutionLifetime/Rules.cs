using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Rules : ISolutionComponent, IBinarySerializable
{
	private Solution _solution;

	private List<RulesRuleSet> _ruleSets;

	internal List<RulesRuleSet> RuleSets => _ruleSets;

	internal Rules(Solution solution)
	{
		_solution = solution;
		_ruleSets = new List<RulesRuleSet>();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectList(_ruleSets);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_ruleSets = new List<RulesRuleSet>();
		reader.ReadObjectList(_ruleSets, delegate(EnhancedBinaryReader innerReader, out RulesRuleSet newObj)
		{
			newObj = new RulesRuleSet(reader, _solution);
			EventSystemHookUp(newObj);
		});
	}

	public void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		XmlNamespaceManager xmlNamespaceManager = null;
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("xsf:ruleSets", solutionNamespaceManager);
		if (xPathNavigator == null)
		{
			return;
		}
		foreach (XPathNavigator item in xPathNavigator.Select("xsf:ruleSet", solutionNamespaceManager))
		{
			RulesRuleSet rulesRuleSet = new RulesRuleSet();
			foreach (XPathNavigator item2 in item.Select("xsf:rule", solutionNamespaceManager))
			{
				RuleAction ruleAction = null;
				string attribute = item2.GetAttribute("isEnabled", string.Empty);
				string text = item2.GetAttribute("condition", string.Empty);
				string attribute2 = item2.GetAttribute("caption", string.Empty);
				if (attribute == "no")
				{
					continue;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = "true()";
				}
				xmlNamespaceManager = XPathManager.GetNamespaceManagerFromNavigator(item2);
				ParsedXPath condition = _solution.XPathManager.CreateXPath(text, xmlNamespaceManager, ConverterLogId.ConverterXPathParsingFailedRules, ConverterLogLocation.Manifest(item2));
				if (!item2.MoveToFirstChild())
				{
					continue;
				}
				do
				{
					switch (item2.Name)
					{
					case "xsf:assignmentAction":
					{
						string attribute6 = item2.GetAttribute("targetField", string.Empty);
						ParsedXPath targetField = _solution.XPathManager.CreateXPath(attribute6, xmlNamespaceManager, ConverterLogId.ConverterXPathParsingFailedRules, ConverterLogLocation.Manifest(item2));
						ParsedXPath expression = _solution.XPathManager.CreateXPath(item2.GetAttribute("expression", string.Empty), xmlNamespaceManager, ConverterLogId.ConverterXPathParsingFailedRules, ConverterLogLocation.Manifest(item2));
						ruleAction = new RulesAssignmentAction(condition, targetField, expression, rulesRuleSet, attribute2);
						break;
					}
					case "xsf:queryAction":
					{
						string attribute8 = item2.GetAttribute("adapter", string.Empty);
						ruleAction = new RulesQueryAction(condition, attribute8, rulesRuleSet, attribute2);
						break;
					}
					case "xsf:submitAction":
					{
						string attribute7 = item2.GetAttribute("adapter", string.Empty);
						ruleAction = new RulesSubmitAction(condition, attribute7, rulesRuleSet, attribute2);
						break;
					}
					case "xsf:closeDocumentAction":
					{
						ruleAction = new RulesCloseDocAction(condition, rulesRuleSet, attribute2);
						XPathNavigator xPathNavigator4 = item2.SelectSingleNode("@promptToSaveChanges");
						if (xPathNavigator4.Value == "yes")
						{
							_solution.ConverterLog.Add(ConverterLogId.RulesInvalidRulePromptClose, ConverterLogLocation.Manifest(xPathNavigator4));
						}
						break;
					}
					case "xsf:switchViewAction":
					{
						string attribute5 = item2.GetAttribute("view", string.Empty);
						ruleAction = new RulesSwitchViewAction(condition, attribute5, rulesRuleSet, attribute2);
						break;
					}
					case "xsf:exitRuleSet":
						ruleAction = new RulesExitRuleSetAction(condition, rulesRuleSet, attribute2);
						break;
					case "xsf:dialogBoxMessageAction":
						_solution.ConverterLog.Add(ConverterLogId.RulesInvalidRuleDialogMessageBox, ConverterLogLocation.Manifest(item2));
						break;
					case "xsf:dialogBoxExpressionAction":
						_solution.ConverterLog.Add(ConverterLogId.RulesInvalidRuleDialogExpression, ConverterLogLocation.Manifest(item2));
						break;
					case "xsf:signSignatureLineAction":
						_solution.ConverterLog.Add(ConverterLogId.RulesInvalidRuleSignSignatureLine, ConverterLogLocation.Manifest(item2));
						break;
					case "xsf:webPartConnectionAction":
						ruleAction = new RulesWebPartConnectionAction(condition, rulesRuleSet, attribute2);
						break;
					case "xsf:changeAdapterProperty":
					{
						string attribute3 = item2.GetAttribute("adapter", string.Empty);
						string attribute4 = item2.GetAttribute("xsf:changeAdapterProperty", string.Empty);
						ParsedXPath expression = _solution.XPathManager.CreateXPath(item2.GetAttribute("expression", string.Empty), xmlNamespaceManager, ConverterLogId.ConverterXPathParsingFailedRules, ConverterLogLocation.Manifest(item2));
						ruleAction = new RulesChangeAdapterPropertyAction(condition, attribute3, attribute4, expression, rulesRuleSet, attribute2);
						break;
					}
					default:
						throw new InvalidOperationException();
					}
					if (ruleAction != null)
					{
						rulesRuleSet.Rules.Add(ruleAction);
					}
				}
				while (item2.MoveToNext());
			}
			if (rulesRuleSet.Rules.Count <= 0)
			{
				continue;
			}
			string text2 = (rulesRuleSet.RulesSetName = item.GetAttribute("name", string.Empty));
			bool flag = false;
			foreach (XPathNavigator item3 in documentClassNode.Select("xsf:views/xsf:view/xsf:unboundControls/xsf:button", solutionNamespaceManager))
			{
				foreach (XPathNavigator item4 in item3.Select("xsf:ruleSetAction", solutionNamespaceManager))
				{
					if (item4 != null && item4.GetAttribute("ruleSet", string.Empty) == text2)
					{
						string attribute10 = item3.GetAttribute("name", string.Empty);
						rulesRuleSet.UnBoundTargetName = attribute10;
						rulesRuleSet.UnBoundViewName = item3.SelectSingleNode("../..").GetAttribute("name", string.Empty);
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				foreach (XPathNavigator item5 in documentClassNode.Select("xsf:domEventHandlers/xsf:domEventHandler", solutionNamespaceManager))
				{
					foreach (XPathNavigator item6 in item5.Select("xsf:ruleSetAction", solutionNamespaceManager))
					{
						if (!(text2 == item6.GetAttribute("ruleSet", string.Empty)))
						{
							continue;
						}
						flag = true;
						string text3 = item5.GetAttribute("match", string.Empty);
						string attribute11 = item5.GetAttribute("dataObject", string.Empty);
						if (!string.IsNullOrEmpty(text3))
						{
							if (!string.IsNullOrEmpty(attribute11))
							{
								text3 = "xdXDocument:GetDOM(\"" + attribute11 + "\")" + text3;
							}
							ParsedXPath parsedXPath = _solution.XPathManager.CreateXPath(text3, xmlNamespaceManager, ConverterLogId.ConverterXPathParsingFailedRules, ConverterLogLocation.Manifest(item5));
							if (!parsedXPath.IsAbsolutePathExpr)
							{
								ParsedXPath context2 = ParsedXPath.CreateNewFromString("/descendant-or-self::node()", parsedXPath);
								parsedXPath = ParsedXPath.Combine(context2, parsedXPath);
							}
							ParsedXPath site = _solution.XPathManager.CreateXPath(text3, xmlNamespaceManager, ConverterLogId.ConverterXPathParsingFailedRules, ConverterLogLocation.Manifest(item5));
							rulesRuleSet.Site = site;
						}
					}
				}
			}
			if (!flag)
			{
				foreach (XPathNavigator item7 in documentClassNode.Select("xsf:onLoad", solutionNamespaceManager))
				{
					do
					{
						if (item7.MoveToFirstChild())
						{
							string attribute12 = item7.GetAttribute("ruleSet", string.Empty);
							if (attribute12 == rulesRuleSet.RulesSetName)
							{
								flag = true;
								rulesRuleSet.OnLoadRuleSet = true;
							}
						}
					}
					while (item7.MoveToNext());
				}
			}
			if (!flag)
			{
				foreach (XPathNavigator item8 in documentClassNode.Select("xsf:onSubmit", solutionNamespaceManager))
				{
					do
					{
						if (item8.MoveToFirstChild())
						{
							string attribute13 = item8.GetAttribute("xsf:onSubmit", string.Empty);
							if (attribute13 == rulesRuleSet.RulesSetName)
							{
								flag = true;
								rulesRuleSet.OnSubmitRuleSet = true;
							}
						}
					}
					while (item8.MoveToNext());
				}
			}
			_ruleSets.Add(rulesRuleSet);
		}
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		bool result = true;
		foreach (RulesRuleSet ruleSet in _ruleSets)
		{
			if (ruleSet.OnLoadRuleSet)
			{
				result = false;
			}
		}
		return result;
	}

	private void EventSystemHookUp(RulesRuleSet ruleSet)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		if ((ruleSet.UnBoundTargetName != null || ruleSet.Site != null) && !ruleSet.OnSubmitRuleSet && !ruleSet.OnLoadRuleSet && !ruleSet.OnSubmitRuleSet && !ruleSet.OnLoadRuleSet && ruleSet.UnBoundTargetName == null)
		{
			string dom = ParsedXPath.GetDom(ruleSet.Site, shouldNotBeRelative: true);
			((XmlEvent)_solution.DataObjects[dom].InternalXmlEventsManagerAfter[ruleSet.Site.Token]).Changed += new XmlChangedEventHandler(ruleSet.FireRules);
		}
	}

	internal void AnnotateView(View view)
	{
		foreach (RulesRuleSet ruleSet in _solution.Rules.RuleSets)
		{
			if (ruleSet.OnLoadRuleSet || ruleSet.OnSubmitRuleSet || ruleSet.Site == null)
			{
				continue;
			}
			List<SnippetNavigator> list = ViewPathUtils.FindTargetInSnippet(view, ruleSet.Site, null, AutoAnnotate.Target, _solution);
			if (list == null)
			{
				continue;
			}
			EventSystemHookUp(ruleSet);
			foreach (RuleAction rule in ruleSet.Rules)
			{
				if (rule.Type == RulesType.RulesAssignmentAction)
				{
					RulesAssignmentAction rulesAssignmentAction = rule as RulesAssignmentAction;
					rulesAssignmentAction.TargetFieldViewPaths.Clear();
					if (!rulesAssignmentAction.ProcessAssignmentCalculation(view, list, _solution, out var postbackReason))
					{
						foreach (SnippetNavigator item in list)
						{
							SnippetElement snippetElement = item.SnippetElement;
							if (snippetElement.BaseControl is LeafControl)
							{
								snippetElement.SetRoundtripModelToRequired(postbackReason, snippetElement.GetAbsoluteXPath().ExpressionString, rulesAssignmentAction.AssignmentExpression.ExpressionString);
								CustomControls.DetectCustomControlInExpression(rule, snippetElement, _solution);
								continue;
							}
							foreach (SnippetElement childSnippetElement in snippetElement.ChildSnippetElements)
							{
								if (childSnippetElement.BaseControl is Microsoft.Office.InfoPath.Server.Controls.Button && ((Microsoft.Office.InfoPath.Server.Controls.Button)childSnippetElement.BaseControl).ButtonId == ruleSet.UnBoundTargetName)
								{
									childSnippetElement.SetRoundtripModelToRequired(PostbackReason.RulesButton, true, true, MarkForPostbackMode.SelfOnly, false, 0, rulesAssignmentAction.AssignmentExpression.ExpressionString);
									CustomControls.DetectCustomControlInExpression(rule, childSnippetElement, _solution);
								}
							}
						}
						continue;
					}
				}
				foreach (SnippetNavigator item2 in list)
				{
					SnippetElement snippetElement2 = item2.SnippetElement;
					bool bound = true;
					if (ruleSet.UnBoundTargetName != null)
					{
						foreach (SnippetElement childSnippetElement2 in snippetElement2.ChildSnippetElements)
						{
							if (childSnippetElement2.BaseControl is Microsoft.Office.InfoPath.Server.Controls.Button && ((Microsoft.Office.InfoPath.Server.Controls.Button)childSnippetElement2.BaseControl).ButtonId == ruleSet.UnBoundTargetName)
							{
								snippetElement2 = childSnippetElement2;
								bound = false;
								break;
							}
						}
					}
					string expressionName;
					PostbackReason postbackReason2;
					List<SnippetNavigator> list2 = ViewPathUtils.FindSourcesInSnippet(view, item2, rule.Condition, out expressionName, AutoAnnotate.Target, _solution, out postbackReason2, isFilterExpression: false);
					if (list2 == null)
					{
						snippetElement2.SetRoundtripModelToRequired(postbackReason2, snippetElement2.GetAbsoluteXPath().ExpressionString, rule.Condition.ExpressionString);
					}
					else if (rule.Type == RulesType.RulesAssignmentAction && snippetElement2.IsMultipleBoundCollectionDescendant)
					{
						snippetElement2.SetRoundtripModelToRequired(PostbackReason.ComplexMultipleBindingAncestor, snippetElement2.GetAbsoluteXPath().ExpressionString, rule.Condition.ExpressionString);
					}
					else
					{
						snippetElement2.DataActions.Add(DataActionType.Rules, new RulesTargetDataAction(expressionName, rule, bound));
					}
					CustomControls.DetectCustomControlInExpression(rule, snippetElement2, _solution);
				}
			}
		}
	}
}
