namespace Microsoft.Office.Visio.Server.Render;

internal sealed class Ellipse : EllipticalArc
{
	internal Ellipse(PointGeo center, PointGeo onePoint, PointGeo anotherPoint)
	{
		centerPoint = center;
		majorAxis = onePoint - center;
		minorAxis = anotherPoint - center;
		float shiftedAngle = 0f;
		RecalcAxes(ref shiftedAngle);
	}
}
