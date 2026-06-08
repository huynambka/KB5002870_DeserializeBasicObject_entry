using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("NodeList")]
public interface INodeList : IEnumerable<INode>, IEnumerable, IMarkupFormattable
{
	[DomAccessor(Accessors.Getter)]
	[DomName("item")]
	INode this[int index] { get; }

	[DomName("length")]
	int Length { get; }
}
