using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("StyleSheetList")]
public interface IStyleSheetList : IEnumerable<IStyleSheet>, IEnumerable
{
	[DomAccessor(Accessors.Getter)]
	[DomName("item")]
	IStyleSheet this[int index] { get; }

	[DomName("length")]
	int Length { get; }
}
