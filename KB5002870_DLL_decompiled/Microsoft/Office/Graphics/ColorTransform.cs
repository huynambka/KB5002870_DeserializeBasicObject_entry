using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Ofc;

namespace Microsoft.Office.Graphics;

public class ColorTransform
{
	private unsafe TCntPtr_003CGfx_003A_003AIColorTransform_003E* m_ppColorTransform;

	public unsafe ColorTransform()
	{
		//IL_002c: Expected I, but got I8
		//IL_0046: Expected I8, but got I
		//IL_0042: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppColorTransform = (TCntPtr_003CGfx_003A_003AIColorTransform_003E*)ptr;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIColorTransform_003E tCntPtr_003CGfx_003A_003AIColorTransform_003E);
		TCntPtr_003CGfx_003A_003AIColorTransform_003E* ptr2 = global::_003CModule_003E.Gfx_002EIColorTransform_002ECreate(&tCntPtr_003CGfx_003A_003AIColorTransform_003E);
		try
		{
			TCntPtr_003CGfx_003A_003AIColorTransform_003E* ppColorTransform = m_ppColorTransform;
			IColorTransform* ptr3 = (IColorTransform*)(*(ulong*)ptr2);
			*(long*)ptr2 = 0L;
			ulong num = *(ulong*)ppColorTransform;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppColorTransform = (nint)ptr3;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIColorTransform_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIColorTransform_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIColorTransform_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIColorTransform_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIColorTransform_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIColorTransform_003E)));
		}
	}

	public unsafe void SetRecolor(Color darkColor, Color brightColor)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppColorTransform = *(long*)m_ppColorTransform;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Color*, GEL.Color*, void>)(*(ulong*)(*(long*)ppColorTransform + 24)))((nint)ppColorTransform, darkColor.GetInternal(&color), brightColor.GetInternal(&color2));
	}

	public unsafe void SetHueSaturationLuminance(float hue, float saturation, float luminance)
	{
		//IL_0018: Expected I, but got I8
		//IL_0018: Expected I, but got I8
		long ppColorTransform = *(long*)m_ppColorTransform;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, float, float, float, void>)(*(ulong*)(*(long*)ppColorTransform + 32)))((nint)ppColorTransform, hue, saturation, luminance);
	}

	public unsafe void SetBrightnessContrast(float brightness, float contrast)
	{
		//IL_0017: Expected I, but got I8
		//IL_0017: Expected I, but got I8
		long ppColorTransform = *(long*)m_ppColorTransform;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, float, float, void>)(*(ulong*)(*(long*)ppColorTransform + 40)))((nint)ppColorTransform, brightness, contrast);
	}

	public unsafe void SetColorTint(float hue, float amount)
	{
		//IL_0017: Expected I, but got I8
		//IL_0017: Expected I, but got I8
		long ppColorTransform = *(long*)m_ppColorTransform;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, float, float, void>)(*(ulong*)(*(long*)ppColorTransform + 48)))((nint)ppColorTransform, hue, amount);
	}

	public unsafe void SetThreshold(float contrast)
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppColorTransform = *(long*)m_ppColorTransform;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, float, void>)(*(ulong*)(*(long*)ppColorTransform + 56)))((nint)ppColorTransform, contrast);
	}

	public unsafe void SetDuoTone(Color srcColor, Color destColor)
	{
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long ppColorTransform = *(long*)m_ppColorTransform;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Color color2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.Color*, GEL.Color*, void>)(*(ulong*)(*(long*)ppColorTransform + 64)))((nint)ppColorTransform, srcColor.GetInternal(&color), destColor.GetInternal(&color2));
	}

	public unsafe void SetGrayscale([MarshalAs(UnmanagedType.U1)] bool fGrayScaleEnabled)
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		long ppColorTransform = *(long*)m_ppColorTransform;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte, void>)(*(ulong*)(*(long*)ppColorTransform + 72)))((nint)ppColorTransform, fGrayScaleEnabled ? ((byte)1) : ((byte)0));
	}

	internal unsafe IColorTransform* GetInternal()
	{
		//IL_0008: Expected I, but got I8
		return (IColorTransform*)(*(ulong*)m_ppColorTransform);
	}

	internal unsafe static ColorTransform MakeExternal(IColorTransform* gfxColorTransform)
	{
		ColorTransform colorTransform = new ColorTransform();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIColorTransform_003E_002E_003D(colorTransform.m_ppColorTransform, gfxColorTransform);
		return colorTransform;
	}
}
