using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class CssMinimalRenderingVisitor : AspxDepthFirstWalkingVisitor
{
	private enum MinimalRenderingPass
	{
		MergeDynamicallyGeneratedStyles,
		FixupDuplicateRuleSet
	}

	internal const string GeneratedCssClassName = "InfoPath_Generated_Css_";

	private ConverterLog _converterLog;

	private CssStyleSheet _styleSheet;

	private Browser _browser;

	private MinimalRenderingPass _normalizationPass;

	private Dictionary<RuleSetType, Dictionary<RuleSet, RuleSet>> _duplicateRuleSets;

	internal CssMinimalRenderingVisitor(ConverterLog converterLog, Browser browser)
	{
		_converterLog = converterLog;
		_browser = browser;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		_styleSheet = document.CssStyleSheet;
		_normalizationPass = MinimalRenderingPass.MergeDynamicallyGeneratedStyles;
		base.VisitDocument(document);
		_normalizationPass = MinimalRenderingPass.FixupDuplicateRuleSet;
		_duplicateRuleSets = DetectDuplicates(_styleSheet);
		base.VisitDocument(document);
		GenerateShortIDs(_styleSheet);
	}

	internal override void VisitHtmlControl(AspxHtmlControl control)
	{
		FixupMinimalRendering(control);
		base.VisitHtmlControl(control);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		FixupMinimalRendering(control);
		if (_browser.Type == BrowserType.None)
		{
			UpdateMaxTabIndexInSubtree(control);
		}
		base.VisitInfoPathControl(control);
	}

	internal void FixupMinimalRendering(AspxControl control)
	{
		FixupMinimalRendering(control.CssClasses);
		if (!(control is AspxInfoPathControl aspxInfoPathControl))
		{
			return;
		}
		LeafControl leafControl = aspxInfoPathControl.Control as LeafControl;
		if (_browser.IsStandard)
		{
			if ((leafControl != null && leafControl.RequiresWrappingSpanStandards()) || aspxInfoPathControl.Control is MultiSelectListBoxCollection)
			{
				FixupMinimalRendering(aspxInfoPathControl.WrappedCssClasses);
			}
		}
		else if ((leafControl != null && leafControl.RequiresWrappingSpanQuirks(_browser)) || (aspxInfoPathControl.Control is MultiSelectListBoxCollection && _browser.RenderType == RenderType.Strict))
		{
			FixupMinimalRendering(aspxInfoPathControl.WrappedCssClasses);
		}
	}

	internal void FixupMinimalRendering(AspxControlCssClasses cssClasses)
	{
		switch (_normalizationPass)
		{
		case MinimalRenderingPass.MergeDynamicallyGeneratedStyles:
			MergeDynamicallyGeneratedStyles(cssClasses);
			break;
		case MinimalRenderingPass.FixupDuplicateRuleSet:
			FixupDuplicateRuleSet(cssClasses);
			break;
		}
	}

	private void MergeDynamicallyGeneratedStyles(AspxControlCssClasses cssClasses)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			if (cssClassType == CssClassType.ConditionalFormatting)
			{
				continue;
			}
			List<RuleSet> list;
			try
			{
				list = cssClasses.ClassReferences[cssClassType];
			}
			catch (Exception)
			{
				throw;
			}
			List<RuleSet> list2 = new List<RuleSet>();
			foreach (RuleSet item2 in list)
			{
				if (item2.IsGeneratedRuleSet())
				{
					list2.Add(item2);
				}
			}
			if (list2.Count <= 1)
			{
				continue;
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			foreach (RuleSet item3 in list2)
			{
				list.Remove(item3);
				item3.Style.Render(stringWriter);
			}
			RuleSet item = new RuleSet(_converterLog, ".InfoPath_Generated_Css_{" + stringWriter.GetStringBuilder().ToString() + "}");
			list.Add(item);
			_styleSheet.RuleSets[RuleSetType.StyleElementDefined].Add(item);
		}
	}

	private void FixupDuplicateRuleSet(AspxControlCssClasses cssClasses)
	{
		CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			List<RuleSet> list = cssClasses.ClassReferences[cssClassType];
			for (int j = 0; j < list.Count; j++)
			{
				RuleSetType[] ruleSetTypes = CssStyleSheet.RuleSetTypes;
				foreach (RuleSetType ruleSetType in ruleSetTypes)
				{
					if (RuleSetTypeInCssClassType(ruleSetType, cssClassType))
					{
						RuleSet key = list[j];
						if (_duplicateRuleSets[ruleSetType].TryGetValue(key, out var value))
						{
							list.RemoveAt(j);
							list.Insert(j, value);
						}
					}
				}
			}
		}
	}

	internal static bool RuleSetTypeInCssClassType(RuleSetType ruleSetType, CssClassType cssClassType)
	{
		bool result = false;
		switch (ruleSetType)
		{
		case RuleSetType.StyleElementDefined:
		case RuleSetType.StyleAttributeDefined:
			result = cssClassType == CssClassType.Normal;
			break;
		case RuleSetType.Hover:
			result = cssClassType == CssClassType.Hover;
			break;
		case RuleSetType.Selection:
			result = cssClassType == CssClassType.Selection;
			break;
		case RuleSetType.Error:
			result = cssClassType == CssClassType.Error;
			break;
		case RuleSetType.PrintPreview:
			result = cssClassType == CssClassType.PrintPreview;
			break;
		case RuleSetType.ConditionalFormatting:
			result = true;
			break;
		}
		return result;
	}

	internal static void GenerateShortIDs(CssStyleSheet cssStyleSheet)
	{
		foreach (List<RuleSet> value in cssStyleSheet.RuleSets.Values)
		{
			foreach (RuleSet item in value)
			{
				item.ClassName = cssStyleSheet.GenerateNewCssId();
			}
		}
	}

	internal static Dictionary<RuleSetType, Dictionary<RuleSet, RuleSet>> DetectDuplicates(CssStyleSheet cssStyleSheet)
	{
		Dictionary<RuleSetType, Dictionary<RuleSet, RuleSet>> dictionary = new Dictionary<RuleSetType, Dictionary<RuleSet, RuleSet>>(EnumComparer.IntValue(RuleSetType.StyleElementDefined));
		RuleSetType[] ruleSetTypes = CssStyleSheet.RuleSetTypes;
		foreach (RuleSetType key in ruleSetTypes)
		{
			Dictionary<string, RuleSet> dictionary2 = new Dictionary<string, RuleSet>(StringComparer.Ordinal);
			Dictionary<RuleSet, RuleSet> dictionary3 = new Dictionary<RuleSet, RuleSet>();
			List<RuleSet> list = new List<RuleSet>();
			foreach (RuleSet item in cssStyleSheet.RuleSets[key])
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				item.Style.Render(stringWriter);
				string key2 = stringWriter.GetStringBuilder().ToString();
				if (!dictionary2.TryGetValue(key2, out var value))
				{
					dictionary2.Add(key2, item);
					list.Add(item);
				}
				else
				{
					dictionary3.Add(item, value);
				}
			}
			cssStyleSheet.RuleSets[key].Clear();
			cssStyleSheet.RuleSets[key].AddRange(list);
			dictionary[key] = dictionary3;
		}
		return dictionary;
	}

	private static void UpdateMaxTabIndexInSubtree(AspxControl aspxControl)
	{
		if (!(aspxControl is AspxInfoPathControl { Control: var control }) || !control.TabIndex.HasValue)
		{
			return;
		}
		int value = control.TabIndex.Value;
		if (value <= 0)
		{
			return;
		}
		for (AspxControl parent = aspxControl.Parent; parent != null; parent = parent.Parent)
		{
			if (parent is AspxInfoPathControl { Control: var control2 } && control2.MaxTabIndexInSubtree < value)
			{
				control2.MaxTabIndexInSubtree = value;
			}
		}
	}
}
