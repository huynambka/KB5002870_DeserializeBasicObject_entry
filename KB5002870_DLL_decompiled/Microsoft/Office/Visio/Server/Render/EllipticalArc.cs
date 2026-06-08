using System;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal class EllipticalArc
{
	private PointGeo startPoint;

	private PointGeo controlPoint;

	private PointGeo endPoint;

	private float majorAxisAngle;

	private float majorToMinorAxisRatio;

	protected PointGeo centerPoint;

	protected PointGeo majorAxis;

	protected PointGeo minorAxis;

	private float startAngle;

	private float endAngle;

	internal PointGeo MajorAxis => majorAxis;

	internal PointGeo MinorAxis => minorAxis;

	internal float StartAngle => startAngle;

	internal float EndAngle => endAngle;

	internal PointGeo CenterPoint => centerPoint;

	internal EllipticalArc()
	{
	}

	internal EllipticalArc(PointGeo startPoint, PointGeo controlPoint, PointGeo endPoint, float majorAxisAngle, float majorToMinorAxisRatio)
	{
		this.startPoint = startPoint;
		this.controlPoint = controlPoint;
		this.endPoint = endPoint;
		this.majorAxisAngle = majorAxisAngle;
		this.majorToMinorAxisRatio = majorToMinorAxisRatio;
	}

	internal EllipticalArc(PointGeo startPoint, float bow, PointGeo endPoint)
	{
		PointGeo pointGeo = endPoint - startPoint;
		float num = pointGeo.Length / 2f;
		float num2 = (bow + num * num / bow) / 2f;
		num = 1f / (2f * num);
		PointGeo pointGeo2 = new PointGeo((0f - pointGeo.Y) * num, pointGeo.X * num);
		centerPoint = (startPoint + endPoint) * 0.5f + pointGeo2 * (num2 - bow);
		num2 = Math.Abs(num2);
		majorAxis = new PointGeo(num2, 0f);
		minorAxis = new PointGeo(0f, num2);
		pointGeo = startPoint - centerPoint;
		if (GeometryUtility.FZero(pointGeo.X, 1E-09f) && GeometryUtility.FZero(pointGeo.Y, 1E-09f))
		{
			Logger.Current.LogMessageTag(1624206u, LogCategory.RDM, LogTraceLevel.Medium, "The check with the given EllipticalArc's start to center GeometryUtility.FZero failed. Is throwing an exception now.");
			throw new InvalidOperationException();
		}
		startAngle = (float)Math.Atan2(pointGeo.Y, pointGeo.X);
		pointGeo = endPoint - centerPoint;
		if (GeometryUtility.FZero(pointGeo.X, 1E-09f) && GeometryUtility.FZero(pointGeo.Y, 1E-09f))
		{
			Logger.Current.LogMessageTag(1624207u, LogCategory.RDM, LogTraceLevel.Medium, "The check with the given EllipticalArc's end to center GeometryUtility.FZero check failed. Is throwing an exception now.");
			throw new InvalidOperationException();
		}
		endAngle = (float)Math.Atan2(pointGeo.Y, pointGeo.X);
		if (bow < 0f)
		{
			FlipMinorAxis();
		}
		if (endAngle < startAngle)
		{
			if (endAngle < 0f)
			{
				endAngle += (float)Math.PI * 2f;
			}
			else
			{
				startAngle -= (float)Math.PI * 2f;
			}
		}
	}

	internal static bool IsZeroSizeArc(PointGeo startPoint, float bow, PointGeo endPoint)
	{
		PointGeo pointGeo = endPoint - startPoint;
		float a = pointGeo.Length / 2f;
		if (GeometryUtility.FZero(a, 1E-06f) || GeometryUtility.FZero(bow, 1E-06f))
		{
			return true;
		}
		return false;
	}

	internal bool CalculateAxisAndAngles()
	{
		startAngle = (endAngle = 0f);
		float num = (float)Math.Cos(majorAxisAngle);
		float num2 = (float)Math.Sin(majorAxisAngle);
		Matrix matrix = new Matrix(num, num2, (0f - majorToMinorAxisRatio) * num2, majorToMinorAxisRatio * num, 0.0, 0.0);
		if (GeometryUtility.Collinear(endPoint, startPoint, controlPoint, 1E-06f))
		{
			return false;
		}
		PointGeo a = GeometryUtility.TransformPoint(matrix, startPoint);
		PointGeo b = GeometryUtility.TransformPoint(matrix, controlPoint);
		PointGeo c = GeometryUtility.TransformPoint(matrix, endPoint);
		centerPoint = CenterFromPoints(a, b, c);
		if (centerPoint == null)
		{
			return false;
		}
		float num3 = PointDistance(a, centerPoint);
		if (GeometryUtility.FZero(num3, 1E-06f))
		{
			return false;
		}
		GetAngles(a, b, c);
		matrix.M12 = (0f - num2) / majorToMinorAxisRatio;
		matrix.M21 = num2;
		matrix.M22 = num / majorToMinorAxisRatio;
		centerPoint = GeometryUtility.TransformPoint(matrix, centerPoint);
		majorAxis = new PointGeo(num3 * num, num3 * num2);
		num3 /= majorToMinorAxisRatio;
		minorAxis = new PointGeo((0f - num3) * num2, num3 * num);
		if (startAngle > endAngle)
		{
			FlipMinorAxis();
		}
		return true;
	}

	internal static PointGeo CenterFromPoints(PointGeo a, PointGeo b, PointGeo c)
	{
		PointGeo a2 = b - a;
		PointGeo b2 = c - a;
		float num = GeometryUtility.Determinant(a2, b2) * 2f;
		if (GeometryUtility.FZero(num, 1E-09f))
		{
			return null;
		}
		float num2 = a.DotProduct(a);
		float num3 = c.DotProduct(c) - num2;
		num2 = b.DotProduct(b) - num2;
		float x = GeometryUtility.Determinant(num2, b.Y - a.Y, num3, c.Y - a.Y) / num;
		num2 = GeometryUtility.Determinant(b.X - a.X, num2, c.X - a.X, num3) / num;
		return new PointGeo(x, num2);
	}

	internal static float PointDistance(PointGeo a, PointGeo b)
	{
		PointGeo pointGeo = a - b;
		return pointGeo.Length;
	}

	internal void GetAngles(PointGeo a, PointGeo b, PointGeo c)
	{
		PointGeo pointGeo = a - centerPoint;
		if (GeometryUtility.FZero(pointGeo.X, 1E-09f) && GeometryUtility.FZero(pointGeo.Y, 1E-09f))
		{
			Logger.Current.LogMessageTag(1624211u, LogCategory.RDM, LogTraceLevel.Medium, "The check with the given EllipticalArc's angle to center GeometryUtility.FZero failed. Is throwing an exception now.");
			throw new InvalidOperationException();
		}
		startAngle = (float)Math.Atan2(pointGeo.Y, pointGeo.X);
		pointGeo = c - centerPoint;
		if (GeometryUtility.FZero(pointGeo.X, 1E-09f) && GeometryUtility.FZero(pointGeo.Y, 1E-09f))
		{
			Logger.Current.LogMessageTag(1624212u, LogCategory.RDM, LogTraceLevel.Medium, "The check with the given EllipticalArc's angle C-P to center GeometryUtility.FZero failed. Is throwing an exception now.");
			throw new InvalidOperationException();
		}
		endAngle = (float)Math.Atan2(pointGeo.Y, pointGeo.X);
		pointGeo = b - centerPoint;
		if (GeometryUtility.FZero(pointGeo.X, 1E-09f) && GeometryUtility.FZero(pointGeo.Y, 1E-09f))
		{
			Logger.Current.LogMessageTag(1624213u, LogCategory.RDM, LogTraceLevel.Medium, "The check with the given EllipticalArc's angle B-P to center GeometryUtility.FZero failed. Is throwing an exception now.");
			throw new InvalidOperationException();
		}
		double num = (float)Math.Atan2(pointGeo.Y, pointGeo.X);
		if ((!((double)startAngle < num) || !(num < (double)endAngle)) && (!((double)endAngle < num) || !(num < (double)startAngle)))
		{
			if (startAngle < endAngle)
			{
				startAngle += (float)Math.PI * 2f;
			}
			else
			{
				startAngle -= (float)Math.PI * 2f;
			}
		}
	}

	internal void FlipMinorAxis()
	{
		startAngle = 0f - startAngle;
		endAngle = 0f - endAngle;
		minorAxis = -minorAxis;
	}

	internal bool RecalcAxes(ref float shiftedAngle)
	{
		float num = majorAxis * minorAxis;
		bool result = false;
		if (!GeometryUtility.FZero(num, 5E-06f))
		{
			PointGeo pointGeo = majorAxis;
			PointGeo pointGeo2 = minorAxis;
			float num2 = pointGeo * pointGeo - pointGeo2 * pointGeo2;
			shiftedAngle = (float)Math.Atan2(2f * num, num2) / 2f;
			num = (float)Math.Sin(shiftedAngle);
			num2 = (float)Math.Cos(shiftedAngle);
			majorAxis = pointGeo * num2 + pointGeo2 * num;
			minorAxis = pointGeo * (0f - num) + pointGeo2 * num2;
			result = true;
		}
		return result;
	}
}
