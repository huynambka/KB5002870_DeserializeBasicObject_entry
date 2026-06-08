using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class EllipseCoord : GeometryCoord
{
	private double centerPtX;

	private double centerPtY;

	private double point1X;

	private double point2Y;

	public List<GeometryCoord> PathMarkup
	{
		get
		{
			double radX = point1X - centerPtX;
			double radY = centerPtY - point2Y;
			double num = 2.0 * centerPtX - point1X;
			double num2 = centerPtY;
			double endX = point1X;
			double endY = centerPtY;
			List<GeometryCoord> list = new List<GeometryCoord>();
			list.Add(new LineToCoord(Convert.ToString(num, CultureInfo.InvariantCulture), Convert.ToString(num2, CultureInfo.InvariantCulture), 'M'));
			list.Add(new EllipticalArcToCoord(list[0], radX, radY, 0.0, EllipticalArcToCoord.ArcType.LargeArc, EllipticalArcToCoord.SweepDirection.Clockwise, endX, endY, 'A'));
			list.Add(new EllipticalArcToCoord(list[1], radX, radY, 0.0, EllipticalArcToCoord.ArcType.LargeArc, EllipticalArcToCoord.SweepDirection.Clockwise, num, num2, 'A'));
			return list;
		}
	}

	public string CanvasLeft => Convert.ToString(2.0 * centerPtX - point1X, CultureInfo.InvariantCulture);

	public string CanvasTop => Convert.ToString(centerPtY, CultureInfo.InvariantCulture);

	public string Width => Convert.ToString(2.0 * (point1X - centerPtX), CultureInfo.InvariantCulture);

	public string Height => Convert.ToString(2.0 * (centerPtY - point2Y), CultureInfo.InvariantCulture);

	internal EllipseCoord(double left, double top, double width, double height)
	{
		double num = width / 2.0;
		double num2 = height / 2.0;
		centerPtX = left + num;
		centerPtY = top + num2;
		point1X = centerPtX + num;
		point2Y = top;
	}

	internal bool UpdateValue(double value, Geometry.GeomCoords ellipseCoords)
	{
		bool result = true;
		switch (ellipseCoords)
		{
		case Geometry.GeomCoords.centerPtX:
			centerPtX = value;
			break;
		case Geometry.GeomCoords.centerPtY:
			centerPtY = value;
			break;
		case Geometry.GeomCoords.pt1X:
			point1X = value;
			break;
		case Geometry.GeomCoords.pt2Y:
			point2Y = value;
			break;
		default:
			result = false;
			break;
		}
		return result;
	}
}
