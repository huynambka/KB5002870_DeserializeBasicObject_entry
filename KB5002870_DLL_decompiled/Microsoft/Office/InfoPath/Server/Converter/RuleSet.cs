using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class RuleSet : ICssComponent
{
	private bool _initialized;

	private CssStyle _style;

	private List<Selector> _selectors;

	private string _normalizedClassName;

	public bool Initialized
	{
		get
		{
			return _initialized;
		}
		set
		{
			_initialized = value;
		}
	}

	internal string ClassName
	{
		get
		{
			return _normalizedClassName;
		}
		set
		{
			_normalizedClassName = value;
		}
	}

	internal CssStyle Style
	{
		get
		{
			return _style;
		}
		set
		{
			_style = value;
		}
	}

	internal List<Selector> Selectors => _selectors;

	internal RuleSet()
	{
		_style = new CssStyle();
		_selectors = new List<Selector>();
	}

	internal RuleSet(ConverterLog converterLog, string cssClassDefinition)
	{
		CssScanner scanner = new CssScanner(converterLog, ConverterLogLocation.NoInformation(), cssClassDefinition);
		_selectors = new List<Selector>();
		_style = new CssStyle();
		_initialized = true;
		Parse(scanner);
	}

	public void Render(TextWriter writer)
	{
		if (_normalizedClassName != null)
		{
			writer.Write(".");
			writer.Write(_normalizedClassName);
		}
		else
		{
			bool flag = true;
			foreach (Selector selector in Selectors)
			{
				if (!flag)
				{
					writer.Write(", ");
				}
				selector.Render(writer);
				flag = false;
			}
		}
		writer.Write('{');
		Style.Render(writer);
		writer.Write('}');
	}

	public void Parse(CssScanner scanner)
	{
		Selector selector = new Selector();
		selector.Parse(scanner);
		if (selector.Initialized)
		{
			_selectors.Add(selector);
		}
		while (scanner.Kind == CssScanner.LexKind.Comma)
		{
			scanner.NextLex();
			Selector selector2 = new Selector();
			selector2.Parse(scanner);
			if (selector2.Initialized)
			{
				_selectors.Add(selector2);
			}
		}
		if (scanner.Kind == CssScanner.LexKind.LCurly)
		{
			scanner.NextLex();
		}
		_style.Parse(scanner);
		if (scanner.Kind == CssScanner.LexKind.RCurly)
		{
			scanner.NextLex();
		}
		_initialized = true;
	}

	internal bool Match(string elementName, List<string> classNames)
	{
		Selector selector = Selectors[0];
		if (selector.SimpleSelectors.Count != 1)
		{
			return false;
		}
		SimpleSelector selector2 = selector.SimpleSelectors[0].Selector;
		bool result = selector2.MatchAllElements || string.CompareOrdinal(selector2.ElementName, elementName) == 0;
		bool flag = true;
		foreach (string @class in selector2.Classes)
		{
			flag = flag && classNames.Contains(@class);
		}
		if (flag)
		{
			return result;
		}
		return false;
	}

	internal bool IsGeneratedRuleSet()
	{
		if (Selectors.Count == 1)
		{
			Selector selector = Selectors[0];
			if (selector.SimpleSelectors.Count == 1)
			{
				SimpleSelector selector2 = selector.SimpleSelectors[0].Selector;
				if (string.IsNullOrEmpty(selector2.ElementName) && selector2.MatchAllElements && selector2.Pseudos.Count == 0 && selector2.Ids.Count == 0 && selector2.Classes.Count == 1 && string.Compare(selector2.Classes[0], "InfoPath_Generated_Css_", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void SplitOffMarginStyleStandards(out RuleSet wrappedRuleSet, out RuleSet controlRuleSet)
	{
		wrappedRuleSet = new RuleSet();
		controlRuleSet = Clone();
		wrappedRuleSet.Selectors.Add(new Selector(createDefaultSelector: true));
		wrappedRuleSet.Style.Margin = controlRuleSet.Style.Margin.Clone();
		controlRuleSet.Style.Margin.AllSides = new Length(0.0, Length.LengthType.Pixel);
	}

	internal void SplitOffBorderMarginPaddingStylesQuirks(out RuleSet wrappedRuleSet, out RuleSet controlRuleSet)
	{
		wrappedRuleSet = new RuleSet();
		controlRuleSet = Clone();
		wrappedRuleSet.Selectors.Add(new Selector(createDefaultSelector: true));
		wrappedRuleSet.Style.Border = controlRuleSet.Style.Border.Clone();
		wrappedRuleSet.Style.Padding = controlRuleSet.Style.Padding.Clone();
		controlRuleSet.Style.Border.Width.AllSides = new Length(0.0, Length.LengthType.Pixel);
		controlRuleSet.Style.Padding.AllSides = new Length(0.0, Length.LengthType.Pixel);
		wrappedRuleSet.Style.Margin = controlRuleSet.Style.Margin.Clone();
		controlRuleSet.Style.Margin.AllSides = new Length(0.0, Length.LengthType.Pixel);
	}

	internal RuleSet Remove100PercentWidth()
	{
		RuleSet ruleSet = Clone();
		if (ruleSet.Style.Declarations.TryGetValue("width", out var value) && value.Equals("100%"))
		{
			ruleSet.Style.Declarations.Remove("width");
			ruleSet.Style.Declarations.Add("width", "auto");
		}
		return ruleSet;
	}

	internal RuleSet Clone()
	{
		RuleSet ruleSet = new RuleSet();
		ruleSet.Initialized = Initialized;
		ruleSet.Style = Style.Clone();
		foreach (Selector selector in Selectors)
		{
			ruleSet.Selectors.Add(selector.Clone());
		}
		ruleSet.ClassName = ClassName;
		return ruleSet;
	}
}
