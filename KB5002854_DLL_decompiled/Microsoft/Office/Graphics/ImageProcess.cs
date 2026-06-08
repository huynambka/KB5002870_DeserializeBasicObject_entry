using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.Office.Graphics;

public class ImageProcess : IDisposable
{
	private unsafe Pixels* m_pPixels;

	public unsafe ImageProcess(IntPtr imageBytePtr, int width, int height, int stride, GelPixelFormat pixelFormat)
	{
		//IL_0061: Expected I, but got I8
		//IL_001a: Expected I8, but got I
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(32uL);
		Pixels* p = (Pixels*)ptr;
		try
		{
			*(long*)ptr = (nint)imageBytePtr.ToPointer();
			*(int*)((ulong)(nint)ptr + 8uL) = width;
			*(int*)((ulong)(nint)ptr + 12uL) = height;
			*(int*)((ulong)(nint)ptr + 16uL) = stride;
			*(GelPixelFormat*)((ulong)(nint)ptr + 24uL) = pixelFormat;
			*(sbyte*)((ulong)(nint)ptr + 28uL) = 0;
			if (pixelFormat == GelPixelFormat.Format24bppRGB)
			{
				*(sbyte*)((ulong)(nint)ptr + 20uL) = 3;
			}
			else
			{
				*(sbyte*)((ulong)(nint)ptr + 20uL) = 4;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		m_pPixels = (Pixels*)ptr;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool DeNoise(double deNoisePercentage)
	{
		Pixels* pPixels = m_pPixels;
		if (pPixels != null)
		{
			return global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EPixels_002EDeNoise(pPixels, deNoisePercentage);
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Sharpen(double sharpPercentage)
	{
		//IL_001f: Expected I, but got I8
		//IL_003e: Expected I, but got I8
		bool result = false;
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(40uL);
		SharpenFilter1D* p = (SharpenFilter1D*)ptr;
		SharpenFilter1D* ptr2;
		try
		{
			ptr2 = global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002ESharpenFilter1D_002E_007Bctor_007D((SharpenFilter1D*)ptr, sharpPercentage);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		if (ptr2 != null)
		{
			if (*(int*)((ulong)(nint)ptr2 + 16uL) > 1)
			{
				result = Convolve1D((Filter1D*)ptr2);
			}
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, void*>)(*(ulong*)(*(ulong*)ptr2)))((nint)ptr2, 1u);
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Blur(double blurPercentage)
	{
		//IL_001d: Expected I, but got I8
		//IL_003e: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(40uL);
		BlurFilter1D* p = (BlurFilter1D*)ptr;
		BlurFilter1D* ptr2;
		try
		{
			ptr2 = global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EBlurFilter1D_002E_007Bctor_007D((BlurFilter1D*)ptr, blurPercentage);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.delete(p, null);
			throw;
		}
		bool result = false;
		if (ptr2 != null)
		{
			if (*(int*)((ulong)(nint)ptr2 + 16uL) > 1)
			{
				result = Convolve1D((Filter1D*)ptr2);
			}
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, void*>)(*(ulong*)(*(ulong*)ptr2)))((nint)ptr2, 1u);
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool AdjustGamma(double gamma)
	{
		//IL_00a4: Expected I, but got I8
		if (gamma < 0.0)
		{
			gamma = 0.0;
		}
		gamma = ((!(gamma >= 9.999999717180685E-10)) ? 32.0 : (1.0 / gamma));
		if (gamma > 32.0)
		{
			gamma = 32.0;
		}
		int num = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0BAA_0040E _0024ArrayType_0024_0024_0024BY0BAA_0040E);
		_0024ArrayType_0024_0024_0024BY0BAA_0040E* ptr = &_0024ArrayType_0024_0024_0024BY0BAA_0040E;
		do
		{
			double num2 = System.Math.Floor(System.Math.Pow((double)num / 255.0, gamma) * 255.0);
			int num3 = (int)((!(num2 < 256.0)) ? 255 : ((uint)num2 & 0xFF));
			*(sbyte*)ptr = (sbyte)num3;
			num++;
			ptr = (_0024ArrayType_0024_0024_0024BY0BAA_0040E*)((ulong)(nint)ptr + 1uL);
		}
		while (num < 256);
		global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EPixels_002EPointOp(m_pPixels, (byte*)(&_0024ArrayType_0024_0024_0024BY0BAA_0040E));
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool AdjustBrightnessAndContrast(double brightnessPercentage, double contrastPercentage)
	{
		//IL_00da: Expected I, but got I8
		//IL_01f6: Expected I, but got I8
		//IL_0177: Expected I, but got I8
		double num = brightnessPercentage / 100.0;
		double num2 = (contrastPercentage - 50.0) / 50.0;
		int num3 = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0BAA_0040E _0024ArrayType_0024_0024_0024BY0BAA_0040E);
		if (num2 <= 0.0)
		{
			double num4 = num2 + 1.0;
			double num5 = 1.0 - (1.0 - num4 + num4 * 2.0);
			double num6 = (1.0 - num5) * num + num5;
			double num7 = num6 * 255.0;
			_0024ArrayType_0024_0024_0024BY0BAA_0040E* ptr = &_0024ArrayType_0024_0024_0024BY0BAA_0040E;
			do
			{
				double num8 = (double)num3 * num4 + num7;
				int num9 = (int)((!(num8 < 255.0)) ? 255 : ((num8 > 0.0) ? ((uint)num8 & 0xFF) : 0));
				*(sbyte*)ptr = (sbyte)num9;
				num3++;
				ptr = (_0024ArrayType_0024_0024_0024BY0BAA_0040E*)((ulong)(nint)ptr + 1uL);
			}
			while (num3 <= 255);
		}
		else
		{
			double num10 = 1.0 - num2;
			double num11 = 1.0 - (1.0 - num10 + num10 * 2.0);
			double num12 = (1.0 - num11) * (1.0 - num) + num11;
			if (num10 == 0.0)
			{
				double num13 = num12 * 256.0;
				if (0.0 < num13)
				{
					_0024ArrayType_0024_0024_0024BY0BAA_0040E* ptr2 = &_0024ArrayType_0024_0024_0024BY0BAA_0040E;
					while (num3 < 256)
					{
						*(sbyte*)ptr2 = 0;
						num3++;
						ptr2 = (_0024ArrayType_0024_0024_0024BY0BAA_0040E*)((ulong)(nint)ptr2 + 1uL);
						if (!((double)num3 < num13))
						{
							break;
						}
					}
				}
				long num14 = num3;
				if (num14 < 256)
				{
					// IL initblk instruction
					System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned((ref *(_003F*)num14) + (ref *(_003F*)(&_0024ArrayType_0024_0024_0024BY0BAA_0040E)), -1, 256L - (long)num3);
				}
			}
			else
			{
				double num15 = num12 * 255.0;
				_0024ArrayType_0024_0024_0024BY0BAA_0040E* ptr3 = &_0024ArrayType_0024_0024_0024BY0BAA_0040E;
				do
				{
					double num16 = ((double)num3 - num15) / num10;
					int num17 = (int)((!(num16 < 255.0)) ? 255 : ((num16 > 0.0) ? ((uint)num16 & 0xFF) : 0));
					*(sbyte*)ptr3 = (sbyte)num17;
					num3++;
					ptr3 = (_0024ArrayType_0024_0024_0024BY0BAA_0040E*)((ulong)(nint)ptr3 + 1uL);
				}
				while (num3 < 256);
			}
		}
		global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EPixels_002EPointOp(m_pPixels, (byte*)(&_0024ArrayType_0024_0024_0024BY0BAA_0040E));
		return true;
	}

	private void _007EImageProcess()
	{
		_0021ImageProcess();
	}

	private unsafe void _0021ImageProcess()
	{
		//IL_001a: Expected I, but got I8
		Pixels* pPixels = m_pPixels;
		if (pPixels != null)
		{
			global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EPixels_002E__delDtor(pPixels, 1u);
			m_pPixels = null;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool Convolve1D(Filter1D* pFilter)
	{
		//IL_00ed: Expected I, but got I8
		//IL_0066: Expected I4, but got I8
		//IL_00a1: Expected I8, but got I
		int num = *(int*)((ulong)(nint)pFilter + 16uL);
		Pixels* pPixels = m_pPixels;
		int num2 = *(int*)((ulong)(nint)pPixels + 8uL);
		if (num <= num2)
		{
			int num3 = *(int*)((ulong)(nint)pPixels + 12uL);
			if (num <= num3)
			{
				byte b = *(byte*)((ulong)(nint)pPixels + 20uL);
				if ((uint)b < 3u)
				{
					return false;
				}
				int num4 = *(int*)((ulong)(nint)pPixels + 12uL);
				ulong num5 = (ulong)(*(int*)((ulong)(nint)pPixels + 16uL) * num4);
				void* ptr = global::_003CModule_003E.Ofc_002EMalloc(num5);
				// IL initblk instruction
				System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(ptr, 0, num5);
				void* ptr2 = global::_003CModule_003E.Ofc_002EMalloc(32uL);
				Pixels* p = (Pixels*)ptr2;
				try
				{
					Pixels* pPixels2 = m_pPixels;
					GelPixelFormat gelPixelFormat = *(GelPixelFormat*)((ulong)(nint)pPixels2 + 24uL);
					int num6 = *(int*)((ulong)(nint)pPixels2 + 16uL);
					int num7 = *(int*)((ulong)(nint)pPixels2 + 12uL);
					int num8 = *(int*)((ulong)(nint)pPixels2 + 8uL);
					*(long*)ptr2 = (nint)ptr;
					*(int*)((ulong)(nint)ptr2 + 8uL) = num8;
					*(int*)((ulong)(nint)ptr2 + 12uL) = num7;
					*(int*)((ulong)(nint)ptr2 + 16uL) = num6;
					*(GelPixelFormat*)((ulong)(nint)ptr2 + 24uL) = gelPixelFormat;
					*(sbyte*)((ulong)(nint)ptr2 + 28uL) = 1;
					if (gelPixelFormat == GelPixelFormat.Format24bppRGB)
					{
						*(sbyte*)((ulong)(nint)ptr2 + 20uL) = 3;
					}
					else
					{
						*(sbyte*)((ulong)(nint)ptr2 + 20uL) = 4;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.delete(p, null);
					throw;
				}
				int num9 = 0;
				Pixels* pPixels3 = m_pPixels;
				if (0 < *(int*)((ulong)(nint)pPixels3 + 12uL))
				{
					int num10 = *(int*)((ulong)(nint)pPixels3 + 8uL);
					do
					{
						int num11 = 0;
						if (0 < num10)
						{
							do
							{
								Color color = global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EPixels_002EConvolvePixelInX(pPixels3, num9, num11, pFilter);
								global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EPixels_002ESetPixel((Pixels*)ptr2, num9, num11, color);
								num11++;
								pPixels3 = m_pPixels;
								num10 = *(int*)((ulong)(nint)pPixels3 + 8uL);
							}
							while (num11 < num10);
						}
						num9++;
						pPixels3 = m_pPixels;
					}
					while (num9 < *(int*)((ulong)(nint)pPixels3 + 12uL));
				}
				int num12 = 0;
				pPixels = m_pPixels;
				if (0 < *(int*)((ulong)(nint)pPixels + 12uL))
				{
					int num13 = *(int*)((ulong)(nint)pPixels + 8uL);
					do
					{
						int num14 = 0;
						if (0 < num13)
						{
							do
							{
								Color color2 = global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EPixels_002EConvolvePixelInY((Pixels*)ptr2, num12, num14, pFilter);
								global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EPixels_002ESetPixel(m_pPixels, num12, num14, color2);
								num14++;
								num13 = *(int*)((ulong)(nint)m_pPixels + 8uL);
							}
							while (num14 < num13);
						}
						num12++;
					}
					while (num12 < *(int*)((ulong)(nint)m_pPixels + 12uL));
				}
				global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EPixels_002E__delDtor((Pixels*)ptr2, 1u);
				return true;
			}
		}
		return false;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021ImageProcess();
			return;
		}
		try
		{
			_0021ImageProcess();
		}
		finally
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~ImageProcess()
	{
		Dispose(A_0: false);
	}
}
