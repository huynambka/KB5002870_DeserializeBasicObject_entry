namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class TextTransformInfo
{
	internal enum Alignment
	{
		Top,
		Center,
		Bottom,
		Left,
		Right
	}

	private double height;

	private Alignment verticalAlignment;

	private Alignment horizontalAlignment;

	private double topMargin;

	private double bottomMargin;

	private double originalBlockHeight;

	private double originalBlockWidth;

	private double renderedWidth;

	internal double Height => height;

	internal double OriginalBlockHeight => originalBlockHeight;

	internal double OriginalBlockWidth => originalBlockWidth;

	internal double TopMargin => topMargin;

	internal double BottomMargin => bottomMargin;

	internal Alignment VerticalAlignment => verticalAlignment;

	internal Alignment HorizontalAlignment => horizontalAlignment;

	internal double RenderedWidth => renderedWidth;

	internal TextTransformInfo(double textHeight, double textBlockHeight, double textBlockWidth, double marginTop, double marginBottom, Alignment vertAlignment, Alignment horizAlignment, double width)
	{
		height = textHeight;
		verticalAlignment = vertAlignment;
		horizontalAlignment = horizAlignment;
		topMargin = marginTop;
		bottomMargin = marginBottom;
		originalBlockHeight = textBlockHeight;
		originalBlockWidth = textBlockWidth;
		renderedWidth = width;
	}
}
