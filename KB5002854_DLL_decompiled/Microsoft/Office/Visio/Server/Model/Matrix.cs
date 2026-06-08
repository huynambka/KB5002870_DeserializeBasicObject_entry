using System;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Matrix
{
	public static readonly Matrix Identity = new Matrix(1.0, 0.0, 0.0, 1.0, 0.0, 0.0);

	private double m11;

	private double m12;

	private double m21;

	private double m22;

	private double offsetX;

	private double offsetY;

	public double M11
	{
		get
		{
			return m11;
		}
		set
		{
			m11 = value;
		}
	}

	public double M12
	{
		get
		{
			return m12;
		}
		set
		{
			m12 = value;
		}
	}

	public double M21
	{
		get
		{
			return m21;
		}
		set
		{
			m21 = value;
		}
	}

	public double M22
	{
		get
		{
			return m22;
		}
		set
		{
			m22 = value;
		}
	}

	public double OffsetX
	{
		get
		{
			return offsetX;
		}
		set
		{
			offsetX = value;
		}
	}

	public double OffsetY
	{
		get
		{
			return offsetY;
		}
		set
		{
			offsetY = value;
		}
	}

	public Matrix(double m11, double m12, double m21, double m22, double dx, double dy)
	{
		this.m11 = m11;
		this.m12 = m12;
		this.m21 = m21;
		this.m22 = m22;
		offsetX = dx;
		offsetY = dy;
	}

	public Matrix()
	{
	}

	public static Matrix Append(Matrix matrix1, Matrix matrix2)
	{
		double m11Val = matrix1.m11 * matrix2.m11 + matrix1.m12 * matrix2.m21;
		double m12Val = matrix1.m11 * matrix2.m12 + matrix1.m12 * matrix2.m22;
		double m21Val = matrix1.m21 * matrix2.m11 + matrix1.m22 * matrix2.m21;
		double m22Val = matrix1.m21 * matrix2.m12 + matrix1.m22 * matrix2.m22;
		double offsetXVal = matrix1.offsetX * matrix2.m11 + matrix1.offsetY * matrix2.m21 + matrix2.offsetX;
		double offsetYVal = matrix1.offsetX * matrix2.m12 + matrix1.offsetY * matrix2.m22 + matrix2.offsetY;
		Matrix matrix3 = new Matrix();
		matrix3.SetMatrixInternal(m11Val, m12Val, m21Val, m22Val, offsetXVal, offsetYVal);
		return matrix3;
	}

	public bool IsIdentity()
	{
		if (M11 == 1.0 && M12 == 0.0 && M21 == 0.0 && M22 == 1.0 && OffsetX == 0.0)
		{
			return OffsetY == 0.0;
		}
		return false;
	}

	public Point TransformPoint(Point point)
	{
		double x = M11 * point.X + M12 * point.Y + OffsetX;
		double y = M21 * point.X + M22 * point.Y + OffsetY;
		return new Point(x, y);
	}

	public Point InvertTransformPoint(Point point)
	{
		double num = point.X - OffsetX;
		double num2 = point.Y - OffsetY;
		if (IsIdentity())
		{
			return point;
		}
		double[,] array = new double[2, 3];
		array[0, 0] = M11;
		array[0, 1] = M12;
		array[1, 0] = M21;
		array[1, 1] = M22;
		array[0, 2] = num;
		array[1, 2] = num2;
		if (Math.Abs(array[0, 0]) < Math.Abs(array[1, 0]))
		{
			for (int i = 0; i < 3; i = checked(i + 1))
			{
				double num3 = array[0, i];
				array[0, i] = array[1, i];
				array[1, i] = num3;
			}
		}
		double num4 = (0.0 - array[1, 0]) / array[0, 0];
		array[1, 0] += num4 * array[0, 0];
		array[1, 1] += num4 * array[0, 1];
		array[1, 2] += num4 * array[0, 2];
		num2 = array[1, 2] / array[1, 1];
		num = (array[0, 2] - array[0, 1] * num2) / array[0, 0];
		return new Point(num, num2);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5}", m11, m12, m21, m22, offsetX, offsetY);
	}

	public void SetMatrixInternal(double m11Val, double m12Val, double m21Val, double m22Val, double offsetXVal, double offsetYVal)
	{
		m11 = m11Val;
		m12 = m12Val;
		m21 = m21Val;
		m22 = m22Val;
		offsetX = offsetXVal;
		offsetY = offsetYVal;
	}

	public void Scaling(double scale)
	{
		m11 *= scale;
		m12 *= scale;
		m21 *= scale;
		m22 *= scale;
		offsetX *= scale;
		offsetY *= scale;
	}
}
