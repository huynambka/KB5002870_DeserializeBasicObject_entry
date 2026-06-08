using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("DOMStringList")]
public interface IStringList : IEnumerable<string>, IEnumerable
{
	[DomAccessor(Accessors.Getter)]
	[DomName("item")]
	string this[int index] { get; }

	[DomName("length")]
	int Length { get; }

	[DomName("contains")]
	bool Contains(string entry);
}
