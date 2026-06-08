using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class CssStyleSheet : ICssComponent
{
	private Dictionary<RuleSetType, List<RuleSet>> _ruleSets;

	private int _uniqueId;

	private string _variablePrefix;

	internal static RuleSetType[] RuleSetTypes = CreateRuleSetTypes();

	public bool Initialized => true;

	internal Dictionary<RuleSetType, List<RuleSet>> RuleSets => _ruleSets;

	private static RuleSetType[] CreateRuleSetTypes()
	{
		return new RuleSetType[7]
		{
			RuleSetType.StyleElementDefined,
			RuleSetType.StyleAttributeDefined,
			RuleSetType.Hover,
			RuleSetType.Selection,
			RuleSetType.Error,
			RuleSetType.PrintPreview,
			RuleSetType.ConditionalFormatting
		};
	}

	internal CssStyleSheet(string variablePrefix)
	{
		_variablePrefix = variablePrefix;
		_ruleSets = new Dictionary<RuleSetType, List<RuleSet>>(EnumComparer.IntValue(RuleSetType.StyleElementDefined));
		RuleSetType[] ruleSetTypes = RuleSetTypes;
		foreach (RuleSetType key in ruleSetTypes)
		{
			_ruleSets[key] = new List<RuleSet>();
		}
	}

	public void Render(TextWriter writer)
	{
		RuleSetType[] ruleSetTypes = RuleSetTypes;
		foreach (RuleSetType key in ruleSetTypes)
		{
			foreach (RuleSet item in RuleSets[key])
			{
				item.Render(writer);
				writer.Write("\n");
			}
		}
	}

	public void Parse(CssScanner scanner)
	{
		while (SimpleSelector.CanStartWith(scanner) || scanner.Kind == CssScanner.LexKind.At || scanner.Kind == CssScanner.LexKind.LXmlComment || scanner.Kind == CssScanner.LexKind.RXmlComment)
		{
			if (SimpleSelector.CanStartWith(scanner))
			{
				ParseRuleSet(scanner);
			}
			else if (scanner.Kind == CssScanner.LexKind.At)
			{
				scanner.NextLex();
				string stringValue = scanner.StringValue;
				if (scanner.Kind == CssScanner.LexKind.Identifier)
				{
					if (stringValue.Equals("media", StringComparison.OrdinalIgnoreCase))
					{
						SkipOverToken(scanner, CssScanner.LexKind.LCurly);
						Parse(scanner);
						SkipOverToken(scanner, CssScanner.LexKind.RCurly);
					}
					else if (stringValue.Equals("font-face", StringComparison.OrdinalIgnoreCase) || stringValue.Equals("page", StringComparison.OrdinalIgnoreCase))
					{
						SkipOverToken(scanner, CssScanner.LexKind.LCurly);
						CssStyleSheet cssStyleSheet = new CssStyleSheet(_variablePrefix);
						cssStyleSheet.Parse(scanner);
						SkipOverToken(scanner, CssScanner.LexKind.RCurly);
					}
					else
					{
						SkipOverToken(scanner, CssScanner.LexKind.SemiColon);
					}
				}
				else
				{
					SkipOverToken(scanner, CssScanner.LexKind.SemiColon);
				}
			}
			else
			{
				scanner.NextLex();
			}
		}
		if (scanner.Kind != CssScanner.LexKind.Eof && scanner.Kind != CssScanner.LexKind.RCurly)
		{
			scanner.ConverterLog.Add(ConverterLogId.ConverterCssUnfinishedStylesheet, scanner.LogLocation);
		}
	}

	internal static void SkipOverToken(CssScanner scanner, CssScanner.LexKind token)
	{
		while (scanner.Kind != CssScanner.LexKind.Eof && scanner.Kind != token)
		{
			scanner.NextLex();
		}
		if (scanner.Kind == token)
		{
			scanner.NextLex();
		}
	}

	internal void ParseRuleSet(CssScanner scanner)
	{
		RuleSet ruleSet = new RuleSet();
		ruleSet.Parse(scanner);
		if (ruleSet.Initialized)
		{
			RuleSets[RuleSetType.StyleElementDefined].Add(ruleSet);
		}
	}

	internal RuleSet AddStyleAttribute(CssScanner scanner, RuleSetType type)
	{
		RuleSet ruleSet = null;
		CssStyle cssStyle = new CssStyle();
		cssStyle.Parse(scanner);
		if (cssStyle.Initialized)
		{
			ruleSet = new RuleSet();
			ruleSet.Style = cssStyle;
			RuleSets[type].Add(ruleSet);
		}
		return ruleSet;
	}

	internal string GenerateNewCssId()
	{
		string result = ViewScriptVariableDispenser.GeneratedBase36Id(_uniqueId) + "_" + _variablePrefix;
		_uniqueId++;
		return result;
	}

	internal RuleSet GetNormalizedRuleSet(string classIdentifier)
	{
		foreach (List<RuleSet> value in RuleSets.Values)
		{
			foreach (RuleSet item in value)
			{
				if (item.ClassName == classIdentifier)
				{
					return item;
				}
			}
		}
		return null;
	}

	internal RuleSetType FindTypeOfRuleSet(RuleSet ruleSetToFind)
	{
		RuleSetType[] ruleSetTypes = RuleSetTypes;
		foreach (RuleSetType ruleSetType in ruleSetTypes)
		{
			foreach (RuleSet item in RuleSets[ruleSetType])
			{
				if (item == ruleSetToFind)
				{
					return ruleSetType;
				}
			}
		}
		return RuleSetType.StyleAttributeDefined;
	}

	internal CssStyleSheet Clone()
	{
		CssStyleSheet cssStyleSheet = new CssStyleSheet(_variablePrefix);
		RuleSetType[] ruleSetTypes = RuleSetTypes;
		foreach (RuleSetType key in ruleSetTypes)
		{
			foreach (RuleSet item in RuleSets[key])
			{
				cssStyleSheet.RuleSets[key].Add(item.Clone());
			}
		}
		return cssStyleSheet;
	}
}
