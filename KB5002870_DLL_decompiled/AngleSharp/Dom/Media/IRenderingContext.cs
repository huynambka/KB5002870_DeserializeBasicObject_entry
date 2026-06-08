using AngleSharp.Attributes;
using AngleSharp.Dom.Html;

namespace AngleSharp.Dom.Media;

[DomName("RenderingContext")]
public interface IRenderingContext
{
	string ContextId { get; }

	bool IsFixed { get; }

	IHtmlCanvasElement Host { get; }

	byte[] ToImage(string type);
}
