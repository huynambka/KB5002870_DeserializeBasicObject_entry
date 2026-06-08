using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class CssNormalizationVisitor : AspxDepthFirstWalkingVisitor
{
	private enum NormalizationPass
	{
		MatchClasses,
		ExtractStyleAttributes
	}

	private ConverterLog _converterLog;

	private CssStyleSheet _styleSheet;

	private Dictionary<RuleSet, RuleSet> _usedRules;

	private NormalizationPass _pass;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.View _view;

	private Browser _browser;

	internal CssNormalizationVisitor(ConverterLog converterLog, Browser browser, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		_converterLog = converterLog;
		_usedRules = new Dictionary<RuleSet, RuleSet>();
		_view = view;
		_browser = browser;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		_styleSheet = document.CssStyleSheet;
		foreach (KeyValuePair<RuleSetType, List<RuleSet>> ruleSet in _styleSheet.RuleSets)
		{
			NormalizeStyleSheet(ruleSet.Value);
		}
		_pass = NormalizationPass.MatchClasses;
		base.VisitDocument(document);
		document.BodyRuleSets = MatchCssRule("body", new List<string>(), markAsUsed: false);
		_pass = NormalizationPass.ExtractStyleAttributes;
		base.VisitDocument(document);
		foreach (List<RuleSet> value in _styleSheet.RuleSets.Values)
		{
			value.RemoveAll((RuleSet rule) => !_usedRules.ContainsKey(rule));
		}
	}

	internal override void VisitHtmlControl(AspxHtmlControl control)
	{
		switch (_pass)
		{
		case NormalizationPass.MatchClasses:
			MatchCssRule(control);
			RemoveDeprecatedCssStyles(control);
			break;
		case NormalizationPass.ExtractStyleAttributes:
			StripStyleAttribute(control);
			RemoveDeprecatedCssStyles(control);
			break;
		}
		base.VisitHtmlControl(control);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		switch (_pass)
		{
		case NormalizationPass.MatchClasses:
			MatchCssRule(control);
			RemoveDeprecatedCssStyles(control);
			break;
		case NormalizationPass.ExtractStyleAttributes:
			StripStyleAttribute(control);
			RemoveDeprecatedCssStyles(control);
			break;
		}
		base.VisitInfoPathControl(control);
	}

	internal void MatchCssRule(AspxControl control)
	{
		List<string> list = new List<string>();
		if (control.Attributes.TryGetValue("class", out var value))
		{
			string[] array = value.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				list.Add(text.ToLowerInvariant());
			}
			control.Attributes.Remove("class");
		}
		string elementName = null;
		if (control.Type == AspxControlType.Html)
		{
			if (!((AspxHtmlControl)control).DontMatchCssByElementName)
			{
				elementName = control.Name;
			}
		}
		else if (control.Type == AspxControlType.InfoPath)
		{
			AspxInfoPathControl aspxInfoPathControl = control as AspxInfoPathControl;
			if (aspxInfoPathControl.Control is BaseList)
			{
				elementName = "select";
			}
		}
		List<RuleSet> collection = MatchCssRule(elementName, list, markAsUsed: true);
		control.CssClasses.ClassReferences[CssClassType.Normal].AddRange(collection);
	}

	internal List<RuleSet> MatchCssRule(string elementName, List<string> classes, bool markAsUsed)
	{
		List<RuleSet> list = new List<RuleSet>();
		foreach (RuleSet item in _styleSheet.RuleSets[RuleSetType.StyleElementDefined])
		{
			if (item.Match(elementName, classes))
			{
				list.Add(item);
				if (markAsUsed && !_usedRules.ContainsKey(item))
				{
					_usedRules.Add(item, item);
				}
			}
		}
		return list;
	}

	internal void StripStyleAttribute(AspxControl control)
	{
		if (!control.Attributes.TryGetValue("style", out var value))
		{
			return;
		}
		CssScanner scanner = new CssScanner(_converterLog, control.LogLocation, value);
		RuleSet ruleSet = _styleSheet.AddStyleAttribute(scanner, RuleSetType.StyleAttributeDefined);
		if (ruleSet != null)
		{
			control.CssClasses.ClassReferences[CssClassType.Normal].Add(ruleSet);
			control.CssClasses.OriginalStyleClassReference = ruleSet;
			if (!_usedRules.ContainsKey(ruleSet))
			{
				_usedRules.Add(ruleSet, ruleSet);
			}
		}
		control.Attributes.Remove("style");
	}

	internal static void NormalizeStyleSheet(List<RuleSet> ruleSets)
	{
		List<RuleSet> list = new List<RuleSet>();
		foreach (RuleSet ruleSet2 in ruleSets)
		{
			if (!ruleSet2.Style.Initialized)
			{
				continue;
			}
			if (ruleSet2.Selectors.Count == 1)
			{
				list.Add(ruleSet2);
				continue;
			}
			foreach (Selector selector in ruleSet2.Selectors)
			{
				RuleSet ruleSet = new RuleSet();
				ruleSet.Selectors.Add(selector);
				ruleSet.Style = ruleSet2.Style.Clone();
				ruleSet.Initialized = true;
				list.Add(ruleSet);
			}
		}
		ruleSets.Clear();
		ruleSets.AddRange(list);
	}

	private void RemoveDeprecatedCssStyles(AspxControl control)
	{
		foreach (RuleSet item in control.CssClasses.ClassReferences[CssClassType.Normal])
		{
			if (item.Style.Declarations.TryGetValue("text-indent", out var value) && ShouldRemoveTextIndent(control, value))
			{
				item.Style.Declarations.Remove("text-indent");
				if (_browser.Type == BrowserType.None)
				{
					_converterLog.Add(ConverterLogId.UnsupportedTextIndentation, ConverterLogLocation.NoInformation(), _view.Name);
				}
			}
		}
	}

	private static bool ShouldRemoveTextIndent(AspxControl control, string textIndentValue)
	{
		if (string.Equals(textIndentValue, "-9999px", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (string.Equals(textIndentValue, "0", StringComparison.Ordinal) && control is AspxInfoPathControl aspxInfoPathControl && (aspxInfoPathControl.Control is DatePicker || aspxInfoPathControl.Control is MultiSelectListBoxCollection))
		{
			return false;
		}
		return true;
	}
}
