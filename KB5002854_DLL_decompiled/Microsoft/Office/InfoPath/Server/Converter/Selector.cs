using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class Selector : ICssComponent
{
	internal enum SelectorCombinator
	{
		Root,
		Child,
		PrecedingSibling,
		Descendant
	}

	internal sealed class SelectorOperatorPair
	{
		private SimpleSelector _selector;

		private SelectorCombinator _combinator;

		internal SimpleSelector Selector => _selector;

		internal SelectorCombinator Combinator => _combinator;

		internal SelectorOperatorPair(SelectorCombinator combinator, SimpleSelector selector)
		{
			_selector = selector;
			_combinator = combinator;
		}
	}

	private List<SelectorOperatorPair> _simpleSelectors;

	public bool Initialized => _simpleSelectors.Count > 0;

	internal List<SelectorOperatorPair> SimpleSelectors => _simpleSelectors;

	internal Selector()
		: this(createDefaultSelector: false)
	{
	}

	internal Selector(bool createDefaultSelector)
	{
		_simpleSelectors = new List<SelectorOperatorPair>();
		if (createDefaultSelector)
		{
			SimpleSelector selector = new SimpleSelector
			{
				MatchAllElements = true
			};
			_simpleSelectors.Add(new SelectorOperatorPair(SelectorCombinator.Root, selector));
		}
	}

	public void Render(TextWriter writer)
	{
		foreach (SelectorOperatorPair simpleSelector in _simpleSelectors)
		{
			switch (simpleSelector.Combinator)
			{
			case SelectorCombinator.Child:
				writer.Write(" > ");
				break;
			case SelectorCombinator.PrecedingSibling:
				writer.Write(" + ");
				break;
			case SelectorCombinator.Descendant:
				writer.Write(" ");
				break;
			}
			simpleSelector.Selector.Render(writer);
		}
	}

	public void Parse(CssScanner scanner)
	{
		if (SimpleSelector.CanStartWith(scanner))
		{
			SimpleSelector simpleSelector = new SimpleSelector();
			simpleSelector.Parse(scanner);
			_simpleSelectors.Add(new SelectorOperatorPair(SelectorCombinator.Root, simpleSelector));
			while (scanner.Kind == CssScanner.LexKind.Plus || scanner.Kind == CssScanner.LexKind.Gt || SimpleSelector.CanStartWith(scanner))
			{
				SelectorCombinator combinator = ((scanner.Kind != CssScanner.LexKind.Plus) ? ((scanner.Kind == CssScanner.LexKind.Gt) ? SelectorCombinator.Child : ((!SimpleSelector.CanStartWith(scanner)) ? SelectorCombinator.Descendant : SelectorCombinator.Descendant)) : SelectorCombinator.PrecedingSibling);
				SimpleSelector simpleSelector2 = new SimpleSelector();
				simpleSelector2.Parse(scanner);
				_simpleSelectors.Add(new SelectorOperatorPair(combinator, simpleSelector2));
			}
		}
	}

	internal Selector Clone()
	{
		Selector selector = new Selector();
		foreach (SelectorOperatorPair simpleSelector in SimpleSelectors)
		{
			selector.SimpleSelectors.Add(new SelectorOperatorPair(simpleSelector.Combinator, simpleSelector.Selector.Clone()));
		}
		return selector;
	}
}
