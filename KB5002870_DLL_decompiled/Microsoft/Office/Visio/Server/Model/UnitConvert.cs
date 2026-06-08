using System;

namespace Microsoft.Office.Visio.Server.Model;

internal static class UnitConvert
{
	private const double PointsFactor = 1.0 / 72.0;

	private const double DegreesFactor = Math.PI / 180.0;

	private const double PercentFactor = 0.01;

	private const double ArtLengthFactor = 7.874015748031496E-05;

	private const double ArtAngleFactor = 1.6666666666666667E-05;

	private const double ArtToPercentFactor = 0.001;

	private const double ArtToFractionFactor = 1E-05;

	public static double PointsToDefault(double value)
	{
		return value * (1.0 / 72.0);
	}

	public static double DegreesToDefault(double value)
	{
		return value * (Math.PI / 180.0);
	}

	public static double PercentToDefault(double value)
	{
		return value * 0.01;
	}

	public static double DefaultToPercent(double value)
	{
		return value / 0.01;
	}

	public static double ArtToDefaultLength(double value)
	{
		return PointsToDefault(value * 7.874015748031496E-05);
	}

	public static double ArtToDefaultAngle(double value)
	{
		return DegreesToDefault(value * 1.6666666666666667E-05);
	}

	public static double ArtToPercent(double value)
	{
		return PercentToDefault(value * 0.001);
	}

	public static double ArtToFraction(double value)
	{
		return value * 1E-05;
	}
}
