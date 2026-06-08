using AngleSharp.Dom.Css;

namespace AngleSharp.Services;

public interface IPseudoElementSelectorFactory
{
	ISelector Create(string name);
}
