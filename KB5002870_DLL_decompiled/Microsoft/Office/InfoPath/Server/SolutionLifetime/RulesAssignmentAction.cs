using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesAssignmentAction : RuleAction, IBinarySerializable
{
	private ParsedXPath _targetField;

	private ParsedXPath _assignmentExpression;

	private string _assignmentExpressionName;

	private List<ViewPath> _targetFieldViewPaths;

	internal List<ViewPath> TargetFieldViewPaths => _targetFieldViewPaths;

	internal ParsedXPath TargetField => _targetField;

	internal ParsedXPath AssignmentExpression => _assignmentExpression;

	internal string AssignmentExpressionName => _assignmentExpressionName;

	internal RulesAssignmentAction(ParsedXPath condition, ParsedXPath targetField, ParsedXPath expression, RulesRuleSet rulesSet, string ruleCaption)
		: base(condition, RulesType.RulesAssignmentAction, rulesSet, ruleCaption)
	{
		_targetField = targetField;
		_assignmentExpression = expression;
		_targetFieldViewPaths = new List<ViewPath>();
	}

	internal RulesAssignmentAction(EnhancedBinaryReader reader, Solution solution, RulesRuleSet rulesSet)
	{
		ParsedXPath condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		ParsedXPath targetField = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		ParsedXPath assignmentExpression = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		string ruleCaption = reader.ReadStringOrNull();
		_condition = condition;
		_targetField = targetField;
		_assignmentExpression = assignmentExpression;
		_type = RulesType.RulesAssignmentAction;
		_rulesSet = rulesSet;
		_ruleCaption = ruleCaption;
	}

	internal bool ProcessAssignmentCalculation(View view, List<SnippetNavigator> siteSnippets, Solution solution, out PostbackReason postbackReason)
	{
		bool flag = true;
		postbackReason = PostbackReason.Default;
		bool flag2 = false;
		foreach (SnippetNavigator siteSnippet in siteSnippets)
		{
			List<SnippetNavigator> list = ViewPathUtils.FindSourcesInSnippet(view, siteSnippet, _assignmentExpression, out _assignmentExpressionName, AutoAnnotate.Target, solution, out postbackReason, isFilterExpression: false);
			if (flag && list == null)
			{
				flag = false;
			}
			ParsedXPath newXPath;
			XPathType xPathType = ViewPathUtils.SimplifyXPath(_targetField, out newXPath, solution);
			if (xPathType == XPathType.Unsupported)
			{
				throw new InvalidOperationException();
			}
			SnippetsForXPath snippetsForXPath = ViewPathUtils.LocateXPathInSnippet(siteSnippet, siteSnippet, newXPath, solution, addNodesNotInSnippet: true);
			if (snippetsForXPath.ViewPathType != ViewPathType.FullyInSnippet || xPathType == XPathType.RequiresRoundtrip)
			{
				return false;
			}
			foreach (SnippetNavigator snippetNavigator in snippetsForXPath.SnippetNavigators)
			{
				ViewPath item = ViewPathUtils.CreateViewPath(siteSnippet.SnippetElement, snippetNavigator.SnippetElement, new Dictionary<SnippetElement, bool>());
				if (snippetNavigator.SnippetElement.BaseControl is InlinePicture || snippetNavigator.SnippetElement.BaseControl is FileAttachment)
				{
					postbackReason = PostbackReason.UnsupportedTarget;
					flag2 = true;
				}
				if (!_targetFieldViewPaths.Contains(item))
				{
					_targetFieldViewPaths.Add(item);
				}
			}
		}
		if (flag2)
		{
			if (flag)
			{
				return !flag2;
			}
			return false;
		}
		if (siteSnippets.Count > 1)
		{
			SnippetEntryType type = siteSnippets[0].SnippetElement.Type;
			for (int i = 1; i < siteSnippets.Count; i++)
			{
				SnippetEntryType type2 = siteSnippets[i].SnippetElement.Type;
				if (type != type2)
				{
					flag2 = true;
					if (postbackReason == PostbackReason.Default)
					{
						postbackReason = PostbackReason.NotAllSourcesAreInSnippet;
					}
					break;
				}
			}
		}
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)_type);
		ParsedXPath.SerializationHelper.Serialize(writer, _condition);
		ParsedXPath.SerializationHelper.Serialize(writer, _targetField);
		ParsedXPath.SerializationHelper.Serialize(writer, _assignmentExpression);
		writer.WriteStringOrNull(base.RuleCaption);
	}
}
