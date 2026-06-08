using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;
using AngleSharp.Css;

namespace AngleSharp.Dom.Css;

[DomName("MediaList")]
public interface IMediaList : ICssNode, IStyleFormattable, IEnumerable<ICssMedium>, IEnumerable
{
	[DomName("mediaText")]
	string MediaText { get; set; }

	[DomName("length")]
	int Length { get; }

	[DomAccessor(Accessors.Getter)]
	[DomName("item")]
	string this[int index] { get; }

	[DomName("appendMedium")]
	void Add(string medium);

	[DomName("removeMedium")]
	void Remove(string medium);

	bool Validate(RenderDevice device);
}
