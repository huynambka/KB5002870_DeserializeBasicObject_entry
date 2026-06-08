using System.Collections.Generic;
using AngleSharp.Css.Values;

namespace AngleSharp.Dom.Css;

public interface IKeyframeSelector : ICssNode, IStyleFormattable
{
	IEnumerable<Percent> Stops { get; }

	string Text { get; }
}
