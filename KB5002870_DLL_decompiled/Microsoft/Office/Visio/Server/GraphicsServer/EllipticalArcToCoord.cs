using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class EllipticalArcToCoord : GeometryCoord
{
	internal enum SweepDirection
	{
		Clockwise,
		Counterclockwise
	}

	internal enum ArcType
	{
		LargeArc,
		SmallArc
	}

	private object coordBefore;

	private double radiusX;

	private double radiusY;

	private double rotationAngle;

	private ArcType arcType;

	private SweepDirection sweepDirection;

	private double endPointX;

	private double endPointY;

	private char syntaxChar;

	private double? controlPtX;

	private double? controlPtY;

	private double? arcRatio;

	public PointF EndPoint => new PointF(Convert.ToSingle(endPointX), Convert.ToSingle(endPointY));

	internal EllipticalArcToCoord(object lastCoord, double radX, double radY, double angle, ArcType type, SweepDirection sweepDir, double endX, double endY, char ch)
	{
		coordBefore = lastCoord;
		radiusX = radX;
		radiusY = radY;
		rotationAngle = angle;
		arcType = type;
		sweepDirection = sweepDir;
		endPointX = endX;
		endPointY = endY;
		syntaxChar = char.ToUpper(ch, CultureInfo.InvariantCulture);
	}

	internal bool UpdateValue(double newValue, Geometry.GeomCoords geomCoord)
	{
		switch (geomCoord)
		{
		case Geometry.GeomCoords.lineToX:
			endPointX = newValue;
			break;
		case Geometry.GeomCoords.lineToY:
			endPointY = newValue;
			break;
		case Geometry.GeomCoords.arcAngle:
			rotationAngle = newValue;
			break;
		case Geometry.GeomCoords.controlPointX:
			controlPtX = newValue;
			break;
		case Geometry.GeomCoords.controlPointY:
			controlPtY = newValue;
			break;
		case Geometry.GeomCoords.arcRatio:
			arcRatio = newValue;
			break;
		default:
			return false;
		}
		return true;
	}

	internal string GetXAMLString()
	{
		if (controlPtX.HasValue && controlPtY.HasValue && arcRatio.HasValue && coordBefore != null)
		{
			double value = 0.0;
			double value2 = 0.0;
			if (coordBefore is LineToCoord)
			{
				LineToCoord lineToCoord = coordBefore as LineToCoord;
				value = lineToCoord.XCoordAsDouble();
				value2 = lineToCoord.YCoordAsDouble();
			}
			else if (coordBefore is EllipticalArcToCoord)
			{
				EllipticalArcToCoord ellipticalArcToCoord = coordBefore as EllipticalArcToCoord;
				value = ellipticalArcToCoord.endPointX;
				value2 = ellipticalArcToCoord.endPointY;
			}
			PointF[] array = new PointF[3]
			{
				new PointF(Convert.ToSingle(value), Convert.ToSingle(value2)),
				new PointF(Convert.ToSingle(controlPtX.Value), Convert.ToSingle(controlPtY.Value)),
				new PointF(Convert.ToSingle(endPointX), Convert.ToSingle(endPointY))
			};
			using (Matrix matrix = new Matrix())
			{
				matrix.Rotate(Convert.ToSingle(0.0 - rotationAngle));
				matrix.Scale(Convert.ToSingle(1.0 / arcRatio.Value), 1f);
				matrix.TransformPoints(array);
			}
			Vector vector = new Vector(array[1].X - array[0].X, array[1].Y - array[0].Y);
			Vector vector2 = new Vector(array[2].X - array[0].X, array[2].Y - array[0].Y);
			Vector vector3 = new Vector(array[2].X - array[1].X, array[2].Y - array[1].Y);
			sweepDirection = ((!(Vector.CrossProduct(vector, vector2) > 0.0)) ? SweepDirection.Counterclockwise : SweepDirection.Clockwise);
			arcType = ((!(-vector * vector3 > 0.0)) ? ArcType.SmallArc : ArcType.LargeArc);
			using Matrix matrix2 = new Matrix(array[0].X - array[1].X, array[0].X - array[2].X, array[0].Y - array[1].Y, array[0].Y - array[2].Y, 0f, 0f);
			if (matrix2.IsInvertible)
			{
				matrix2.Invert();
				PointF[] array2 = new PointF[1]
				{
					new PointF(0.5f * (array[0].X * array[0].X - array[1].X * array[1].X + array[0].Y * array[0].Y - array[1].Y * array[1].Y), 0.5f * (array[0].X * array[0].X - array[2].X * array[2].X + array[0].Y * array[0].Y - array[2].Y * array[2].Y))
				};
				matrix2.TransformPoints(array2);
				PointF pointF = array2[0];
				radiusY = new Vector(array[0].X - pointF.X, array[0].Y - pointF.Y).Length;
				radiusX = radiusY * arcRatio.Value;
			}
		}
		controlPtX = null;
		controlPtY = null;
		arcRatio = null;
		return string.Format(CultureInfo.InvariantCulture, "{0}{1} {2} {3} {4} {5} {6} {7}", syntaxChar, radiusX, radiusY, rotationAngle, (arcType == ArcType.LargeArc) ? "1" : "0", (sweepDirection == SweepDirection.Clockwise) ? "1" : "0", endPointX, endPointY);
	}
}
