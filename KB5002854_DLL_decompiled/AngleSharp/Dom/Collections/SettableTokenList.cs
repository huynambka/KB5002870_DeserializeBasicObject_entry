using System.Collections;
using System.Collections.Generic;

namespace AngleSharp.Dom.Collections;

internal sealed class SettableTokenList : TokenList, ISettableTokenList, ITokenList, IEnumerable<string>, IEnumerable
{
	public string Value
	{
		get
		{
			return ToString();
		}
		set
		{
			Update(value);
		}
	}

	internal SettableTokenList(string value)
		: base(value)
	{
	}
}
