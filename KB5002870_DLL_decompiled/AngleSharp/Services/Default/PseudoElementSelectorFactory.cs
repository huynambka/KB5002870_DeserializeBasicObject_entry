using System;
using System.Collections.Generic;
using AngleSharp.Css;
using AngleSharp.Dom;
using AngleSharp.Dom.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Services.Default;

public sealed class PseudoElementSelectorFactory : IPseudoElementSelectorFactory
{
	private readonly Dictionary<string, ISelector> selectors = new Dictionary<string, ISelector>(StringComparer.OrdinalIgnoreCase)
	{
		{
			PseudoElementNames.Before,
			SimpleSelector.PseudoElement((IElement el) => el.IsPseudo("::" + PseudoElementNames.Before), PseudoElementNames.Before)
		},
		{
			PseudoElementNames.After,
			SimpleSelector.PseudoElement((IElement el) => el.IsPseudo("::" + PseudoElementNames.After), PseudoElementNames.After)
		},
		{
			PseudoElementNames.Selection,
			SimpleSelector.PseudoElement((IElement el) => false, PseudoElementNames.Selection)
		},
		{
			PseudoElementNames.FirstLine,
			SimpleSelector.PseudoElement((IElement el) => el.HasChildNodes && el.ChildNodes[0].NodeType == NodeType.Text, PseudoElementNames.FirstLine)
		},
		{
			PseudoElementNames.FirstLetter,
			SimpleSelector.PseudoElement((IElement el) => el.HasChildNodes && el.ChildNodes[0].NodeType == NodeType.Text && el.ChildNodes[0].TextContent.Length > 0, PseudoElementNames.FirstLetter)
		},
		{
			PseudoElementNames.Content,
			SimpleSelector.PseudoElement((IElement el) => false, PseudoElementNames.Content)
		}
	};

	public ISelector Create(string name)
	{
		ISelector value = null;
		if (selectors.TryGetValue(name, out value))
		{
			return value;
		}
		return null;
	}
}
