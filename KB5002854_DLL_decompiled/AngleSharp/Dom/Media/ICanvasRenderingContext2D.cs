using AngleSharp.Attributes;
using AngleSharp.Dom.Html;

namespace AngleSharp.Dom.Media;

[DomName("CanvasRenderingContext2D")]
public interface ICanvasRenderingContext2D : IRenderingContext
{
	[DomName("canvas")]
	IHtmlCanvasElement Canvas { get; }

	[DomName("width")]
	int Width { get; set; }

	[DomName("height")]
	int Height { get; set; }

	[DomName("save")]
	void SaveState();

	[DomName("restore")]
	void RestoreState();
}
