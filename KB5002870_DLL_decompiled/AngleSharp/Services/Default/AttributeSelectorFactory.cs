using System.Collections.Generic;
using AngleSharp.Css;
using AngleSharp.Dom.Css;

namespace AngleSharp.Services.Default;

public sealed class AttributeSelectorFactory : IAttributeSelectorFactory
{
	private delegate ISelector Creator(string name, string value, string prefix);

	private readonly Dictionary<string, Creator> creators = new Dictionary<string, Creator>
	{
		{
			CombinatorSymbols.Exactly,
			SimpleSelector.AttrMatch
		},
		{
			CombinatorSymbols.InList,
			SimpleSelector.AttrList
		},
		{
			CombinatorSymbols.InToken,
			SimpleSelector.AttrHyphen
		},
		{
			CombinatorSymbols.Begins,
			SimpleSelector.AttrBegins
		},
		{
			CombinatorSymbols.Ends,
			SimpleSelector.AttrEnds
		},
		{
			CombinatorSymbols.InText,
			SimpleSelector.AttrContains
		},
		{
			CombinatorSymbols.Unlike,
			SimpleSelector.AttrNotMatch
		}
	};

	public ISelector Create(string combinator, string name, string value, string prefix)
	{
		Creator value2 = null;
		if (creators.TryGetValue(combinator, out value2))
		{
			return value2(name, value, prefix);
		}
		return SimpleSelector.AttrAvailable(name, value);
	}
}
