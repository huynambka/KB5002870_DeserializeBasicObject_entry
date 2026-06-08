using System.Runtime.CompilerServices;

namespace Microsoft.Office.Graphics;

public struct VectorUV
{
	public float U;

	public float V;

	public double Length
	{
		get
		{
			double num = V;
			double num2 = U;
			return global::_003CModule_003E.sqrtf((float)(num2 * num2 + num * num));
		}
	}

	public VectorUV(float u, float v)
	{
		U = u;
		V = v;
	}

	public static VectorUV operator +(VectorUV a, VectorUV b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out VectorUV result);
		result.U = (float)((double)a.U + (double)b.U);
		result.V = (float)((double)a.V + (double)b.V);
		return result;
	}

	public static VectorUV operator -(VectorUV a)
	{
		float v = 0f - a.V;
		float u = 0f - a.U;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out VectorUV result);
		result.U = u;
		result.V = v;
		return result;
	}

	public static VectorUV operator -(VectorUV a, VectorUV b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out VectorUV result);
		result.U = (float)((double)a.U - (double)b.U);
		result.V = (float)((double)a.V - (double)b.V);
		return result;
	}

	public static VectorUV operator *(VectorUV a, float scale)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out VectorUV result);
		result.U = (float)((double)a.U * (double)scale);
		result.V = (float)((double)a.V * (double)scale);
		return result;
	}

	public static VectorUV operator *(VectorUV a, VectorUV b)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out VectorUV result);
		result.U = (float)((double)a.U * (double)b.U);
		result.V = (float)((double)a.V * (double)b.V);
		return result;
	}

	public static VectorUV operator /(VectorUV a, float scale)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out VectorUV result);
		result.U = (float)((double)a.U / (double)scale);
		result.V = (float)((double)a.V / (double)scale);
		return result;
	}

	public double Cross(VectorUV a)
	{
		return (double)U * (double)a.V - (double)V * (double)a.U;
	}
}
