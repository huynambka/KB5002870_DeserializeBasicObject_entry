using System;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal static class GeometryUtility
{
	public const float FUZZ_GEN = 1E-09f;

	public const float FUZZ_DIST = 1E-06f;

	public const float FUZZ_RAD = 5E-06f;

	public const float PI = (float)Math.PI;

	public const float TWOPI = (float)Math.PI * 2f;

	internal static float Determinant(float a11, float a12, float a21, float a22)
	{
		return a11 * a22 - a12 * a21;
	}

	internal static float Determinant(PointGeo a, PointGeo b)
	{
		return a.X * b.Y - a.Y * b.X;
	}

	internal static bool FZero(float a, float fuzz)
	{
		return Math.Abs(a) <= fuzz;
	}

	internal static bool FZero(double a, double fuzz)
	{
		return Math.Abs(a) <= fuzz;
	}

	internal static bool FEqual(float a, float b, float fuzz)
	{
		return Math.Abs(a - b) <= fuzz;
	}

	internal static bool FEqual(double a, double b, double fuzz)
	{
		return Math.Abs(a - b) <= fuzz;
	}

	internal static PointGeo TransformPoint(Matrix m, PointGeo p)
	{
		PointGeo pointGeo = new PointGeo(0f, 0f);
		pointGeo.X = (float)m.M11 * p.X + (float)m.M12 * p.Y;
		pointGeo.Y = (float)m.M21 * p.X + (float)m.M22 * p.Y;
		return pointGeo;
	}

	internal static bool Collinear(PointGeo a, PointGeo b, PointGeo p, float tolerance)
	{
		PointGeo b2 = p - a;
		PointGeo pointGeo = b - a;
		float length = pointGeo.Length;
		if (!FZero(length, tolerance))
		{
			return FZero(Determinant(pointGeo, b2), 2f * length * tolerance);
		}
		return true;
	}
}
