using AngleSharp.Css;

namespace AngleSharp.Dom.Css;

public interface ISelector : ICssNode, IStyleFormattable
{
	Priority Specifity { get; }

	string Text { get; }

	bool Match(IElement element);
}
