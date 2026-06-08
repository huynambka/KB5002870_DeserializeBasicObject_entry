using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("HTMLCollection")]
public interface IHtmlCollection<T> : IEnumerable<T>, IEnumerable where T : IElement
{
	[DomName("length")]
	int Length { get; }

	[DomAccessor(Accessors.Getter)]
	[DomName("item")]
	T this[int index] { get; }

	[DomAccessor(Accessors.Getter)]
	[DomName("namedItem")]
	T this[string id] { get; }
}
