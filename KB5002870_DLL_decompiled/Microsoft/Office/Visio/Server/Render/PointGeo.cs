using System;

namespace Microsoft.Office.Visio.Server.Render;

internal class PointGeo
{
	private float x;

	private float y;

	internal float X
	{
		get
		{
			return x;
		}
		set
		{
			x = value;
		}
	}

	internal float Y
	{
		get
		{
			return y;
		}
		set
		{
			y = value;
		}
	}

	internal float Length => (float)Math.Sqrt(x * x + y * y);

	internal PointGeo(float x, float y)
	{
		this.x = x;
		this.y = y;
	}

	public static PointGeo operator +(PointGeo a, PointGeo b)
	{
		return new PointGeo(a.X + b.X, a.Y + b.Y);
	}

	public static PointGeo operator -(PointGeo a, PointGeo b)
	{
		return new PointGeo(a.X - b.X, a.Y - b.Y);
	}

	public static float operator *(PointGeo a, PointGeo b)
	{
		return a.X * b.X + a.Y * b.Y;
	}

	public static PointGeo operator -(PointGeo a)
	{
		return new PointGeo(0f - a.X, 0f - a.Y);
	}

	public static PointGeo operator *(PointGeo a, float scale)
	{
		return new PointGeo(a.X * scale, a.Y * scale);
	}

	internal float DotProduct(PointGeo v)
	{
		return x * v.X + y * v.Y;
	}
}
