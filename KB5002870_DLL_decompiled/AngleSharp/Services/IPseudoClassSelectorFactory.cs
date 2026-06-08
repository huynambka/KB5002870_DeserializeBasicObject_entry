using AngleSharp.Dom.Css;

namespace AngleSharp.Services;

public interface IPseudoClassSelectorFactory
{
	ISelector Create(string name);
}
