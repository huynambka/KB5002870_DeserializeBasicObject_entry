namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

public sealed class ReplaceObjectPostProcessParams
{
	public string CorrelationId { get; set; }

	public EditSlideId SlideId { get; set; }

	public uint ShapeViewWidth { get; set; }

	public uint ShapeViewHeight { get; set; }

	public uint RenderStartIndex { get; set; }

	public uint RenderCount { get; set; }

	public DrawingElementAlternate[] Alternates { get; set; }
}
