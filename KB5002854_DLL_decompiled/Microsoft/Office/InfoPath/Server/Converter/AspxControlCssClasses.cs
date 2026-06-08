using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class AspxControlCssClasses
{
	private Dictionary<CssClassType, List<RuleSet>> _cssClassReferences;

	private RuleSet _originalStyleClassReference;

	internal static CssClassType[] CssClassTypes = CreateCssClassTypes();

	internal Dictionary<CssClassType, List<RuleSet>> ClassReferences => _cssClassReferences;

	internal RuleSet OriginalStyleClassReference
	{
		get
		{
			return _originalStyleClassReference;
		}
		set
		{
			_originalStyleClassReference = value;
		}
	}

	private static CssClassType[] CreateCssClassTypes()
	{
		return new CssClassType[6]
		{
			CssClassType.Normal,
			CssClassType.Hover,
			CssClassType.Selection,
			CssClassType.Error,
			CssClassType.PrintPreview,
			CssClassType.ConditionalFormatting
		};
	}

	internal AspxControlCssClasses()
	{
		Clear();
	}

	internal void InjectRulesetWithoutStyle(CssClassType cssClassType, string ruleSetName)
	{
		RuleSet ruleSet = new RuleSet();
		ruleSet.ClassName = ruleSetName;
		_cssClassReferences[cssClassType].Insert(0, ruleSet);
	}

	internal void CopyControlStateTo(AspxControlCssClasses target)
	{
		target.ClassReferences.Clear();
		CssClassType[] cssClassTypes = CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			List<RuleSet> list = new List<RuleSet>();
			target.ClassReferences.Add(key, list);
			foreach (RuleSet item in ClassReferences[key])
			{
				list.Add(item);
			}
		}
		target.OriginalStyleClassReference = OriginalStyleClassReference;
	}

	internal void CopyStyleTo(AspxControlCssClasses targetControl, string cssStyle)
	{
		CopyStyleTo(targetControl, cssStyle, null, null);
	}

	internal void CopyStyleTo(AspxControlCssClasses targetControl, string cssStyle, string defaultValue, CssClassType? skippedStyleType)
	{
		CssClassType[] cssClassTypes = CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			if (skippedStyleType == cssClassType)
			{
				continue;
			}
			CssStyle effectiveCssStyle = GetEffectiveCssStyle(cssClassType, cssStyle);
			if (effectiveCssStyle == null)
			{
				continue;
			}
			if (!effectiveCssStyle.Declarations.TryGetValue(cssStyle, out var value))
			{
				if (string.IsNullOrEmpty(defaultValue))
				{
					continue;
				}
				value = defaultValue;
			}
			int num = targetControl.ClassReferences[cssClassType].Count;
			if (num == 0)
			{
				targetControl.ClassReferences[cssClassType].Add(new RuleSet());
				num++;
			}
			targetControl.ClassReferences[cssClassType][num - 1].Style.Declarations[cssStyle] = value;
		}
	}

	internal void Clear()
	{
		_cssClassReferences = new Dictionary<CssClassType, List<RuleSet>>(EnumComparer.IntValue(CssClassType.Normal));
		CssClassType[] cssClassTypes = CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			_cssClassReferences[key] = new List<RuleSet>();
		}
		_originalStyleClassReference = null;
	}

	internal CssStyle GetEffectiveCssStyle(CssClassType cssClassType, string cssStyleName)
	{
		CssStyle result = new CssStyle();
		int count = ClassReferences[cssClassType].Count;
		if (count >= 1)
		{
			result = ClassReferences[cssClassType][count - 1].Style;
		}
		if (ClassReferences.ContainsKey(cssClassType))
		{
			foreach (RuleSet item in ClassReferences[cssClassType])
			{
				if (item.Style.Initialized)
				{
					if (item.Style.Declarations.ContainsKey(cssStyleName))
					{
						result = item.Style;
					}
					else if (cssStyleName.Equals("padding") && item.Style.Padding.Initialized)
					{
						result = item.Style;
					}
					else if (cssStyleName.Equals("margin") && item.Style.Margin.Initialized)
					{
						result = item.Style;
					}
					else if (cssStyleName.Equals("border") && item.Style.Border.Initialized)
					{
						result = item.Style;
					}
				}
			}
		}
		return result;
	}

	internal void RenderForClientSnippet(ScriptWriter writer)
	{
		writer.WriteStartArray();
		CssClassType[] cssClassTypes = CssClassTypes;
		foreach (CssClassType key in cssClassTypes)
		{
			List<RuleSet> ruleSets = _cssClassReferences[key];
			writer.WriteValue(RenderClasses(ruleSets));
		}
		writer.WriteEndArray();
	}

	internal static string RenderClasses(List<RuleSet> ruleSets)
	{
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (RuleSet ruleSet in ruleSets)
		{
			if (!flag)
			{
				stringBuilder.Append(" ");
			}
			stringBuilder.Append(ruleSet.ClassName);
			flag = false;
		}
		return stringBuilder.ToString();
	}

	internal void SplitOffBorderMarginPaddingStylesQuirks(CssStyleSheet cssStyleSheet, out AspxControlCssClasses wrappedClasses, out AspxControlCssClasses controlCssClasses)
	{
		wrappedClasses = new AspxControlCssClasses();
		controlCssClasses = new AspxControlCssClasses();
		CssClassType[] cssClassTypes = CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			foreach (RuleSet item in _cssClassReferences[cssClassType])
			{
				RuleSet wrappedRuleSet;
				RuleSet controlRuleSet;
				if (cssClassType != CssClassType.ConditionalFormatting)
				{
					item.SplitOffBorderMarginPaddingStylesQuirks(out wrappedRuleSet, out controlRuleSet);
				}
				else
				{
					wrappedRuleSet = item.Clone();
					controlRuleSet = item.Clone();
				}
				wrappedClasses.ClassReferences[cssClassType].Add(wrappedRuleSet);
				controlCssClasses.ClassReferences[cssClassType].Add(controlRuleSet);
				RuleSetType key = cssStyleSheet.FindTypeOfRuleSet(item);
				cssStyleSheet.RuleSets[key].Add(wrappedRuleSet);
				cssStyleSheet.RuleSets[key].Add(controlRuleSet);
			}
		}
	}

	internal void SplitOffMarginStyleStandards(CssStyleSheet cssStyleSheet, out AspxControlCssClasses wrappedClasses, out AspxControlCssClasses controlCssClasses)
	{
		wrappedClasses = new AspxControlCssClasses();
		controlCssClasses = new AspxControlCssClasses();
		CssClassType[] cssClassTypes = CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			foreach (RuleSet item in _cssClassReferences[cssClassType])
			{
				RuleSet wrappedRuleSet;
				RuleSet controlRuleSet;
				if (cssClassType != CssClassType.ConditionalFormatting)
				{
					item.SplitOffMarginStyleStandards(out wrappedRuleSet, out controlRuleSet);
				}
				else
				{
					wrappedRuleSet = new RuleSet();
					if (item.Initialized && item.Style.Declarations.TryGetValue("display", out var value) && value.Equals("none", StringComparison.OrdinalIgnoreCase))
					{
						wrappedRuleSet.Style.Declarations.Add("display", "none");
						wrappedRuleSet.ClassName = cssStyleSheet.GenerateNewCssId();
						wrappedRuleSet.Initialized = true;
					}
					controlRuleSet = item.Clone();
				}
				wrappedClasses.ClassReferences[cssClassType].Add(wrappedRuleSet);
				controlCssClasses.ClassReferences[cssClassType].Add(controlRuleSet);
				RuleSetType key = cssStyleSheet.FindTypeOfRuleSet(item);
				cssStyleSheet.RuleSets[key].Add(wrappedRuleSet);
				cssStyleSheet.RuleSets[key].Add(controlRuleSet);
			}
		}
	}

	internal void RemoveStyle(CssClassType cssClassType, string style)
	{
		List<RuleSet> list = ClassReferences[cssClassType];
		foreach (RuleSet item in list)
		{
			Dictionary<string, string> declarations = item.Style.Declarations;
			if (declarations.ContainsKey(style))
			{
				declarations.Remove(style);
			}
		}
	}

	internal void SetStyle(CssClassType cssClassType, string style, string styleValue, Solution solution)
	{
		List<RuleSet> list = ClassReferences[cssClassType];
		int count = list.Count;
		if (count == 0)
		{
			RuleSet item = new RuleSet(solution.ConverterLog, ".InfoPath_Generated_Css_{" + style + ":" + styleValue + "}");
			ClassReferences[CssClassType.Normal].Add(item);
		}
		else
		{
			list[count - 1].Style.Declarations[style] = styleValue;
		}
	}

	internal bool Contains100PercentWidth()
	{
		CssStyle effectiveCssStyle = GetEffectiveCssStyle(CssClassType.Normal, "width");
		if (effectiveCssStyle != null && effectiveCssStyle.Declarations.TryGetValue("width", out var value) && value == "100%")
		{
			return true;
		}
		return false;
	}

	internal static bool ContainsStyleOutSideCssStyleIgnoreConditionalFormatting(Dictionary<CssClassType, List<RuleSet>> classReferences, string strStyleType, CssClassType cssClassType)
	{
		CssClassType[] cssClassTypes = CssClassTypes;
		foreach (CssClassType cssClassType2 in cssClassTypes)
		{
			if (cssClassType2 == cssClassType || cssClassType2 == CssClassType.ConditionalFormatting)
			{
				continue;
			}
			foreach (RuleSet item in classReferences[cssClassType2])
			{
				if (item.Style.Declarations.TryGetValue(strStyleType, out var _))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool ContainsStyleOutSideNormalAndErrorCssStyles(Dictionary<CssClassType, List<RuleSet>> classReferences, string strStyleType)
	{
		CssClassType[] cssClassTypes = CssClassTypes;
		foreach (CssClassType cssClassType in cssClassTypes)
		{
			if (cssClassType == CssClassType.Normal || cssClassType == CssClassType.Error)
			{
				continue;
			}
			foreach (RuleSet item in classReferences[cssClassType])
			{
				if (item.Style.Declarations.TryGetValue(strStyleType, out var _))
				{
					return true;
				}
			}
		}
		return false;
	}
}
