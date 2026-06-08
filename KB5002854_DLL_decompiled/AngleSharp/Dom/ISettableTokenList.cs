using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("DOMSettableTokenList")]
public interface ISettableTokenList : ITokenList, IEnumerable<string>, IEnumerable
{
	[DomName("value")]
	string Value { get; set; }
}
