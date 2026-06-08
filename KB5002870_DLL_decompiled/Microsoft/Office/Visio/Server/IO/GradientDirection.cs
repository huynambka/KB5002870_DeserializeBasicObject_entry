namespace Microsoft.Office.Visio.Server.IO;

internal enum GradientDirection : byte
{
	GradientLinear = 0,
	GradientRadialFirst = 1,
	GradientRadialBottomRight = 1,
	GradientRadialBottomLeft = 2,
	GradientRadialCenter = 3,
	GradientRadialCenterTop = 4,
	GradientRadialCenterBottom = 5,
	GradientRadialTopRight = 6,
	GradientRadialTopLeft = 7,
	GradientRadialLast = 7,
	GradientRectFirst = 8,
	GradientRectBottomRight = 8,
	GradientRectBottomLeft = 9,
	GradientRectCenter = 10,
	GradientRectTopRight = 11,
	GradientRectTopLeft = 12,
	GradientRectLast = 12,
	GradientPath = 13
}
