using System.Collections.Generic;

namespace AngleSharp.Css.Values;

public interface IGradient : IImageSource
{
	IEnumerable<GradientStop> Stops { get; }

	bool IsRepeating { get; }
}
