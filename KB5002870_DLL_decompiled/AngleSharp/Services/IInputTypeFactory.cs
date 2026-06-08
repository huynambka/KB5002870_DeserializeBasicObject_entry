using AngleSharp.Dom.Html;
using AngleSharp.Html.InputTypes;

namespace AngleSharp.Services;

internal interface IInputTypeFactory
{
	BaseInputType Create(IHtmlInputElement input, string type);
}
