using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using GEL;
using Gfx;
using Math;
using Ofc;

namespace Microsoft.Office.Graphics;

public class EffectParams : IDisposable
{
	private unsafe TCntPtr_003CGfx_003A_003AIEffectParams_003E* m_ppEffectParams;

	public unsafe ParamSoftEdges SoftEdges
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppEffectParams = *(long*)m_ppEffectParams;
			GEL.ParamSoftEdges* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamSoftEdges*>)(*(ulong*)(*(long*)ppEffectParams + 64)))((nint)ppEffectParams);
			if (ptr != null)
			{
				return new ParamSoftEdges((float)(*(double*)ptr));
			}
			return null;
		}
		set
		{
			//IL_003d: Expected I, but got I8
			//IL_003d: Expected I, but got I8
			//IL_0027: Expected I, but got I8
			//IL_0027: Expected I, but got I8
			if ((object)value != null)
			{
				long ppEffectParams = *(long*)m_ppEffectParams;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.ParamSoftEdges paramSoftEdges);
				*(double*)(&paramSoftEdges) = value.Radius;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamSoftEdges*, byte>)(*(ulong*)(*(long*)ppEffectParams + 144)))((nint)ppEffectParams, &paramSoftEdges);
			}
			else
			{
				long ppEffectParams2 = *(long*)m_ppEffectParams;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppEffectParams2 + 104)))((nint)ppEffectParams2);
			}
		}
	}

	public unsafe ParamReflection Reflection
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppEffectParams = *(long*)m_ppEffectParams;
			GEL.ParamReflection* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamReflection*>)(*(ulong*)(*(long*)ppEffectParams + 56)))((nint)ppEffectParams);
			if (ptr != null)
			{
				return ParamReflection.MakeExternal(ptr);
			}
			return null;
		}
		set
		{
			//IL_0039: Expected I, but got I8
			//IL_0039: Expected I, but got I8
			//IL_0023: Expected I, but got I8
			//IL_0023: Expected I, but got I8
			if ((object)value != null)
			{
				long ppEffectParams = *(long*)m_ppEffectParams;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.ParamReflection paramReflection);
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamReflection*, byte>)(*(ulong*)(*(long*)ppEffectParams + 136)))((nint)ppEffectParams, ParamReflection.GetInternal(&paramReflection, value));
			}
			else
			{
				long ppEffectParams2 = *(long*)m_ppEffectParams;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppEffectParams2 + 96)))((nint)ppEffectParams2);
			}
		}
	}

	public unsafe ParamInnerShadow InnerShadow
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppEffectParams = *(long*)m_ppEffectParams;
			GEL.ParamInnerShadow* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamInnerShadow*>)(*(ulong*)(*(long*)ppEffectParams + 48)))((nint)ppEffectParams);
			if (ptr != null)
			{
				return ParamInnerShadow.MakeExternal(ptr);
			}
			return null;
		}
		set
		{
			//IL_0039: Expected I, but got I8
			//IL_0039: Expected I, but got I8
			//IL_0023: Expected I, but got I8
			//IL_0023: Expected I, but got I8
			if ((object)value != null)
			{
				long ppEffectParams = *(long*)m_ppEffectParams;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.ParamInnerShadow paramInnerShadow);
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamInnerShadow*, byte>)(*(ulong*)(*(long*)ppEffectParams + 128)))((nint)ppEffectParams, ParamInnerShadow.GetInternal(&paramInnerShadow, value));
			}
			else
			{
				long ppEffectParams2 = *(long*)m_ppEffectParams;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppEffectParams2 + 88)))((nint)ppEffectParams2);
			}
		}
	}

	public unsafe ParamShadow Shadow
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppEffectParams = *(long*)m_ppEffectParams;
			GEL.ParamShadow* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamShadow*>)(*(ulong*)(*(long*)ppEffectParams + 40)))((nint)ppEffectParams);
			if (ptr != null)
			{
				return ParamShadow.MakeExternal(ptr);
			}
			return null;
		}
		set
		{
			//IL_0036: Expected I, but got I8
			//IL_0036: Expected I, but got I8
			//IL_0020: Expected I, but got I8
			//IL_0020: Expected I, but got I8
			if ((object)value != null)
			{
				long ppEffectParams = *(long*)m_ppEffectParams;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.ParamShadow paramShadow);
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamShadow*, byte>)(*(ulong*)(*(long*)ppEffectParams + 120)))((nint)ppEffectParams, ParamShadow.GetInternal(&paramShadow, value));
			}
			else
			{
				long ppEffectParams2 = *(long*)m_ppEffectParams;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppEffectParams2 + 80)))((nint)ppEffectParams2);
			}
		}
	}

	public unsafe ParamGlow Glow
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppEffectParams = *(long*)m_ppEffectParams;
			GEL.ParamGlow* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamGlow*>)(*(ulong*)(*(long*)ppEffectParams + 32)))((nint)ppEffectParams);
			if (ptr != null)
			{
				return ParamGlow.MakeExternal(ptr);
			}
			return null;
		}
		set
		{
			//IL_0036: Expected I, but got I8
			//IL_0036: Expected I, but got I8
			//IL_0020: Expected I, but got I8
			//IL_0020: Expected I, but got I8
			if ((object)value != null)
			{
				long ppEffectParams = *(long*)m_ppEffectParams;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.ParamGlow paramGlow);
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, GEL.ParamGlow*, byte>)(*(ulong*)(*(long*)ppEffectParams + 112)))((nint)ppEffectParams, ParamGlow.GetInternal(&paramGlow, value));
			}
			else
			{
				long ppEffectParams2 = *(long*)m_ppEffectParams;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ppEffectParams2 + 72)))((nint)ppEffectParams2);
			}
		}
	}

	public unsafe EffectFlags EffectFlags
	{
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppEffectParams = *(long*)m_ppEffectParams;
			return (EffectFlags)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IEffectParams.EffectFlags>)(*(ulong*)(*(long*)ppEffectParams + 24)))((nint)ppEffectParams);
		}
	}

	public unsafe bool HasAnyEffect
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0013: Expected I, but got I8
			//IL_0013: Expected I, but got I8
			long ppEffectParams = *(long*)m_ppEffectParams;
			return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ppEffectParams + 16)))((nint)ppEffectParams) != 0;
		}
	}

	public unsafe EffectParams()
	{
		//IL_002c: Expected I, but got I8
		//IL_0046: Expected I8, but got I
		//IL_0042: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		void* ptr = global::_003CModule_003E.Ofc_002EMalloc(8uL);
		*(long*)ptr = 0L;
		m_ppEffectParams = (TCntPtr_003CGfx_003A_003AIEffectParams_003E*)ptr;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIEffectParams_003E tCntPtr_003CGfx_003A_003AIEffectParams_003E);
		TCntPtr_003CGfx_003A_003AIEffectParams_003E* ptr2 = global::_003CModule_003E.Gfx_002EIEffectParams_002ECreate(&tCntPtr_003CGfx_003A_003AIEffectParams_003E);
		try
		{
			TCntPtr_003CGfx_003A_003AIEffectParams_003E* ppEffectParams = m_ppEffectParams;
			IEffectParams* ptr3 = (IEffectParams*)(*(ulong*)ptr2);
			*(long*)ptr2 = 0L;
			ulong num = *(ulong*)ppEffectParams;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			*(long*)ppEffectParams = (nint)ptr3;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIEffectParams_003E*, void>)(&global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIEffectParams_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIEffectParams_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CGfx_003A_003AIEffectParams_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIEffectParams_003E)) + 8)))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIEffectParams_003E)));
		}
	}

	private void _007EEffectParams()
	{
		_0021EffectParams();
	}

	private unsafe void _0021EffectParams()
	{
		//IL_002c: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AIEffectParams_003E* ppEffectParams = m_ppEffectParams;
		if (ppEffectParams != null)
		{
			TCntPtr_003CGfx_003A_003AIEffectParams_003E* ptr = ppEffectParams;
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
			global::_003CModule_003E.delete(ptr);
			m_ppEffectParams = null;
		}
	}

	public unsafe Rect Measure(Rect sourceBounds, Matrix9A preTransform, float fontHeightInPts, float actualLineAscent, float actualLineDescent, Rect rectOverride, CustomRotation rotation)
	{
		//IL_003f: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		long ppEffectParams = *(long*)m_ppEffectParams;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003Cdouble_003E tRect_003Cdouble_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Matrix9A matrix9A);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
		TRect_003Cdouble_003E* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TRect_003Cdouble_003E*, TRect_003Cdouble_003E*, GEL.Matrix9A*, double, double, double, TRect_003Cdouble_003E*, GEL.CustomRotation, TRect_003Cdouble_003E*>)(*(ulong*)(*(long*)ppEffectParams + 152)))((nint)ppEffectParams, &tRect_003Cdouble_003E, (TRect_003Cdouble_003E*)sourceBounds.GetInternal(&rect), preTransform.GetInternal(&matrix9A), fontHeightInPts, actualLineAscent, actualLineDescent, (TRect_003Cdouble_003E*)rectOverride.GetInternal(&rect2), (GEL.CustomRotation)rotation);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect3);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock(ref rect3, ptr, 32);
		return Rect.MakeExternal(&rect3);
	}

	public unsafe Rect Measure(Rect sourceBounds)
	{
		//IL_007e: Expected I, but got I8
		//IL_007e: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003Cdouble_003E tRect_003Cdouble_003E);
		*(double*)(&tRect_003Cdouble_003E) = 1.0;
		System.Runtime.CompilerServices.Unsafe.As<TRect_003Cdouble_003E, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tRect_003Cdouble_003E, 8)) = 1.0;
		System.Runtime.CompilerServices.Unsafe.As<TRect_003Cdouble_003E, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tRect_003Cdouble_003E, 16)) = 0.0;
		System.Runtime.CompilerServices.Unsafe.As<TRect_003Cdouble_003E, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tRect_003Cdouble_003E, 24)) = 0.0;
		long ppEffectParams = *(long*)m_ppEffectParams;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003Cdouble_003E tRect_003Cdouble_003E2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
		TRect_003Cdouble_003E* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TRect_003Cdouble_003E*, TRect_003Cdouble_003E*, GEL.Matrix9A*, double, double, double, TRect_003Cdouble_003E*, GEL.CustomRotation, TRect_003Cdouble_003E*>)(*(ulong*)(*(long*)ppEffectParams + 152)))((nint)ppEffectParams, &tRect_003Cdouble_003E2, (TRect_003Cdouble_003E*)sourceBounds.GetInternal(&rect), global::_003CModule_003E.GEL_002EGetIdentityMatrix(), 0.0, 0.0, 0.0, &tRect_003Cdouble_003E, (GEL.CustomRotation)0);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock(ref rect2, ptr, 32);
		return Rect.MakeExternal(&rect2);
	}

	internal unsafe static IEffectParams* GetInternal(EffectParams effectParams)
	{
		//IL_0008: Expected I, but got I8
		return (IEffectParams*)(*(ulong*)effectParams.m_ppEffectParams);
	}

	internal unsafe static EffectParams MakeExternal(IEffectParams* gfxEffectParams)
	{
		EffectParams effectParams = new EffectParams();
		global::_003CModule_003E.Ofc_002ETCntPtr_003CGfx_003A_003AIEffectParams_003E_002E_003D(effectParams.m_ppEffectParams, gfxEffectParams);
		return effectParams;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021EffectParams();
			return;
		}
		try
		{
			_0021EffectParams();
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

	~EffectParams()
	{
		Dispose(A_0: false);
	}
}
