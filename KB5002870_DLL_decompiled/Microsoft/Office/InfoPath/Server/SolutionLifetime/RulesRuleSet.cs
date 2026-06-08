using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesRuleSet : IBinarySerializable
{
	private ParsedXPath _site;

	private SnippetEntryType _snippetType;

	private string _rulesSetName;

	private string _unBoundTargetName;

	private string _unBoundViewName;

	private bool _onLoadRule;

	private bool _onSubmitRule;

	private bool _repeatingElement;

	private List<RuleAction> _rules;

	internal List<RuleAction> Rules => _rules;

	internal ParsedXPath Site
	{
		get
		{
			return _site;
		}
		set
		{
			_site = value;
		}
	}

	internal SnippetEntryType ControlSnippetType
	{
		get
		{
			return _snippetType;
		}
		set
		{
			_snippetType = value;
		}
	}

	internal bool OnLoadRuleSet
	{
		get
		{
			return _onLoadRule;
		}
		set
		{
			_onLoadRule = value;
		}
	}

	internal bool RepeatingElement
	{
		get
		{
			return _repeatingElement;
		}
		set
		{
			_repeatingElement = value;
		}
	}

	internal bool OnSubmitRuleSet
	{
		get
		{
			return _onSubmitRule;
		}
		set
		{
			_onSubmitRule = value;
		}
	}

	internal string RulesSetName
	{
		get
		{
			return _rulesSetName;
		}
		set
		{
			_rulesSetName = value;
		}
	}

	internal string UnBoundTargetName
	{
		get
		{
			return _unBoundTargetName;
		}
		set
		{
			_unBoundTargetName = value;
		}
	}

	internal string UnBoundViewName
	{
		get
		{
			return _unBoundViewName;
		}
		set
		{
			_unBoundViewName = value;
		}
	}

	internal RulesRuleSet()
	{
		_rules = new List<RuleAction>();
		_snippetType = SnippetEntryType.Invalid;
	}

	internal RulesRuleSet(EnhancedBinaryReader reader, Solution solution)
	{
		RulesRuleSet ruleSet = this;
		_rules = new List<RuleAction>();
		if (reader.ReadBoolean())
		{
			_site = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		}
		UnBoundTargetName = reader.ReadStringOrNull();
		UnBoundViewName = reader.ReadStringOrNull();
		RulesSetName = reader.ReadStringOrNull();
		_onLoadRule = reader.ReadBoolean();
		_onSubmitRule = reader.ReadBoolean();
		_snippetType = (SnippetEntryType)reader.ReadInt32();
		_repeatingElement = reader.ReadBoolean();
		reader.ReadObjectList(_rules, delegate(EnhancedBinaryReader innerReader, out RuleAction newObj)
		{
			newObj = RuleAction.Deserialize(reader, solution, ruleSet);
		});
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(UnBoundTargetName == null && _site != null);
		if (UnBoundTargetName == null && _site != null)
		{
			ParsedXPath.SerializationHelper.Serialize(writer, _site);
		}
		writer.WriteStringOrNull(UnBoundTargetName);
		writer.WriteStringOrNull(UnBoundViewName);
		writer.WriteStringOrNull(RulesSetName);
		writer.Write(_onLoadRule);
		writer.Write(_onSubmitRule);
		writer.Write((int)_snippetType);
		writer.Write(_repeatingElement);
		writer.WriteObjectList(_rules);
	}

	internal void EvaluateExpression(Document document, XPathNavigator targetNavigator)
	{
		if (_rules.Count <= 0)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		int i = 0;
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("RuleSet", "EvaluateExpression");
		try
		{
			for (; i < _rules.Count; i++)
			{
				if (!flag2)
				{
					flag = DeclarativeValidation.EvaluateCondition(targetNavigator, _rules[i].Condition.GetExpression(targetNavigator, ProcessorObject.ExecutionMode.Calculations));
				}
				if (document.RulesState.ExitRuleSet)
				{
					break;
				}
				if (flag || flag2)
				{
					RuleAction ruleAction = _rules[i];
					ruleAction.EvaluateExpression(document, targetNavigator);
					if (i + 1 < _rules.Count)
					{
						flag2 = ruleAction.RuleCaption == _rules[i + 1].RuleCaption;
					}
				}
			}
			document.RulesState.ExitRuleSet = false;
		}
		catch (InfoPathException ex)
		{
			requestMonitoredScope.SetErrorDetails(ex);
			if (document.RulesSubmitInProgress || ex is InfoPathFailureNoRetryException)
			{
				throw;
			}
			if (ex is DataAdapterException)
			{
				throw;
			}
			throw new RulesException(ex, ex.UserMessage);
		}
	}

	internal void FireRules(object sender, XmlEventArgs xmlEventArgs)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Invalid comparison between Unknown and I4
		XPathNavigator xPathNavigator = XPathNavigatorHost.UnWrap(xmlEventArgs.Site);
		Document document = ((IXmlEventArgsInternal)xmlEventArgs).Document;
		if (document.RulesState.RepeatingElement == RepeatingElementState.UnInitialized)
		{
			document.RulesState.RepeatingElement = (RepeatingElement ? RepeatingElementState.Repeating : RepeatingElementState.NotRepeating);
		}
		if (xmlEventArgs.UndoRedo)
		{
			return;
		}
		if (document.RulesState.ExceededMaximumStackDepth && !document.RulesState.AddedWarning)
		{
			Monitoring.LogEventTag(1831953462u, MonitoringEvent.IpfsRulesExceededStackDepth, document.Solution);
			document.UserMessages.AddWarningMessage(UserMessages.GenericWarningMessage, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataActionsMaxDepthExceeded));
			document.RulesState.AddedWarning = true;
		}
		else
		{
			if ((int)xmlEventArgs.Operation != 4 && (int)xmlEventArgs.Operation != 1)
			{
				return;
			}
			bool flag = IsLeafNode(xPathNavigator, sender as XPathNavigator, xmlEventArgs.Operation);
			RepeatingElementState repeatingElement = document.RulesState.RepeatingElement;
			if (((int)xmlEventArgs.Operation != 1 || (flag && document.RulesState.RepeatingElement != RepeatingElementState.Repeating) || !document.RulesDBMode) && ((int)xmlEventArgs.Operation != 1 || !flag || document.RulesState.RepeatingElement != RepeatingElementState.NotRepeating || document.RulesDBMode) && ((int)xmlEventArgs.Operation != 4 || flag))
			{
				if (document.RulesState.RepeatingElement == RepeatingElementState.Repeating && flag)
				{
					document.RulesState.RepeatingElement = RepeatingElementState.NotRepeating;
				}
				EvaluateExpression(document, xPathNavigator);
				document.RulesState.RepeatingElement = repeatingElement;
			}
		}
	}

	private static bool IsLeafNode(XPathNavigator targetNode, XPathNavigator sender, XmlOperation action)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (targetNode.IsSamePosition(sender) && (int)action == 4)
		{
			return true;
		}
		if (!targetNode.HasChildren)
		{
			return true;
		}
		if (targetNode.HasChildren)
		{
			XPathNodeIterator xPathNodeIterator = targetNode.SelectChildren(System.Xml.XPath.XPathNodeType.All);
			if (xPathNodeIterator.Count == 1 && xPathNodeIterator.Current.NodeType == System.Xml.XPath.XPathNodeType.Text)
			{
				return true;
			}
			if (xPathNodeIterator.Count == 1 && xPathNodeIterator.MoveNext() && xPathNodeIterator.Current.NodeType == System.Xml.XPath.XPathNodeType.Text)
			{
				return true;
			}
		}
		return false;
	}
}
